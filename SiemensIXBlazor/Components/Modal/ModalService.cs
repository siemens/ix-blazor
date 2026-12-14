// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using System.Text.Json;
using Microsoft.JSInterop;

namespace SiemensIXBlazor.Components.Modal;

internal sealed class ModalRequest
{
    internal ModalRequest(ModalConfig config, IModalInstance instance)
    {
        Config = config;
        Instance = instance;
    }

    public ModalConfig Config { get; }
    internal IModalInstance Instance { get; }
    internal TaskCompletionSource Ready { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
}

/// <summary>
/// Opens and controls modals rendered by <see cref="ModalHost"/>.
/// Register this service and render one <see cref="ModalHost"/> in the application layout.
/// </summary>
public sealed class ModalService
{
    private readonly IJSRuntime _jsRuntime;
    private readonly Dictionary<string, ModalRequest> _requests = new();

    public ModalService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public event Action? Changed;
    private Action? _hostChanged;

    internal void AttachHost(Action changed)
    {
        if (_hostChanged is not null)
            throw new InvalidOperationException("Only one ModalHost may use a ModalService instance.");
        _hostChanged = changed;
        Changed += changed;
    }

    internal void DetachHost(Action changed)
    {
        if (_hostChanged != changed)
        {
            return;
        }
        Changed -= changed;
        _hostChanged = null;
    }

    internal ModalRequest[] Requests => _requests.Values.ToArray();

    public Task<ModalInstance<TReason>> OpenAsync<TReason>(ModalConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);
        if (_hostChanged is null)
            throw new InvalidOperationException("Render a ModalHost before opening a modal.");

        var instance = new ModalInstance<TReason>(this, $"ix-modal-{Guid.NewGuid():N}");
        _requests.Add(instance.Id, new ModalRequest(config, instance));
        Changed?.Invoke();
        return Task.FromResult(instance);
    }

    public Task<ModalInstance<TReason>> ShowAsync<TReason>(ModalConfig config) => OpenAsync<TReason>(config);

    internal async Task CloseAsync<TReason>(ModalInstance<TReason> instance, TReason reason)
    {
        await WaitUntilReadyAsync(instance);
        await _jsRuntime.InvokeVoidAsync("siemensIXInterop.modal.close", instance.Id, reason);
    }

    internal async Task DismissAsync<TReason>(ModalInstance<TReason> instance, TReason? reason)
    {
        await WaitUntilReadyAsync(instance);
        await _jsRuntime.InvokeVoidAsync("siemensIXInterop.modal.dismiss", instance.Id, reason);
    }

    internal Task<bool> BeforeDismissAsync(string id, JsonElement? reason)
    {
        if (!_requests.TryGetValue(id, out var request))
            return Task.FromResult(false);

        return request.Config.BeforeDismiss?.Invoke(reason) ?? Task.FromResult(true);
    }

    internal void HandleClose(string id, JsonElement? reason) => Complete(id, true, reason);

    internal void HandleDismiss(string id, JsonElement? reason) => Complete(id, false, reason);

    private async Task WaitUntilReadyAsync<TReason>(ModalInstance<TReason> instance)
    {
        if (!_requests.TryGetValue(instance.Id, out var request) || request.Instance != instance)
            throw new InvalidOperationException("The modal instance is no longer active.");
        await request.Ready.Task;
        if (!_requests.TryGetValue(instance.Id, out var current) || current != request)
            throw new InvalidOperationException("The modal instance is no longer active.");
    }

    internal void MarkReady(string id)
    {
        if (_requests.TryGetValue(id, out var request))
        {
            request.Ready.TrySetResult();
        }
    }

    private void Complete(string id, bool close, JsonElement? reason)
    {
        if (!_requests.Remove(id, out var request))
        {
            return;
        }
        request.Ready.TrySetCanceled();
        try
        {
            if (close)
            {
                request.Instance.CompleteClose(reason);
            }
            else
            {
                request.Instance.CompleteDismiss(reason);
            }
        }
        finally { Changed?.Invoke(); }
    }

    internal void Abandon(string id)
    {
        if (_requests.Remove(id, out var request))
        {
            request.Ready.TrySetCanceled();
            request.Instance.Cancel();
        }
    }
}
