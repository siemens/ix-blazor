// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SiemensIXBlazor.Enums;
using SiemensIXBlazor.Objects;
using System.Text.Json;

namespace SiemensIXBlazor.Components
{
    public partial class ToastContainer : IAsyncDisposable
    {
        [Parameter, EditorRequired]
        public string Id { get; set; } = string.Empty;
        [Parameter]
        public ToastPosition Position { get; set; } = ToastPosition.BottomRight;
        [Parameter]
        public RenderFragment? ChildContent { get; set; }

        private Lazy<Task<IJSObjectReference>>? _moduleTask;
        private DotNetObjectReference<ToastContainer>? _dotNetReference;
        private readonly Dictionary<string, ToastResult> _toastResults = [];
        private readonly Dictionary<string, JsonElement?> _earlyCloseResults = [];
        private int _pendingShows;
        private bool _disposed;

        public async Task<ToastResult> ShowToast(ToastConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            ObjectDisposedException.ThrowIf(_disposed, this);

            var module = await GetModule();
            ObjectDisposedException.ThrowIf(_disposed, this);
            _dotNetReference ??= DotNetObjectReference.Create(this);

            _pendingShows++;
            try
            {
                var handle = await module.InvokeAsync<string>(
                    "showToast",
                    _dotNetReference,
                    Id,
                    JsonConvert.SerializeObject(config));

                ObjectDisposedException.ThrowIf(_disposed, this);
                var result = new ToastResult(module, handle);
                if (_earlyCloseResults.Remove(handle, out var closedValue))
                    result.NotifyClosed(closedValue);
                else
                    _toastResults[handle] = result;
                return result;
            }
            finally
            {
                if (--_pendingShows == 0)
                {
                    _earlyCloseResults.Clear();
                }
            }
        }

        [JSInvokable]
        public Task ToastClosed(string handle, JsonElement? value)
        {
            if (_disposed)
            {
                return Task.CompletedTask;
            }
            if (_toastResults.Remove(handle, out var result))
                result.NotifyClosed(value);
            else if (_pendingShows > 0)
                _earlyCloseResults.TryAdd(handle, value?.Clone());

            return Task.CompletedTask;
        }

        private Task<IJSObjectReference> GetModule()
        {
            _moduleTask ??= new(() => JSRuntime.InvokeAsync<IJSObjectReference>(
                "import", "./_content/Siemens.IX.Blazor/js/siemens-ix/interops/toastInterop.js").AsTask());

            return _moduleTask.Value;
        }

        public override async ValueTask DisposeAsync()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            try
            {
                if (_moduleTask is not null && _moduleTask.IsValueCreated)
                {
                    var module = await _moduleTask.Value;
                    await module.InvokeVoidAsync("dispose", Id);
                    await module.DisposeAsync();
                }
            }
            catch (JSDisconnectedException)
            {
            }
            finally
            {
                foreach (var result in _toastResults.Values)
                {
                    result.Cancel();
                }
                _toastResults.Clear();
                _earlyCloseResults.Clear();
                _dotNetReference?.Dispose();
                _dotNetReference = null;
            }
        }
    }
}
