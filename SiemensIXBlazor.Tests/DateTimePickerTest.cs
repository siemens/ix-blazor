// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using System.Text.Json;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Moq;
using SiemensIXBlazor.Components;
using SiemensIXBlazor.Enums.TimePicker;
using SiemensIXBlazor.Objects;

namespace SiemensIXBlazor.Tests;

public class DateTimePickerTest : TestContextBase
{
    [Fact]
    public async Task DisposalDuringFailedRegistrationCancelsRender()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var disposing = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var listener = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        runtime.Setup(js => js.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>())).ReturnsAsync(module.Object);
        module.Setup(js => js.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>())).Returns(() =>
        {
            started.TrySetResult();
            return new ValueTask<string>(listener.Task);
        });
        Services.AddSingleton<IJSRuntime>(runtime.Object);
        var cut = Render<DateTimePicker>(p => p.Add(c => c.Id, "date-failed-listener"));
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5));
        var disposal = cut.InvokeAsync(async () =>
        {
            var pending = cut.Instance.DisposeAsync();
            disposing.TrySetResult();
            await pending;
        });
        await disposing.Task.WaitAsync(TimeSpan.FromSeconds(5));
        listener.SetException(new JSException("Element removed"));
        await disposal.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.False(Renderer.UnhandledException.IsCompleted);
    }

    [Fact]
    public async Task DisposalDuringModuleImportDoesNotRegisterListeners()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var disposing = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var import = new TaskCompletionSource<IJSObjectReference>(TaskCreationOptions.RunContinuationsAsynchronously);
        runtime.Setup(js => js.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>())).Returns(() =>
        {
            started.TrySetResult();
            return new ValueTask<IJSObjectReference>(import.Task);
        });
        Services.AddSingleton<IJSRuntime>(runtime.Object);
        var cut = Render<DateTimePicker>(p => p.Add(c => c.Id, "date-import-race"));
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5));
        var disposal = cut.InvokeAsync(async () =>
        {
            var pending = cut.Instance.DisposeAsync();
            disposing.TrySetResult();
            await pending;
        });
        await disposing.Task.WaitAsync(TimeSpan.FromSeconds(5));
        import.SetResult(module.Object);
        await disposal.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.DoesNotContain(module.Invocations, call => call.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            (string)call.Arguments[0] == "listenEvent");
        Assert.False(Renderer.UnhandledException.IsCompleted);
    }

    [Fact]
    public async Task DisposalDuringRegistrationStopsRemainingListeners()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var disposed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var listener = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        runtime.Setup(js => js.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>())).ReturnsAsync(module.Object);
        module.Setup(js => js.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>())).Returns(() =>
        {
            started.TrySetResult();
            return new ValueTask<string>(listener.Task);
        });
        Services.AddSingleton<IJSRuntime>(runtime.Object);
        var cut = Render<DateTimePicker>(p => p.Add(c => c.Id, "date-race"));
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5));
        var disposal = cut.InvokeAsync(async () =>
        {
            var pending = cut.Instance.DisposeAsync();
            disposed.TrySetResult();
            await pending;
        });
        await disposed.Task.WaitAsync(TimeSpan.FromSeconds(5));
        listener.SetResult("listener");
        await disposal.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.False(Renderer.UnhandledException.IsCompleted);
        Assert.Single(module.Invocations, call => call.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            (string)call.Arguments[0] == "listenEvent");
        Assert.Contains(module.Invocations, call => call.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            (string)call.Arguments[0] == "removeEventListener");
    }

    [Fact]
    public void OfficialPropertiesRender()
    {
        var cut = Render<DateTimePicker>(parameters => parameters
            .Add(p => p.Id, "datetime-picker")
            .Add(p => p.MinTime, "08:00")
            .Add(p => p.MaxTime, "18:00")
            .Add(p => p.ShowTimeReference, true)
            .Add(p => p.TimeReference, TimeReference.PM)
            .Add(p => p.ShowWeekNumbers, true));

        Assert.Contains("min-time=\"08:00\"", cut.Markup);
        Assert.Contains("max-time=\"18:00\"", cut.Markup);
        Assert.Contains("show-time-reference", cut.Markup);
        Assert.Contains("time-reference=\"PM\"", cut.Markup);
        Assert.Contains("show-week-numbers", cut.Markup);
    }

    [Fact]
    public async Task DateChangePreservesOfficialStringAndRangeForms()
    {
        var received = new List<DateTimeDateChangeEvent>();
        var cut = Render<DateTimePicker>(parameters => parameters
            .Add(p => p.Id, "datetime-picker")
            .Add(p => p.DateChangeEvent,
                EventCallback.Factory.Create<DateTimeDateChangeEvent>(this, value => received.Add(value))));

        await cut.Instance.DateChange(JsonSerializer.SerializeToElement("2026/01/01 12:00:00"));
        await cut.Instance.DateChange(JsonSerializer.SerializeToElement(new { from = "2026/01/01", to = "2026/01/31" }));

        Assert.Equal("2026/01/01 12:00:00", received[0].Value);
        Assert.Equal("2026/01/01", received[1].From);
        Assert.Equal("2026/01/31", received[1].To);
    }

    [Fact]
    public async Task TimeAndDateSelectEventsForwardTypedPayloads()
    {
        string? time = null;
        DateTimePickerResponse? selected = null;
        var cut = Render<DateTimePicker>(parameters => parameters
            .Add(p => p.Id, "datetime-picker")
            .Add(p => p.TimeChangeEvent, EventCallback.Factory.Create<string>(this, value => time = value))
            .Add(p => p.DateSelectEvent, EventCallback.Factory.Create<DateTimePickerResponse>(this, value => selected = value)));

        await cut.Instance.TimeChange("14:30:00");
        await cut.Instance.DateSelect(JsonSerializer.SerializeToElement(new
        {
            from = "2026/08/27",
            to = "2026/08/27",
            time = "14:30:00"
        }));

        Assert.Equal("14:30:00", time);
        Assert.NotNull(selected);
        Assert.Equal("2026/08/27", selected!.From);
        Assert.Equal("2026/08/27", selected.To);
        Assert.Equal("14:30:00", selected.Time);
    }

    [Fact]
    public async Task PreservesIsoFieldsAndCancelEvent()
    {
        DateTimePickerResponse? selection = null;
        DateTimeDateChangeEvent? change = null;
        var canceled = false;
        var cut = Render<DateTimePicker>(p => p.Add(x => x.Id, "picker")
            .Add(x => x.RequireConfirmation, true)
            .Add(x => x.DateSelectEvent, EventCallback.Factory.Create<DateTimePickerResponse>(this, value => selection = value))
            .Add(x => x.DateChangeEvent, EventCallback.Factory.Create<DateTimeDateChangeEvent>(this, value => change = value))
            .Add(x => x.DateCancelEvent, EventCallback.Factory.Create(this, () => canceled = true)));
        var payload = JsonSerializer.SerializeToElement(new { from = "2026/11/28", isoFrom = "2026-11-28", time = "14:00", isoTime = "14:00:00.000" });
        await cut.Instance.DateSelect(payload);
        await cut.Instance.DateChange(payload);
        await cut.Instance.DateCancel();

        Assert.Equal("true", cut.Find("ix-datetime-picker").GetAttribute("require-confirmation"));
        Assert.Equal("2026-11-28", selection?.IsoFrom);
        Assert.Equal("14:00:00.000", change?.IsoTime);
        Assert.True(canceled);
    }
}
