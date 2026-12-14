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

namespace SiemensIXBlazor.Tests;

public class CardAccordionTests : TestContextBase
{
    [Fact]
    public void RendersOfficialPropertiesAndContent()
    {
        var cut = Render<CardAccordion>(parameters => parameters
            .Add(p => p.AriaLabelExpandButton, "Expand card")
            .Add(p => p.Collapse, true)
            .Add(p => p.ChildContent, builder => builder.AddContent(0, "Accordion content")));

        cut.MarkupMatches("<ix-card-accordion slot=\"card-accordion\" aria-label-expand-button=\"Expand card\" collapse=\"true\" outline=\"true\">Accordion content</ix-card-accordion>");
    }

    [Fact]
    public void CollapseUsesNativeDefaultAndVariantIsOmitted()
    {
        var cut = Render<CardAccordion>((Action<Bunit.ComponentParameterCollectionBuilder<CardAccordion>>)(_ => { }));

        Assert.False(cut.Instance.Collapse);
        Assert.DoesNotContain("collapse", cut.Markup);
        Assert.DoesNotContain("variant", cut.Markup);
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

}
