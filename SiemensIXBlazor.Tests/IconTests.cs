// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
// -----------------------------------------------------------------------

using Bunit;
using SiemensIXBlazor.Components;
using SiemensIXBlazor.Enums.Icon;

namespace SiemensIXBlazor.Tests;

public class IconTests : TestContextBase
{
    [Theory]
    [InlineData(IconSize.Size12, "12")]
    [InlineData(IconSize.Size16, "16")]
    [InlineData(IconSize.Size20, "20")]
    [InlineData(IconSize.Size24, "24")]
    [InlineData(IconSize.Size32, "32")]
    [InlineData(IconSize.Size48, "48")]
    public void UsesNativeSizeAndCustomAttributes(IconSize size, string wire)
    {
        var cut = Render<Icon>(p => p.Add(x => x.Name, "add").Add(x => x.Size, size)
            .Add(x => x.Color, "--si-sys-color-text-primary").Add(x => x.LazyLoading, true)
            .Add(x => x.UserAttributes, new Dictionary<string, object> { ["aria-label"] = "Add" }));
        var icon = cut.Find("ix-icon");

        Assert.Equal(wire, icon.GetAttribute("size"));
        Assert.Equal("add", icon.GetAttribute("name"));
        Assert.Equal("true", icon.GetAttribute("lazy-loading"));
        Assert.Equal("Add", icon.GetAttribute("aria-label"));
    }
}
