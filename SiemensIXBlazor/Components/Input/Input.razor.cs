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
using SiemensIXBlazor.Enums.Input;
using SiemensIXBlazor.Interops;
using SiemensIXBlazor.Objects;
using System.Text.Json;

namespace SiemensIXBlazor.Components.Input
{
    public partial class Input
    {
        private string _value = "";
        private BaseInterop? _interop;

        [Parameter, EditorRequired]
        public string Id { get; set; } = string.Empty;

        [Parameter]
        public string? Placeholder {  get; set; }

        [Parameter]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "BL0007", Justification = "The setter preserves the existing null-to-empty value normalization.")]
        public string Value
        {
            get => _value;
            set => _value = value ?? "";
        }

        [Parameter]
        public bool Disabled { get; set; } = false;

        [Parameter]
        public bool Readonly { get; set; } = false;

        [Parameter]
        public InputType Type { get; set; } = InputType.Text;

        [Parameter]
        public string? Label { get; set; }

        [Parameter]
        public string? HelperText { get; set; }

        [Parameter]
        public string? InfoText { get; set; }

        [Parameter]
        public string? WarningText { get; set; }

        [Parameter]
        public string? ValidText { get; set; }

        [Parameter]
        public string? InvalidText { get; set; }

        [Parameter]
        public string? AllowedCharactersPattern { get; set; }

        [Parameter]
        public int? MaxLength { get; set; }

        [Parameter]
        public int? MinLength { get; set; }

        [Parameter]
        public bool Required { get; set; } = false;

        [Parameter]
        public string? Name { get; set; }

        [Parameter]
        public bool? ShowTextAsTooltip { get; set; }

        [Parameter]
        public string? Pattern { get; set; }

        [Parameter]
        public bool SuppressSubmitOnEnter { get; set; } = false;

        [Parameter]
        public TextAlignment TextAlignment { get; set; } = TextAlignment.Start;

        [Parameter]
        public RenderFragment? StartSlot { get; set; }

        [Parameter]
        public RenderFragment? EndSlot { get; set; }

        [Parameter]
        public EventCallback<string> ValueChangeEvent { get; set; }

        [Parameter]
        public EventCallback<string> ValueChanged { get; set; }

        [Parameter]
        public EventCallback<string> IxChangeEvent { get; set; }

        [Parameter]
        public EventCallback IxBlurEvent { get; set; }

        [Parameter]
        public EventCallback<ValidityState> ValidityStateChangeEvent { get; set; }

        public async Task ClearAsync()
        {
            _interop ??= new(JSRuntime);
            RegisterDisposable(_interop);
            await _interop.InvokeElementMethodAsync(Id, "clear");
        }

        public async Task FocusInputAsync()
        {
            _interop ??= new(JSRuntime);
            RegisterDisposable(_interop);
            await _interop.InvokeVoidMethod(Id, "focusInput");
        }

        public async Task<IJSObjectReference?> GetNativeInputElementAsync()
        {
            _interop ??= new(JSRuntime);
            RegisterDisposable(_interop);
            return await _interop.InvokeElementMethodAsync<IJSObjectReference>(Id, "getNativeInputElement");
        }

        public async Task<ValidityState> GetValidityStateAsync()
        {
            _interop ??= new(JSRuntime);
            RegisterDisposable(_interop);
            return await _interop.InvokeMethod<ValidityState>(Id, "getValidityState");
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _interop ??= new(JSRuntime);
                await _interop.AddEventListener(this, Id, "valueChange", "ValueChange");
                await _interop.AddEventListener(this, Id, "ixChange", "IxChange");
                await _interop.AddEventListener(this, Id, "ixBlur", "IxBlur", includeDetail: false);
                await _interop.AddEventListener(this, Id, "validityStateChange", "ValidityStateChange");
            }
        }

        [JSInvokable]
        public async Task ValueChange(JsonElement valueState)
        {
            string newValue = valueState.GetString() ?? "";
            _value = newValue;
            await ValueChangeEvent.InvokeAsync(newValue);
            await ValueChanged.InvokeAsync(newValue);
            await InvokeAsync(StateHasChanged);
        }

        [JSInvokable]
        public async Task IxChange(JsonElement valueState)
        {
            await IxChangeEvent.InvokeAsync(valueState.GetString() ?? "");
        }

        [JSInvokable]
        public async Task IxBlur()
        {
            await IxBlurEvent.InvokeAsync();
        }

        [JSInvokable]
        public async Task ValidityStateChange(ValidityState validityState)
        {
            await ValidityStateChangeEvent.InvokeAsync(validityState);
        }
    }
}
