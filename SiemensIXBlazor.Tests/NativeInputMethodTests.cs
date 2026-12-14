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
using SiemensIXBlazor.Components.DateInput;
using SiemensIXBlazor.Components.Input;
using SiemensIXBlazor.Components.NumberInput;
using SiemensIXBlazor.Components.TextArea;
using SiemensIXBlazor.Components.TimeInput;
using SelectComponent = SiemensIXBlazor.Components.Select;

namespace SiemensIXBlazor.Tests;

public class NativeInputMethodTests : TestContextBase
{
    [Fact]
    public async Task InputComponentsExposeNativeInputMethods()
    {
        var input = Render<Input>(parameters => parameters.Add(p => p.Id, "input"));
        var numberInput = Render<NumberInput>(parameters => parameters.Add(p => p.Id, "number-input"));
        var textarea = Render<TextArea>(parameters => parameters.Add(p => p.Id, "textarea"));
        var dateInput = Render<DateInput>(parameters => parameters.Add(p => p.Id, "date-input"));
        var timeInput = Render<TimeInput>(parameters => parameters.Add(p => p.Id, "time-input"));
        var select = Render<SelectComponent>(parameters => parameters.Add(p => p.Id, "select"));

        Assert.Null(await input.Instance.GetNativeInputElementAsync());
        Assert.Null(await numberInput.Instance.GetNativeInputElementAsync());
        Assert.Null(await textarea.Instance.GetNativeInputElementAsync());
        Assert.Null(await dateInput.Instance.GetNativeInputElementAsync());
        Assert.Null(await timeInput.Instance.GetNativeInputElementAsync());
        Assert.Null(await select.Instance.GetNativeInputElementAsync());

        await input.Instance.FocusInputAsync();
        await numberInput.Instance.FocusInputAsync();
        await textarea.Instance.FocusInputAsync();
        await select.Instance.FocusInputAsync();
    }

    [Fact]
    public async Task TextInputsExposeClearAndValidityMethods()
    {
        var input = Render<Input>(p => p.Add(x => x.Id, "input"));
        var number = Render<NumberInput>(p => p.Add(x => x.Id, "number").Add(x => x.Value, null)
            .Add(x => x.ShowStepperButtons, false));
        var text = Render<TextArea>(p => p.Add(x => x.Id, "text"));
        await input.Instance.ClearAsync();
        await number.Instance.ClearAsync();
        await text.Instance.ClearAsync();
        _ = await number.Instance.GetValidityStateAsync();
        _ = await text.Instance.GetValidityStateAsync();
        Assert.Null(number.Find("ix-number-input").GetAttribute("show-stepper-buttons"));
        Assert.Null(number.Find("ix-number-input").GetAttribute("value"));
    }
}
