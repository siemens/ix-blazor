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
using Newtonsoft.Json;

namespace SiemensIXBlazor.Components.ECharts
{
    public partial class ECharts
    {
        private bool _chartInitialized;
        private bool _disposed;
        private string? _initializedId;
        private readonly SemaphoreSlim _chartGate = new(1, 1);

        [Parameter, EditorRequired]
        public string Id { get; set; } = string.Empty;

        public async Task InitialChart(dynamic options)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            await _chartGate.WaitAsync();
            try
            {
                ObjectDisposedException.ThrowIf(_disposed, this);
                string serializedOptions = JsonConvert.SerializeObject(options);
                var id = Id;
                if (_chartInitialized && _initializedId != id)
                {
                    await JSRuntime.InvokeVoidAsync("siemensIXInterop.disposeChart", _initializedId);
                }
                _chartInitialized = false;
                await JSRuntime.InvokeVoidAsync("siemensIXInterop.initializeChart", id, serializedOptions);
                _initializedId = id;
                _chartInitialized = true;
            }
            finally
            {
                _chartGate.Release();
            }
        }

        public override async ValueTask DisposeAsync()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            await _chartGate.WaitAsync();
            try
            {
                if (_chartInitialized)
                {
                    await JSRuntime.InvokeVoidAsync("siemensIXInterop.disposeChart", _initializedId);
                }
            }
            catch (JSDisconnectedException)
            {
            }
            finally
            {
                _chartInitialized = false;
                _chartGate.Release();
            }

            await base.DisposeAsync();
        }
    }
}
