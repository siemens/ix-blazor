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
using SiemensIXBlazor.Enums.Tooltip;
using SiemensIXBlazor.Interops;

namespace SiemensIXBlazor.Components
{
    public partial class Tooltip : IAsyncDisposable
    {
        [Parameter, EditorRequired]
        public string Id { get; set; } = string.Empty;
        [Parameter]
        public bool Interactive { get; set; } = false;
        [Parameter]
        public string? TitleContent { get; set; }
        [Parameter]
        public TooltipVariant Placement { get; set; } = TooltipVariant.top;
        [Parameter]
        public object? For { get; set; }
        [Parameter]
        public RenderFragment? TitleIconContent { get; set; }
        [Parameter]
        public RenderFragment? TitleContentSlot { get; set; }
        [Parameter]
        public RenderFragment? ChildContent { get; set; }

        private BaseInterop? _interop;
        private ElementReference _tooltipElement;
        private object? _anchorSnapshot;
        private int _anchorVersion;
        private int _appliedAnchorVersion = -1;
        private string? _appliedId;

        protected override void OnParametersSet()
        {
            object? snapshot = For is System.Collections.IEnumerable items && For is not string
                ? items.Cast<object?>().ToArray()
                : For;
            bool same = snapshot is object?[] current && _anchorSnapshot is object?[] previous
                ? current.SequenceEqual(previous)
                : Equals(snapshot, _anchorSnapshot);
            if (!same)
            {
                _anchorSnapshot = snapshot;
                _anchorVersion++;
            }
        }
        private int? _lastHideDelay;
        [Parameter]
        public int ShowDelay { get; set; }
        [Parameter]
        public int? HideDelay { get; set; }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            var version = _anchorVersion;
            var id = Id;
            var anchor = _anchorSnapshot;
            var delay = HideDelay;
            var element = _tooltipElement;
            if (_appliedAnchorVersion != version || _appliedId != id)
            {
                if (anchor is not null && anchor is not string)
                {
                    _interop ??= new(JSRuntime);
                    RegisterDisposable(_interop);
                    await _interop.SetTooltipTargetAsync(element, anchor);
                }
                if (_anchorVersion != version || Id != id)
                {
                    return;
                }
                _appliedAnchorVersion = version;
                _appliedId = id;
                _lastHideDelay = delay;
            }
            else if (_lastHideDelay != delay)
            {
                _interop ??= new(JSRuntime);
                RegisterDisposable(_interop);
                await _interop.SetTooltipHideDelayAsync(element, delay);
                if (_anchorVersion == version && Id == id)
                {
                    _lastHideDelay = delay;
                }
            }
        }

        public override async ValueTask DisposeAsync()
        {
            await base.DisposeAsync();
        }
    }
}
