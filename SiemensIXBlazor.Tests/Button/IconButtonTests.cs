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
using SiemensIXBlazor.Enums.Button;

namespace SiemensIXBlazor.Tests
{
    public class IconButtonTests : TestContextBase
    {
        [Fact]
        public void UsesNewDefaultSize()
        {
            var cut = Render<IconButton>();
            Assert.Equal("20", cut.Find("ix-icon-button").GetAttribute("size"));
        }

        [Theory]
        [InlineData(IconButtonSize._12, "12")]
        [InlineData(IconButtonSize._16, "16")]
        [InlineData(IconButtonSize._20, "20")]
        [InlineData(IconButtonSize._24, "24")]
        public void RendersSupportedSizes(IconButtonSize size, string expected)
        {
            var cut = Render<IconButton>(parameters => parameters.Add(p => p.Size, size));
            Assert.Equal(expected, cut.Find("ix-icon-button").GetAttribute("size"));
        }

        [Fact]
        public void IconButtonRendersWithoutCrashing()
        {
            // Arrange
            var cut = Render<IconButton>(parameters =>
            {
                parameters.Add(p => p.IconColor, "--si-sys-color-text-accent");
                parameters.Add(p => p.Disabled, true);
                parameters.Add(p => p.Icon, "testIcon");
                parameters.Add(p => p.Loading, true);
                parameters.Add(p => p.Oval, true);
                parameters.Add(p => p.Size, IconButtonSize._12);
                parameters.Add(p => p.Type, ButtonType.Button);
                parameters.Add(p => p.Variant, ButtonVariant.subtle_primary);
            });

            // Assert
            cut.MarkupMatches("<ix-icon-button disabled=\"true\" type=\"button\" variant=\"subtle-primary\" icon-color=\"--si-sys-color-text-accent\" icon=\"testIcon\" oval=\"true\" loading=\"true\" size=\"12\"></ix-icon-button>");
        }

        [Fact]
        public void IconButtonComponentHandlesClickEvent()
        {
            // Arrange
            var clickInvoked = false;
            var cut = Render<IconButton>(parameters => parameters
                .Add(p => p.ClickEvent, EventCallback.Factory.Create(this, () => clickInvoked = true)));

            // Act
            cut.Find("ix-icon-button").Click();

            // Assert
            Assert.True(clickInvoked);
        }
    }
}
