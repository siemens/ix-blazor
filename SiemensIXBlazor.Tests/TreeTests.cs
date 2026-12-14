// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2025 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
// -----------------------------------------------------------------------

using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Moq;
using SiemensIXBlazor.Components.Tree;
using SiemensIXBlazor.Objects;
using System.Text.Json;

namespace SiemensIXBlazor.Tests;

public class TreeTests : TestContextBase
{
    [Fact]
    public void Render_WithOfficialTreeProperties_ShouldRenderTreeComponent()
    {
        var model = new Dictionary<string, TreeNode>
        {
            ["root"] = new() { Id = "root", HasChildren = true, Children = ["node"] },
            ["node"] = new() { Id = "node", Data = new TreeData { Name = "Node" } }
        };

        var cut = Render<Tree>(parameters => parameters
            .Add(p => p.Id, "tree-id")
            .Add(p => p.Root, "root")
            .Add(p => p.Model, model)
            .Add(p => p.ToggleOnItemClick, true)
            .AddChildContent("Slotted content"));

        var tree = cut.Find("ix-tree");
        Assert.Equal("tree-id", tree.GetAttribute("id"));
        Assert.Equal("root", tree.GetAttribute("root"));
        Assert.Contains("Slotted content", cut.Markup);
    }

    [Fact]
    public async Task ContextChanged_ShouldDeserializeDisabledState()
    {
        var cut = Render<Tree>(parameters => parameters
            .Add(p => p.Id, "tree-id")
            .Add(p => p.ContextChangedEvent, EventCallback.Factory.Create<Dictionary<string, TreeContextNode>>(
                this, _ => { })));

        Dictionary<string, TreeContextNode>? receivedContext = null;
        cut.Render(parameters => parameters
            .Add(p => p.ContextChangedEvent, EventCallback.Factory.Create<Dictionary<string, TreeContextNode>>(
                this, context => receivedContext = context)));

        using var document = JsonDocument.Parse("{\"node1\":{\"isExpanded\":true,\"isSelected\":false,\"isDisabled\":true}}");
        await cut.Instance.ContextChanged(document.RootElement);

        Assert.NotNull(receivedContext);
        Assert.True(receivedContext!["node1"].IsExpanded);
        Assert.True(receivedContext["node1"].IsDisabled);
    }

    [Fact]
    public async Task NodeToggled_ShouldExposeOfficialIsExpandedProperty()
    {
        var cut = Render<Tree>(parameters => parameters
            .Add(p => p.Id, "tree-id"));
        TreeNodeToggledEventResult? result = null;

        cut.Render(parameters => parameters
            .Add(p => p.NodeToggledEvent, EventCallback.Factory.Create<TreeNodeToggledEventResult>(
                this, value => result = value)));

        using var document = JsonDocument.Parse("{\"id\":\"node1\",\"isExpanded\":true}");
        await cut.Instance.NodeToggled(document.RootElement);

        Assert.NotNull(result);
        Assert.Equal("node1", result!.Id);
        Assert.True(result.IsExpanded);
    }

    [Fact]
    public async Task NodeRemoved_ShouldInvokeLegacyAndDetailedCallbacks()
    {
        var legacyCallbackCalled = false;
        TreeNodeRemovedEventArgs? receivedDetails = null;
        var cut = Render<Tree>(parameters => parameters
            .Add(p => p.Id, "tree-id")
            .Add(p => p.NodeRemovedEvent, EventCallback.Factory.Create(
                this, () => legacyCallbackCalled = true))
            .Add(p => p.NodeRemovedDetailsEvent, EventCallback.Factory.Create<TreeNodeRemovedEventArgs>(
                this, details => receivedDetails = details)));

        using var document = JsonDocument.Parse("{\"nodeIds\":[\"node-1\",\"node-2\"]}");
        await cut.Instance.NodeRemoved(document.RootElement);

        Assert.True(legacyCallbackCalled);
        Assert.NotNull(receivedDetails);
        Assert.Equal(["node-1", "node-2"], receivedDetails!.NodeIds);
    }

    [Fact]
    public async Task NodeRemoved_ShouldSupportEmptyDetails()
    {
        TreeNodeRemovedEventArgs? receivedDetails = null;
        var cut = Render<Tree>(parameters => parameters
            .Add(p => p.Id, "tree-id")
            .Add(p => p.NodeRemovedDetailsEvent, EventCallback.Factory.Create<TreeNodeRemovedEventArgs>(
                this, details => receivedDetails = details)));

        using var document = JsonDocument.Parse("{\"nodeIds\":[]}");
        await cut.Instance.NodeRemoved(document.RootElement);

        Assert.NotNull(receivedDetails);
        Assert.Empty(receivedDetails!.NodeIds);
    }

    [Fact]
    public async Task NodeRemoved_ShouldUseEmptyDetailsForMissingPayloadFields()
    {
        TreeNodeRemovedEventArgs? receivedDetails = null;
        var cut = Render<Tree>(parameters => parameters
            .Add(p => p.Id, "tree-id")
            .Add(p => p.NodeRemovedDetailsEvent, EventCallback.Factory.Create<TreeNodeRemovedEventArgs>(
                this, details => receivedDetails = details)));

        using var document = JsonDocument.Parse("{}");
        await cut.Instance.NodeRemoved(document.RootElement);

        Assert.NotNull(receivedDetails);
        Assert.Empty(receivedDetails!.NodeIds);
    }

    [Fact]
    public async Task NodeToggled_ShouldUseDefaultsForMissingPayloadFields()
    {
        TreeNodeToggledEventResult? result = null;
        var cut = Render<Tree>(parameters => parameters
            .Add(p => p.Id, "tree-id")
            .Add(p => p.NodeToggledEvent, EventCallback.Factory.Create<TreeNodeToggledEventResult>(
                this, value => result = value)));

        using var document = JsonDocument.Parse("{}");
        await cut.Instance.NodeToggled(document.RootElement);

        Assert.NotNull(result);
        Assert.Equal(string.Empty, result!.Id);
        Assert.False(result.IsExpanded);
    }

    [Fact]
    public async Task TreeMethodsIgnoreEmptyDirtyItemLists()
    {
        var cut = Render<Tree>(parameters => parameters.Add(p => p.Id, "tree-methods"));

        await cut.Instance.MarkItemsAsDirty();
        await cut.Instance.MarkItemAsDirty();
    }

    [Fact]
    public async Task TreeMethods_ShouldAcceptOfficialMethodShapes()
    {
        var cut = Render<Tree>(parameters => parameters
            .Add(p => p.Id, "tree-methods"));

        await cut.Instance.MarkItemsAsDirty("item1", "item2");
        await cut.Instance.RefreshTree(new RefreshTreeOptions { Force = true });
    }

    [Fact]
    public async Task NodeRemovedRegistrationCompletingDuringDisposalIsRemovedBeforeModuleDisposal()
    {
        var runtime = new Mock<IJSRuntime>();
        var baseModule = new Mock<IJSObjectReference>();
        var treeModule = new Mock<IJSObjectReference>();
        var registrationStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var listenerIdSource = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var disposalStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        runtime
            .Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.IsAny<object[]?>()))
            .ReturnsAsync(baseModule.Object);
        runtime
            .Setup(value => value.InvokeAsync<IJSObjectReference>("import", It.Is<object[]?>(arguments =>
                arguments != null && ((string)arguments[0]).EndsWith("treeInterop.js", StringComparison.Ordinal))))
            .ReturnsAsync(treeModule.Object);
        baseModule
            .SetupSequence(value => value.InvokeAsync<string>("listenEvent", It.IsAny<object[]?>()))
            .ReturnsAsync("context-listener")
            .ReturnsAsync("click-listener")
            .ReturnsAsync("toggle-listener");
        treeModule
            .Setup(value => value.InvokeAsync<string>("listenNodeRemoved", It.IsAny<object[]?>()))
            .Returns(() =>
            {
                registrationStarted.SetResult();
                return new ValueTask<string>(listenerIdSource.Task);
            });
        Services.AddSingleton<IJSRuntime>(runtime.Object);

        var cut = Render<Tree>(parameters => parameters.Add(p => p.Id, "tree-race"));
        await registrationStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
        var disposal = cut.InvokeAsync(async () =>
        {
            var pending = cut.Instance.DisposeAsync();
            disposalStarted.SetResult();
            await pending;
        });

        try
        {
            await disposalStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.False(disposal.IsCompleted);
            treeModule.Verify(value => value.DisposeAsync(), Times.Never);
        }
        finally
        {
            listenerIdSource.TrySetResult("node-removed-listener");
        }

        await disposal.WaitAsync(TimeSpan.FromSeconds(5));

        var operations = treeModule.Invocations.Select(invocation =>
            invocation.Method.Name == nameof(IJSObjectReference.DisposeAsync)
                ? invocation.Method.Name
                : (string)invocation.Arguments[0]).ToArray();
        Assert.Equal(["listenNodeRemoved", "removeNodeRemovedListener", "DisposeAsync"], operations);
        var registration = treeModule.Invocations.First();
        var reference = Assert.IsType<DotNetObjectReference<Tree>>(((object[])registration.Arguments[1])[0]);
        Assert.Throws<ObjectDisposedException>(() => reference.Value);
        var removal = treeModule.Invocations[1];
        Assert.Equal("node-removed-listener", ((object[])removal.Arguments[1]).Single());
    }

    [Fact]
    public void TreeNode_ShouldSerializeDisabledProperty()
    {
        var node = new TreeNode { Id = "node", Disabled = true };
        var json = Newtonsoft.Json.JsonConvert.SerializeObject(node);

        Assert.Contains("\"disabled\":true", json);
    }

    [Fact]
    public async Task TreeItem_ShouldRenderPropertiesAndInvokeEvents()
    {
        var toggled = false;
        var clicked = false;

        var cut = Render<TreeItem>(parameters => parameters
            .Add(p => p.Text, "Node")
            .Add(p => p.HasChildren, true)
            .Add(p => p.Disabled, true)
            .Add(p => p.Context, new TreeContextNode { IsSelected = true, IsDisabled = true })
            .Add(p => p.ToggleEvent, EventCallback.Factory.Create(this, () => toggled = true))
            .Add(p => p.ItemClickEvent, EventCallback.Factory.Create(this, () => clicked = true))
            .AddChildContent("Custom content"));

        var item = cut.Find("ix-tree-item");
        Assert.Equal("Node", item.GetAttribute("text"));
        Assert.Contains("Custom content", cut.Markup);

        await cut.Instance.Toggle();
        await cut.Instance.ItemClick();

        Assert.True(toggled);
        Assert.True(clicked);
    }

    [Fact]
    public void TreeItemRendersAccessibilityLabels()
    {
        var cut = Render<TreeItem>(p => p.Add(x => x.AriaLabelTreeCollapsed, "Expand node"));

        Assert.Equal("Expand node", cut.Find("ix-tree-item").GetAttribute("aria-label-tree-collapsed"));
        Assert.Equal("Collapse tree item", cut.Find("ix-tree-item").GetAttribute("aria-label-tree-expanded"));
    }
}
