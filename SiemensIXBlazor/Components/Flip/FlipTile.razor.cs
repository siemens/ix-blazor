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
using SiemensIXBlazor.Enums.Flip;

namespace SiemensIXBlazor.Components
{
    public partial class FlipTile : IAsyncDisposable
    {
        [Parameter, EditorRequired]
        public string Id { get; set; } = string.Empty;
        [Parameter]
        public RenderFragment? ChildContent { get; set; }
        [Parameter]
        public RenderFragment? HeaderContent { get; set; }
        [Parameter]
        public RenderFragment? FooterContent { get; set; }
        [Parameter]
        public FlipTileVariant Variant { get; set; } = FlipTileVariant.filled;
        [Parameter]
        public string? AriaLabelEyeIconButton { get; set; }
        [Parameter]
        public object Height { get; set; } = 242;
        [Parameter]
        public object Width { get; set; } = 256;

        [Parameter]
        public int Index { get; set; } = 0;

        [Parameter]
        public EventCallback<int> ToggleEvent { get; set; }

        private BaseInterop? _interop;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _interop = new(JSRuntime);
                await _interop.AddEventListener(this, Id, "toggle", "ToggleClicked", true, new NativeEventOptions { HostOnly = true, IgnoreCanceled = true });

            }
        }

        [JSInvokable]
        public async Task ToggleClicked(int index)
        {
            await ToggleEvent.InvokeAsync(index);
        }

        public override async ValueTask DisposeAsync()
        {
            await base.DisposeAsync();
        }
    }
}
