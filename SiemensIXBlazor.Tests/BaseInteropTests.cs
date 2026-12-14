// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
// -----------------------------------------------------------------------

using Microsoft.JSInterop;
using Moq;
using SiemensIXBlazor.Components;
using SiemensIXBlazor.Interops;

namespace SiemensIXBlazor.Tests;

public class BaseInteropTests
{
    [Fact]
    public async Task ListenerCanOmitNonSerializableEventDetails()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        runtime
            .Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        module
            .Setup(value => value.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .ReturnsAsync("listener-1");

        var interop = new BaseInterop(runtime.Object);
        await interop.AddEventListener(new object(), "element", "blur", "Blurred", includeDetail: false);

        Assert.Contains(module.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            invocation.Arguments.Count == 2 &&
            (string)invocation.Arguments[0] == "listenEvent" &&
            invocation.Arguments[1] is object[] arguments &&
            arguments.Length == 5 &&
            arguments[4] is false);
    }

    [Fact]
    public async Task DisposeRemovesRegisteredEventListeners()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        runtime
            .Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        module
            .Setup(value => value.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .ReturnsAsync("listener-1");

        var interop = new BaseInterop(runtime.Object);
        await interop.AddEventListener(new object(), "element", "change", "Changed");
        await interop.DisposeAsync();

        Assert.Contains(module.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            invocation.Arguments.Count == 2 &&
            (string)invocation.Arguments[0] == "removeEventListener" &&
            invocation.Arguments[1] is object[] arguments &&
            arguments.Length == 1 &&
            (string)arguments[0] == "listener-1");
    }

    [Fact]
    public async Task BaseComponentDisposesRegisteredInterop()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        runtime
            .Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        module
            .Setup(value => value.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .ReturnsAsync("listener-1");

        var component = new TestInteropComponent();
        var interop = new BaseInterop(runtime.Object);

        await interop.AddEventListener(component, "element", "change", "Changed");
        await component.DisposeAsync();

        Assert.Contains(module.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            invocation.Arguments.Count == 2 &&
            (string)invocation.Arguments[0] == "removeEventListener" &&
            invocation.Arguments[1] is object[] arguments &&
            arguments.Length == 1 &&
            (string)arguments[0] == "listener-1");
    }

    [Fact]
    public async Task MultipleComponentInstancesDisposeOnlyTheirOwnListeners()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        runtime
            .Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        module
            .SetupSequence(value => value.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .ReturnsAsync("listener-1")
            .ReturnsAsync("listener-2");

        var firstComponent = new TestInteropComponent();
        var secondComponent = new TestInteropComponent();
        var firstInterop = new BaseInterop(runtime.Object);
        var secondInterop = new BaseInterop(runtime.Object);

        await firstInterop.AddEventListener(firstComponent, "first", "change", "Changed");
        await secondInterop.AddEventListener(secondComponent, "second", "change", "Changed");

        await firstComponent.DisposeAsync();

        var removalsAfterFirstDisposal = GetRemovedListenerIds(module);
        Assert.Equal(["listener-1"], removalsAfterFirstDisposal);

        await secondComponent.DisposeAsync();

        Assert.Equal(["listener-1", "listener-2"], GetRemovedListenerIds(module));
    }

    [Fact]
    public async Task RepeatedComponentMountsAndUnmountsRemoveEachListenerOnce()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        runtime
            .Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        module
            .SetupSequence(value => value.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .ReturnsAsync("listener-1")
            .ReturnsAsync("listener-2")
            .ReturnsAsync("listener-3");

        for (var index = 1; index <= 3; index++)
        {
            var component = new TestInteropComponent();
            var interop = new BaseInterop(runtime.Object);

            await interop.AddEventListener(component, $"element-{index}", "change", "Changed");
            await component.DisposeAsync();
            await component.DisposeAsync();
        }

        Assert.Equal(["listener-1", "listener-2", "listener-3"], GetRemovedListenerIds(module));
    }

    [Fact]
    public async Task BaseComponentDisposesRegisteredCustomResource()
    {
        var component = new TestInteropComponent();
        var resource = new TestDisposable();

        component.Register(resource);
        await component.DisposeAsync();

        Assert.True(resource.IsDisposed);
    }

    [Fact]
    public async Task BaseComponentContinuesCleanupAndPropagatesUnexpectedResourceFailure()
    {
        var component = new TestInteropComponent();
        var failure = new InvalidOperationException("unexpected disposal failure");
        var completed = new TestDisposable();
        component.Register(new ThrowingDisposable(failure));
        component.Register(completed);

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() => component.DisposeAsync().AsTask());

        Assert.Same(failure, thrown);
        Assert.True(completed.IsDisposed);
    }

    [Fact]
    public async Task BaseComponentIgnoresCircuitDisconnectionAndContinuesCleanup()
    {
        var component = new TestInteropComponent();
        var completed = new TestDisposable();
        component.Register(new ThrowingDisposable(new JSDisconnectedException("circuit disconnected")));
        component.Register(completed);

        await component.DisposeAsync();

        Assert.True(completed.IsDisposed);
    }

    [Fact]
    public async Task ResourceRegisteredAfterComponentDisposalIsDisposed()
    {
        var component = new TestInteropComponent();
        var resource = new TestDisposable();

        await component.DisposeAsync();
        component.Register(resource);

        Assert.True(resource.IsDisposed);
    }

    [Fact]
    public async Task ListenerRegistrationAfterDisposalIsRejected()
    {
        var runtime = new Mock<IJSRuntime>();
        var interop = new BaseInterop(runtime.Object);

        await interop.DisposeAsync();

        await Assert.ThrowsAsync<ObjectDisposedException>(() =>
            interop.AddEventListener(new object(), "element", "change", "Changed"));
    }

    [Fact]
    public async Task ListenerRegistrationFailureDoesNotLeakTheInteropReference()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        runtime
            .Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        module
            .Setup(value => value.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .ThrowsAsync(new JSException("listener registration failed"));

        var interop = new BaseInterop(runtime.Object);

        await Assert.ThrowsAsync<JSException>(() =>
            interop.AddEventListener(new object(), "element", "change", "Changed"));
        await interop.DisposeAsync();

        Assert.DoesNotContain(module.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            invocation.Arguments.Count > 0 &&
            (string)invocation.Arguments[0] == "removeEventListener");
    }

    [Fact]
    public async Task DisposalContinuesAndPropagatesUnexpectedListenerRemovalFailure()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        runtime
            .Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        module
            .Setup(value => value.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .ReturnsAsync("listener-1");
        module
            .Setup(value => value.InvokeAsync<Microsoft.JSInterop.Infrastructure.IJSVoidResult>(
                "removeEventListener", It.IsAny<object[]?>()))
            .ThrowsAsync(new JSException("listener removal failed"));

        var interop = new BaseInterop(runtime.Object);
        await interop.AddEventListener(new object(), "element", "change", "Changed");

        await Assert.ThrowsAsync<JSException>(() => interop.DisposeAsync().AsTask());

        Assert.Contains(module.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            invocation.Arguments.Count == 2 &&
            (string)invocation.Arguments[0] == "removeEventListener");
        Assert.Contains(module.Invocations, invocation => invocation.Method.Name == nameof(IJSObjectReference.DisposeAsync));
    }

    [Fact]
    public async Task DisposalPropagatesUnexpectedImportFailureAfterRegistrationWasStarted()
    {
        var runtime = new Mock<IJSRuntime>();
        runtime
            .Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ThrowsAsync(new JSException("module import failed"));

        var interop = new BaseInterop(runtime.Object);

        await Assert.ThrowsAsync<JSException>(() =>
            interop.AddEventListener(new object(), "element", "change", "Changed"));
        await Assert.ThrowsAsync<JSException>(() => interop.DisposeAsync().AsTask());
    }

    [Fact]
    public async Task DisposalPropagatesUnexpectedModuleDisposalFailure()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        runtime
            .Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        module
            .Setup(value => value.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .ReturnsAsync("listener-1");
        module
            .Setup(value => value.DisposeAsync())
            .Returns(new ValueTask(Task.FromException(new JSException("module disposal failed"))));

        var interop = new BaseInterop(runtime.Object);
        await interop.AddEventListener(new object(), "element", "change", "Changed");

        await Assert.ThrowsAsync<JSException>(() => interop.DisposeAsync().AsTask());
        Assert.Contains(module.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            invocation.Arguments.Count == 2 &&
            (string)invocation.Arguments[0] == "removeEventListener");
    }

    [Fact]
    public async Task DisposalIgnoresCircuitDisconnectionAndStillReleasesModule()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        runtime
            .Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        module
            .Setup(value => value.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .ReturnsAsync("listener-1");
        module
            .Setup(value => value.InvokeAsync<Microsoft.JSInterop.Infrastructure.IJSVoidResult>(
                "removeEventListener", It.IsAny<object[]?>()))
            .ThrowsAsync(new JSDisconnectedException("circuit disconnected"));
        module
            .Setup(value => value.DisposeAsync())
            .Returns(new ValueTask(Task.FromException(new JSDisconnectedException("circuit disconnected"))));

        var interop = new BaseInterop(runtime.Object);
        await interop.AddEventListener(new object(), "element", "change", "Changed");

        await interop.DisposeAsync();

        Assert.Contains(module.Invocations, invocation => invocation.Method.Name == nameof(IJSObjectReference.DisposeAsync));
    }

    [Fact]
    public async Task RegistrationCompletingDuringDisposalIsRemovedImmediately()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        var listenerIdSource = new TaskCompletionSource<string>();
        runtime
            .Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        module
            .Setup(value => value.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .Returns(() => new ValueTask<string>(listenerIdSource.Task));

        var interop = new BaseInterop(runtime.Object);
        Task registration = interop.AddEventListener(new object(), "element", "change", "Changed");
        await Task.Delay(10);
        Task disposal = interop.DisposeAsync().AsTask();
        listenerIdSource.SetResult("race-listener");

        await Task.WhenAll(registration, disposal);

        Assert.Contains(module.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            invocation.Arguments.Count == 2 &&
            (string)invocation.Arguments[0] == "removeEventListener" &&
            invocation.Arguments[1] is object[] arguments &&
            (string)arguments.Single() == "race-listener");
    }

    [Fact]
    public async Task FailedRegistrationDuringOwnerDisposalCancelsAndReleasesReference()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        var listener = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        runtime.Setup(js => js.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>())).ReturnsAsync(module.Object);
        module.Setup(js => js.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .Returns(() => new ValueTask<string>(listener.Task));
        var component = new TestInteropComponent();
        var interop = new BaseInterop(runtime.Object);

        var registration = interop.AddEventListener(component, "element", "change", "Changed");
        var disposal = component.DisposeAsync().AsTask();
        var failure = new JSException("Element removed");
        listener.SetException(failure);

        var exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => registration);
        Assert.Same(failure, exception.InnerException);
        await disposal.WaitAsync(TimeSpan.FromSeconds(5));
        var call = Assert.Single(module.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            (string)invocation.Arguments[0] == "listenEvent");
        var reference = Assert.IsType<DotNetObjectReference<object>>(((object[])call.Arguments[1])[0]);
        Assert.Throws<ObjectDisposedException>(() => reference.Value);
    }

    [Fact]
    public async Task PropertyUpdateFailurePropagatesWhileOwnerIsActive()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        runtime.Setup(js => js.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>())).ReturnsAsync(module.Object);
        module.Setup(js => js.InvokeAsync<Microsoft.JSInterop.Infrastructure.IJSVoidResult>(
                "setElementProperty", It.IsAny<object[]?>()))
            .ThrowsAsync(new JSException("property update failed"));
        var component = new TestInteropComponent();
        var interop = new BaseInterop(runtime.Object);
        component.Register(interop);

        var exception = await Assert.ThrowsAsync<JSException>(() => interop.SetElementProperty("element", "disabled", true));
        Assert.Equal("property update failed", exception.Message);
        await component.DisposeAsync();
    }

    [Fact]
    public async Task PropertyUpdateFailureAfterOwnerDisposalCancelsWithOriginalError()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        var update = new TaskCompletionSource<Microsoft.JSInterop.Infrastructure.IJSVoidResult>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        runtime.Setup(js => js.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>())).ReturnsAsync(module.Object);
        module.Setup(js => js.InvokeAsync<Microsoft.JSInterop.Infrastructure.IJSVoidResult>(
                "setElementProperty", It.IsAny<object[]?>()))
            .Returns(() => new ValueTask<Microsoft.JSInterop.Infrastructure.IJSVoidResult>(update.Task));
        var component = new TestInteropComponent();
        var interop = new BaseInterop(runtime.Object);
        component.Register(interop);
        var failure = new JSException("element removed");

        var propertyUpdate = interop.SetElementProperty("element", "disabled", true);
        await component.DisposeAsync();
        update.SetException(failure);

        var exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => propertyUpdate);
        Assert.Same(failure, exception.InnerException);
    }

    [Fact]
    public async Task NativeMethodsForwardArgumentsAndPreserveObjectReferenceResults()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        var nativeReference = new Mock<IJSObjectReference>();
        runtime.Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        module.Setup(value => value.InvokeAsync<IJSObjectReference>("invokeElementMethod", It.IsAny<object[]?>()))
            .ReturnsAsync(nativeReference.Object);
        module.Setup(value => value.InvokeAsync<int>("invokeMethod", It.IsAny<object[]?>()))
            .ReturnsAsync(42);
        await using var interop = new BaseInterop(runtime.Object);

        var result = await interop.InvokeElementMethodAsync<IJSObjectReference>("input", "getNativeInputElement");
        Assert.Same(nativeReference.Object, result);
        Assert.Equal(42, await interop.InvokeMethod<int>("element", "method", false, null));
        await interop.InvokeElementMethodAsync("dropdown", "showAt", 10, 20);
        await interop.InvokeVoidMethod("dropdown", "showAt", 30, 40);

        Assert.Contains(module.Invocations, invocation =>
            (string)invocation.Arguments[0] == "invokeMethod" &&
            invocation.Arguments[1] is object[] args && args.SequenceEqual(new object?[] { "element", "method", false, null }));
        Assert.Contains(module.Invocations, invocation =>
            (string)invocation.Arguments[0] == "invokeElementMethod" &&
            invocation.Arguments[1] is object[] args && args.SequenceEqual(new object[] { "dropdown", "showAt", 10, 20 }));
        Assert.Contains(module.Invocations, invocation =>
            (string)invocation.Arguments[0] == "invokeVoidMethod" &&
            invocation.Arguments[1] is object[] args && args.SequenceEqual(new object[] { "dropdown", "showAt", 30, 40 }));
    }

    [Fact]
    public async Task NullAndUndefinedPropertyAssignmentsAreDistinct()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        runtime.Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        await using var interop = new BaseInterop(runtime.Object);

        await interop.SetElementProperty("element", "anchor", null);
        await interop.SetElementProperty("element", "outline", false);
        await interop.ClearElementProperty("element", "anchor");

        Assert.Contains(module.Invocations, invocation =>
            (string)invocation.Arguments[0] == "setElementProperty" &&
            invocation.Arguments[1] is object[] args && args.SequenceEqual(new object?[] { "element", "anchor", null }));
        Assert.Contains(module.Invocations, invocation =>
            (string)invocation.Arguments[0] == "setElementProperty" &&
            invocation.Arguments[1] is object[] args && args.SequenceEqual(new object[] { "element", "outline", false }));
        Assert.Contains(module.Invocations, invocation =>
            (string)invocation.Arguments[0] == "clearElementProperty" &&
            invocation.Arguments[1] is object[] args && args.SequenceEqual(new object[] { "element", "anchor" }));
    }

    [Fact]
    public async Task ListenerOptionsAndExplicitRemovalAreSupported()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        runtime.Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        module.SetupSequence(value => value.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .ReturnsAsync("first").ReturnsAsync("second");
        var interop = new BaseInterop(runtime.Object);
        var options = new NativeEventOptions { HostOnly = true, IgnoreCanceled = true };
        var listener = await interop.RegisterEventListenerAsync(new object(), "element", "change", "Changed", options: options);
        await interop.RegisterEventListenerAsync(new object(), "element", "close", "Closed");

        Assert.Equal("first", listener);
        Assert.Contains(module.Invocations, invocation =>
            (string)invocation.Arguments[0] == "listenEvent" &&
            invocation.Arguments[1] is object[] args && args.Length == 6 && ReferenceEquals(args[5], options));
        await interop.RemoveEventListenerAsync(listener);
        await interop.RemoveEventListenerAsync(listener);
        await interop.DisposeAsync();
        Assert.Equal(["first", "second"], GetRemovedListenerIds(module));
    }

    [Fact]
    public async Task DisposedComponentCannotRegisterNewListener()
    {
        var runtime = new Mock<IJSRuntime>();
        var component = new TestInteropComponent();
        var interop = new BaseInterop(runtime.Object);
        await component.DisposeAsync();

        await Assert.ThrowsAsync<ObjectDisposedException>(() =>
            interop.AddEventListener(component, "element", "change", "Changed"));
        Assert.Empty(runtime.Invocations);
    }

    private sealed class TestInteropComponent : IXBaseComponent
    {
        public void Register(IAsyncDisposable resource) => RegisterDisposable(resource);
    }

    private static List<string> GetRemovedListenerIds(Mock<IJSObjectReference> module)
    {
        return module.Invocations
            .Where(invocation =>
                invocation.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
                invocation.Arguments.Count == 2 &&
                (string)invocation.Arguments[0] == "removeEventListener" &&
                invocation.Arguments[1] is object[] arguments &&
                arguments.Length == 1)
            .Select(invocation => (string)((object[])invocation.Arguments[1])[0])
            .ToList();
    }

    private sealed class TestDisposable : IAsyncDisposable
    {
        public bool IsDisposed { get; private set; }

        public ValueTask DisposeAsync()
        {
            IsDisposed = true;
            return ValueTask.CompletedTask;
        }
    }

    private sealed class ThrowingDisposable(Exception failure) : IAsyncDisposable
    {
        public ValueTask DisposeAsync() => ValueTask.FromException(failure);
    }
}
