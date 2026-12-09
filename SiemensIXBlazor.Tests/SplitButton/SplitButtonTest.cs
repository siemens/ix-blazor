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
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Moq;
using SiemensIXBlazor.Enums.Button;

namespace SiemensIXBlazor.Tests.SplitButton;

public class SplitButtonTests : TestContextBase
{
    [Fact]
    public void BooleanCloseBehaviorUsesNativeBooleanProperty()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        runtime.Setup(js => js.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>())).ReturnsAsync(module.Object);
        module.Setup(js => js.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>())).ReturnsAsync("listener");
        Services.AddSingleton<IJSRuntime>(runtime.Object);
        var cut = Render<Components.SplitButton>(p => p.Add(c => c.Id, "split").Add(c => c.CloseBehavior, CloseBehavior.False));
        Assert.Null(cut.Find("ix-split-button").GetAttribute("close-behavior"));
        cut.WaitForAssertion(() => Assert.Contains(module.Invocations, call =>
            call.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            (string)call.Arguments[0] == "setElementProperty" &&
            call.Arguments[1] is object[] args && args.Length == 3 &&
            (string)args[1] == "closeBehavior" && args[2] is false));
        cut.Render(p => p.Add(c => c.CloseBehavior, CloseBehavior.True));
        cut.WaitForAssertion(() => Assert.Contains(module.Invocations, call =>
            call.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            (string)call.Arguments[0] == "setElementProperty" &&
            call.Arguments[1] is object[] args && args.Length == 3 &&
            (string)args[1] == "closeBehavior" && args[2] is true));
        cut.Render(p => p.Add(c => c.CloseBehavior, CloseBehavior.Inside));
        Assert.Equal("inside", cut.Find("ix-split-button").GetAttribute("close-behavior"));
    }

    [Fact]
    public void SplitButtonRendersCorrectly()
    {
        // Arrange
        var cut = Render<Components.SplitButton>(parameters => parameters
            .Add(p => p.Id, "testId")
            .Add(p => p.Disabled, true)
            .Add(p => p.DisableButton, true)
            .Add(p => p.DisableDropdownButton, true)
            .Add(p => p.Icon, "test-icon")
            .Add(p => p.Label, "Test Label")
            .Add(p => p.SplitIcon, "context-menu")
            .Add(p => p.CloseBehavior, CloseBehavior.Both)
            .Add(p => p.Variant, ButtonVariant.primary)
        );

        // Assert
        cut.MarkupMatches(
            "<ix-split-button id=\"testId\" disabled='true' disable-button='true' disable-dropdown-button='true' icon=\"test-icon\" label=\"Test Label\" split-icon=\"context-menu\" variant=\"primary\" close-behavior=\"both\"></ix-split-button>");
    }

    [Fact]
    public void ButtonClickedEventWorks()
    {
        // Arrange
        var buttonClicked = false;
        var cut = Render<Components.SplitButton>(parameters => parameters
            .Add(p => p.Id, "testId")
            .Add(p => p.ButtonClickedEvent, EventCallback.Factory.Create<MouseEventArgs>(this, _ => buttonClicked = true))
        );

        // Act
        cut.Instance.ButtonClicked(new MouseEventArgs());

        // Assert
        Assert.True(buttonClicked);
    }

    [Fact]
    public void EnableTopLayerDefaultsToFalse()
    {
        // Arrange
        var cut = Render<Components.SplitButton>(parameters => parameters
            .Add(p => p.Id, "test-id"));

        // Assert
        Assert.False(cut.Instance.EnableTopLayer);
        Assert.DoesNotContain("enable-top-layer", cut.Markup);
    }

    [Fact]
    public void EnableTopLayerTrueRendersAttribute()
    {
        // Arrange
        var cut = Render<Components.SplitButton>(parameters => parameters
            .Add(p => p.Id, "test-id")
            .Add(p => p.EnableTopLayer, true));

        // Assert
        Assert.True(cut.Instance.EnableTopLayer);
        Assert.Contains("enable-top-layer", cut.Markup);
    }
}
