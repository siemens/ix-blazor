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
using System.Runtime.ExceptionServices;

namespace SiemensIXBlazor.Interops
{
    public class BaseInterop : IAsyncDisposable
    {
        private readonly Lazy<Task<IJSObjectReference>> moduleTask;
        private readonly Dictionary<string, IDisposable> listeners = [];
        private readonly SemaphoreSlim registrationGate = new(1, 1);
        private readonly object lifecycleLock = new();
        private Task? disposalTask;
        private bool disposed;
        private CancellationToken ownerDisposalToken;

        public BaseInterop(IJSRuntime jsRuntime)
        {
            moduleTask = new(() => jsRuntime.InvokeAsync<IJSObjectReference>(
                "import", "./_content/Siemens.IX.Blazor/js/siemens-ix/interops/baseJsInterop.js").AsTask());
        }

        internal void BindOwner(CancellationToken disposalToken) => ownerDisposalToken = disposalToken;

        public Task AddEventListener(
            object classObject, string id, string eventName, string callbackFunctionName,
            bool includeDetail = true) =>
            AddEventListener(classObject, id, eventName, callbackFunctionName, includeDetail, null);

        public async Task AddEventListener(
            object classObject, string id, string eventName, string callbackFunctionName,
            bool includeDetail, NativeEventOptions? options)
        {
            await RegisterEventListenerAsync(classObject, id, eventName, callbackFunctionName, includeDetail, options);
        }

        public async Task<string> RegisterEventListenerAsync(
            object classObject, string id, string eventName, string callbackFunctionName,
            bool includeDetail = true, NativeEventOptions? options = null)
        {
            ArgumentNullException.ThrowIfNull(classObject);
            if (classObject is IInteropOwner owner)
            {
                ownerDisposalToken = owner.DisposalToken;
                ObjectDisposedException.ThrowIf(ownerDisposalToken.IsCancellationRequested, classObject);
                owner.RegisterDisposable(this);
            }
            await registrationGate.WaitAsync();
            try
            {
                var module = await GetModuleAsync();
                var objectReference = DotNetObjectReference.Create(classObject);
                string listenerId;
                try
                {
                    listenerId = options is null
                        ? await module.InvokeAsync<string>("listenEvent", objectReference, id, eventName, callbackFunctionName, includeDetail)
                        : await module.InvokeAsync<string>("listenEvent", objectReference, id, eventName, callbackFunctionName, includeDetail, options);
                    listeners.Add(listenerId, objectReference);
                }
                catch (JSException exception) when (ownerDisposalToken.IsCancellationRequested)
                {
                    objectReference.Dispose();
                    throw new OperationCanceledException("The component was disposed during listener registration.", exception, ownerDisposalToken);
                }
                catch
                {
                    objectReference.Dispose();
                    throw;
                }
                ownerDisposalToken.ThrowIfCancellationRequested();
                return listenerId;
            }
            finally
            {
                registrationGate.Release();
            }
        }

        public async Task RemoveEventListenerAsync(string listenerId)
        {
            await registrationGate.WaitAsync();
            try
            {
                if (!listeners.TryGetValue(listenerId, out var reference))
                {
                    return;
                }

                var module = await moduleTask.Value;
                await module.InvokeVoidAsync("removeEventListener", listenerId);
                listeners.Remove(listenerId);
                reference.Dispose();
            }
            finally
            {
                registrationGate.Release();
            }
        }

        public Task SetElementProperty(string id, string propertyName, object? propertyValue) =>
            InvokePropertyUpdateAsync(module => module.InvokeVoidAsync("setElementProperty", id, propertyName, propertyValue));

        internal Task SetTooltipTargetAsync(ElementReference element, object target) =>
            InvokePropertyUpdateAsync(module => module.InvokeVoidAsync("setTooltipTarget", element, target));

        internal Task SetTooltipHideDelayAsync(ElementReference element, int? delay) =>
            InvokePropertyUpdateAsync(module => module.InvokeVoidAsync("setTooltipHideDelay", element, delay));

        public Task ClearElementProperty(string id, string propertyName) =>
            InvokePropertyUpdateAsync(module => module.InvokeVoidAsync("clearElementProperty", id, propertyName));

        private async Task InvokePropertyUpdateAsync(Func<IJSObjectReference, ValueTask> update)
        {
            try
            {
                var module = await GetModuleAsync();
                await update(module);
            }
            catch (JSException exception) when (ownerDisposalToken.IsCancellationRequested)
            {
                throw new OperationCanceledException("The component was disposed during a property update.", exception, ownerDisposalToken);
            }
        }

        public Task<T?> InvokeElementMethodAsync<T>(string id, string methodName) =>
            InvokeElementMethodAsync<T>(id, methodName, []);

        public async Task<T?> InvokeElementMethodAsync<T>(string id, string methodName, params object?[] arguments)
        {
            var module = await GetModuleAsync();
            return await module.InvokeAsync<T>("invokeElementMethod", CreateMethodArguments(id, methodName, arguments));
        }

        public Task InvokeElementMethodAsync(string id, string methodName) =>
            InvokeElementMethodAsync(id, methodName, []);

        public async Task InvokeElementMethodAsync(string id, string methodName, params object?[] arguments)
        {
            var module = await GetModuleAsync();
            await module.InvokeVoidAsync("invokeElementMethod", CreateMethodArguments(id, methodName, arguments));
        }

        public ValueTask<T> InvokeMethod<T>(string id, string methodName) => InvokeMethod<T>(id, methodName, []);

        public async ValueTask<T> InvokeMethod<T>(string id, string methodName, params object?[] arguments)
        {
            var module = await GetModuleAsync();
            return await module.InvokeAsync<T>("invokeMethod", CreateMethodArguments(id, methodName, arguments));
        }

        public ValueTask InvokeVoidMethod(string id, string methodName) => InvokeVoidMethod(id, methodName, []);

        public async ValueTask InvokeVoidMethod(string id, string methodName, params object?[] arguments)
        {
            var module = await GetModuleAsync();
            await module.InvokeVoidAsync("invokeVoidMethod", CreateMethodArguments(id, methodName, arguments));
        }

        private static object?[] CreateMethodArguments(string id, string methodName, object?[] arguments) =>
            [id, methodName, .. arguments];

        private async Task<IJSObjectReference> GetModuleAsync()
        {
            Task<IJSObjectReference> task;
            lock (lifecycleLock)
            {
                ownerDisposalToken.ThrowIfCancellationRequested();
                ObjectDisposedException.ThrowIf(disposed, this);
                task = moduleTask.Value;
            }
            var module = await task;
            ownerDisposalToken.ThrowIfCancellationRequested();
            return module;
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
                List<Exception> disposalFailures = [];
                IJSObjectReference? module = null;
                if (moduleTask.IsValueCreated)
                {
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
                }

                foreach (var (listenerId, reference) in listeners)
                {
                    try
                    {
                        if (module is not null)
                        {
                            await module.InvokeVoidAsync("removeEventListener", listenerId);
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
                throw new AggregateException("Failed to dispose interop resources.", failures);
            }
        }
    }
}
