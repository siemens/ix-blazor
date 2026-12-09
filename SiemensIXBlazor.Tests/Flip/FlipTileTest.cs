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
using SiemensIXBlazor.Enums.Flip;

namespace SiemensIXBlazor.Tests.Flip;

public class FlipTileTest : TestContextBase
{
    [Fact]
    public void ComponentRendersAndSetsPropertiesCorrectly()
    {
        // Arrange
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip")
            .Add(p => p.ChildContent, (RenderFragment)(builder => builder.AddMarkupContent(0, "Test content")))
            .Add(p => p.Variant, FlipTileVariant.accent)
            .Add(p => p.Height, 20)
            .Add(p => p.Width, 25)
            .Add(p => p.Index, 5));

        // Assert
        cut.MarkupMatches("<ix-flip-tile id=\"ix-flip\" variant=\"accent\" height=\"20\" width=\"25\" index=\"5\" >Test content</ix-flip-tile>");
    }

    [Fact]
    public void ComponentRendersWithAllPropertiesSet()
    {
        // Arrange
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip-complete")
            .Add(p => p.ChildContent, (RenderFragment)(builder => builder.AddMarkupContent(0, "Full test")))
            .Add(p => p.Variant, FlipTileVariant.warning)
            .Add(p => p.AriaLabelEyeIconButton, "Toggle view")
            .Add(p => p.Height, 30)
            .Add(p => p.Width, 35)
            .Add(p => p.Index, 3));

        // Assert
        cut.MarkupMatches("<ix-flip-tile id=\"ix-flip-complete\" variant=\"warning\" aria-label-eye-icon-button=\"Toggle view\" height=\"30\" width=\"35\" index=\"3\" >Full test</ix-flip-tile>");
    }

    [Fact]
    public void ToggleEventWorksAsExpected()
    {
        var isToggleEventOccured = false;

        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip")
            .Add(p => p.ChildContent, (RenderFragment)(builder => builder.AddMarkupContent(0, "Test content")))
            .Add(p => p.Variant, FlipTileVariant.danger)
            .Add(p => p.ToggleEvent, EventCallback.Factory.Create<int>(this, () => isToggleEventOccured = true))
            .Add(p => p.Height, 20)
            .Add(p => p.Width, 25));


        // Act
        //cut.Find("ix-flip").Click();

        cut.Instance.ToggleEvent.InvokeAsync();

        // Assert
        Assert.True(isToggleEventOccured);
    }

    [Fact]
    public void DefaultVariantIsFilled()
    {
        // Arrange & Act
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip")
            .Add(p => p.ChildContent, (RenderFragment)(builder => builder.AddMarkupContent(0, "Test content"))));

        // Assert
        Assert.Equal(FlipTileVariant.filled, cut.Instance.Variant);
        cut.MarkupMatches("<ix-flip-tile id=\"ix-flip\" variant=\"filled\" height=\"242\" width=\"256\" index=\"0\" >Test content</ix-flip-tile>");
    }

    [Fact]
    public void DefaultHeightAndWidthAreSet()
    {
        // Arrange & Act
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip"));

        // Assert
        Assert.Equal(242, cut.Instance.Height);
        Assert.Equal(256, cut.Instance.Width);
    }

    [Fact]
    public void DefaultIndexIsZero()
    {
        // Arrange & Act
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip"));

        // Assert
        Assert.Equal(0, cut.Instance.Index);
    }

    [Fact]
    public void AriaLabelEyeIconButtonRendersWhenSet()
    {
        // Arrange & Act
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip")
            .Add(p => p.AriaLabelEyeIconButton, "Show details"));

        // Assert
        var element = cut.Find("ix-flip-tile");
        Assert.Equal("Show details", element.GetAttribute("aria-label-eye-icon-button"));
    }

    [Fact]
    public void AriaLabelEyeIconButtonIsOptional()
    {
        // Arrange & Act
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip"));

        // Assert
        Assert.Null(cut.Instance.AriaLabelEyeIconButton);
    }

    [Fact]
    public void CustomHeightAndWidthRenderCorrectly()
    {
        // Arrange & Act
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip")
            .Add(p => p.Height, 50)
            .Add(p => p.Width, 60));

        // Assert
        var element = cut.Find("ix-flip-tile");
        Assert.Equal("50", element.GetAttribute("height"));
        Assert.Equal("60", element.GetAttribute("width"));
    }

    [Fact]
    public void AutoHeightAndWidthRenderCorrectly()
    {
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip-auto")
            .Add(p => p.Height, "auto")
            .Add(p => p.Width, "auto"));

        var element = cut.Find("ix-flip-tile");

        Assert.Equal("auto", element.GetAttribute("height"));
        Assert.Equal("auto", element.GetAttribute("width"));
    }

    [Fact]
    public void NumberAndAutoDimensionsAreAccepted()
    {
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip-values")
            .Add(p => p.Height, 20.5)
            .Add(p => p.Width, "auto"));

        var element = cut.Find("ix-flip-tile");

        Assert.Equal("20.5", element.GetAttribute("height"));
        Assert.Equal("auto", element.GetAttribute("width"));
    }

    [Fact]
    public void IndexPropertyRenders()
    {
        // Arrange & Act
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip")
            .Add(p => p.Index, 7));

        // Assert
        Assert.Equal(7, cut.Instance.Index);
        var element = cut.Find("ix-flip-tile");
        Assert.Equal("7", element.GetAttribute("index"));
    }

    [Theory]
    [InlineData(FlipTileVariant.danger, "danger")]
    [InlineData(FlipTileVariant.filled, "filled")]
    [InlineData(FlipTileVariant.information, "information")]
    [InlineData(FlipTileVariant.outline, "outline")]
    [InlineData(FlipTileVariant.accent, "accent")]
    [InlineData(FlipTileVariant.warning, "warning")]
    [InlineData(FlipTileVariant.caution, "caution")]
    [InlineData(FlipTileVariant.critical, "critical")]
    [InlineData(FlipTileVariant.success, "success")]
    [InlineData(FlipTileVariant.neutral, "neutral")]
    public void AllVariantsRenderCorrectly(FlipTileVariant variant, string expectedVariant)
    {
        // Arrange & Act
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip")
            .Add(p => p.Variant, variant)
            .Add(p => p.ChildContent, (RenderFragment)(builder => builder.AddMarkupContent(0, "Test content"))));

        // Assert
        Assert.Equal(variant, cut.Instance.Variant);
        cut.MarkupMatches($"<ix-flip-tile id=\"ix-flip\" variant=\"{expectedVariant}\" height=\"242\" width=\"256\" index=\"0\" >Test content</ix-flip-tile>");
    }

    [Fact]
    public void ChildContentRendersCorrectly()
    {
        // Arrange
        var complexContent = "<div class=\"test\"><span>Complex</span> content</div>";

        // Act
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip")
            .Add(p => p.ChildContent, (RenderFragment)(builder => builder.AddMarkupContent(0, complexContent))));

        // Assert
        var element = cut.Find("ix-flip-tile");
        Assert.Contains("Complex", element.InnerHtml);
        Assert.Contains("content", element.InnerHtml);
    }

    [Fact]
    public void HeaderAndFooterSlotsRenderCorrectly()
    {
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip-slots")
            .Add(p => p.HeaderContent, (RenderFragment)(builder => builder.AddContent(0, "Header")))
            .Add(p => p.FooterContent, (RenderFragment)(builder => builder.AddContent(0, "Footer"))));

        Assert.Equal("Header", cut.Find("[slot='header']").TextContent);
        Assert.Equal("Footer", cut.Find("[slot='footer']").TextContent);
    }

    [Fact]
    public void ToggleEventReceivesCorrectIndex()
    {
        // Arrange
        int receivedIndex = -1;

        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip")
            .Add(p => p.Index, 42)
            .Add(p => p.ToggleEvent, EventCallback.Factory.Create<int>(this, (index) => receivedIndex = index)));

        // Act
        cut.Instance.ToggleClicked(42);

        // Assert
        Assert.Equal(42, receivedIndex);
    }

    [Fact]
    public void IdIsRequiredAndRendersCorrectly()
    {
        // Arrange & Act
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "custom-flip-id"));

        // Assert
        var element = cut.Find("ix-flip-tile");
        Assert.Equal("custom-flip-id", element.GetAttribute("id"));
    }

    [Fact]
    public void ComponentSupportsUserAttributes()
    {
        // Arrange & Act
        var cut = Render<FlipTile>(parameters => parameters
            .Add(p => p.Id, "ix-flip")
            .AddUnmatched("data-testid", "flip-test")
            .AddUnmatched("custom-attr", "custom-value"));

        // Assert
        var element = cut.Find("ix-flip-tile");
        Assert.Equal("flip-test", element.GetAttribute("data-testid"));
        Assert.Equal("custom-value", element.GetAttribute("custom-attr"));
    }
}
