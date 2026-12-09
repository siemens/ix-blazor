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

namespace SiemensIXBlazor.Tests.Group;

public class GroupTest : TestContextBase
{
    [Fact]
    public void ComponentRendersWithParametersSetCorrectly()
    {
        // Arrange
        var cut = Render<Components.Group>(parameters => parameters
            .Add(p => p.Id, "testId")
            .Add(p => p.Expanded, true)
            .Add(p => p.ExpandOnHeaderClick, false)
            .Add(p => p.Header, "testHeader")
            .Add(p => p.Index, 1)
            .Add(p => p.Selected, true)
            .Add(p => p.SubHeader, "testSubHeader")
            .Add(p => p.SuppressHeaderSelection, false)
            .Add(p => p.ExpandedChangedEvent, EventCallback.Factory.Create(this, (bool value) => { }))
            .Add(p => p.SelectGroupEvent, EventCallback.Factory.Create(this, (bool value) => { }))
            .Add(p => p.SelectItemEvent, EventCallback.Factory.Create(this, (int value) => { })));

        // Assert
        cut.MarkupMatches(
            "<ix-group header=\"testHeader\" sub-header=\"testSubHeader\" expanded=\"true\" index=\"1\" selected=\"true\" id=\"testId\"></ix-group>");
    }

    [Fact]
    public async Task EventCallbacksTriggered()
    {
        // Arrange
        var expandedChangedEventWasCalled = false;
        var selectGroupEventWasCalled = false;
        var selectItemEventValue = 0;

        var cut = Render<Components.Group>(parameters => parameters
            .Add(p => p.Id, "testId")
            .Add(p => p.ExpandedChangedEvent,
                EventCallback.Factory.Create(this, (bool value) => { expandedChangedEventWasCalled = true; }))
            .Add(p => p.SelectGroupEvent,
                EventCallback.Factory.Create(this, (bool value) => { selectGroupEventWasCalled = true; }))
            .Add(p => p.SelectItemEvent,
                EventCallback.Factory.Create(this, (int value) => { selectItemEventValue = value; })));

        // Act
        await cut.Instance.ExpandedChanged(true);
        await cut.Instance.GroupSelected(true);
        await cut.Instance.ItemSelected(1);

        // Assert
        Assert.True(expandedChangedEventWasCalled);
        Assert.True(selectGroupEventWasCalled);
        Assert.Equal(1, selectItemEventValue);
    }

    [Fact]
    public void HeaderAndFooterSlotsRenderCorrectly()
    {
        var cut = Render<Components.Group>(parameters => parameters
            .Add(p => p.Id, "testId")
            .Add(p => p.HeaderContent, (RenderFragment)(builder => builder.AddContent(0, "Header")))
            .Add(p => p.FooterContent, (RenderFragment)(builder => builder.AddContent(0, "Footer"))));

        Assert.Equal("Header", cut.Find("[slot='header']").TextContent);
        Assert.Equal("Footer", cut.Find("[slot='footer']").TextContent);
    }

    [Fact]
    public void DropdownSlotRendersCorrectly()
    {
        var cut = Render<Components.Group>(parameters => parameters
            .Add(p => p.Id, "testId")
            .Add(p => p.DropdownContent, (RenderFragment)(builder =>
            {
                builder.OpenElement(0, "ix-dropdown");
                builder.AddAttribute(1, "slot", "dropdown");
                builder.AddContent(2, "Group actions");
                builder.CloseElement();
            })));

        var dropdown = cut.Find("ix-dropdown[slot='dropdown']");
        Assert.Equal("Group actions", dropdown.TextContent);
    }
    [Fact]
    public void DropdownWrapperReceivesNativeSlotAndAccessibilityLabels()
    {
        var cut = Render<Components.Group>(p => p
            .Add(x => x.Id, "group")
            .Add(x => x.AriaLabelExpand, "Expand group")
            .Add(x => x.AriaLabelSelect, "Select group")
            .Add(x => x.DropdownContent, builder =>
            {
                builder.OpenComponent<Components.Dropdown>(0);
                builder.AddAttribute(1, nameof(Components.Dropdown.Id), "actions");
                builder.CloseComponent();
            }));
        var group = cut.Find("ix-group");
        Assert.Equal("Expand group", group.GetAttribute("aria-label-expand"));
        Assert.Equal("Select group", group.GetAttribute("aria-label-select"));
        Assert.NotNull(cut.Find("ix-group > ix-dropdown[slot='dropdown']"));
    }
}
