// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using Bunit;
using SiemensIXBlazor.Components;
using SiemensIXBlazor.Enums.ActionCard;

namespace SiemensIXBlazor.Tests
{
    public class ActionCardTests : TestContextBase
    {
        [Fact]
        public void ComponentRendersWithoutCrashing()
        {
            // Arrange
            var cut = Render<ActionCard>((Action<Bunit.ComponentParameterCollectionBuilder<ActionCard>>)(_ => { }));

            // Assert
            cut.MarkupMatches("<ix-action-card variant='base' outline='true' clickable='true'></ix-action-card>");
        }

        [Fact]
        public void IconPropertyIsSetCorrectly()
        {
            // Arrange
            var cut = Render<ActionCard>(parameters => parameters.Add(p => p.Icon, "testIcon"));

            // Assert
            Assert.Equal("testIcon", cut.Instance.Icon);
        }

        [Fact]
        public void HeadingPropertyIsSetCorrectly()
        {
            // Arrange
            var cut = Render<ActionCard>(parameters => parameters.Add(p => p.Heading, "testHeading"));

            // Assert
            Assert.Equal("testHeading", cut.Instance.Heading);
        }

        [Fact]
        public void SubHeadingPropertyIsSetCorrectly()
        {
            // Arrange
            var cut = Render<ActionCard>(parameters => parameters.Add(p => p.SubHeading, "testSubHeading"));

            // Assert
            Assert.Equal("testSubHeading", cut.Instance.SubHeading);
        }

        [Fact]
        public void SelectedPropertyIsSetCorrectly()
        {
            // Arrange
            var cut = Render<ActionCard>(parameters => parameters.Add(p => p.Selected, true));

            // Assert
            Assert.True(cut.Instance.Selected);
            Assert.Contains("selected", cut.Markup);
        }

        [Fact]
        public void VariantPropertyIsSetCorrectly()
        {
            // Arrange
            var cut = Render<ActionCard>(parameters => parameters.Add(p => p.Variant, ActionCardVariant.@base));

            // Assert
            Assert.Equal(ActionCardVariant.@base, cut.Instance.Variant);
        }

        [Fact]
        public void ClickableDefaultsToTrue()
        {
            // Arrange
            var cut = Render<ActionCard>((Action<Bunit.ComponentParameterCollectionBuilder<ActionCard>>)(_ => { }));

            // Assert
            Assert.True(cut.Instance.Clickable);
            Assert.Equal("true", cut.Find("ix-action-card").GetAttribute("clickable"));
        }

        [Fact]
        public void ClickableFalseRendersAttribute()
        {
            // Arrange
            var cut = Render<ActionCard>(parameters => parameters
                .Add(p => p.Clickable, false));

            // Assert
            Assert.False(cut.Instance.Clickable);
            Assert.Equal("false", cut.Find("ix-action-card").GetAttribute("clickable"));
        }

        [Fact]
        public void RendersDefaultContent()
        {
            var cut = Render<ActionCard>(parameters => parameters
                .Add(p => p.ChildContent, builder => builder.AddContent(0, "Additional content")));

            Assert.Contains("Additional content", cut.Markup);
        }

        [Fact]
        public void OutlineDefaultsToTrueAndSupportsExplicitFalse()
        {
            var cut = Render<ActionCard>();
            Assert.Equal("true", cut.Find("ix-action-card").GetAttribute("outline"));
            cut.Render(p => p.Add(x => x.Outline, false));
            Assert.Equal("false", cut.Find("ix-action-card").GetAttribute("outline"));
            cut.Render(p => p.Add(x => x.Outline, true));
            Assert.Equal("true", cut.Find("ix-action-card").GetAttribute("outline"));
        }

        [Theory]
        [InlineData(ActionCardVariant.@base, "base")]
        [InlineData(ActionCardVariant.danger, "danger")]
        [InlineData(ActionCardVariant.warning, "warning")]
        [InlineData(ActionCardVariant.caution, "caution")]
        [InlineData(ActionCardVariant.information, "information")]
        [InlineData(ActionCardVariant.accent, "accent")]
        [InlineData(ActionCardVariant.critical, "critical")]
        [InlineData(ActionCardVariant.success, "success")]
        [InlineData(ActionCardVariant.neutral, "neutral")]
        public void RendersV6Status(ActionCardVariant variant, string expected)
        {
            var cut = Render<ActionCard>(p => p.Add(x => x.Variant, variant));
            Assert.Equal(expected, cut.Find("ix-action-card").GetAttribute("variant"));
        }
    }
}
