// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
// -----------------------------------------------------------------------

using Bunit;
using System.Globalization;
using SiemensIXBlazor.Components;
using SiemensIXBlazor.Components.NumberInput;
using SiemensIXBlazor.Components.Slider;

namespace SiemensIXBlazor.Tests;

public class NumberInputTest : TestContextBase
{
    [Fact]
    public void NumericAttributesUseInvariantCulture()
    {
        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            var number = Render<NumberInput>(p => p.Add(c => c.Id, "number")
                .Add(c => c.Value, 1.5).Add(c => c.Min, 0.5).Add(c => c.Max, 5.5).Add(c => c.Step, 0.5));
            var slider = Render<Slider>(p => p.Add(c => c.Id, "slider")
                .Add(c => c.Value, 1.5).Add(c => c.Min, 0.5).Add(c => c.Max, 5.5)
                .Add(c => c.Step, 0.5).Add(c => c.TraceReference, 0.5));
            var progress = Render<ProgressIndicator>(p => p.Add(c => c.Min, 0.5)
                .Add(c => c.Max, 5.5).Add(c => c.Value, 1.5));
            var events = Render<SiemensIXBlazor.Components.EventList>(p => p.Add(c => c.ItemHeight, 1.5));

            foreach (var element in new[] { number.Find("ix-number-input"), slider.Find("ix-slider"), progress.Find("ix-progress-indicator") })
            {
                Assert.Equal("0.5", element.GetAttribute("min"));
                Assert.Equal("5.5", element.GetAttribute("max"));
                Assert.Equal("1.5", element.GetAttribute("value"));
            }
            Assert.Equal("0.5", number.Find("ix-number-input").GetAttribute("step"));
            Assert.Equal("0.5", slider.Find("ix-slider").GetAttribute("step"));
            Assert.Equal("0.5", slider.Find("ix-slider").GetAttribute("trace-reference"));
            Assert.Equal("1.5", events.Find("ix-event-list").GetAttribute("item-height"));

            number.Render(p => p.Add(c => c.Step, "any").Add(c => c.Min, null));
            Assert.Equal("any", number.Find("ix-number-input").GetAttribute("step"));
            Assert.Null(number.Find("ix-number-input").GetAttribute("min"));
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    [Fact]
    public void RendersInitialValueBeforeNativeUpgrade()
    {
        var cut = Render<NumberInput>(p => p.Add(c => c.Id, "number-initial").Add(c => c.Value, 12.5));

        Assert.Equal("12.5", cut.Find("ix-number-input").GetAttribute("value"));
    }
}
