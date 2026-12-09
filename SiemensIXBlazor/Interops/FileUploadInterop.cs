// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using Microsoft.JSInterop;
using System.Runtime.ExceptionServices;

namespace SiemensIXBlazor.Interops
{
    internal class FileUploadInterop : IAsyncDisposable
    {
        private readonly Lazy<Task<IJSObjectReference>> moduleTask;
        private readonly List<(IDisposable Reference, string ListenerId)> listeners = [];
        private readonly SemaphoreSlim registrationGate = new(1, 1);
        private readonly object lifecycleLock = new();
        private Task? disposalTask;
        private bool disposed;

        public FileUploadInterop(IJSRuntime jsRuntime)
        {
            moduleTask = new(() => jsRuntime.InvokeAsync<IJSObjectReference>(
                "import", $"./_content/Siemens.IX.Blazor/js/siemens-ix/interops/fileUploadInterop.js").AsTask());
        }

        public async Task AddEventListener(object classObject, string id, string eventName, string callbackFunctionName)
        {
            await registrationGate.WaitAsync();
            try
            {
                var module = await GetModuleAsync();
                var objectReference = DotNetObjectReference.Create(classObject);
                try
                {
                    var listenerId = await module.InvokeAsync<string?>(
                        "fileUploadEventHandler", objectReference, id, eventName, callbackFunctionName);
                    if (listenerId is null)
                    {
                        objectReference.Dispose();
                        return;
                    }

                    listeners.Add((objectReference, listenerId));
                }
                catch
                {
                    objectReference.Dispose();
                    throw;
                }
            }
            finally
            {
                registrationGate.Release();
            }
        }

        public async Task SetFilesToUpload(string id, object files)
        {
            await registrationGate.WaitAsync();
            try
            {
                var module = await GetModuleAsync();
                await module.InvokeVoidAsync("setFilesToUpload", id, files);
            }
            finally
            {
                registrationGate.Release();
            }
        }

        private Task<IJSObjectReference> GetModuleAsync()
        {
            lock (lifecycleLock)
            {
                ObjectDisposedException.ThrowIf(disposed, this);
                return moduleTask.Value;
            }
        }

        public ValueTask DisposeAsync()
        {
            lock (lifecycleLock)
            {
                disposed = true;
                disposalTask ??= DisposeCoreAsync();
                return new ValueTask(disposalTask);
            }
        }

        private async Task DisposeCoreAsync()
        {
            await registrationGate.WaitAsync();
            try
            {
                if (!moduleTask.IsValueCreated)
                {
                    return;
                }

                IJSObjectReference? module = null;
                List<Exception> disposalFailures = [];
                try
                {
                    module = await moduleTask.Value;
                }
                catch (JSDisconnectedException)
                {
                }
                catch (Exception exception)
                {
                    disposalFailures.Add(exception);
                }

                foreach ((IDisposable reference, string listenerId) in listeners)
                {
                    try
                    {
                        if (module is not null)
                        {
                            await module.InvokeVoidAsync("removeFileUploadEventHandler", listenerId);
                        }
                    }
                    catch (JSDisconnectedException)
                    {
                    }
                    catch (Exception exception)
                    {
                        disposalFailures.Add(exception);
                    }
                    finally
                    {
                        reference.Dispose();
                    }
                }

                listeners.Clear();

                if (module is not null)
                {
                    try
                    {
                        await module.DisposeAsync();
                    }
                    catch (JSDisconnectedException)
                    {
                    }
                    catch (Exception exception)
                    {
                        disposalFailures.Add(exception);
                    }
                }

                ThrowDisposalFailures(disposalFailures);
            }
            finally
            {
                registrationGate.Release();
            }
        }

        private static void ThrowDisposalFailures(List<Exception> failures)
        {
            if (failures.Count == 1)
            {
                ExceptionDispatchInfo.Capture(failures[0]).Throw();
            }
            else if (failures.Count > 1)
            {
                throw new AggregateException("Failed to dispose file upload interop resources.", failures);
            }
        }
    }
}
