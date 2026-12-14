// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SiemensIXBlazor.Interops;

namespace SiemensIXBlazor.Components
{
    public partial class Group : IAsyncDisposable
    {
        [Parameter]
        public RenderFragment? ChildContent { get; set; }
        [Parameter]
        public RenderFragment? HeaderContent { get; set; }
        [Parameter]
        public RenderFragment? DropdownContent { get; set; }
        [Parameter]
        public RenderFragment? FooterContent { get; set; }
        [Parameter, EditorRequired]
        public string Id { get; set; } = string.Empty;
        [Parameter]
        public bool Expanded { get; set; } = false;
        [Parameter]
        public bool ExpandOnHeaderClick { get; set; } = false;
        [Parameter]
        public string? Header { get; set; }
        [Parameter]
        public string? AriaLabelExpand { get; set; }
        [Parameter]
        public string? AriaLabelSelect { get; set; }
        [Parameter]
        public int? Index { get; set; }
        [Parameter]
        public bool? Selected { get; set; }
        [Parameter]
        public string? SubHeader { get; set; }
        [Parameter]
        public bool SuppressHeaderSelection { get; set; } = false;
        [Parameter]
        public EventCallback<bool> ExpandedChangedEvent { get; set; }
        [Parameter]
        public EventCallback<bool> SelectGroupEvent { get; set; }
        [Parameter]
        public EventCallback<int> SelectItemEvent { get; set; }

        private BaseInterop? _interop;

        protected async override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _interop = new(JSRuntime);

                await _interop.AddEventListener(this, Id, "expandedChanged", nameof(ExpandedChanged), true, new NativeEventOptions { HostOnly = true, IgnoreCanceled = true });
                await _interop.AddEventListener(this, Id, "selectGroup", nameof(GroupSelected), true, new NativeEventOptions { HostOnly = true, IgnoreCanceled = true });
                await _interop.AddEventListener(this, Id, "selectItem", nameof(ItemSelected), true, new NativeEventOptions { HostOnly = true, IgnoreCanceled = true });
            }
        }

        [JSInvokable]
        public Task ExpandedChanged(bool value)
        {
            Expanded = value;
            return ExpandedChangedEvent.InvokeAsync(value);
        }

        [JSInvokable]
        public Task GroupSelected(bool value)
        {
            Selected = value;
            return SelectGroupEvent.InvokeAsync(value);
        }

        [JSInvokable]
        public Task ItemSelected(int index)
        {
            Index = index;
            return SelectItemEvent.InvokeAsync(index);
        }

        public override async ValueTask DisposeAsync()
        {
            await base.DisposeAsync();
        }
    }
}
