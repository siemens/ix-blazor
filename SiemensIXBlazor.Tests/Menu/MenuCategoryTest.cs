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
using SiemensIXBlazor.Components.MenuCategory;

namespace SiemensIXBlazor.Tests.Menu
{
    public class MenuCategoryTests : TestContextBase
    {
        [Fact]
        public void MenuCategoryRendersCorrectly()
        {
            // Arrange
            var cut = Render<MenuCategory>(parameters => parameters
                .Add(p => p.Icon, "testIcon")
                .Add(p => p.Label, "Test Label")
                .Add(p => p.Notifications, 5)
                .Add(p => p.ChildContent, (RenderFragment)(builder =>
                {
                    builder.OpenElement(0, "div");
                    builder.AddContent(1, "Test child content");
                    builder.CloseElement();
                }))
                .Add(p => p.TooltipText, "Test tooltip")
            );

            // Assert
            // Adjust the expected markup to match your component's output
            cut.MarkupMatches("<ix-menu-category icon=\"testIcon\" label=\"Test Label\" notifications=\"5\" tooltip-text=\"Test tooltip\"><div>Test child content</div></ix-menu-category>");
        }
    }
}
