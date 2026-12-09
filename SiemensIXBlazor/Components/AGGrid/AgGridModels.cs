// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using System.Text.Json.Serialization;

namespace SiemensIXBlazor.Components.AGGrid;

public sealed record AgGridRowNode<TData>(
    [property: JsonPropertyName("id")] string? Id,
    [property: JsonPropertyName("rowIndex")] int? RowIndex,
    [property: JsonPropertyName("rowPinned")] string? RowPinned,
    [property: JsonPropertyName("data")] TData? Data,
    [property: JsonPropertyName("selected")] bool? Selected,
    [property: JsonPropertyName("expanded")] bool? Expanded);

public sealed record AgGridCellPosition(
    [property: JsonPropertyName("rowIndex")] int RowIndex,
    [property: JsonPropertyName("columnId")] string ColumnId,
    [property: JsonPropertyName("rowPinned")] string? RowPinned = null);

public sealed record AgGridVerticalPixelRange(
    [property: JsonPropertyName("top")] int Top,
    [property: JsonPropertyName("bottom")] int Bottom);

public sealed record AgGridHorizontalPixelRange(
    [property: JsonPropertyName("left")] int Left,
    [property: JsonPropertyName("right")] int Right);

public sealed record AgGridRowPosition(
    [property: JsonPropertyName("rowIndex")] int RowIndex,
    [property: JsonPropertyName("rowPinned")] string? RowPinned = null);

public sealed record AgGridGetCellValueParameters(
    int DisplayedRowIndex,
    string ColumnKey,
    bool? UseFormatter = null,
    AgGridCellValueSource? From = null,
    bool? TransformValues = null)
{
    internal Dictionary<string, object?> ToDictionary()
    {
        Dictionary<string, object?> values = [];
        AgGridSerialization.Add(values, "useFormatter", UseFormatter);
        AgGridSerialization.Add(values, "from", From switch
        {
            null => null,
            AgGridCellValueSource.Edit => "edit",
            AgGridCellValueSource.Batch => "batch",
            AgGridCellValueSource.Data => "data",
            _ => throw new ArgumentOutOfRangeException(nameof(From), From, null),
        });
        AgGridSerialization.Add(values, "transformValues", TransformValues);
        return values;
    }
}

public sealed record AgGridColumnState(
    [property: JsonPropertyName("colId")] string ColId,
    [property: JsonPropertyName("hide")] bool? Hide = null,
    [property: JsonPropertyName("width")] int? Width = null,
    [property: JsonPropertyName("flex")] int? Flex = null,
    [property: JsonPropertyName("sort")] string? Sort = null,
    [property: JsonPropertyName("sortType")] string? SortType = null,
    [property: JsonPropertyName("sortIndex")] int? SortIndex = null,
    [property: JsonPropertyName("aggFunc")] object? AggFunc = null,
    [property: JsonPropertyName("pivot")] bool? Pivot = null,
    [property: JsonPropertyName("pivotIndex")] int? PivotIndex = null,
    [property: JsonPropertyName("pinned")] object? Pinned = null,
    [property: JsonPropertyName("rowGroup")] bool? RowGroup = null,
    [property: JsonPropertyName("rowGroupIndex")] int? RowGroupIndex = null);

public sealed record AgGridColumnStateDefaults(
    [property: JsonPropertyName("hide")] bool? Hide = null,
    [property: JsonPropertyName("width")] int? Width = null,
    [property: JsonPropertyName("flex")] int? Flex = null,
    [property: JsonPropertyName("sort")] string? Sort = null,
    [property: JsonPropertyName("sortType")] string? SortType = null,
    [property: JsonPropertyName("sortIndex")] int? SortIndex = null,
    [property: JsonPropertyName("aggFunc")] object? AggFunc = null,
    [property: JsonPropertyName("pivot")] bool? Pivot = null,
    [property: JsonPropertyName("pivotIndex")] int? PivotIndex = null,
    [property: JsonPropertyName("pinned")] object? Pinned = null,
    [property: JsonPropertyName("rowGroup")] bool? RowGroup = null,
    [property: JsonPropertyName("rowGroupIndex")] int? RowGroupIndex = null);

public sealed record AgGridApplyColumnStateParameters(
    [property: JsonPropertyName("state")] IReadOnlyList<AgGridColumnState>? State = null,
    [property: JsonPropertyName("applyOrder")] bool? ApplyOrder = null,
    [property: JsonPropertyName("defaultState")] AgGridColumnStateDefaults? DefaultState = null);

public sealed record AgGridStartEditingCellParameters(
    [property: JsonPropertyName("rowIndex")] int RowIndex,
    [property: JsonPropertyName("colKey")] string ColumnKey,
    [property: JsonPropertyName("rowPinned")] string? RowPinned = null,
    [property: JsonPropertyName("key")] string? Key = null);

public sealed record AgGridColumnWidthLimit(
    [property: JsonPropertyName("colId")] string ColId,
    [property: JsonPropertyName("minWidth")] int? MinWidth = null,
    [property: JsonPropertyName("maxWidth")] int? MaxWidth = null);

public sealed record AgGridColumnGroupState(
    [property: JsonPropertyName("groupId")] string GroupId,
    [property: JsonPropertyName("open")] bool Open);

public sealed record AgGridColumnWidth(
    [property: JsonPropertyName("key")] string Key,
    [property: JsonPropertyName("newWidth")] int NewWidth);

public sealed record AgGridSizeToFitColumnLimit(
    [property: JsonPropertyName("key")] string Key,
    [property: JsonPropertyName("minWidth")] int? MinWidth = null,
    [property: JsonPropertyName("maxWidth")] int? MaxWidth = null);

public sealed class AgGridAutoGenerateColumnDefsOptions
{
    public AgGridObjectValuesHandling? ObjectValues { get; set; }
    public AgGridArrayValuesHandling? ArrayValues { get; set; }
    public AgGridNullishValuesHandling? NullishValues { get; set; }

    internal Dictionary<string, object?> ToDictionary()
    {
        Dictionary<string, object?> values = [];
        AgGridSerialization.Add(values, "objectValues", ObjectValues switch
        {
            null => null,
            AgGridObjectValuesHandling.Group => "group",
            AgGridObjectValuesHandling.Flatten => "flatten",
            AgGridObjectValuesHandling.Skip => "skip",
            _ => throw new ArgumentOutOfRangeException(nameof(ObjectValues), ObjectValues, null),
        });
        AgGridSerialization.Add(values, "arrayValues", ArrayValues switch
        {
            null => null,
            AgGridArrayValuesHandling.Primitives => "primitives",
            AgGridArrayValuesHandling.Include => "include",
            AgGridArrayValuesHandling.Skip => "skip",
            _ => throw new ArgumentOutOfRangeException(nameof(ArrayValues), ArrayValues, null),
        });
        AgGridSerialization.Add(values, "nullishValues", NullishValues switch
        {
            null => null,
            AgGridNullishValuesHandling.Include => "include",
            AgGridNullishValuesHandling.Skip => "skip",
            _ => throw new ArgumentOutOfRangeException(nameof(NullishValues), NullishValues, null),
        });
        return values;
    }
}

public readonly record struct AgGridAutoGenerateColumnDefs
{
    private readonly object _value;

    private AgGridAutoGenerateColumnDefs(object value)
    {
        _value = value;
    }

    public static implicit operator AgGridAutoGenerateColumnDefs(bool enabled) => new(enabled);

    public static implicit operator AgGridAutoGenerateColumnDefs(AgGridAutoGenerateColumnDefsOptions options) =>
        new(options);

    internal object Value => _value;
}

public readonly record struct AgGridCellDataType
{
    private readonly object _value;

    private AgGridCellDataType(object value)
    {
        _value = value;
    }

    public static implicit operator AgGridCellDataType(bool infer) => new(infer);
    public static implicit operator AgGridCellDataType(string dataType) => new(dataType);

    internal object Value => _value;
}

public enum AgGridObjectValuesHandling
{
    Group,
    Flatten,
    Skip,
}

public enum AgGridArrayValuesHandling
{
    Primitives,
    Include,
    Skip,
}

public enum AgGridNullishValuesHandling
{
    Include,
    Skip,
}

public enum AgGridPaginationPanelType
{
    PageSize,
    RowSummary,
    PageSummary,
    PageNumbers,
}

public sealed record AgGridPaginationPageSizeSelector
{
    private readonly object _value;

    private AgGridPaginationPageSizeSelector(object value)
    {
        _value = value;
    }

    public static AgGridPaginationPageSizeSelector Enabled(bool enabled) => new(enabled);

    public static AgGridPaginationPageSizeSelector PageSizes(IReadOnlyList<int> pageSizes)
    {
        ArgumentNullException.ThrowIfNull(pageSizes);
        return new(pageSizes);
    }

    internal object Value => _value;
}

public enum AgGridClickSelectionMode
{
    EnableSelection,
    EnableDeselection,
}

public enum AgGridSelectAllMode
{
    All,
    Filtered,
    CurrentPage,
}

public enum AgGridCheckboxLocation
{
    SelectionColumn,
    AutoGroupColumn,
}

public enum AgGridCsvExportedRows
{
    All,
    FilteredAndSorted,
}

public enum AgGridCellValueSource
{
    Edit,
    Batch,
    Data,
}

public enum AgGridTooltipTrigger
{
    Hover,
    Focus,
}

public enum AgGridTooltipShowMode
{
    Standard,
    WhenTruncated,
}

public enum AgGridOverlayType
{
    Loading,
    NoRows,
    NoMatchingRows,
    Exporting,
    FileInput,
}

public sealed record AgGridPaginationPanel(
    AgGridPaginationPanelType Type,
    bool? SuppressPageInput = null,
    int? PaginationPageSize = null,
    AgGridPaginationPageSizeSelector? PaginationPageSizeSelector = null)
{
    internal object ToValue()
    {
        string type = Type switch
        {
            AgGridPaginationPanelType.PageSize => "pageSize",
            AgGridPaginationPanelType.RowSummary => "rowSummary",
            AgGridPaginationPanelType.PageSummary => "pageSummary",
            AgGridPaginationPanelType.PageNumbers => "pageNumbers",
            _ => throw new ArgumentOutOfRangeException(nameof(Type), Type, null),
        };

        if (SuppressPageInput is null && PaginationPageSize is null && PaginationPageSizeSelector is null)
        {
            return type;
        }

        Dictionary<string, object?> values = new() { ["type"] = type };
        AgGridSerialization.Add(values, "suppressPageInput", SuppressPageInput);
        AgGridSerialization.Add(values, "paginationPageSize", PaginationPageSize);
        AgGridSerialization.Add(values, "paginationPageSizeSelector", PaginationPageSizeSelector?.Value);
        return values;
    }
}

public sealed class AgGridCsvExportParameters
{
    public bool? AllColumns { get; set; }
    public IReadOnlyList<string>? ColumnKeys { get; set; }
    public string? FileName { get; set; }
    public AgGridCsvExportedRows? ExportedRows { get; set; }
    public IReadOnlyList<AgGridRowPosition>? RowPositions { get; set; }
    public bool? OnlySelected { get; set; }
    public bool? OnlySelectedAllPages { get; set; }
    public bool? SkipColumnGroupHeaders { get; set; }
    public bool? SkipColumnHeaders { get; set; }
    public bool? SkipRowGroups { get; set; }
    public bool? SkipPinnedTop { get; set; }
    public bool? SkipPinnedBottom { get; set; }
    public bool? SkipPinnedRowDuplicates { get; set; }
    public AgGridCellValueSource? ValueFrom { get; set; }
    public bool? TransformValues { get; set; }
    public bool? ExportRowNumbers { get; set; }
    public string? ColumnSeparator { get; set; }
    public bool? SuppressQuotes { get; set; }
    public object? PrependContent { get; set; }
    public object? AppendContent { get; set; }

    internal Dictionary<string, object?> ToDictionary()
    {
        Dictionary<string, object?> values = [];
        AgGridSerialization.Add(values, "allColumns", AllColumns);
        AgGridSerialization.Add(values, "columnKeys", ColumnKeys);
        AgGridSerialization.Add(values, "fileName", FileName);
        AgGridSerialization.Add(values, "exportedRows", ExportedRows switch
        {
            null => null,
            AgGridCsvExportedRows.All => "all",
            AgGridCsvExportedRows.FilteredAndSorted => "filteredAndSorted",
            _ => throw new ArgumentOutOfRangeException(nameof(ExportedRows), ExportedRows, null),
        });
        AgGridSerialization.Add(values, "rowPositions", RowPositions);
        AgGridSerialization.Add(values, "onlySelected", OnlySelected);
        AgGridSerialization.Add(values, "onlySelectedAllPages", OnlySelectedAllPages);
        AgGridSerialization.Add(values, "skipColumnGroupHeaders", SkipColumnGroupHeaders);
        AgGridSerialization.Add(values, "skipColumnHeaders", SkipColumnHeaders);
        AgGridSerialization.Add(values, "skipRowGroups", SkipRowGroups);
        AgGridSerialization.Add(values, "skipPinnedTop", SkipPinnedTop);
        AgGridSerialization.Add(values, "skipPinnedBottom", SkipPinnedBottom);
        AgGridSerialization.Add(values, "skipPinnedRowDuplicates", SkipPinnedRowDuplicates);
        AgGridSerialization.Add(values, "valueFrom", ValueFrom switch
        {
            null => null,
            AgGridCellValueSource.Edit => "edit",
            AgGridCellValueSource.Batch => "batch",
            AgGridCellValueSource.Data => "data",
            _ => throw new ArgumentOutOfRangeException(nameof(ValueFrom), ValueFrom, null),
        });
        AgGridSerialization.Add(values, "transformValues", TransformValues);
        AgGridSerialization.Add(values, "exportRowNumbers", ExportRowNumbers);
        AgGridSerialization.Add(values, "columnSeparator", ColumnSeparator);
        AgGridSerialization.Add(values, "suppressQuotes", SuppressQuotes);
        AgGridSerialization.Add(values, "prependContent", PrependContent);
        AgGridSerialization.Add(values, "appendContent", AppendContent);
        return values;
    }
}

public sealed class AgGridSizeColumnsToFitParameters
{
    public int? DefaultMinWidth { get; set; }
    public int? DefaultMaxWidth { get; set; }
    public IReadOnlyList<AgGridSizeToFitColumnLimit>? ColumnLimits { get; set; }

    internal Dictionary<string, object?> ToDictionary()
    {
        Dictionary<string, object?> values = [];
        AgGridSerialization.Add(values, "defaultMinWidth", DefaultMinWidth);
        AgGridSerialization.Add(values, "defaultMaxWidth", DefaultMaxWidth);
        AgGridSerialization.Add(values, "columnLimits", ColumnLimits);
        return values;
    }
}

public sealed class AgGridAutoSizeColumnsParameters
{
    public bool? SkipHeader { get; set; }
    public int? DefaultMinWidth { get; set; }
    public int? DefaultMaxWidth { get; set; }
    public IReadOnlyList<string>? ColumnIds { get; set; }
    public IReadOnlyList<AgGridColumnWidthLimit>? ColumnLimits { get; set; }
    public bool? ScaleUpToFitGridWidth { get; set; }

    internal Dictionary<string, object?> ToDictionary()
    {
        Dictionary<string, object?> values = [];
        AgGridSerialization.Add(values, "skipHeader", SkipHeader);
        AgGridSerialization.Add(values, "defaultMinWidth", DefaultMinWidth);
        AgGridSerialization.Add(values, "defaultMaxWidth", DefaultMaxWidth);
        AgGridSerialization.Add(values, "colIds", ColumnIds);
        AgGridSerialization.Add(values, "columnLimits", ColumnLimits);
        AgGridSerialization.Add(values, "scaleUpToFitGridWidth", ScaleUpToFitGridWidth);
        return values;
    }
}

public sealed class AgGridDefaultColumnGroupDefinition
{
    public string? HeaderName { get; set; }
    public string? HeaderTooltip { get; set; }
    public object? HeaderClass { get; set; }
    public object? HeaderStyle { get; set; }
    public bool? OpenByDefault { get; set; }
    public bool? MarryChildren { get; set; }
    public bool? SuppressStickyLabel { get; set; }
    public bool? SuppressHeaderContextMenu { get; set; }
    public bool? SuppressHeaderMenuButton { get; set; }
    public string? HeaderGroupComponent { get; set; }
    public object? HeaderGroupComponentParams { get; set; }
    public Dictionary<string, object?> AdditionalOptions { get; } = [];

    internal Dictionary<string, object?> ToDictionary()
    {
        Dictionary<string, object?> values = [];
        AgGridSerialization.Add(values, "headerName", HeaderName);
        AgGridSerialization.Add(values, "headerTooltip", HeaderTooltip);
        AgGridSerialization.Add(values, "headerClass", HeaderClass);
        AgGridSerialization.Add(values, "headerStyle", HeaderStyle);
        AgGridSerialization.Add(values, "openByDefault", OpenByDefault);
        AgGridSerialization.Add(values, "marryChildren", MarryChildren);
        AgGridSerialization.Add(values, "suppressStickyLabel", SuppressStickyLabel);
        AgGridSerialization.Add(values, "suppressHeaderContextMenu", SuppressHeaderContextMenu);
        AgGridSerialization.Add(values, "suppressHeaderMenuButton", SuppressHeaderMenuButton);
        AgGridSerialization.Add(values, "headerGroupComponent", HeaderGroupComponent);
        AgGridSerialization.Add(values, "headerGroupComponentParams", HeaderGroupComponentParams);
        AgGridSerialization.MergeAdditional(values, AdditionalOptions, nameof(AgGridDefaultColumnGroupDefinition));
        return values;
    }
}

public sealed record AgGridAutoSizeStrategy(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("defaultMinWidth")] int? DefaultMinWidth = null,
    [property: JsonPropertyName("defaultMaxWidth")] int? DefaultMaxWidth = null,
    [property: JsonPropertyName("width")] int? Width = null,
    [property: JsonPropertyName("skipHeader")] bool? SkipHeader = null,
    [property: JsonPropertyName("colIds")] IReadOnlyList<string>? ColumnIds = null,
    [property: JsonPropertyName("columnLimits")] IReadOnlyList<AgGridColumnWidthLimit>? ColumnLimits = null,
    [property: JsonPropertyName("scaleUpToFitGridWidth")] bool? ScaleUpToFitGridWidth = null,
    [property: JsonPropertyName("continuous")] bool? Continuous = null,
    [property: JsonPropertyName("applyToUiActions")] bool? ApplyToUiActions = null);
