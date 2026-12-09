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

public partial class List
{
    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;
    [Parameter]
    public string Id { get; set; } = $"ix-list-{Guid.NewGuid():N}";
    [Parameter]
    public bool Divider { get; set; }
    [Parameter]
    public ListItemGap ItemGap { get; set; } = ListItemGap.sm;
    [Parameter]
    public ListItemVariant? Variant { get; set; }
    [Parameter]
    public bool? Active { get; set; }
    [Parameter]
    public bool? Disabled { get; set; }
    [Parameter]
    public bool? Checkbox { get; set; }
    [Parameter]
    public bool? ActionOnHover { get; set; }
    [Parameter]
    public ListItemActionSlotAlignment? ActionSlotAlignment { get; set; }
    [Parameter]
    public bool Draggable { get; set; }
    [Parameter]
    public ListDragBehavior DragBehavior { get; set; } = ListDragBehavior.dynamic;
    [Parameter]
    public string I18nListItem { get; set; } = "List item";
    [Parameter]
    public string I18nReorderLifted { get; set; } = "{item} lifted. Use arrow keys to move, Enter or Space to drop, and Escape to cancel.";
    [Parameter]
    public string I18nReorderPosition { get; set; } = "{item}, position {position} of {total}";
    [Parameter]
    public string I18nReorderDropped { get; set; } = "{item} dropped at position {position} of {total}.";
    [Parameter]
    public string I18nReorderCancelled { get; set; } = "{item} reorder cancelled.";
    [Parameter]
    public RenderFragment? ChildContent { get; set; }
    [Parameter]
    public EventCallback<ListItemOrderChangeEventArgs> ItemOrderChangeEvent { get; set; }

    private BaseInterop? _interop;
    private ListDefaults? _lastDefaults;
    private bool _disposed;
    private ListDefaults Defaults => new(Variant, Active, Disabled, Checkbox, ActionOnHover, ActionSlotAlignment, Divider);
    private static string? BooleanAttribute(bool? value) => value.HasValue ? (value.Value ? "true" : "false") : null;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_disposed)
        {
            return;
        }
        _interop ??= new BaseInterop(JSRuntime);
        if (firstRender)
            await _interop.AddEventListener(this, Id, "itemOrderChange", nameof(ItemOrderChange), true,
                new NativeEventOptions { HostOnly = true });

        var defaults = Defaults;
        if (_disposed || _lastDefaults == defaults)
        {
            return;
        }
        await UpdateOptionalProperty("variant", defaults.Variant?.ToString(), _lastDefaults?.Variant?.ToString());
        await UpdateOptionalProperty("active", defaults.Active, _lastDefaults?.Active);
        await UpdateOptionalProperty("disabled", defaults.Disabled, _lastDefaults?.Disabled);
        await UpdateOptionalProperty("checkbox", defaults.Checkbox, _lastDefaults?.Checkbox);
        await UpdateOptionalProperty("actionOnHover", defaults.ActionOnHover, _lastDefaults?.ActionOnHover);
        await UpdateOptionalProperty("actionSlotAlignment", defaults.ActionSlotAlignment?.ToString(), _lastDefaults?.ActionSlotAlignment?.ToString());
        if (!_disposed)
        {
            _lastDefaults = defaults;
        }
    }

    private async Task UpdateOptionalProperty(string property, object? value, object? previous)
    {
        if (_disposed || Equals(value, previous))
        {
            return;
        }
        if (value is null)
        {
            await _interop!.ClearElementProperty(Id, property);
        }
        else
        {
            await _interop!.SetElementProperty(Id, property, value);
        }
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

    [JSInvokable]
    public Task ItemOrderChange(ListItemOrderChangeEventArgs value) =>
        _disposed ? Task.CompletedTask : ItemOrderChangeEvent.InvokeAsync(value);
}
