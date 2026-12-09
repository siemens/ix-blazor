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
using SiemensIXBlazor.Components;

namespace SiemensIXBlazor.Tests;

public class EmptyStateTest : TestContextBase
{
    [Fact]
    public void ComponentRendersWithCorrectProperties()
    {
        // Arrange
        var cut = Render<EmptyState>(parameters => parameters
            .Add(p => p.Id, "testId")
            .Add(p => p.Action, "testAction")
            .Add(p => p.Header, "testHeader")
            .Add(p => p.Icon, "testIcon")
            .Add(p => p.Layout, "compact")
            .Add(p => p.Description, "testDescription"));

        // Assert
        cut.MarkupMatches(
            "<ix-empty-state header=\"testHeader\" description=\"testDescription\" icon=\"testIcon\" action=\"testAction\" id=\"testId\" layout=\"compact\"></ix-empty-state>");
    }

    [Fact]
    public async Task ActionClickedEventInvoked()
    {
        // Arrange
        var eventCalled = false;
        var cut = Render<EmptyState>(parameters => parameters
            .Add(p => p.Id, "testId")
            .Add(p => p.ActionClickedEvent, EventCallback.Factory.Create(this, () => eventCalled = true)));

        // Act
        await cut.Instance.ActionClicked();

        // Assert
        Assert.True(eventCalled);
    }

    [Fact]
    public void DescriptionCanBeReplacedAndCleared()
    {
        var cut = Render<EmptyState>(parameters => parameters
            .Add(p => p.Id, "testId")
            .Add(p => p.Header, "Header"));
        Assert.False(cut.Find("ix-empty-state").HasAttribute("description"));

        cut.Render(parameters => parameters.Add(p => p.Description, "Description"));
        var element = cut.Find("ix-empty-state");
        Assert.Equal("Description", element.GetAttribute("description"));
        Assert.False(element.HasAttribute("sub-header"));
        Assert.Equal("Header", element.GetAttribute("header"));

        cut.Render(parameters => parameters.Add(p => p.Description, (string?)null));
        Assert.False(cut.Find("ix-empty-state").HasAttribute("description"));
    }
}
