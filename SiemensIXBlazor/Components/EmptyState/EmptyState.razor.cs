// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using System;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SiemensIXBlazor.Interops;

namespace SiemensIXBlazor.Components
{
    public partial class EmptyState
    {
        [Parameter, EditorRequired]
        public string Id { get; set; }
        [Parameter]
        public string? AriaLabelEmptyStateIcon { get; set; }
        /// <summary>
        /// Optional empty state action
        /// </summary>
        [Parameter]
        public string? Action { get; set; }
        /// <summary>
        /// Empty state header
        /// </summary>
        [Parameter]
        public string? Header { get; set; }
        /// <summary>
        /// Optional empty state icon
        /// </summary>
        [Parameter]
        public string? Icon { get; set; }
        /// <summary>
        /// Optional empty state layout - one of 'large', 'compact' or 'compactBreak'
        /// </summary>
        [Parameter]
        public string Layout { get; set; } = "large";
        /// <summary>
        /// Optional empty state description
        /// </summary>
        [Parameter]
        public string? Description { get; set; }
        /// <summary>
        /// Empty state action click event
        /// </summary>
        [Parameter]
        public EventCallback ActionClickedEvent { get; set; }

        private BaseInterop? _interop;

        protected async override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _interop ??= new(JSRuntime);

                await _interop.AddEventListener(this, Id, "actionClick", "ActionClicked", includeDetail: false);
            }
        }

        [JSInvokable]
        public async Task ActionClicked()
        {
            await ActionClickedEvent.InvokeAsync();
        }

    }
}
