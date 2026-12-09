// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
// -----------------------------------------------------------------------

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace SiemensIXBlazor.Components.Slider
{
    public partial class Slider
    {
        private Lazy<Task<IJSObjectReference>>? _moduleTask;
        private DotNetObjectReference<Slider>? _dotNetReference;
        private string? _listenerId;
        private double[]? _lastMarker;
        private readonly SemaphoreSlim _lifecycleGate = new(1, 1);
        private bool _disposed;


        [Parameter, EditorRequired]
        public string Id { get; set; } = string.Empty;
        [Parameter]
        public RenderFragment? ChildContent { get; set; }
        [Parameter]
        public bool Disabled { get; set; } = false;
        [Parameter]
        public string? HelperText { get; set; }
        [Parameter]
        public string? Label { get; set; }
        [Parameter]
        public string? InvalidText { get; set; }
        [Parameter]
        public string? InfoText { get; set; }
        [Parameter]
        public string? WarningText { get; set; }
        [Parameter]
        public string? ValidText { get; set; }
        [Parameter]
        public bool ShowTextAsTooltip { get; set; } = false;
        [Parameter]
        public RenderFragment? LabelStart { get; set; }
        [Parameter]
        public RenderFragment? LabelEnd { get; set; }
        [Parameter]
        public double[]? Marker { get; set; }
        [Parameter]
        public double Max { get; set; } = 100;
        [Parameter]
        public double Min { get; set; } = 0;
        [Parameter]
        public double Step { get; set; } = 1;
        [Parameter]
        public bool Trace { get; set; } = false;
        [Parameter]
        public double TraceReference { get; set; } = 0;
        [Parameter]
        public double Value { get; set; } = 0;
        [Parameter]
        public EventCallback<double> ValueChangeEvent { get; set; }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await _lifecycleGate.WaitAsync();
            try
            {
                if (_disposed)
                {
                    return;
                }
                if (firstRender)
                {
                    _moduleTask = new(() => JSRuntime.InvokeAsync<IJSObjectReference>(
                        "import", "./_content/Siemens.IX.Blazor/js/siemens-ix/interops/sliderInterop.js").AsTask());

                    var module = await _moduleTask.Value;

                    if (_disposed)
                    {
                        return;
                    }

                    _dotNetReference = DotNetObjectReference.Create(this);
                    _listenerId = await module.InvokeAsync<string?>(
                        "listenEvent",
                        _dotNetReference,
                        Id,
                        "valueChange",
                        "ValueChanged"
                    );

                    if (_disposed)
                    {
                        return;
                    }
                }
                if (Marker is null ? _lastMarker is not null : _lastMarker is null || !Marker.SequenceEqual(_lastMarker))
                {
                    var module = await _moduleTask!.Value;
                    await module.InvokeAsync<object>("setMarker", Id, Marker);
                    _lastMarker = Marker?.ToArray();
                }
            }
            finally
            {
                _lifecycleGate.Release();
            }
        }

        [JSInvokable]
        public async Task ValueChanged(double value)
        {
            if (_disposed)
            {
                return;
            }
            Value = value;
            await ValueChangeEvent.InvokeAsync(value);
        }

        public override async ValueTask DisposeAsync()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            await _lifecycleGate.WaitAsync();
            try
            {
                if (_moduleTask?.IsValueCreated == true)
                {
                    var module = await _moduleTask.Value;
                    if (_listenerId is not null)
                    {
                        try
                        {
                            await module.InvokeVoidAsync("removeEventListener", _listenerId);
                        }
                        catch (JSDisconnectedException)
                        {
                        }

                        _listenerId = null;
                    }

                    try
                    {
                        await module.DisposeAsync();
                    }
                    catch (JSDisconnectedException)
                    {
                    }
                }
            }
            catch (JSDisconnectedException)
            {
            }
            finally
            {
                _dotNetReference?.Dispose();
                _dotNetReference = null;
                _lifecycleGate.Release();
            }
            await base.DisposeAsync();
        }
    }
}
