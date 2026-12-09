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

public class KeyValueListTest : TestContextBase
{
    [Fact]
    public void ComponentRendersWithParametersSetCorrectly()
    {
        // Arrange
        var cut = Render<KeyValueList>(parameters => parameters
            .Add(p => p.ChildContent, (RenderFragment)(builder => builder.AddMarkupContent(0, "Test content")))
            .Add(p => p.Striped, true));

        // Assert
        cut.MarkupMatches("<ix-key-value-list striped=\"true\">Test content</ix-key-value-list>");
    }

    [Fact]
    public void HideDividersCanBeEnabledAndResetWithoutChangingStripedContent()
    {
        var cut = Render<KeyValueList>(parameters => parameters
            .Add(p => p.Striped, true)
            .Add(p => p.ChildContent, (RenderFragment)(builder => builder.AddContent(0, "Content"))));
        Assert.False(cut.Instance.HideDividers);
        Assert.False(cut.Find("ix-key-value-list").HasAttribute("hide-dividers"));

        cut.Render(parameters => parameters.Add(p => p.HideDividers, true));
        var list = cut.Find("ix-key-value-list");
        Assert.Equal("true", list.GetAttribute("hide-dividers"));
        Assert.Equal("true", list.GetAttribute("striped"));
        Assert.Equal("Content", list.TextContent.Trim());

        cut.Render(parameters => parameters.Add(p => p.HideDividers, false));
        Assert.False(cut.Find("ix-key-value-list").HasAttribute("hide-dividers"));
    }
}
