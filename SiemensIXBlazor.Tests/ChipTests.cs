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
    public class ChipTests : TestContextBase
    {
        [Fact]
        public void ChipRendersWithoutCrashing()
        {
            // Arrange
            var cut = Render<Chip>(parameters =>
            {
                parameters.Add(p => p.Id, "testId");
                parameters.Add(p => p.Inactive, true);
                parameters.Add(p => p.Background, "testBackground");
                parameters.Add(p => p.CenterContent, true);
                parameters.Add(p => p.Closable, true);
                parameters.Add(p => p.ChipColor, "testColor");
                parameters.Add(p => p.Icon, "testIcon");
                parameters.Add(p => p.TooltipText, "tooltipText");
                parameters.Add(p => p.Outline, true);
                parameters.Add(p => p.Variant, Enums.Chip.ChipVariant.neutral);
            });

            // Assert
            cut.MarkupMatches("<ix-chip id=\"testId\" closable=\"true\" outline=\"true\" inactive=\"true\" background=\"testBackground\" aria-label-close-button=\"Close chip\" center-content='true' chip-color=\"testColor\" icon=\"testIcon\" variant=\"neutral\" tooltip-text='tooltipText'></ix-chip>");
        }

        [Fact]
        public void ChipRendersChildContent()
        {
            // Arrange
            var expectedContent = "Expected content";

            // Act
            var cut = Render<Chip>(parameters => parameters
                .Add(p => p.ChildContent, builder =>
                {
                    builder.AddContent(0, expectedContent);
                }));

            // Assert
            Assert.Contains(expectedContent, cut.Markup);
        }

        [Fact]
        public void ChipWithCenterContentTrue()
        {
            // Arrange
            var cut = Render<Chip>(parameters =>
            {
                parameters.Add(p => p.Id, "centeredChip");
                parameters.Add(p => p.CenterContent, true);
            });

            // Assert
            cut.MarkupMatches("<ix-chip id=\"centeredChip\" aria-label-close-button=\"Close chip\" center-content='true' variant=\"accent\"></ix-chip>");
        }

        [Fact]
        public void ChipWithCenterContentFalse()
        {
            // Arrange
            var cut = Render<Chip>(parameters =>
            {
                parameters.Add(p => p.Id, "notCenteredChip");
                parameters.Add(p => p.CenterContent, false);
            });

            // Assert
            cut.MarkupMatches("<ix-chip id=\"notCenteredChip\" aria-label-close-button=\"Close chip\" variant=\"accent\"></ix-chip>");
        }

        [Fact]
        public void ChipMapsIconAccessibilityAndBooleanTooltip()
        {
            var cut = Render<Chip>(parameters => parameters
                .Add(p => p.Id, "accessibleChip")
                .Add(p => p.Icon, "info")
                .Add(p => p.AriaLabelIcon, "Information")
                .Add(p => p.TooltipText, true)
                .Add(p => p.ChildContent, builder => builder.AddContent(0, "Chip label")));

            Assert.Equal("Information", cut.Instance.AriaLabelIcon);
            Assert.Equal(true, cut.Instance.TooltipText);
            Assert.Contains("aria-label-icon=\"Information\"", cut.Markup);
            Assert.Contains("tooltip-text=\"\"", cut.Markup);
            Assert.DoesNotContain("tooltip-text=\"True\"", cut.Markup);
        }

        [Fact]
        public void ChipFalseTooltipDoesNotRenderTooltipAttribute()
        {
            var cut = Render<Chip>(parameters => parameters
                .Add(p => p.Id, "noTooltipChip")
                .Add(p => p.TooltipText, false));

            Assert.DoesNotContain("tooltip-text", cut.Markup);
        }

        [Fact]
        public void RendersV6DefaultStatus()
        {
            var cut = Render<Chip>(p => p.Add(x => x.Id, "status-test"));
            Assert.Equal("accent", cut.Find("ix-chip").GetAttribute("variant"));
        }

        [Theory]
        [InlineData(SiemensIXBlazor.Enums.Chip.ChipVariant.danger, "danger")]
        [InlineData(SiemensIXBlazor.Enums.Chip.ChipVariant.warning, "warning")]
        [InlineData(SiemensIXBlazor.Enums.Chip.ChipVariant.caution, "caution")]
        [InlineData(SiemensIXBlazor.Enums.Chip.ChipVariant.information, "information")]
        [InlineData(SiemensIXBlazor.Enums.Chip.ChipVariant.accent, "accent")]
        [InlineData(SiemensIXBlazor.Enums.Chip.ChipVariant.critical, "critical")]
        [InlineData(SiemensIXBlazor.Enums.Chip.ChipVariant.success, "success")]
        [InlineData(SiemensIXBlazor.Enums.Chip.ChipVariant.neutral, "neutral")]
        [InlineData(SiemensIXBlazor.Enums.Chip.ChipVariant.custom, "custom")]
        public void RendersV6Status(SiemensIXBlazor.Enums.Chip.ChipVariant value, string expected)
        {
            var cut = Render<Chip>(p => p.Add(x => x.Id, "status-test").Add(x => x.Variant, value));
            Assert.Equal(expected, cut.Find("ix-chip").GetAttribute("variant"));
        }
    }
}
