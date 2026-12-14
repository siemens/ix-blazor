// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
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

public class InfoPageTest : TestContextBase
{
    [Fact]
    public void OmittedIconAndColorPreserveNativeDefaults()
    {
        var cut = Render<InfoPage>(p => p.Add(c => c.TitleText, "Unavailable"));
        var element = cut.Find("ix-info-page");
        Assert.Equal("Unavailable", element.GetAttribute("title-text"));
        Assert.False(element.HasAttribute("icon"));
        Assert.False(element.HasAttribute("icon-color"));
        Assert.Empty(element.Children);
    }

    [Fact]
    public void RendersOptionalPropertiesAndNamedSlots()
    {
        var cut = Render<InfoPage>(p => p
            .Add(c => c.TitleText, "Unavailable")
            .Add(c => c.Description, "Try again")
            .Add(c => c.Icon, "info")
            .Add(c => c.IconColor, "--si-sys-color-text-secondary")
            .Add(c => c.ImageContent, (RenderFragment)(b => b.AddContent(0, "Image")))
            .Add(c => c.ActionsContent, (RenderFragment)(b => b.AddContent(0, "Retry"))));
        var element = cut.Find("ix-info-page");
        Assert.Equal("Try again", element.GetAttribute("description"));
        Assert.Equal("info", element.GetAttribute("icon"));
        Assert.Equal("--si-sys-color-text-secondary", element.GetAttribute("icon-color"));
        Assert.Equal("Image", cut.Find("[slot='image']").TextContent);
        Assert.Equal("Retry", cut.Find("[slot='actions']").TextContent);
    }
}
