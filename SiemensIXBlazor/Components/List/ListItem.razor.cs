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
using SiemensIXBlazor.Enums.List;
using SiemensIXBlazor.Interops;
using SiemensIXBlazor.Objects.List;

namespace SiemensIXBlazor.Components;

public partial class ListItem
{
    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;
    [CascadingParameter]
    private ListDefaults? ParentDefaults { get; set; }
    [Parameter]
    public string Id { get; set; } = $"ix-list-item-{Guid.NewGuid():N}";
    [Parameter]
    public ListItemVariant? Variant { get; set; }
    [Parameter]
    public string? Label { get; set; }
    [Parameter]
    public string? Description { get; set; }
    [Parameter]
    public string? Icon { get; set; }
    [Parameter]
    public string? AriaLabelIcon { get; set; }
    [Parameter]
    public string AriaLabelDragGripper { get; set; } = "Reorder list item";
    [Parameter]
    public string AriaLabelCheckbox { get; set; } = "Select list item";
    [Parameter]
    public bool Selected { get; set; }
    [Parameter]
    public bool? Active { get; set; }
    [Parameter]
    public bool? Disabled { get; set; }
    [Parameter]
    public bool? Checkbox { get; set; }
    [Parameter]
    public bool? Divider { get; set; }
    [Parameter]
    public bool? ActionOnHover { get; set; }
    [Parameter]
    public ListItemActionSlotAlignment? ActionSlotAlignment { get; set; }
    [Parameter]
    public RenderFragment? ChildContent { get; set; }
    [Parameter]
    public RenderFragment? ActionContent { get; set; }
    [Parameter]
    public EventCallback<ListItemReference> ItemClickEvent { get; set; }
    [Parameter]
    public EventCallback<bool> SelectedChangeEvent { get; set; }
    [Parameter]
    public EventCallback<bool> SelectedChanged { get; set; }

    private BaseInterop? _interop;
    private ListDefaults? _lastParent;
    private ListDefaults? _lastEffective;
    private bool _disposed;
    private ListItemVariant EffectiveVariant => Variant ?? ParentDefaults?.Variant ?? ListItemVariant.filled;
    private bool EffectiveActive => Active ?? ParentDefaults?.Active ?? false;
    private bool EffectiveDisabled => Disabled ?? ParentDefaults?.Disabled ?? false;
    private bool EffectiveCheckbox => Checkbox ?? ParentDefaults?.Checkbox ?? false;
    private bool EffectiveDivider => Divider ?? ParentDefaults?.Divider ?? false;
    private bool EffectiveActionOnHover => ActionOnHover ?? ParentDefaults?.ActionOnHover ?? false;
    private ListItemActionSlotAlignment EffectiveAlignment => ActionSlotAlignment ?? ParentDefaults?.ActionSlotAlignment ?? ListItemActionSlotAlignment.center;
    private static string BooleanAttribute(bool value) => value ? "true" : "false";

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_disposed)
        {
            return;
        }
        _interop ??= new BaseInterop(JSRuntime);
        if (firstRender)
        {
            await _interop.AddEventListener(this, Id, "itemClick", nameof(ItemClick), true,
                new NativeEventOptions { HostOnly = true });
            if (_disposed)
            {
                return;
            }
            await _interop.AddEventListener(this, Id, "selectedChange", nameof(SelectedChange), true,
                new NativeEventOptions { HostOnly = true });
            if (_disposed)
            {
                return;
            }
        }

        var effective = new ListDefaults(EffectiveVariant, EffectiveActive, EffectiveDisabled,
            EffectiveCheckbox, EffectiveActionOnHover, EffectiveAlignment, EffectiveDivider);
        if (_disposed || (_lastEffective == effective && _lastParent == ParentDefaults))
        {
            return;
        }

        await _interop.SetElementProperty(Id, "variant", EffectiveVariant.ToString());
        if (_disposed)
        {
            return;
        }
        await _interop.SetElementProperty(Id, "active", EffectiveActive);
        if (_disposed)
        {
            return;
        }
        await _interop.SetElementProperty(Id, "disabled", EffectiveDisabled);
        if (_disposed)
        {
            return;
        }
        await _interop.SetElementProperty(Id, "checkbox", EffectiveCheckbox);
        if (_disposed)
        {
            return;
        }
        await _interop.SetElementProperty(Id, "divider", EffectiveDivider);
        if (_disposed)
        {
            return;
        }
        await _interop.SetElementProperty(Id, "actionOnHover", EffectiveActionOnHover);
        if (_disposed)
        {
            return;
        }
        await _interop.SetElementProperty(Id, "actionSlotAlignment", EffectiveAlignment.ToString());
        if (_disposed)
        {
            return;
        }
        _lastEffective = effective;
        _lastParent = ParentDefaults;
    }

    public override async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        await base.DisposeAsync();
    }

    public async Task<IJSObjectReference?> GetNativeElementAsync()
    {
        var module = await JSRuntime.InvokeAsync<IJSObjectReference>("import",
            "./_content/Siemens.IX.Blazor/js/siemens-ix/interops/listInterop.js");
        try
        {
            return await module.InvokeAsync<IJSObjectReference?>("getListItem", Id);
        }
        finally
        {
            await module.DisposeAsync();
        }
    }

    [JSInvokable]
    public Task ItemClick(ListItemReference value) => _disposed ? Task.CompletedTask : ItemClickEvent.InvokeAsync(value);

    [JSInvokable]
    public async Task SelectedChange(bool value)
    {
        if (_disposed)
        {
            return;
        }
        await SelectedChangeEvent.InvokeAsync(value);
        await SelectedChanged.InvokeAsync(value);
    }
}
