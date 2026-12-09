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
using System.Runtime.ExceptionServices;

namespace SiemensIXBlazor.Components
{
    public class IXBaseComponent : ComponentBase, IAsyncDisposable, IInteropOwner
    {
        private readonly HashSet<IAsyncDisposable> interops = [];
        private readonly object interopLock = new();
        private readonly CancellationTokenSource disposalSource = new();
        private bool disposed;

        protected CancellationToken DisposalToken => disposalSource.Token;

        [Parameter(CaptureUnmatchedValues = true)]
        public IReadOnlyDictionary<string, object>? UserAttributes { get; set; }
        [Parameter]
        public string? Class { get; set; }
        [Parameter]
        public string? Style { get; set; }

        protected void RegisterDisposable(IAsyncDisposable disposable)
        {
            ArgumentNullException.ThrowIfNull(disposable);

            if (disposable is BaseInterop interop)
            {
                interop.BindOwner(disposalSource.Token);
            }

            lock (interopLock)
            {
                if (!disposed)
                {
                    interops.Add(disposable);
                    return;
                }
            }

            _ = DisposeLateResourceAsync(disposable);
        }

        void IInteropOwner.RegisterDisposable(IAsyncDisposable disposable) => RegisterDisposable(disposable);
        CancellationToken IInteropOwner.DisposalToken => disposalSource.Token;

        public virtual async ValueTask DisposeAsync()
        {
            IAsyncDisposable[] resources;
            lock (interopLock)
            {
                if (disposed)
                {
                    return;
                }

                disposed = true;
                resources = interops.ToArray();
                interops.Clear();
            }

            disposalSource.Cancel();

            List<Exception> disposalFailures = [];
            foreach (var resource in resources)
            {
                try
                {
                    await DisposeResourceAsync(resource);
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

        private static async Task DisposeLateResourceAsync(IAsyncDisposable resource)
        {
            try
            {
                await DisposeResourceAsync(resource);
            }
            catch (JSDisconnectedException)
            {
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine($"Failed to dispose late component interop: {exception}");
            }
        }

        private static async Task DisposeResourceAsync(IAsyncDisposable resource)
        {
            await resource.DisposeAsync();
        }

        private static void ThrowDisposalFailures(List<Exception> failures)
        {
            if (failures.Count == 1)
            {
                ExceptionDispatchInfo.Capture(failures[0]).Throw();
            }
            else if (failures.Count > 1)
            {
                throw new AggregateException("Failed to dispose component interop resources.", failures);
            }
        }
    }
}
