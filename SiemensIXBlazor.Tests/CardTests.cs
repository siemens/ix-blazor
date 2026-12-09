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

namespace SiemensIXBlazor.Tests
{
    public class CardTests : TestContextBase
    {
        [Fact]
        public void CardRendersWithoutCrashing()
        {
            // Arrange
            var cut = Render<Card>(parameters =>
            {
                parameters.Add(p => p.Selected, true);
                parameters.Add(p => p.Variant, Enums.CardVariant.neutral);
            });

            // Assert
            cut.MarkupMatches("<ix-card outline=\"true\" clickable=\"false\" variant=\"neutral\" selected=\"true\"></ix-card>");
        }

        [Fact]
        public void CardRendersChildContent()
        {
            // Arrange
            var expectedContent = "Expected content";

            // Act
            var cut = Render<Card>(parameters => parameters
                .Add(p => p.ChildContent, builder =>
                {
                    builder.AddContent(0, expectedContent);
                }));

            // Assert
            cut.MarkupMatches("<ix-card outline=\"true\" clickable=\"false\" variant=\"base\">Expected content</ix-card>");
        }

        [Fact]
        public void ClickableDefaultsToFalse()
        {
            // Arrange
            var cut = Render<Card>((Action<Bunit.ComponentParameterCollectionBuilder<Card>>)(_ => { }));

            // Assert
            Assert.False(cut.Instance.Clickable);
            Assert.Equal("false", cut.Find("ix-card").GetAttribute("clickable"));
        }

        [Fact]
        public void ClickableTrueRendersAttribute()
        {
            // Arrange
            var cut = Render<Card>(parameters => parameters
                .Add(p => p.Clickable, true));

            // Assert
            Assert.True(cut.Instance.Clickable);
            Assert.Equal("true", cut.Find("ix-card").GetAttribute("clickable"));
        }

        [Fact]
        public void SelectedDefaultsToFalse()
        {
            var cut = Render<Card>((Action<Bunit.ComponentParameterCollectionBuilder<Card>>)(_ => { }));

            Assert.False(cut.Instance.Selected);
            Assert.DoesNotContain("selected", cut.Markup);
        }

        [Fact]
        public void OutlineDefaultsToTrueAndSupportsExplicitFalse()
        {
            var cut = Render<Card>();
            Assert.Equal("true", cut.Find("ix-card").GetAttribute("outline"));
            cut.Render(p => p.Add(x => x.Outline, false));
            Assert.Equal("false", cut.Find("ix-card").GetAttribute("outline"));
            cut.Render(p => p.Add(x => x.Outline, true));
            Assert.Equal("true", cut.Find("ix-card").GetAttribute("outline"));
        }

        [Theory]
        [InlineData(SiemensIXBlazor.Enums.CardVariant.@base, "base")]
        [InlineData(SiemensIXBlazor.Enums.CardVariant.danger, "danger")]
        [InlineData(SiemensIXBlazor.Enums.CardVariant.warning, "warning")]
        [InlineData(SiemensIXBlazor.Enums.CardVariant.caution, "caution")]
        [InlineData(SiemensIXBlazor.Enums.CardVariant.information, "information")]
        [InlineData(SiemensIXBlazor.Enums.CardVariant.accent, "accent")]
        [InlineData(SiemensIXBlazor.Enums.CardVariant.critical, "critical")]
        [InlineData(SiemensIXBlazor.Enums.CardVariant.success, "success")]
        [InlineData(SiemensIXBlazor.Enums.CardVariant.neutral, "neutral")]
        public void RendersV6Status(SiemensIXBlazor.Enums.CardVariant variant, string expected)
        {
            var cut = Render<Card>(p => p.Add(x => x.Variant, variant));
            Assert.Equal(expected, cut.Find("ix-card").GetAttribute("variant"));
        }
    }
}
