// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

namespace SiemensIXBlazor.Components.AGGrid;

public sealed class AgGridOptions
{
    private bool? _suppressCopyRowsToClipboard;
    private bool? _suppressCopySingleCellRanges;

    public string? GridId { get; set; }
    public object? Context { get; set; }
    public object? InitialState { get; set; }
    public AgGridSelectionOptions? RowSelection { get; set; }
    public bool? Pagination { get; set; }
    public int? PaginationPageSize { get; set; }
    public bool? PaginationAutoPageSize { get; set; }
    public object? PaginationPageSizeSelector { get; set; }
    public IReadOnlyList<AgGridPaginationPanel>? PaginationPanels { get; set; }
    public bool? PaginateChildRows { get; set; }
    public bool? SuppressPaginationPanel { get; set; }
    public bool? Loading { get; set; }
    public bool? SuppressNoRowsOverlay { get; set; }
    public IReadOnlyList<AgGridOverlayType>? SuppressOverlays { get; set; }
    /// <summary>
    /// Enables alternating row backgrounds in the official iX AG Grid theme.
    /// </summary>
    public bool StripedRows { get; set; }
    public bool? AnimateRows { get; set; }
    public bool? RowDragManaged { get; set; }
    public bool? SuppressContextMenu { get; set; }
    public bool? PreventDefaultOnContextMenu { get; set; }
    public bool? AllowContextMenuWithControlKey { get; set; }
    public bool? SuppressMenuHide { get; set; }
    public bool? EnableBrowserTooltips { get; set; }
    public int? TooltipSwitchShowDelay { get; set; }
    public int? TooltipHideDelay { get; set; }
    public bool? TooltipMouseTrack { get; set; }
    public bool? TooltipInteraction { get; set; }
    public AgGridTooltipTrigger? TooltipTrigger { get; set; }
    public AgGridTooltipShowMode? TooltipShowMode { get; set; }
    public bool? SuppressCellFocus { get; set; }
    public bool? SuppressHeaderFocus { get; set; }
    public bool? SuppressRowHoverHighlight { get; set; }
    public bool? ColumnHoverHighlight { get; set; }
    public bool? SuppressRowTransform { get; set; }
    public bool? SuppressRowVirtualisation { get; set; }
    public bool? SuppressColumnVirtualisation { get; set; }
    public bool? EnableContentVisibilityAuto { get; set; }
    public int? ContentVisibilityAutoDelay { get; set; }
    public bool? EnableCellTextSelection { get; set; }
    public bool? EnsureDomOrder { get; set; }
    public bool? EnableRtl { get; set; }
    public bool? MaintainColumnOrder { get; set; }
    public bool? SuppressMovableColumns { get; set; }
    public bool? SuppressColumnMoveAnimation { get; set; }
    public bool? SuppressMoveWhenColumnDragging { get; set; }
    public bool? SuppressAutoSize { get; set; }
    public int? AutoSizePadding { get; set; }
    public bool? SkipHeaderOnAutoSize { get; set; }
    public bool? AnimateColumnResizing { get; set; }
    public bool? ReadOnlyEdit { get; set; }
    public bool? SingleClickEdit { get; set; }
    public bool? SuppressClickEdit { get; set; }
    public bool? StopEditingWhenCellsLoseFocus { get; set; }
    public bool? SuppressStartEditOnTab { get; set; }
    public bool? EnterNavigatesVertically { get; set; }
    public bool? EnterNavigatesVerticallyAfterEdit { get; set; }
    public bool? EnableCellEditingOnBackspace { get; set; }
    public bool? UndoRedoCellEditing { get; set; }
    public int? UndoRedoCellEditingLimit { get; set; }
    public int? AsyncTransactionWaitMillis { get; set; }
    public bool? SuppressModelUpdateAfterUpdateTransaction { get; set; }
    public bool? ResetRowDataOnUpdate { get; set; }
    public bool? CacheQuickFilter { get; set; }
    public bool? IncludeHiddenColumnsInQuickFilter { get; set; }
    public bool? CopyHeadersToClipboard { get; set; }
    public bool? CopyGroupHeadersToClipboard { get; set; }
    public string? ClipboardDelimiter { get; set; }
    [Obsolete("Use RowSelection.CopySelectedRows instead.")]
    public bool? SuppressCopyRowsToClipboard
    {
        get => _suppressCopyRowsToClipboard;
        set => _suppressCopyRowsToClipboard = value;
    }
    public bool? SuppressClipboardPaste { get; set; }
    [Obsolete("Use RowSelection.CopySelectedRows instead.")]
    public bool? SuppressCopySingleCellRanges
    {
        get => _suppressCopySingleCellRanges;
        set => _suppressCopySingleCellRanges = value;
    }
    public bool? SuppressLastEmptyLineOnPaste { get; set; }
    public int? RowHeight { get; set; }
    public int? HeaderHeight { get; set; }
    public int? GroupHeaderHeight { get; set; }
    public int? FloatingFiltersHeight { get; set; }
    public int? PivotHeaderHeight { get; set; }
    public int? PivotGroupHeaderHeight { get; set; }
    public int? TabIndex { get; set; }
    public int? RowBuffer { get; set; }
    public bool? SuppressFocusAfterRefresh { get; set; }
    public bool? SuppressChangeDetection { get; set; }
    public bool? EnableCellExpressions { get; set; }
    public bool? EnableCellSpan { get; set; }
    public bool? ValueCache { get; set; }
    public bool? ValueCacheNeverExpires { get; set; }
    public bool? AccentedSort { get; set; }
    public bool? SuppressMultiSort { get; set; }
    public bool? AlwaysMultiSort { get; set; }
    public string? MultiSortKey { get; set; }
    public bool? SuppressMaintainUnsortedOrder { get; set; }
    public bool? AlwaysShowHorizontalScroll { get; set; }
    public bool? AlwaysShowVerticalScroll { get; set; }
    public bool? SuppressHorizontalScroll { get; set; }
    public bool? SuppressScrollOnNewData { get; set; }
    public bool? SuppressScrollWhenPopupsAreOpen { get; set; }
    public bool? SuppressInputClearButton { get; set; }
    public bool? EnableInputAutoComplete { get; set; }
    public object? RowClass { get; set; }
    public IReadOnlyDictionary<string, object?>? RowStyle { get; set; }
    public int? CacheOverflowSize { get; set; }
    public int? InfiniteInitialRowCount { get; set; }
    public int? CacheBlockSize { get; set; }
    public int? MaxBlocksInCache { get; set; }
    public int? MaxConcurrentDatasourceRequests { get; set; }
    public int? BlockLoadDebounceMillis { get; set; }
    public bool? SuppressCsvExport { get; set; }
    public AgGridCsvExportParameters? DefaultCsvExportParams { get; set; }
    public AgGridAutoGenerateColumnDefs? AutoGenerateColumnDefs { get; set; }
    public IReadOnlyDictionary<string, AgGridColumnDefinition>? ColumnTypes { get; set; }
    public AgGridDefaultColumnGroupDefinition? DefaultColumnGroupDefinition { get; set; }
    public AgGridAutoSizeStrategy? AutoSizeStrategy { get; set; }
    public AgGridColumnDefinition? DefaultColumnDefinition { get; set; }
    public int? TooltipShowDelay { get; set; }
    public string? DomLayout { get; set; }
    public string? QuickFilterText { get; set; }
    public string? OverlayLoadingTemplate { get; set; }
    public string? OverlayNoRowsTemplate { get; set; }
    public Dictionary<string, string>? LocaleText { get; set; }
    public Dictionary<string, object?> AdditionalOptions { get; } = [];

    internal Dictionary<string, object?> ToDictionary()
    {
        Dictionary<string, object?> values = [];
        AgGridSerialization.Add(values, "gridId", GridId);
        AgGridSerialization.Add(values, "context", Context);
        AgGridSerialization.Add(values, "initialState", InitialState);
        AgGridSerialization.Add(values, "rowSelection", RowSelection?.ToDictionary());
        AgGridSerialization.Add(values, "pagination", Pagination);
        AgGridSerialization.Add(values, "paginationPageSize", PaginationPageSize);
        AgGridSerialization.Add(values, "paginationAutoPageSize", PaginationAutoPageSize);
        AgGridSerialization.Add(values, "paginationPageSizeSelector", PaginationPageSizeSelector);
        if (PaginationPanels is not null)
        {
            values["paginationPanels"] = PaginationPanels.Select(panel => panel.ToValue()).ToArray();
        }
        AgGridSerialization.Add(values, "paginateChildRows", PaginateChildRows);
        AgGridSerialization.Add(values, "suppressPaginationPanel", SuppressPaginationPanel);
        AgGridSerialization.Add(values, "loading", Loading);
        AgGridSerialization.Add(values, "suppressNoRowsOverlay", SuppressNoRowsOverlay);
        AgGridSerialization.Add(values, "suppressOverlays", SuppressOverlays?.Select(overlay => overlay switch
        {
            AgGridOverlayType.Loading => "loading",
            AgGridOverlayType.NoRows => "noRows",
            AgGridOverlayType.NoMatchingRows => "noMatchingRows",
            AgGridOverlayType.Exporting => "exporting",
            AgGridOverlayType.FileInput => "fileInput",
            _ => throw new ArgumentOutOfRangeException(nameof(SuppressOverlays), overlay, null),
        }).ToArray());
        AgGridSerialization.Add(values, "animateRows", AnimateRows);
        AgGridSerialization.Add(values, "rowDragManaged", RowDragManaged);
        AgGridSerialization.Add(values, "suppressContextMenu", SuppressContextMenu);
        AgGridSerialization.Add(values, "preventDefaultOnContextMenu", PreventDefaultOnContextMenu);
        AgGridSerialization.Add(values, "allowContextMenuWithControlKey", AllowContextMenuWithControlKey);
        AgGridSerialization.Add(values, "suppressMenuHide", SuppressMenuHide);
        AgGridSerialization.Add(values, "enableBrowserTooltips", EnableBrowserTooltips);
        AgGridSerialization.Add(values, "tooltipSwitchShowDelay", TooltipSwitchShowDelay);
        AgGridSerialization.Add(values, "tooltipHideDelay", TooltipHideDelay);
        AgGridSerialization.Add(values, "tooltipMouseTrack", TooltipMouseTrack);
        AgGridSerialization.Add(values, "tooltipInteraction", TooltipInteraction);
        AgGridSerialization.Add(values, "tooltipTrigger", TooltipTrigger switch
        {
            null => null,
            AgGridTooltipTrigger.Hover => "hover",
            AgGridTooltipTrigger.Focus => "focus",
            _ => throw new ArgumentOutOfRangeException(nameof(TooltipTrigger), TooltipTrigger, null),
        });
        AgGridSerialization.Add(values, "tooltipShowMode", TooltipShowMode switch
        {
            null => null,
            AgGridTooltipShowMode.Standard => "standard",
            AgGridTooltipShowMode.WhenTruncated => "whenTruncated",
            _ => throw new ArgumentOutOfRangeException(nameof(TooltipShowMode), TooltipShowMode, null),
        });
        AgGridSerialization.Add(values, "suppressCellFocus", SuppressCellFocus);
        AgGridSerialization.Add(values, "suppressHeaderFocus", SuppressHeaderFocus);
        AgGridSerialization.Add(values, "suppressRowHoverHighlight", SuppressRowHoverHighlight);
        AgGridSerialization.Add(values, "columnHoverHighlight", ColumnHoverHighlight);
        AgGridSerialization.Add(values, "suppressRowTransform", SuppressRowTransform);
        AgGridSerialization.Add(values, "suppressRowVirtualisation", SuppressRowVirtualisation);
        AgGridSerialization.Add(values, "suppressColumnVirtualisation", SuppressColumnVirtualisation);
        AgGridSerialization.Add(values, "enableContentVisibilityAuto", EnableContentVisibilityAuto);
        AgGridSerialization.Add(values, "contentVisibilityAutoDelay", ContentVisibilityAutoDelay);
        AgGridSerialization.Add(values, "enableCellTextSelection", EnableCellTextSelection);
        AgGridSerialization.Add(values, "ensureDomOrder", EnsureDomOrder);
        AgGridSerialization.Add(values, "enableRtl", EnableRtl);
        AgGridSerialization.Add(values, "maintainColumnOrder", MaintainColumnOrder);
        AgGridSerialization.Add(values, "suppressMovableColumns", SuppressMovableColumns);
        AgGridSerialization.Add(values, "suppressColumnMoveAnimation", SuppressColumnMoveAnimation);
        AgGridSerialization.Add(values, "suppressMoveWhenColumnDragging", SuppressMoveWhenColumnDragging);
        AgGridSerialization.Add(values, "suppressAutoSize", SuppressAutoSize);
        AgGridSerialization.Add(values, "autoSizePadding", AutoSizePadding);
        AgGridSerialization.Add(values, "skipHeaderOnAutoSize", SkipHeaderOnAutoSize);
        AgGridSerialization.Add(values, "animateColumnResizing", AnimateColumnResizing);
        AgGridSerialization.Add(values, "readOnlyEdit", ReadOnlyEdit);
        AgGridSerialization.Add(values, "singleClickEdit", SingleClickEdit);
        AgGridSerialization.Add(values, "suppressClickEdit", SuppressClickEdit);
        AgGridSerialization.Add(values, "stopEditingWhenCellsLoseFocus", StopEditingWhenCellsLoseFocus);
        AgGridSerialization.Add(values, "suppressStartEditOnTab", SuppressStartEditOnTab);
        AgGridSerialization.Add(values, "enterNavigatesVertically", EnterNavigatesVertically);
        AgGridSerialization.Add(values, "enterNavigatesVerticallyAfterEdit", EnterNavigatesVerticallyAfterEdit);
        AgGridSerialization.Add(values, "enableCellEditingOnBackspace", EnableCellEditingOnBackspace);
        AgGridSerialization.Add(values, "undoRedoCellEditing", UndoRedoCellEditing);
        AgGridSerialization.Add(values, "undoRedoCellEditingLimit", UndoRedoCellEditingLimit);
        AgGridSerialization.Add(values, "asyncTransactionWaitMillis", AsyncTransactionWaitMillis);
        AgGridSerialization.Add(
            values,
            "suppressModelUpdateAfterUpdateTransaction",
            SuppressModelUpdateAfterUpdateTransaction);
        AgGridSerialization.Add(values, "resetRowDataOnUpdate", ResetRowDataOnUpdate);
        AgGridSerialization.Add(values, "cacheQuickFilter", CacheQuickFilter);
        AgGridSerialization.Add(values, "includeHiddenColumnsInQuickFilter", IncludeHiddenColumnsInQuickFilter);
        AgGridSerialization.Add(values, "copyHeadersToClipboard", CopyHeadersToClipboard);
        AgGridSerialization.Add(values, "copyGroupHeadersToClipboard", CopyGroupHeadersToClipboard);
        AgGridSerialization.Add(values, "clipboardDelimiter", ClipboardDelimiter);
        AgGridSerialization.Add(values, "suppressCopyRowsToClipboard", _suppressCopyRowsToClipboard);
        AgGridSerialization.Add(values, "suppressClipboardPaste", SuppressClipboardPaste);
        AgGridSerialization.Add(values, "suppressCopySingleCellRanges", _suppressCopySingleCellRanges);
        AgGridSerialization.Add(values, "suppressLastEmptyLineOnPaste", SuppressLastEmptyLineOnPaste);
        AgGridSerialization.Add(values, "rowHeight", RowHeight);
        AgGridSerialization.Add(values, "headerHeight", HeaderHeight);
        AgGridSerialization.Add(values, "groupHeaderHeight", GroupHeaderHeight);
        AgGridSerialization.Add(values, "floatingFiltersHeight", FloatingFiltersHeight);
        AgGridSerialization.Add(values, "pivotHeaderHeight", PivotHeaderHeight);
        AgGridSerialization.Add(values, "pivotGroupHeaderHeight", PivotGroupHeaderHeight);
        AgGridSerialization.Add(values, "tabIndex", TabIndex);
        AgGridSerialization.Add(values, "rowBuffer", RowBuffer);
        AgGridSerialization.Add(values, "suppressFocusAfterRefresh", SuppressFocusAfterRefresh);
        AgGridSerialization.Add(values, "suppressChangeDetection", SuppressChangeDetection);
        AgGridSerialization.Add(values, "enableCellExpressions", EnableCellExpressions);
        AgGridSerialization.Add(values, "enableCellSpan", EnableCellSpan);
        AgGridSerialization.Add(values, "valueCache", ValueCache);
        AgGridSerialization.Add(values, "valueCacheNeverExpires", ValueCacheNeverExpires);
        AgGridSerialization.Add(values, "accentedSort", AccentedSort);
        AgGridSerialization.Add(values, "suppressMultiSort", SuppressMultiSort);
        AgGridSerialization.Add(values, "alwaysMultiSort", AlwaysMultiSort);
        AgGridSerialization.Add(values, "multiSortKey", MultiSortKey);
        AgGridSerialization.Add(values, "suppressMaintainUnsortedOrder", SuppressMaintainUnsortedOrder);
        AgGridSerialization.Add(values, "alwaysShowHorizontalScroll", AlwaysShowHorizontalScroll);
        AgGridSerialization.Add(values, "alwaysShowVerticalScroll", AlwaysShowVerticalScroll);
        AgGridSerialization.Add(values, "suppressHorizontalScroll", SuppressHorizontalScroll);
        AgGridSerialization.Add(values, "suppressScrollOnNewData", SuppressScrollOnNewData);
        AgGridSerialization.Add(values, "suppressScrollWhenPopupsAreOpen", SuppressScrollWhenPopupsAreOpen);
        AgGridSerialization.Add(values, "suppressInputClearButton", SuppressInputClearButton);
        AgGridSerialization.Add(values, "enableInputAutoComplete", EnableInputAutoComplete);
        AgGridSerialization.Add(values, "rowClass", RowClass);
        AgGridSerialization.Add(values, "rowStyle", RowStyle);
        AgGridSerialization.Add(values, "cacheOverflowSize", CacheOverflowSize);
        AgGridSerialization.Add(values, "infiniteInitialRowCount", InfiniteInitialRowCount);
        AgGridSerialization.Add(values, "cacheBlockSize", CacheBlockSize);
        AgGridSerialization.Add(values, "maxBlocksInCache", MaxBlocksInCache);
        AgGridSerialization.Add(values, "maxConcurrentDatasourceRequests", MaxConcurrentDatasourceRequests);
        AgGridSerialization.Add(values, "blockLoadDebounceMillis", BlockLoadDebounceMillis);
        AgGridSerialization.Add(values, "suppressCsvExport", SuppressCsvExport);
        AgGridSerialization.Add(values, "defaultCsvExportParams", DefaultCsvExportParams?.ToDictionary());
        AgGridSerialization.Add(values, "autoGenerateColumnDefs", AutoGenerateColumnDefs switch
        {
            { Value: AgGridAutoGenerateColumnDefsOptions autoGenerateOptions } => autoGenerateOptions.ToDictionary(),
            { } autoGenerateValue => autoGenerateValue.Value,
            _ => null,
        });
        if (ColumnTypes is not null)
        {
            values["columnTypes"] = ColumnTypes.ToDictionary(
                columnType => columnType.Key,
                columnType => (object?)((IAgGridColumnDefinition)columnType.Value).ToDictionary());
        }
        AgGridSerialization.Add(values, "defaultColGroupDef", DefaultColumnGroupDefinition?.ToDictionary());
        AgGridSerialization.Add(values, "autoSizeStrategy", AutoSizeStrategy);
        AgGridSerialization.Add(
            values,
            "defaultColDef",
            DefaultColumnDefinition is null
                ? null
                : ((IAgGridColumnDefinition)DefaultColumnDefinition).ToDictionary());
        AgGridSerialization.Add(values, "tooltipShowDelay", TooltipShowDelay);
        AgGridSerialization.Add(values, "domLayout", DomLayout);
        AgGridSerialization.Add(values, "quickFilterText", QuickFilterText);
        AgGridSerialization.Add(values, "overlayLoadingTemplate", OverlayLoadingTemplate);
        AgGridSerialization.Add(values, "overlayNoRowsTemplate", OverlayNoRowsTemplate);
        AgGridSerialization.Add(values, "localeText", LocaleText);
        AgGridSerialization.MergeAdditional(values, AdditionalOptions, nameof(AgGridOptions));
        return values;
    }
}

public sealed class AgGridSelectionOptions
{
    public string Mode { get; set; } = "multiRow";
    public bool? Checkboxes { get; set; }
    public bool? HeaderCheckbox { get; set; }
    public bool? EnableClickSelection { get; set; }
    public AgGridClickSelectionMode? ClickSelectionMode { get; set; }
    public AgGridSelectAllMode? SelectAll { get; set; }
    public AgGridCheckboxLocation? CheckboxLocation { get; set; }
    public bool? HideDisabledCheckboxes { get; set; }
    public bool? CopySelectedRows { get; set; }
    public bool? EnableSelectionWithoutKeys { get; set; }
    public bool? CtrlASelectsRows { get; set; }

    internal Dictionary<string, object?> ToDictionary()
    {
        Dictionary<string, object?> values = new() { ["mode"] = Mode };
        AgGridSerialization.Add(values, "checkboxes", Checkboxes);
        AgGridSerialization.Add(values, "headerCheckbox", HeaderCheckbox);
        if (ClickSelectionMode is not null && EnableClickSelection is not null)
        {
            throw new InvalidOperationException(
                $"{nameof(AgGridSelectionOptions)} cannot set both {nameof(EnableClickSelection)} " +
                $"and {nameof(ClickSelectionMode)}.");
        }
        object? clickSelection = ClickSelectionMode switch
        {
            null => EnableClickSelection,
            AgGridClickSelectionMode.EnableSelection => "enableSelection",
            AgGridClickSelectionMode.EnableDeselection => "enableDeselection",
            _ => throw new ArgumentOutOfRangeException(nameof(ClickSelectionMode), ClickSelectionMode, null),
        };
        AgGridSerialization.Add(values, "enableClickSelection", clickSelection);
        AgGridSerialization.Add(values, "selectAll", SelectAll switch
        {
            null => null,
            AgGridSelectAllMode.All => "all",
            AgGridSelectAllMode.Filtered => "filtered",
            AgGridSelectAllMode.CurrentPage => "currentPage",
            _ => throw new ArgumentOutOfRangeException(nameof(SelectAll), SelectAll, null),
        });
        AgGridSerialization.Add(values, "checkboxLocation", CheckboxLocation switch
        {
            null => null,
            AgGridCheckboxLocation.SelectionColumn => "selectionColumn",
            AgGridCheckboxLocation.AutoGroupColumn => "autoGroupColumn",
            _ => throw new ArgumentOutOfRangeException(nameof(CheckboxLocation), CheckboxLocation, null),
        });
        AgGridSerialization.Add(values, "hideDisabledCheckboxes", HideDisabledCheckboxes);
        AgGridSerialization.Add(values, "copySelectedRows", CopySelectedRows);
        AgGridSerialization.Add(values, "enableSelectionWithoutKeys", EnableSelectionWithoutKeys);
        AgGridSerialization.Add(values, "ctrlASelectsRows", CtrlASelectsRows);
        return values;
    }
}

internal static class AgGridSerialization
{
    internal static void Add(Dictionary<string, object?> target, string name, object? value)
    {
        if (value is not null)
        {
            target[name] = value;
        }
    }

    internal static void MergeAdditional(
        Dictionary<string, object?> target,
        IReadOnlyDictionary<string, object?> additional,
        string owner)
    {
        foreach ((string name, object? value) in additional)
        {
            if (!target.TryAdd(name, value))
            {
                throw new InvalidOperationException(
                    $"{owner}.{nameof(AgGridOptions.AdditionalOptions)} contains '{name}', which is already configured by a typed property.");
            }
        }
    }
}
