// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using Microsoft.JSInterop;

namespace SiemensIXBlazor.Interops;

internal sealed class DropdownInterop(IJSRuntime jsRuntime, string elementId, CancellationToken disposalToken) : IAsyncDisposable
{
    private readonly Lazy<Task<IJSObjectReference>> moduleTask = new(() => jsRuntime.InvokeAsync<IJSObjectReference>(
        "import", "./_content/Siemens.IX.Blazor/js/siemens-ix/interops/dropdownInterop.js").AsTask());
    private DotNetObjectReference<object>? dotNetReference;
    private readonly SemaphoreSlim lifecycleGate = new(1, 1);

    public async Task AttachEventAsync(object caller, string elementId, string eventName, string callbackName, bool preventDefault = false)
    {
        await lifecycleGate.WaitAsync();
        try
        {
            disposalToken.ThrowIfCancellationRequested();
            dotNetReference ??= DotNetObjectReference.Create(caller);
            var module = await moduleTask.Value;
            disposalToken.ThrowIfCancellationRequested();
            await module.InvokeVoidAsync("attachEvent", dotNetReference, elementId, eventName, callbackName, preventDefault);
            disposalToken.ThrowIfCancellationRequested();
        }
        finally
        {
            lifecycleGate.Release();
        }
    }

    public Task SetPropertyAsync(string elementId, string propertyName, object propertyValue) =>
        InvokeAsync(module => module.InvokeVoidAsync("setProperty", elementId, propertyName, propertyValue).AsTask());

    public Task SetReferenceAsync(string elementId, string propertyName, object? value) =>
        InvokeAsync(module => module.InvokeVoidAsync("setReference", elementId, propertyName, value).AsTask());

    public Task ShowAtAsync(string elementId, double x, double y) =>
        InvokeAsync(module => module.InvokeVoidAsync("showAt", elementId, x, y).AsTask());

    public Task UpdatePositionAsync(string elementId) =>
        InvokeAsync(module => module.InvokeVoidAsync("updatePosition", elementId).AsTask());

    private async Task InvokeAsync(Func<IJSObjectReference, Task> action)
    {
        await lifecycleGate.WaitAsync();
        try
        {
            disposalToken.ThrowIfCancellationRequested();
            var module = await moduleTask.Value;
            disposalToken.ThrowIfCancellationRequested();
            await action(module);
            disposalToken.ThrowIfCancellationRequested();
        }
        finally
        {
            lifecycleGate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await lifecycleGate.WaitAsync();
        try
        {
            if (moduleTask.IsValueCreated)
            {
                var module = await moduleTask.Value;
                await module.InvokeVoidAsync("detachEvents", elementId);
                await module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
        }
        finally
        {
            dotNetReference?.Dispose();
            dotNetReference = null;
            lifecycleGate.Release();
        }
    }
}
