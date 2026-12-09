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
using SiemensIXBlazor.Enums.KPI;

namespace SiemensIXBlazor.Tests;

public class KPITest : TestContextBase
{
    [Fact]
    public void ComponentRendersWithParametersSetCorrectly()
    {
        // Arrange
        var cut = Render<KPI>(parameters => parameters
            .Add(p => p.Label, "testLabel")
            .Add(p => p.Orientation, KpiOrientation.Horizontal)
            .Add(p => p.State, KpiState.Neutral)
            .Add(p => p.Unit, "testUnit")
            .Add(p => p.Value, "testValue"));

        // Assert
        cut.MarkupMatches("<ix-kpi label=\"testLabel\" value=\"testValue\" orientation=\"horizontal\" state=\"neutral\" unit=\"testUnit\"></ix-kpi>");

    }

    [Fact]
    public void ComponentRendersNumericValueWithoutUnsupportedAttributes()
    {
        var cut = Render<KPI>(parameters => parameters
            .Add(p => p.Label, "Temperature")
            .Add(p => p.Value, 42)
            .Add(p => p.State, KpiState.Warning));

        Assert.Equal(42, cut.Instance.Value);
        Assert.Contains("value=\"42\"", cut.Markup);
        Assert.DoesNotContain("aria-label-warning-icon", cut.Markup);
        Assert.DoesNotContain("aria-label-alarm-icon", cut.Markup);
        Assert.DoesNotContain("onreadystatechange", cut.Markup);
    }

    [Fact]
    public void RendersV6DefaultStatus()
    {
        var cut = Render<KPI>();
        Assert.Equal("neutral", cut.Find("ix-kpi").GetAttribute("state"));
    }

    [Theory]
    [InlineData(SiemensIXBlazor.Enums.KPI.KpiState.Danger, "danger")]
    [InlineData(SiemensIXBlazor.Enums.KPI.KpiState.Warning, "warning")]
    [InlineData(SiemensIXBlazor.Enums.KPI.KpiState.Caution, "caution")]
    [InlineData(SiemensIXBlazor.Enums.KPI.KpiState.Information, "information")]
    [InlineData(SiemensIXBlazor.Enums.KPI.KpiState.Accent, "accent")]
    [InlineData(SiemensIXBlazor.Enums.KPI.KpiState.Critical, "critical")]
    [InlineData(SiemensIXBlazor.Enums.KPI.KpiState.Success, "success")]
    [InlineData(SiemensIXBlazor.Enums.KPI.KpiState.Neutral, "neutral")]
    public void RendersV6Status(SiemensIXBlazor.Enums.KPI.KpiState value, string expected)
    {
        var cut = Render<KPI>(p => p.Add(x => x.State, value));
        Assert.Equal(expected, cut.Find("ix-kpi").GetAttribute("state"));
    }
}
