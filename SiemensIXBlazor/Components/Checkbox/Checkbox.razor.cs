using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SiemensIXBlazor.Interops;
using System.Text.Json;

namespace SiemensIXBlazor.Components.Checkbox
{
    public partial class Checkbox
    {
        private bool _checked = false;
        private bool _indeterminate = false;
        private string _value = "on";
        private Lazy<Task<IJSObjectReference>>? moduleTask;
        private BaseInterop? _interop;
        private readonly List<(string FunctionName, string Parameter)> pendingParameterUpdates = [];
        private readonly SemaphoreSlim parameterUpdateGate = new(1, 1);
        private bool _disposed;

        [Parameter]
        public RenderFragment? ChildContent { get; set; }

        [Parameter, EditorRequired]
        public string Id { get; set; } = string.Empty;

        [Parameter]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "BL0007", Justification = "The setter queues the checked value for the underlying web component.")]
        public bool Checked
        {
            get => _checked;
            set
            {
                _checked = value;
                InitialParameter("setChecked", _checked);
            }
        }

        [Parameter]
        public bool Disabled { get; set; } = false;

        [Parameter]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "BL0007", Justification = "The setter queues the indeterminate value for the underlying web component.")]
        public bool Indeterminate
        {
            get => _indeterminate;
            set
            {
                _indeterminate = value;
                InitialParameter("setIndeterminate", _indeterminate);
            }
        }

        [Parameter]
        public string? Label { get; set; }

        [Parameter]
        public string? Name { get; set; }

        [Parameter]
        public bool Required { get; set; } = false;

        [Parameter]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "BL0007", Justification = "The setter queues the value for the underlying web component.")]
        public string Value
        {
            get => _value;
            set
            {
                _value = value;
                InitialParameter("setValue", _value);
            }
        }

        [Parameter]
        public EventCallback<bool> CheckedChangeEvent { get; set; }

        [Parameter]
        public EventCallback IxBlurEvent { get; set; }

        [Parameter]
        public EventCallback<string> ValueChangedEvent { get; set; }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (_disposed)
            {
                return;
            }

            if (firstRender)
            {
                _interop ??= new(JSRuntime);
                await _interop.AddEventListener(this, Id, "checkedChange", "CheckedChanged");
                if (_disposed)
                {
                    return;
                }
                await _interop.AddEventListener(this, Id, "ixBlur", "IxBlur", includeDetail: false);
                if (_disposed)
                {
                    return;
                }
                await _interop.AddEventListener(this, Id, "valueChange", "ValueChanged");
            }

            await parameterUpdateGate.WaitAsync();
            try
            {
                if (_disposed || pendingParameterUpdates.Count == 0 || moduleTask is null)
                {
                    return;
                }

                var module = await moduleTask.Value;
                if (_disposed)
                {
                    return;
                }
                RegisterDisposable(module);

                while (!_disposed && pendingParameterUpdates.Count > 0)
                {
                    var (functionName, parameter) = pendingParameterUpdates[0];
                    await module.InvokeVoidAsync(functionName, Id, parameter);
                    if (_disposed)
                    {
                        return;
                    }
                    pendingParameterUpdates.RemoveAt(0);
                }
            }
            finally
            {
                parameterUpdateGate.Release();
            }
        }

        public override async ValueTask DisposeAsync()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            pendingParameterUpdates.Clear();
            await parameterUpdateGate.WaitAsync();
            try
            {
                await base.DisposeAsync();
            }
            finally
            {
                parameterUpdateGate.Release();
            }
        }

        [JSInvokable]
        public async Task CheckedChanged(JsonElement checkState)
        {
            if (_disposed)
            {
                return;
            }
            bool isChecked = checkState.GetBoolean();
            _checked = isChecked;
            await CheckedChangeEvent.InvokeAsync(isChecked);
        }

        [JSInvokable]
        public async Task IxBlur()
        {
            if (_disposed)
            {
                return;
            }
            await IxBlurEvent.InvokeAsync();
        }

        [JSInvokable]
        public async Task ValueChanged(JsonElement valueState)
        {
            if (_disposed)
            {
                return;
            }
            string value = valueState.GetString() ?? "on";
            _value = value;
            await ValueChangedEvent.InvokeAsync(value);
        }

        private void InitialParameter(string functionName, object param)
        {
            moduleTask ??= new(() => JSRuntime.InvokeAsync<IJSObjectReference>(
                "import", $"./_content/Siemens.IX.Blazor/js/siemens-ix/interops/checkboxInterop.js").AsTask());
            pendingParameterUpdates.Add((functionName, JsonConvert.SerializeObject(param)));
        }

    }

}
