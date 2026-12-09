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
using SiemensIXBlazor.Objects.Breadcrumb;
using System.Text.Json;

namespace SiemensIXBlazor.Components
{
    public partial class Breadcrumb
    {
        [Parameter]
        public RenderFragment? ChildContent { get; set; }
        [Parameter, EditorRequired]
        public string Id { get; set; } = string.Empty;
        [Parameter]
        public EventCallback<BreadcrumbClick> ItemClicked { get; set; }
        [Parameter]
        public EventCallback<BreadcrumbNextClick> NextItemClicked { get; set; }
        [Parameter]
        public bool Subtle { get; set; } = false;
        [Parameter]
        public bool EnableTopLayer { get; set; } = false;
        [Parameter]
        public string AriaLabelPreviousButton { get; set; } = "Show previous breadcrumb items";
        [Parameter]
        public string AriaLabelNextButton { get; set; } = "Show next breadcrumb items";
        [Parameter]
        public BreadcrumbClick[]? NextItems { get; set; }
        [Parameter]
        public int VisibleItemCount { get; set; } = 9;

        private BaseInterop? _interop;
        private BreadcrumbClick[]? _lastNextItems;

        protected async override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _interop ??= new(JSRuntime);

                await _interop.AddEventListener(this, Id, "itemClick", nameof(BreadcrumbItemClicked), true, new NativeEventOptions { HostOnly = true });
                await _interop.AddEventListener(this, Id, "nextClick", nameof(BreadcrumbNextItemClicked), true, new NativeEventOptions { HostOnly = true });
            }

            var nextItems = NextItems?.Select(item => new BreadcrumbClick
            {
                BreadcrumbKey = item.BreadcrumbKey,
                Label = item.Label
            }).ToArray();
            if (nextItems is null && _lastNextItems is null)
                return;

            if (nextItems is not null && _lastNextItems is not null &&
                nextItems.Select(item => (item.BreadcrumbKey, item.Label))
                    .SequenceEqual(_lastNextItems.Select(item => (item.BreadcrumbKey, item.Label))))
                return;

            await _interop!.SetElementProperty(Id, "nextItems", nextItems ?? Array.Empty<BreadcrumbClick>());
            _lastNextItems = nextItems;
        }

        [JSInvokable]
        public async Task BreadcrumbItemClicked(JsonElement item)
        {
            var breadcrumbClick = item.Deserialize<BreadcrumbClick>();
            if (breadcrumbClick is not null)
            {
                await ItemClicked.InvokeAsync(breadcrumbClick);
            }
        }

        [JSInvokable]
        public async Task BreadcrumbNextItemClicked(JsonElement item)
        {
            var nextClick = item.Deserialize<BreadcrumbNextClick>();
            if (nextClick is not null)
            {
                await NextItemClicked.InvokeAsync(nextClick);
            }
        }
    }
}
