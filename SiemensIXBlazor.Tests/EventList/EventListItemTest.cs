// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Moq;
using SiemensIXBlazor.Components;

namespace SiemensIXBlazor.Tests.EventList;

public class EventListItemTest : TestContextBase
{
    [Fact]
    public void ComponentRendersWithCorrectProperties()
    {
        // Arrange
        var cut = Render<EventListItem>(parameters => parameters
            .Add(p => p.Id, "testId")
            .Add(p => p.ChildContent, (RenderFragment)(builder => builder.AddMarkupContent(0, "Test content")))
            .Add(p => p.Chevron, true)
            .Add(p => p.ItemColor, "--si-sys-color-background-danger")
            .Add(p => p.Disabled, false)
            .Add(p => p.Selected, true)
            .Add(p => p.Variant, Enums.EventList.EventListVariant.outline)
            .Add(p => p.ItemClickEvent, EventCallback.Factory.Create(this, () => { })));


        // Assert
        cut.MarkupMatches(
            "<ix-event-list-item id=\"testId\" item-color=\"--si-sys-color-background-danger\" chevron=\"true\" variant=\"outline\" selected=\"true\">Test content</ix-event-list-item>");
    }

    [Fact]
    public void DefaultBooleanPropertiesMatchOfficialDefaults()
    {
        var cut = Render<EventListItem>(parameters => parameters.Add(p => p.Id, "testId"));

        Assert.False(cut.Instance.Chevron);
        Assert.False(cut.Instance.Disabled);
        Assert.False(cut.Instance.Selected);
        Assert.DoesNotContain("opacity", cut.Markup);
    }

    [Fact]
    public async Task ItemClickEventInvoked()
    {
        // Arrange
        var wasClicked = false;
        var cut = Render<EventListItem>(parameters => parameters
            .Add(p => p.ItemClickEvent, EventCallback.Factory.Create(this, () => wasClicked = true)));

        // Act
        await cut.Instance.ItemClicked();

        // Assert
        Assert.True(wasClicked);
    }

    [Fact]
    public void ItemColorCanBeReplacedAndCleared()
    {
        var cut = Render<EventListItem>(parameters => parameters.Add(p => p.Id, "testId"));
        Assert.False(cut.Find("ix-event-list-item").HasAttribute("item-color"));

        cut.Render(parameters => parameters.Add(p => p.ItemColor, "--custom-event-color"));
        Assert.Equal("--custom-event-color", cut.Find("ix-event-list-item").GetAttribute("item-color"));

        cut.Render(parameters => parameters.Add(p => p.ItemColor, (string?)null));
        Assert.False(cut.Find("ix-event-list-item").HasAttribute("item-color"));
    }

    [Fact]
    public async Task RegistersItemClickWithoutEventDetail()
    {
        var cut = Render<EventListItem>(parameters => parameters.Add(p => p.Id, "testId"));
        var runtime = Services.GetRequiredService<IJSRuntime>();
        var module = await runtime.InvokeAsync<IJSObjectReference>("import", "unused");

        Mock.Get(module).Verify(m => m.InvokeAsync<string>("listenEvent", It.Is<object?[]>(args =>
            args.Length == 5 && Equals(args[1], "testId") && Equals(args[2], "itemClick") &&
            Equals(args[3], "ItemClicked") && Equals(args[4], false))), Times.Once);
    }
}
