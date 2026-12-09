// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Microsoft.JSInterop.Infrastructure;
using Moq;
using SiemensIXBlazor.Components.ECharts;

namespace SiemensIXBlazor.Tests;

public class EChartsTest : TestContextBase
{
    [Fact]
    public async Task DisposalWaitsForPendingInitializationAndCleansUp()
    {
        var jsRuntime = new Mock<IJSRuntime>();
        var initialization = new TaskCompletionSource<IJSVoidResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        jsRuntime.Setup(js => js.InvokeAsync<IJSVoidResult>("siemensIXInterop.initializeChart", It.IsAny<object[]?>()))
            .Returns(() => new ValueTask<IJSVoidResult>(initialization.Task));
        Services.AddSingleton<IJSRuntime>(jsRuntime.Object);
        var cut = Render<ECharts>(p => p.Add(c => c.Id, "chart"));

        var pending = cut.Instance.InitialChart(new { });
        var queued = cut.Instance.InitialChart(new { });
        var disposal = cut.Instance.DisposeAsync().AsTask();
        Assert.False(disposal.IsCompleted);
        await Assert.ThrowsAsync<ObjectDisposedException>(() => cut.Instance.InitialChart(new { }));
        initialization.SetResult(default!);
        await Task.WhenAll(pending, disposal).WaitAsync(TimeSpan.FromSeconds(5));
        await Assert.ThrowsAsync<ObjectDisposedException>(() => queued);

        Assert.Contains(jsRuntime.Invocations, call =>
            call.Method.Name == nameof(IJSRuntime.InvokeAsync) &&
            (string)call.Arguments[0] == "siemensIXInterop.disposeChart" &&
            call.Arguments[1] is object[] args && (string)args[0] == "chart");
    }

    [Fact]
    public async Task ReinitializationWithNewIdDisposesPreviousChart()
    {
        var jsRuntime = new Mock<IJSRuntime>();
        Services.AddSingleton<IJSRuntime>(jsRuntime.Object);
        var cut = Render<ECharts>(p => p.Add(c => c.Id, "first"));
        await cut.Instance.InitialChart(new { });
        cut.Render(p => p.Add(c => c.Id, "second"));
        await cut.Instance.InitialChart(new { });
        await cut.Instance.DisposeAsync();

        var disposedIds = jsRuntime.Invocations.Where(call =>
            call.Method.Name == nameof(IJSRuntime.InvokeAsync) &&
            (string)call.Arguments[0] == "siemensIXInterop.disposeChart")
            .Select(call => (string)((object[])call.Arguments[1])[0]).ToArray();
        Assert.Equal(["first", "second"], disposedIds);
    }

    [Fact]
    public async Task DisposalCompletesWhenPendingInitializationFails()
    {
        var jsRuntime = new Mock<IJSRuntime>();
        var initialization = new TaskCompletionSource<IJSVoidResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        jsRuntime.Setup(js => js.InvokeAsync<IJSVoidResult>("siemensIXInterop.initializeChart", It.IsAny<object[]?>()))
            .Returns(() => new ValueTask<IJSVoidResult>(initialization.Task));
        Services.AddSingleton<IJSRuntime>(jsRuntime.Object);
        var cut = Render<ECharts>(p => p.Add(c => c.Id, "chart"));

        var pending = cut.Instance.InitialChart(new { });
        var disposal = cut.Instance.DisposeAsync().AsTask();
        initialization.SetException(new JSException("initialization failed"));
        await Assert.ThrowsAsync<JSException>(() => pending);
        await disposal.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.DoesNotContain(jsRuntime.Invocations, call =>
            call.Method.Name == nameof(IJSRuntime.InvokeAsync) &&
            (string)call.Arguments[0] == "siemensIXInterop.disposeChart");
    }

    [Fact]
    public void ComponentRendersWithCorrectProperties()
    {
        // Arrange
        var cut = Render<ECharts>(parameters => parameters
            .Add(p => p.Id, "testId"));

        // Assert
        cut.MarkupMatches("<div id=\"testId\" style=\"display: block; position: relative; width: 100%; height: 40rem\"></div>");
    }

    [Fact]
    public async Task InitialChartSerializesOptionsAndDisposesInitializedChart()
    {
        var jsRuntime = new Mock<IJSRuntime>();
        Services.AddSingleton<IJSRuntime>(jsRuntime.Object);
        var cut = Render<ECharts>(parameters => parameters.Add(p => p.Id, "chart"));

        await cut.Instance.InitialChart(new
        {
            title = new { text = "Load" },
            values = new[] { 1, 2, 3 },
        });
        await cut.Instance.DisposeAsync();

        Assert.Contains(jsRuntime.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSRuntime.InvokeAsync) &&
            invocation.Arguments.Count == 2 &&
            (string)invocation.Arguments[0] == "siemensIXInterop.initializeChart" &&
            invocation.Arguments[1] is object[] arguments &&
            arguments.Length == 2 &&
            (string)arguments[0] == "chart" &&
            ((string)arguments[1]).Contains("\"text\":\"Load\""));
        Assert.Contains(jsRuntime.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSRuntime.InvokeAsync) &&
            invocation.Arguments.Count == 2 &&
            (string)invocation.Arguments[0] == "siemensIXInterop.disposeChart" &&
            invocation.Arguments[1] is object[] arguments &&
            arguments.Length == 1 &&
            (string)arguments[0] == "chart");
    }

    [Fact]
    public async Task DisposeBeforeInitializationDoesNotCallJavaScript()
    {
        var jsRuntime = new Mock<IJSRuntime>();
        Services.AddSingleton<IJSRuntime>(jsRuntime.Object);
        var cut = Render<ECharts>(parameters => parameters.Add(p => p.Id, "chart"));

        await cut.Instance.DisposeAsync();

        Assert.DoesNotContain(jsRuntime.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSRuntime.InvokeAsync) &&
            invocation.Arguments.Count > 0 &&
            (string)invocation.Arguments[0] == "siemensIXInterop.disposeChart");
    }

    [Fact]
    public async Task FailedReinitializationIsPropagatedAndDoesNotDisposeAsInitialized()
    {
        var jsRuntime = new FailingSecondInitializationJsRuntime();
        Services.AddSingleton<IJSRuntime>(jsRuntime);
        var cut = Render<ECharts>(parameters => parameters.Add(p => p.Id, "chart"));

        await cut.Instance.InitialChart(new { title = new { text = "First" } });
        await Assert.ThrowsAsync<JSException>(() =>
            cut.Instance.InitialChart(new { title = new { text = "Invalid" } }));
        await cut.Instance.DisposeAsync();

        Assert.DoesNotContain("siemensIXInterop.disposeChart", jsRuntime.Invocations);
    }

    private sealed class FailingSecondInitializationJsRuntime : IJSRuntime
    {
        private int _initializationCount;

        public List<string> Invocations { get; } = [];

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
        {
            Invocations.Add(identifier);
            if (identifier == "siemensIXInterop.initializeChart" && ++_initializationCount == 2)
            {
                return ValueTask.FromException<TValue>(new JSException("chart initialization failed"));
            }

            return ValueTask.FromResult(default(TValue)!);
        }

        public ValueTask<TValue> InvokeAsync<TValue>(
            string identifier,
            CancellationToken cancellationToken,
            object?[]? args)
        {
            return InvokeAsync<TValue>(identifier, args);
        }
    }
}
