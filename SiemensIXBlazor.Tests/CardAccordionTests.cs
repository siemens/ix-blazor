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
using SiemensIXBlazor.Enums.CardAccordion;

namespace SiemensIXBlazor.Tests;

public class CardAccordionTests : TestContextBase
{
    [Fact]
    public void RendersOfficialPropertiesAndContent()
    {
        var cut = Render<CardAccordion>(parameters => parameters
            .Add(p => p.AriaLabelExpandButton, "Expand card")
            .Add(p => p.Collapse, true)
            .Add(p => p.Variant, CardAccordionVariant.success)
            .Add(p => p.ChildContent, builder => builder.AddContent(0, "Accordion content")));

        cut.MarkupMatches("<ix-card-accordion slot=\"card-accordion\" aria-label-expand-button=\"Expand card\" collapse=\"true\" outline=\"true\" variant=\"success\">Accordion content</ix-card-accordion>");
    }

    [Fact]
    public void CollapseAndVariantHaveOfficialDefaults()
    {
        var cut = Render<CardAccordion>((Action<Bunit.ComponentParameterCollectionBuilder<CardAccordion>>)(_ => { }));

        Assert.False(cut.Instance.Collapse);
        Assert.Equal(CardAccordionVariant.@base, cut.Instance.Variant);
        Assert.DoesNotContain("collapse", cut.Markup);
        Assert.Contains("variant=\"base\"", cut.Markup);
        Assert.Contains("slot=\"card-accordion\"", cut.Markup);
    }

    [Fact]
    public void OutlineDefaultsToTrueAndSupportsExplicitFalse()
    {
        var cut = Render<CardAccordion>();
        Assert.Equal("true", cut.Find("ix-card-accordion").GetAttribute("outline"));
        cut.Render(p => p.Add(x => x.Outline, false));
        Assert.Equal("false", cut.Find("ix-card-accordion").GetAttribute("outline"));
        cut.Render(p => p.Add(x => x.Outline, true));
        Assert.Equal("true", cut.Find("ix-card-accordion").GetAttribute("outline"));
    }

    [Theory]
    [InlineData(SiemensIXBlazor.Enums.CardAccordion.CardAccordionVariant.@base, "base")]
    [InlineData(SiemensIXBlazor.Enums.CardAccordion.CardAccordionVariant.danger, "danger")]
    [InlineData(SiemensIXBlazor.Enums.CardAccordion.CardAccordionVariant.warning, "warning")]
    [InlineData(SiemensIXBlazor.Enums.CardAccordion.CardAccordionVariant.caution, "caution")]
    [InlineData(SiemensIXBlazor.Enums.CardAccordion.CardAccordionVariant.information, "information")]
    [InlineData(SiemensIXBlazor.Enums.CardAccordion.CardAccordionVariant.accent, "accent")]
    [InlineData(SiemensIXBlazor.Enums.CardAccordion.CardAccordionVariant.critical, "critical")]
    [InlineData(SiemensIXBlazor.Enums.CardAccordion.CardAccordionVariant.success, "success")]
    [InlineData(SiemensIXBlazor.Enums.CardAccordion.CardAccordionVariant.neutral, "neutral")]
    public void RendersV6Status(SiemensIXBlazor.Enums.CardAccordion.CardAccordionVariant variant, string expected)
    {
        var cut = Render<CardAccordion>(p => p.Add(x => x.Variant, variant));
        Assert.Equal(expected, cut.Find("ix-card-accordion").GetAttribute("variant"));
    }
}
