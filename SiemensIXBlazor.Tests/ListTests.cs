// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
// -----------------------------------------------------------------------

using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Microsoft.JSInterop.Infrastructure;
using Moq;
using SiemensIXBlazor.Components;
using SiemensIXBlazor.Enums.List;
using SiemensIXBlazor.Objects;
using SiemensIXBlazor.Objects.List;
using IxList = SiemensIXBlazor.Components.List;

namespace SiemensIXBlazor.Tests;

public class ListTests : TestContextBase
{
    [Fact]
    public async Task DisposalDuringListenerRegistrationStopsPropertyUpdates()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        var registrationStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var listenerId = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        runtime.Setup(js => js.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        module.Setup(js => js.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .Returns(() =>
            {
                registrationStarted.TrySetResult();
                return new ValueTask<string>(listenerId.Task);
            });
        Services.AddSingleton<IJSRuntime>(runtime.Object);

        var cut = Render<IxList>(p => p.Add(x => x.Id, "list-race").Add(x => x.Disabled, true));
        await registrationStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
        var disposal = cut.InvokeAsync(() => cut.Instance.DisposeAsync().AsTask());

        listenerId.SetResult("listener");
        await disposal.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.DoesNotContain(module.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            (string)invocation.Arguments[0] == "setElementProperty");
        Assert.Contains(module.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            (string)invocation.Arguments[0] == "removeEventListener");
        Assert.False(Renderer.UnhandledException.IsCompleted);
    }

    [Fact]
    public async Task DisposalDuringPropertyUpdateStopsRemainingUpdatesAndEvents()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        var propertyStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var propertyCompleted = new TaskCompletionSource<IJSVoidResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        runtime.Setup(js => js.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        module.Setup(js => js.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .ReturnsAsync("listener");
        module.Setup(js => js.InvokeAsync<IJSVoidResult>("setElementProperty", It.IsAny<object[]?>()))
            .Returns(() =>
            {
                propertyStarted.TrySetResult();
                return new ValueTask<IJSVoidResult>(propertyCompleted.Task);
            });
        Services.AddSingleton<IJSRuntime>(runtime.Object);
        var callbacks = 0;
        var cut = Render<IxList>(p => p.Add(x => x.Id, "list-race")
            .Add(x => x.Variant, ListItemVariant.outline)
            .Add(x => x.Disabled, true)
            .Add(x => x.ItemOrderChangeEvent, EventCallback.Factory.Create<ListItemOrderChangeEventArgs>(this, _ => callbacks++)));
        await propertyStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));

        await cut.InvokeAsync(() => cut.Instance.DisposeAsync().AsTask());
        propertyCompleted.SetResult(default!);
        await cut.InvokeAsync(() => Task.CompletedTask);
        await cut.Instance.ItemOrderChange(new ListItemOrderChangeEventArgs());

        Assert.Single(module.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            (string)invocation.Arguments[0] == "setElementProperty");
        Assert.Equal(0, callbacks);
        Assert.False(Renderer.UnhandledException.IsCompleted);
    }

    [Fact]
    public async Task DisposalDuringFailedPropertyUpdateDoesNotFailRendering()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        var propertyStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var propertyCompleted = new TaskCompletionSource<IJSVoidResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        runtime.Setup(js => js.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(module.Object);
        module.Setup(js => js.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .ReturnsAsync("listener");
        module.Setup(js => js.InvokeAsync<IJSVoidResult>("setElementProperty", It.IsAny<object[]?>()))
            .Returns(() =>
            {
                propertyStarted.TrySetResult();
                return new ValueTask<IJSVoidResult>(propertyCompleted.Task);
            });
        Services.AddSingleton<IJSRuntime>(runtime.Object);

        var cut = Render<IxList>(p => p.Add(x => x.Id, "list-race").Add(x => x.Disabled, true));
        await propertyStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await cut.InvokeAsync(() => cut.Instance.DisposeAsync().AsTask());
        propertyCompleted.SetException(new JSException("Element removed while awaiting readiness"));
        await cut.InvokeAsync(() => Task.CompletedTask);

        Assert.False(Renderer.UnhandledException.IsCompleted);
    }

    [Fact]
    public async Task InheritsDefaultsResetsOverridesAndForwardsEvents()
    {
        ListItemOrderChangeEventArgs? order = null;
        bool? selected = null;
        RenderFragment Content(bool? disabled) => builder =>
        {
            builder.OpenComponent<ListItem>(0);
            builder.AddAttribute(1, nameof(ListItem.Id), "item");
            builder.AddAttribute(2, nameof(ListItem.Disabled), disabled);
            builder.AddAttribute(3, nameof(ListItem.SelectedChanged), EventCallback.Factory.Create<bool>(this, value => selected = value));
            builder.CloseComponent();
            builder.OpenComponent<ListItemSeparator>(4);
            builder.CloseComponent();
        };
        var cut = Render<IxList>(p => p.Add(x => x.Id, "list").Add(x => x.Disabled, true)
            .Add(x => x.Variant, ListItemVariant.outline).Add(x => x.ChildContent, Content(false))
            .Add(x => x.ItemOrderChangeEvent, EventCallback.Factory.Create<ListItemOrderChangeEventArgs>(this, value => order = value)));

        Assert.Equal("false", cut.Find("ix-list > ix-list-item").GetAttribute("disabled"));
        Assert.Equal("outline", cut.Find("ix-list > ix-list-item").GetAttribute("variant"));
        Assert.NotNull(cut.Find("ix-list > ix-list-item-separator"));
        cut.Render(p => p.Add(x => x.ChildContent, Content(null)));
        Assert.Equal("true", cut.Find("ix-list > ix-list-item").GetAttribute("disabled"));
        cut.Render(p => p.Add(x => x.Disabled, false));
        Assert.Equal("false", cut.Find("ix-list > ix-list-item").GetAttribute("disabled"));

        await cut.FindComponent<ListItem>().Instance.SelectedChange(true);
        Assert.True(selected == true);
        await cut.Instance.ItemOrderChange(new ListItemOrderChangeEventArgs
        {
            Item = new ListItemReference { Id = "item" },
            OldIndex = 0,
            NewIndex = 1
        });
        Assert.Equal("item", order?.Item.Id);
        Assert.Equal(1, order?.NewIndex);
    }
}
