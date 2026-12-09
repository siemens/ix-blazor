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
using SiemensIXBlazor.Enums.PushCard;

namespace SiemensIXBlazor.Tests
{
    public class PushCardTests : TestContextBase
    {
        [Fact]
        public void PushCardRendersCorrectly()
        {
            // Arrange
            var cut = Render<PushCard>(parameters => parameters
                .Add(p => p.Heading, "Test Heading")
                .Add(p => p.Icon, "testIcon")
                .Add(p => p.AriaLabelIcon, "Test icon")
                .Add(p => p.Notification, "5")
                .Add(p => p.SubHeading, "Test SubHeading")
                .Add(p => p.Expanded, true)
                .Add(p => p.Variant, PushCardVariant.@base)
            );

            // Assert

            cut.MarkupMatches("<ix-push-card outline=\"true\" clickable=\"false\" aria-label-icon=\"Test icon\" heading=\"Test Heading\" icon=\"testIcon\" notification=\"5\" subheading=\"Test SubHeading\" expanded=\"true\" variant=\"base\"></ix-push-card>");
        }

        [Fact]
        public void ClickableDefaultsToFalse()
        {
            // Arrange
            var cut = Render<PushCard>((Action<Bunit.ComponentParameterCollectionBuilder<PushCard>>)(_ => { }));

            // Assert
            Assert.False(cut.Instance.Clickable);
            Assert.Equal("false", cut.Find("ix-push-card").GetAttribute("clickable"));
        }

        [Fact]
        public void ClickableTrueRendersAttribute()
        {
            // Arrange
            var cut = Render<PushCard>(parameters => parameters
                .Add(p => p.Clickable, true));

            // Assert
            Assert.True(cut.Instance.Clickable);
            Assert.Equal("true", cut.Find("ix-push-card").GetAttribute("clickable"));
        }

        [Fact]
        public void ExpandedDefaultsToFalse()
        {
            var cut = Render<PushCard>((Action<Bunit.ComponentParameterCollectionBuilder<PushCard>>)(_ => { }));

            Assert.False(cut.Instance.Expanded);
            Assert.DoesNotContain("expanded", cut.Markup);
        }

        [Fact]
        public void RendersDefaultAndTitleActionContent()
        {
            var cut = Render<PushCard>(parameters => parameters
                .Add(p => p.ChildContent, builder => builder.AddContent(0, "Details"))
                .Add(p => p.TitleAction, builder => builder.AddContent(0, "Action")));

            Assert.Contains("slot=\"title-action\"", cut.Markup);
            Assert.Contains("Action", cut.Markup);
            Assert.Contains("Details", cut.Markup);
        }

        [Fact]
        public void OutlineDefaultsToTrueAndSupportsExplicitFalse()
        {
            var cut = Render<PushCard>();
            Assert.Equal("true", cut.Find("ix-push-card").GetAttribute("outline"));
            cut.Render(p => p.Add(x => x.Outline, false));
            Assert.Equal("false", cut.Find("ix-push-card").GetAttribute("outline"));
            cut.Render(p => p.Add(x => x.Outline, true));
            Assert.Equal("true", cut.Find("ix-push-card").GetAttribute("outline"));
        }

        [Theory]
        [InlineData(SiemensIXBlazor.Enums.PushCard.PushCardVariant.@base, "base")]
        [InlineData(SiemensIXBlazor.Enums.PushCard.PushCardVariant.danger, "danger")]
        [InlineData(SiemensIXBlazor.Enums.PushCard.PushCardVariant.warning, "warning")]
        [InlineData(SiemensIXBlazor.Enums.PushCard.PushCardVariant.caution, "caution")]
        [InlineData(SiemensIXBlazor.Enums.PushCard.PushCardVariant.information, "information")]
        [InlineData(SiemensIXBlazor.Enums.PushCard.PushCardVariant.accent, "accent")]
        [InlineData(SiemensIXBlazor.Enums.PushCard.PushCardVariant.critical, "critical")]
        [InlineData(SiemensIXBlazor.Enums.PushCard.PushCardVariant.success, "success")]
        [InlineData(SiemensIXBlazor.Enums.PushCard.PushCardVariant.neutral, "neutral")]
        public void RendersV6Status(SiemensIXBlazor.Enums.PushCard.PushCardVariant variant, string expected)
        {
            var cut = Render<PushCard>(p => p.Add(x => x.Variant, variant));
            Assert.Equal(expected, cut.Find("ix-push-card").GetAttribute("variant"));
        }
    }
}
