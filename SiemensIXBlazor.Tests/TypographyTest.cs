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
using SiemensIXBlazor.Enums.Typography;

namespace SiemensIXBlazor.Tests;

public class TypographyTest : TestContextBase
{
    [Fact]
    public void TypographyRendersCorrectly()
    {
        // Arrange
        var cut = Render<Typography>(parameters => parameters
            .Add(p => p.Id, "testId")
            .Add(p => p.Format, TypographyFormat.Body_Sm)
            .Add(p => p.Bold, true)
            .Add(p => p.TextColor, TypographyColor.Danger)
            .Add(p => p.TextDecoration, TextDecoration.Line_Through)
            .Add(p => p.ChildContent, (RenderFragment)(builder => builder.AddMarkupContent(0, "Test content")))
        );

        // Assert
        cut.MarkupMatches("<ix-typography id=\"testId\" bold='true' format=\"body-sm\" text-color=\"danger\" text-decoration=\"line-through\">Test content</ix-typography>");
    }

    [Fact]
    public void TypographyOmitsUnsetOptionalAttributesAndUsesDefaultDecoration()
    {
        var cut = Render<Typography>();
        var element = cut.Find("ix-typography");

        Assert.False(element.HasAttribute("format"));
        Assert.False(element.HasAttribute("text-color"));
        Assert.Equal("none", element.GetAttribute("text-decoration"));
    }

    [Theory]
    [InlineData(TypographyColor.Caution, "caution")]
    [InlineData(TypographyColor.Critical, "critical")]
    [InlineData(TypographyColor.Danger, "danger")]
    [InlineData(TypographyColor.Disabled, "disabled")]
    [InlineData(TypographyColor.Information, "information")]
    [InlineData(TypographyColor.Inverse, "inverse")]
    [InlineData(TypographyColor.On_Accent, "on-accent")]
    [InlineData(TypographyColor.On_Caution, "on-caution")]
    [InlineData(TypographyColor.On_Critical, "on-critical")]
    [InlineData(TypographyColor.On_Danger, "on-danger")]
    [InlineData(TypographyColor.On_Information, "on-information")]
    [InlineData(TypographyColor.On_Neutral, "on-neutral")]
    [InlineData(TypographyColor.On_Success, "on-success")]
    [InlineData(TypographyColor.On_Warning, "on-warning")]
    [InlineData(TypographyColor.Primary, "primary")]
    [InlineData(TypographyColor.Secondary, "secondary")]
    [InlineData(TypographyColor.Success, "success")]
    [InlineData(TypographyColor.Warning, "warning")]
    public void TypographyRendersColors(TypographyColor color, string expected)
    {
        var cut = Render<Typography>(parameters => parameters.Add(p => p.TextColor, color));
        Assert.Equal(expected, cut.Find("ix-typography").GetAttribute("text-color"));
    }

    [Theory]
    [InlineData(TypographyFormat.Body, "body")]
    [InlineData(TypographyFormat.Body_Sbold, "body-sbold")]
    [InlineData(TypographyFormat.Body_Paragraph, "body-paragraph")]
    [InlineData(TypographyFormat.Body_Paragraph_Sbold, "body-paragraph-sbold")]
    [InlineData(TypographyFormat.Body_Sm, "body-sm")]
    [InlineData(TypographyFormat.Body_Sm_Sbold, "body-sm-sbold")]
    [InlineData(TypographyFormat.Body_Lg, "body-lg")]
    [InlineData(TypographyFormat.Body_Lg_Sbold, "body-lg-sbold")]
    [InlineData(TypographyFormat.Display, "display")]
    [InlineData(TypographyFormat.Display_Sbold, "display-sbold")]
    [InlineData(TypographyFormat.Display_Lg, "display-lg")]
    [InlineData(TypographyFormat.Display_Lg_Sbold, "display-lg-sbold")]
    [InlineData(TypographyFormat.Display_Xl, "display-xl")]
    [InlineData(TypographyFormat.Display_Xl_Sbold, "display-xl-sbold")]
    [InlineData(TypographyFormat.Display_Xxl, "display-xxl")]
    [InlineData(TypographyFormat.Display_Xxl_Sbold, "display-xxl-sbold")]
    [InlineData(TypographyFormat.H1, "h1")]
    [InlineData(TypographyFormat.H2, "h2")]
    [InlineData(TypographyFormat.H3, "h3")]
    [InlineData(TypographyFormat.H4, "h4")]
    [InlineData(TypographyFormat.H5, "h5")]
    [InlineData(TypographyFormat.H5_Bold, "h5-bold")]
    [InlineData(TypographyFormat.H6, "h6")]
    [InlineData(TypographyFormat.Code, "code")]
    [InlineData(TypographyFormat.Code_Sm, "code-sm")]
    [InlineData(TypographyFormat.Code_Lg, "code-lg")]
    public void TypographyRendersFormats(TypographyFormat format, string expected)
    {
        var cut = Render<Typography>(parameters => parameters.Add(p => p.Format, format));
        Assert.Equal(expected, cut.Find("ix-typography").GetAttribute("format"));
    }
}
