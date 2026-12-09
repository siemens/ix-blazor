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
using SiemensIXBlazor.Enums.LinkButton;

namespace SiemensIXBlazor.Tests;

public class LinkButtonTest : TestContextBase
{
    [Fact]
    public void ComponentRendersWithParametersSetCorrectly()
    {
        // Arrange
        var cut = Render<LinkButton>(parameters => parameters
            .Add(p => p.ChildContent, (RenderFragment)(builder => builder.AddMarkupContent(0, "Test content")))
            .Add(p => p.Disabled, true)
            .Add(p => p.Target, LinkButtonTarget._blank)
            .Add(p => p.Url, "https://example.com"));

        // Assert
        cut.MarkupMatches("<ix-link-button url=\"https://example.com\" disabled=\"true\" target=\"_blank\" icon=\"none\" icon-position=\"start\">Test content</ix-link-button>");
    }
    [Theory]
    [InlineData(LinkButtonIcon.None, "none")]
    [InlineData(LinkButtonIcon.Internal, "internal")]
    [InlineData(LinkButtonIcon.External, "external")]
    [InlineData(LinkButtonIcon.File, "file")]
    [InlineData(LinkButtonIcon.Action, "action")]
    public void RendersIcons(LinkButtonIcon icon, string expected)
    {
        var cut = Render<LinkButton>(p => p.Add(x => x.Icon, icon));
        Assert.Equal(expected, cut.Find("ix-link-button").GetAttribute("icon"));
    }

    [Theory]
    [InlineData(LinkButtonIconPosition.Start, "start")]
    [InlineData(LinkButtonIconPosition.End, "end")]
    public void RendersIconPositions(LinkButtonIconPosition position, string expected)
    {
        var cut = Render<LinkButton>(p => p.Add(x => x.IconPosition, position));
        Assert.Equal(expected, cut.Find("ix-link-button").GetAttribute("icon-position"));
    }
}
