// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using System.Text.Json;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Moq;
using SiemensIXBlazor.Components.Modal;
using SiemensIXBlazor.Enums.Modal;
using SiemensIXBlazor.Tests;
using Xunit;

namespace SiemensIXBlazor.Tests.Modal;

public class ModalServiceTest : TestContextBase
{
    [Fact]
    public async Task ModalHost_ShouldRenderOfficialModalConfiguration()
    {
        Services.AddSingleton<ModalService>(services =>
            new ModalService(services.GetRequiredService<IJSRuntime>()));
        var service = Services.GetRequiredService<ModalService>();
        var host = Render<ModalHost>((Action<Bunit.ComponentParameterCollectionBuilder<ModalHost>>)(_ => { }));

        var config = new ModalConfig
        {
            Content = builder => builder.AddContent(0, "Modal content"),
            Animation = false,
            Backdrop = false,
            CloseOnBackdropClick = true,
            Centered = true,
            IsNonBlocking = true,
            Size = ModalSize.full_width,
        };

        await service.OpenAsync<string>(config);
        host.Render();

        var modal = host.Find("ix-modal");
        Assert.Equal("full-width", modal.GetAttribute("size"));
        Assert.Equal("true", modal.GetAttribute("disable-animation"));
        Assert.Equal("true", modal.GetAttribute("hide-backdrop"));
        Assert.Equal("true", modal.GetAttribute("close-on-backdrop-click"));
        Assert.Equal("true", modal.GetAttribute("centered"));
        Assert.Equal("true", modal.GetAttribute("is-non-blocking"));
        Assert.Contains("Modal content", modal.InnerHtml);
    }

    [Fact]
    public async Task ModalHost_ShouldKeepAnimationAndBackdropEnabledByDefault()
    {
        Services.AddSingleton<ModalService>(services =>
            new ModalService(services.GetRequiredService<IJSRuntime>()));
        var service = Services.GetRequiredService<ModalService>();
        var host = Render<ModalHost>((Action<Bunit.ComponentParameterCollectionBuilder<ModalHost>>)(_ => { }));

        await service.OpenAsync<string>(new ModalConfig
        {
            Content = builder => builder.AddContent(0, "Modal content"),
        });
        host.Render();

        var modal = host.Find("ix-modal");
        Assert.False(modal.HasAttribute("disable-animation"));
        Assert.False(modal.HasAttribute("hide-backdrop"));
    }

    [Fact]
    public async Task ModalService_ShouldPreserveDismissReasonAndAllowCancellation()
    {
        Services.AddSingleton<ModalService>(services =>
            new ModalService(services.GetRequiredService<IJSRuntime>()));
        var service = Services.GetRequiredService<ModalService>();
        var host = Render<ModalHost>((Action<Bunit.ComponentParameterCollectionBuilder<ModalHost>>)(_ => { }));
        var wasCalled = false;
        var config = new ModalConfig
        {
            Content = builder => builder.AddContent(0, "Modal content"),
            BeforeDismiss = reason =>
            {
                wasCalled = reason.HasValue;
                return Task.FromResult(false);
            },
        };

        var instance = await service.OpenAsync<string>(config);
        host.Render();
        var allowed = await host.Instance.BeforeDismiss(GetRequiredId(host.Find("ix-modal")), JsonDocument.Parse("\"blocked\"").RootElement);

        Assert.False(allowed);
        Assert.True(wasCalled);
        Assert.False(instance.Dismissed.IsCompleted);
    }

    [Fact]
    public async Task ModalHost_CompletesCloseAndDismissWithTypedReasons()
    {
        Services.AddSingleton<ModalService>(services =>
            new ModalService(services.GetRequiredService<IJSRuntime>()));
        var service = Services.GetRequiredService<ModalService>();
        var host = Render<ModalHost>((Action<Bunit.ComponentParameterCollectionBuilder<ModalHost>>)(_ => { }));

        var closed = await service.OpenAsync<string>(new ModalConfig
        {
            Content = builder => builder.AddContent(0, "Close content"),
        });
        host.Render();
        await host.Instance.DialogClose(GetRequiredId(host.Find("ix-modal")), JsonDocument.Parse("\"saved\"").RootElement);

        Assert.Equal("saved", await closed.Closed);
        host.Render();

        var dismissed = await service.OpenAsync<int>(new ModalConfig
        {
            Content = builder => builder.AddContent(0, "Dismiss content"),
        });
        host.Render();
        await host.Instance.DialogDismiss(GetRequiredId(host.Find("ix-modal")), JsonDocument.Parse("42").RootElement);

        Assert.Equal(42, await dismissed.Dismissed);
    }

    [Fact]
    public async Task ModalInstance_ForwardsCloseAndDismissCallsToJsRuntime()
    {
        var jsRuntime = new Mock<IJSRuntime>();
        Services.AddSingleton<IJSRuntime>(jsRuntime.Object);
        var ready = new TaskCompletionSource<Microsoft.JSInterop.Infrastructure.IJSVoidResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        jsRuntime.Setup(x => x.InvokeAsync<Microsoft.JSInterop.Infrastructure.IJSVoidResult>(
            "siemensIXInterop.modal.show", It.IsAny<object[]>()))
            .Returns(new ValueTask<Microsoft.JSInterop.Infrastructure.IJSVoidResult>(ready.Task));
        var service = new ModalService(jsRuntime.Object);
        Services.AddSingleton(service);
        _ = Render<ModalHost>();
        var instance = await service.OpenAsync<string>(new ModalConfig());

        var close = instance.CloseAsync("close-reason");
        var dismiss = instance.DismissAsync("dismiss-reason");
        Assert.False(close.IsCompleted);
        Assert.False(dismiss.IsCompleted);
        ready.SetResult(default!);
        await Task.WhenAll(close, dismiss).WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Contains(jsRuntime.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSRuntime.InvokeAsync) &&
            invocation.Arguments.Count == 2 &&
            (string)invocation.Arguments[0] == "siemensIXInterop.modal.close");
        Assert.Contains(jsRuntime.Invocations, invocation =>
            invocation.Method.Name == nameof(IJSRuntime.InvokeAsync) &&
            invocation.Arguments.Count == 2 &&
            (string)invocation.Arguments[0] == "siemensIXInterop.modal.dismiss");
    }

    [Fact]
    public async Task ModalService_SupportsIndependentInstancesAndRejectsStaleHandles()
    {
        Services.AddSingleton<ModalService>(services => new ModalService(services.GetRequiredService<IJSRuntime>()));
        var service = Services.GetRequiredService<ModalService>();
        var host = Render<ModalHost>();
        var first = await service.OpenAsync<string>(new ModalConfig { Content = b => b.AddContent(0, "First"), BeforeDismiss = _ => Task.FromResult(false) });
        var second = await service.OpenAsync<int>(new ModalConfig { Content = b => b.AddContent(0, "Second") });
        host.Render();
        var elements = host.FindAll("ix-modal");
        Assert.Equal(2, elements.Count);
        var firstId = GetRequiredId(elements[0]);
        var secondId = GetRequiredId(elements[1]);
        Assert.NotEqual(firstId, secondId);
        Assert.False(await host.Instance.BeforeDismiss(firstId, null));
        Assert.True(await host.Instance.BeforeDismiss(secondId, null));
        await host.Instance.DialogClose(secondId, JsonDocument.Parse("42").RootElement);
        Assert.Equal(42, await second.Closed);
        Assert.False(first.Closed.IsCompleted);
        host.Render();
        Assert.Equal(firstId, GetRequiredId(host.Find("ix-modal")));
        await host.Instance.DialogClose(secondId, null);
        Assert.False(first.Closed.IsCompleted);
        await host.Instance.DialogDismiss(firstId, JsonDocument.Parse("\"dismissed\"").RootElement);
        Assert.Equal("dismissed", await first.Dismissed);
        await Assert.ThrowsAsync<InvalidOperationException>(() => first.CloseAsync("stale"));
    }

    private static string GetRequiredId(AngleSharp.Dom.IElement element) =>
        element.Id ?? throw new InvalidOperationException("The rendered modal must have an ID.");
}
