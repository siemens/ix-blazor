// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SiemensIXBlazor.Interops;
using SiemensIXBlazor.Objects;
using System.Text.Json;

namespace SiemensIXBlazor.Components.Tree;

public partial class Tree : IAsyncDisposable
{
    private Lazy<Task<IJSObjectReference>>? _moduleTask;
    private BaseInterop? _interop;
    private string? _lastModel;
    private string? _lastRendererModule;
    private string? _lastRendererExport = "renderItem";
    private string? _lastContext;
    private bool? _lastToggleOnItemClick;
    private DotNetObjectReference<Tree>? _nodeRemovedReference;
    private string? _nodeRemovedListenerId;
    private readonly SemaphoreSlim _nodeRemovedRegistrationGate = new(1, 1);
    private bool _disposed;

    [Parameter]
    public string? RendererModule { get; set; }
    [Parameter]
    public string RendererExport { get; set; } = "renderItem";

    [Parameter, EditorRequired]
    public string Id { get; set; } = string.Empty;

    [Parameter]
    public Dictionary<string, TreeNode> Model { get; set; } = new();

    [Parameter]
    public Dictionary<string, TreeContextNode> Context { get; set; } = new();

    [Parameter]
    public string Root { get; set; } = "root";

    [Parameter]
    public bool ToggleOnItemClick { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public EventCallback<Dictionary<string, TreeContextNode>> ContextChangedEvent { get; set; }

    [Parameter]
    public EventCallback NodeRemovedEvent { get; set; }

    [Parameter]
    public EventCallback<TreeNodeRemovedEventArgs> NodeRemovedDetailsEvent { get; set; }

    [Parameter]
    public EventCallback<string> NodeClickedEvent { get; set; }

    [Parameter]
    public EventCallback<TreeNodeToggledEventResult> NodeToggledEvent { get; set; }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_disposed)
        {
            return;
        }
        if (firstRender)
        {
            _interop = new(JSRuntime);

            await _interop.AddEventListener(this, Id, "contextChange", nameof(ContextChanged));
            if (_disposed)
            {
                return;
            }
            await _interop.AddEventListener(this, Id, "nodeClicked", nameof(NodeClicked));
            if (_disposed)
            {
                return;
            }
            await _interop.AddEventListener(this, Id, "nodeToggled", nameof(NodeToggled));
            if (_disposed)
            {
                return;
            }

            await _nodeRemovedRegistrationGate.WaitAsync();
            try
            {
                if (_disposed)
                {
                    return;
                }

                var module = await GetModuleAsync();
                if (_disposed)
                {
                    return;
                }

                _nodeRemovedReference = DotNetObjectReference.Create(this);
                try
                {
                    _nodeRemovedListenerId = await module.InvokeAsync<string>(
                        "listenNodeRemoved", _nodeRemovedReference, Id);
                }
                catch
                {
                    _nodeRemovedReference.Dispose();
                    _nodeRemovedReference = null;
                    throw;
                }
            }
            finally
            {
                _nodeRemovedRegistrationGate.Release();
            }
        }

        if (!_disposed)
        {
            await ApplyPropertiesAsync();
        }
    }

    private async Task<IJSObjectReference> GetModuleAsync()
    {
        _moduleTask ??= new(() => JSRuntime.InvokeAsync<IJSObjectReference>(
            "import", "./_content/Siemens.IX.Blazor/js/siemens-ix/interops/treeInterop.js").AsTask());

        return await _moduleTask.Value;
    }

    private async Task ApplyPropertiesAsync()
    {
        if (_disposed)
        {
            return;
        }
        var module = await GetModuleAsync();
        if (_disposed)
        {
            return;
        }
        var model = JsonConvert.SerializeObject(Model ?? new Dictionary<string, TreeNode>());
        var context = JsonConvert.SerializeObject(Context ?? new Dictionary<string, TreeContextNode>());

        if (_lastRendererModule != RendererModule || _lastRendererExport != RendererExport)
        {
            await module.InvokeVoidAsync("setTreeRenderer", Id, RendererModule, RendererExport);
            if (_disposed)
            {
                return;
            }
            _lastRendererModule = RendererModule;
            _lastRendererExport = RendererExport;
        }

        if (!string.Equals(_lastModel, model, StringComparison.Ordinal))
        {
            await module.InvokeVoidAsync("setTreeModel", Id, model);
            if (_disposed)
            {
                return;
            }
            _lastModel = model;
        }

        if (!string.Equals(_lastContext, context, StringComparison.Ordinal))
        {
            await module.InvokeVoidAsync("setTreeContext", Id, context);
            if (_disposed)
            {
                return;
            }
            _lastContext = context;
        }

        if (_lastToggleOnItemClick != ToggleOnItemClick)
        {
            await module.InvokeVoidAsync("setToggleOnItemClick", Id, ToggleOnItemClick);
            if (_disposed)
            {
                return;
            }
            _lastToggleOnItemClick = ToggleOnItemClick;
        }
    }

    [JSInvokable]
    public async Task ContextChanged(JsonElement context)
    {
        if (_disposed)
        {
            return;
        }
        var changedContext = JsonConvert.DeserializeObject<Dictionary<string, TreeContextNode>>(context.GetRawText())
            ?? new Dictionary<string, TreeContextNode>();
        await ContextChangedEvent.InvokeAsync(changedContext);
    }

    [JSInvokable]
    public async Task NodeRemoved(JsonElement removedNodes)
    {
        if (_disposed)
        {
            return;
        }
        var details = JsonConvert.DeserializeObject<TreeNodeRemovedEventArgs>(removedNodes.GetRawText())
            ?? new TreeNodeRemovedEventArgs();

        await NodeRemovedEvent.InvokeAsync();
        if (!_disposed)
        {
            await NodeRemovedDetailsEvent.InvokeAsync(details);
        }
    }

    [JSInvokable]
    public async Task NodeClicked(string nodeId)
    {
        if (_disposed)
        {
            return;
        }
        await NodeClickedEvent.InvokeAsync(nodeId);
    }

    [JSInvokable]
    public async Task NodeToggled(JsonElement toggledNode)
    {
        if (_disposed)
        {
            return;
        }
        var result = JsonConvert.DeserializeObject<TreeNodeToggledEventResult>(toggledNode.GetRawText())
            ?? new TreeNodeToggledEventResult();
        await NodeToggledEvent.InvokeAsync(result);
    }

    public async Task MarkItemsAsDirty(params string[] itemIdentifiers)
    {
        if (itemIdentifiers == null || itemIdentifiers.Length == 0)
        {
            return;
        }

        var module = await GetModuleAsync();
        await module.InvokeVoidAsync("markItemsAsDirty", Id, itemIdentifiers);
    }

    public Task MarkItemAsDirty(params string[] itemIdentifiers)
    {
        return MarkItemsAsDirty(itemIdentifiers);
    }

    public async Task RefreshTree(RefreshTreeOptions? options = null)
    {
        var module = await GetModuleAsync();
        await module.InvokeVoidAsync("refreshTree", Id, options ?? new RefreshTreeOptions());
    }

    public override async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        await _nodeRemovedRegistrationGate.WaitAsync();
        try
        {
            try
            {
                if (_moduleTask?.IsValueCreated == true && _nodeRemovedListenerId is not null)
                {
                    var module = await _moduleTask.Value;
                    await module.InvokeVoidAsync("removeNodeRemovedListener", _nodeRemovedListenerId);
                }
            }
            catch (JSDisconnectedException)
            {
            }
            finally
            {
                _nodeRemovedReference?.Dispose();
                _nodeRemovedReference = null;
                _nodeRemovedListenerId = null;
            }
        }
        finally
        {
            try
            {
                if (_moduleTask?.IsValueCreated == true)
                {
                    try
                    {
                        var module = await _moduleTask.Value;
                        await module.DisposeAsync();
                    }
                    catch (JSDisconnectedException)
                    {
                    }
                }
            }
            finally
            {
                _nodeRemovedRegistrationGate.Release();
                await base.DisposeAsync();
            }
        }
    }
}
