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
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Microsoft.JSInterop.Infrastructure;
using Moq;
using SiemensIXBlazor.Enums.DropdownButton;

namespace SiemensIXBlazor.Tests.Dropdown;

public class DropdownTest : TestContextBase
{
    [Fact]
    public async Task DisposalWaitsForPendingEventAttachment()
    {
        var runtime = new Mock<IJSRuntime>();
        var module = new Mock<IJSObjectReference>();
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var disposed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var pending = new TaskCompletionSource<IJSVoidResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        runtime.Setup(js => js.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>())).ReturnsAsync(module.Object);
        module.Setup(js => js.InvokeAsync<IJSVoidResult>("attachEvent", It.IsAny<object[]?>())).Returns(() =>
        {
            started.TrySetResult();
            return new ValueTask<IJSVoidResult>(pending.Task);
        });
        Services.AddSingleton<IJSRuntime>(runtime.Object);
        var cut = Render<Components.Dropdown>(p => p.Add(c => c.Id, "dropdown-race"));
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5));
        var disposal = cut.InvokeAsync(async () =>
        {
            var result = cut.Instance.DisposeAsync();
            disposed.TrySetResult();
            await result;
        });
        await disposed.Task.WaitAsync(TimeSpan.FromSeconds(5));
        pending.SetResult(default!);
        await disposal.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Single(module.Invocations, call => call.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            (string)call.Arguments[0] == "attachEvent");
        Assert.Contains(module.Invocations, call => call.Method.Name == nameof(IJSObjectReference.InvokeAsync) &&
            (string)call.Arguments[0] == "detachEvents");
        Assert.False(Renderer.UnhandledException.IsCompleted);
    }

    [Fact]
    public void ComponentRendersWithCorrectProperties()
    {
        // Arrange
        var cut = Render<Components.Dropdown>(parameters => parameters
            .Add(p => p.Id, "testId")
            .Add(p => p.Anchor, "testAnchor")
            .Add(p => p.CloseBehavior, DropdownButtonCloseBehavior.both)
            .Add(p => p.Header, "testHeader")
            .Add(p => p.Placement, "bottom-start")
            .Add(p => p.PositioningStrategy, "fixed")
            .Add(p => p.Show, false)
            .Add(p => p.SuppressAutomaticPlacement, false)
            .Add(p => p.SuppressTriggerVisibilityCheck, true)
            .Add(p => p.DisableFocusHandling, true)
            .Add(p => p.DisableFocusTrap, true)
            .Add(p => p.EnableTopLayer, true)
            .Add(p => p.FocusCheckedItem, true)
            .Add(p => p.Trigger, "testTrigger")
            .Add(p => p.ChildContent, (RenderFragment)(builder => builder.AddMarkupContent(0, "Test content"))));

        // Assert
        cut.MarkupMatches(
            "<ix-dropdown id=\"testId\" trigger=\"testTrigger\" anchor=\"testAnchor\" close-behavior=\"both\" navigation-mode=\"active-descendant\" header=\"testHeader\" placement=\"bottom-start\" positioning-strategy=\"fixed\" suppress-trigger-visibility-check='true' disable-focus-handling='true' disable-focus-trap='true' enable-top-layer='true' focus-checked-item='true'>Test content</ix-dropdown>");
    }

    [Fact]
    public async Task EventCallbacksAreTriggeredCorrectly()
    {
        // Arrange
        var showChange = new List<bool>();
        var showChanged = new List<bool>();

        var cut = Render<Components.Dropdown>(parameters => parameters
            .Add(p => p.Id, "testId")
            .Add(p => p.ShowChangeEvent,
                EventCallback.Factory.Create<bool>(this, showChange.Add))
            .Add(p => p.ShowChangedEvent,
                EventCallback.Factory.Create<bool>(this, showChanged.Add)));

        // Act
        await cut.Instance.ShowChange(true);
        await cut.Instance.ShowChange(false);
        await cut.Instance.ShowChanged(true);
        await cut.Instance.ShowChanged(false);

        // Assert
        Assert.Equal([true, false], showChange);
        Assert.Equal([true, false], showChanged);
    }

    [Fact]
    public void SupportsBooleanCloseBehavior()
    {
        var cut = Render<Components.Dropdown>(parameters => parameters
            .Add(p => p.Id, "testId")
            .Add(p => p.CloseBehavior, false));

        Assert.False((bool)cut.Instance.CloseBehavior);
        Assert.DoesNotContain("close-behavior", cut.Markup);
    }

    [Fact]
    public async Task UpdatePositionIsSafeBeforeAndAfterRendering()
    {
        var unrendered = new Components.Dropdown();
        await unrendered.UpdatePositionAsync();

        var cut = Render<Components.Dropdown>(parameters => parameters.Add(p => p.Id, "dropdown"));
        await cut.Instance.UpdatePositionAsync();
        await cut.Instance.DisposeAsync();
        await cut.Instance.DisposeAsync();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ShowSupportsBothWebComponentBooleanStates(bool show)
    {
        var cut = Render<Components.Dropdown>(parameters => parameters
            .Add(p => p.Id, "dropdown")
            .Add(p => p.Show, show));

        Assert.Equal(show, cut.Instance.Show);
        Assert.Equal(show ? "true" : null, cut.Find("ix-dropdown").GetAttribute("show"));
    }

    [Fact]
    public async Task SupportsRovingNavigationAndPointAnchoring()
    {
        var cut = Render<Components.Dropdown>(p => p
            .Add(c => c.Id, "dropdown")
            .Add(c => c.NavigationMode, SiemensIXBlazor.Enums.Dropdown.DropdownNavigationMode.roving_tabindex)
            .Add(c => c.AnchorPosition, new SiemensIXBlazor.Objects.Dropdown.DropdownAnchorPosition(10, 20)));
        Assert.Equal("roving-tabindex", cut.Find("ix-dropdown").GetAttribute("navigation-mode"));
        await cut.Instance.ShowAtAsync(30, 40);
    }

}
