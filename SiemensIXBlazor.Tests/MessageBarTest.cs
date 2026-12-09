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
using SiemensIXBlazor.Enums.MessageBar;

namespace SiemensIXBlazor.Tests;

public class MessageBarTests : TestContextBase
{
    [Fact]
    public void MessageBarRendersCorrectly()
    {
        // Arrange

        RenderFragment childContent = builder =>
        {
            builder.AddContent(0, "Simple Text");
        };

        // Act
        var cut = Render<MessageBar>(parameters => parameters
            .Add(p => p.Id, "testId")
            .Add(p => p.Class, "test-class")
            .Add(p => p.Style, "width: 100%")
            .Add(p => p.Persistent, true)
            .Add(p => p.Type, MessageBarType.Information)
            .Add(p => p.ChildContent, childContent)
        );

        // Assert
        cut.MarkupMatches("<ix-message-bar id=\"testId\" class=\"test-class\" style=\"width: 100%\" persistent=\"true\" type=\"information\">Simple Text</ix-message-bar>");
    }

    [Fact]
    public async Task ClosedChangeEventWorks()
    {
        // Arrange
        var closed = false;
        var cut = Render<MessageBar>(parameters => parameters
            .Add(p => p.Id, "messageBar")
            .Add(p => p.ClosedChangeEvent, EventCallback.Factory.Create(this, () => closed = true))
        );

        // Act
        await cut.Instance.ClosedChange();

        // Assert
        Assert.True(closed);
    }

    [Fact]
    public async Task CloseAnimationCompletedEventWorks()
    {
        // Arrange
        var animationCompleted = false;
        var cut = Render<MessageBar>(parameters => parameters
            .Add(p => p.Id, "messageBar")
            .Add(p => p.CloseAnimationCompletedEvent, EventCallback.Factory.Create(this, () => animationCompleted = true))
        );

        // Act
        await cut.Instance.CloseAnimationCompleted();

        // Assert
        Assert.True(animationCompleted);
    }

    [Fact]
    public void RendersV6DefaultStatus()
    {
        var cut = Render<MessageBar>(p => p.Add(x => x.Id, "status-test"));
        Assert.Equal("information", cut.Find("ix-message-bar").GetAttribute("type"));
    }

    [Theory]
    [InlineData(SiemensIXBlazor.Enums.MessageBar.MessageBarType.Danger, "danger")]
    [InlineData(SiemensIXBlazor.Enums.MessageBar.MessageBarType.Warning, "warning")]
    [InlineData(SiemensIXBlazor.Enums.MessageBar.MessageBarType.Caution, "caution")]
    [InlineData(SiemensIXBlazor.Enums.MessageBar.MessageBarType.Information, "information")]
    [InlineData(SiemensIXBlazor.Enums.MessageBar.MessageBarType.Accent, "accent")]
    [InlineData(SiemensIXBlazor.Enums.MessageBar.MessageBarType.Critical, "critical")]
    [InlineData(SiemensIXBlazor.Enums.MessageBar.MessageBarType.Success, "success")]
    [InlineData(SiemensIXBlazor.Enums.MessageBar.MessageBarType.Neutral, "neutral")]
    [InlineData(SiemensIXBlazor.Enums.MessageBar.MessageBarType.Error, "error")]
    public void RendersV6Status(SiemensIXBlazor.Enums.MessageBar.MessageBarType value, string expected)
    {
        var cut = Render<MessageBar>(p => p.Add(x => x.Id, "status-test").Add(x => x.Type, value));
        Assert.Equal(expected, cut.Find("ix-message-bar").GetAttribute("type"));
    }
}
