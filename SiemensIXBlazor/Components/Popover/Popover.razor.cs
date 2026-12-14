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
using SiemensIXBlazor.Enums.Popover;
using SiemensIXBlazor.Interops;

namespace SiemensIXBlazor.Components;

public partial class Popover : IAsyncDisposable
{
    [Parameter, EditorRequired]
    public string Id { get; set; } = string.Empty;

    [Parameter]
    public object? Trigger { get; set; }

    [Parameter]
    public bool Show { get; set; }

    [Parameter]
    public PopoverPlacement Placement { get; set; } = PopoverPlacement.Bottom;

    [Parameter]
    public bool HasSpike { get; set; }

    [Parameter]
    public PopoverTriggerMode TriggerMode { get; set; } = PopoverTriggerMode.Click;

    [Parameter]
    public bool CloseOnClickOutside { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public EventCallback<bool> ShowChangeEvent { get; set; }

    [Parameter]
    public EventCallback<bool> ShowChangedEvent { get; set; }

    [Parameter]
    public bool PreventShowChangeDefault { get; set; }

    private BaseInterop _interop = null!;
    private object? _lastTrigger;
    private bool? _lastPreventShowChangeDefault;
    private string? _showChangeListener;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _interop = new(JSRuntime);
            RegisterDisposable(_interop);
            await _interop.AddEventListener(this, Id, "showChanged", "ShowChanged", true, new NativeEventOptions { HostOnly = true });
        }

        if (_lastPreventShowChangeDefault != PreventShowChangeDefault)
        {
            if (_showChangeListener is not null)
                await _interop.RemoveEventListenerAsync(_showChangeListener);
            _showChangeListener = await _interop.RegisterEventListenerAsync(this, Id, "showChange", "ShowChange", true,
                new NativeEventOptions { HostOnly = true, PreventDefault = PreventShowChangeDefault });
            _lastPreventShowChangeDefault = PreventShowChangeDefault;
        }
        if (!Equals(_lastTrigger, Trigger))
        {
            if (Trigger is null)
                await _interop.ClearElementProperty(Id, "trigger");
            else
                await _interop.SetElementProperty(Id, "trigger", Trigger);
            _lastTrigger = Trigger;
        }
    }

    [JSInvokable]
    public Task ShowChange(bool value) => ShowChangeEvent.InvokeAsync(value);

    [JSInvokable]
    public Task ShowChanged(bool value) => ShowChangedEvent.InvokeAsync(value);

    public Task ShowPopover() => _interop.InvokeElementMethodAsync(Id, "showPopover");

    public Task HidePopover() => _interop.InvokeElementMethodAsync(Id, "hidePopover");

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
    }
}
