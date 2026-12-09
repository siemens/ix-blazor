// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Microsoft.JSInterop.Infrastructure;
using Moq;
using SiemensIXBlazor.Components.Modal;
using SiemensIXBlazor.Tests;
using Xunit;

namespace SiemensIXBlazor.Tests.Modal;

public class ModalHeaderTest : TestContextBase
{
    [Fact]
    public async Task DisposalWaitsForPendingCloseListener()
    {
        var runtime = new Mock<IJSRuntime>();
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var disposed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var pending = new TaskCompletionSource<IJSVoidResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        runtime.Setup(js => js.InvokeAsync<IJSVoidResult>("siemensIXInterop.modalHeader.attach", It.IsAny<object[]?>())).Returns(() =>
        {
            started.TrySetResult();
            return new ValueTask<IJSVoidResult>(pending.Task);
        });
        Services.AddSingleton<IJSRuntime>(runtime.Object);
        var cut = Render<ModalHeader>();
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
        Assert.Contains(runtime.Invocations, call => call.Method.Name == nameof(IJSRuntime.InvokeAsync) &&
            (string)call.Arguments[0] == "siemensIXInterop.modalHeader.detach");
        Assert.False(Renderer.UnhandledException.IsCompleted);
    }

    [Fact]
    public void ModalHeader_ShouldRenderOfficialProperties()
    {
        var component = Render<ModalHeader>(parameters => parameters
            .Add(p => p.HideClose, true)
            .Add(p => p.Icon, "info")
            .Add(p => p.AriaLabelIcon, "Information")
            .Add(p => p.AriaLabelCloseIconButton, "Close dialog")
            .Add(p => p.IconColor, "color-info")
            .AddChildContent("Modal title"));

        var element = component.Find("ix-modal-header");
        Assert.Equal("true", element.GetAttribute("hide-close"));
        Assert.Equal("info", element.GetAttribute("icon"));
        Assert.Equal("Information", element.GetAttribute("aria-label-icon"));
        Assert.Equal("Close dialog", element.GetAttribute("aria-label-close-icon-button"));
        Assert.Equal("color-info", element.GetAttribute("icon-color"));
        Assert.Contains("Modal title", element.InnerHtml);
    }

    [Fact]
    public void ModalHeader_ShouldUseOfficialCloseLabelByDefault()
    {
        var component = Render<ModalHeader>((Action<Bunit.ComponentParameterCollectionBuilder<ModalHeader>>)(_ => { }));

        Assert.Equal("Close modal", component.Instance.AriaLabelCloseIconButton);
    }
}
