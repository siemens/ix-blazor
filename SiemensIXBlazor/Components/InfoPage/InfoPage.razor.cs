// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using Microsoft.AspNetCore.Components;

namespace SiemensIXBlazor.Components;

public partial class InfoPage
{
    [Parameter, EditorRequired]
    public string TitleText { get; set; } = string.Empty;
    [Parameter]
    public string? Description { get; set; }
    [Parameter]
    public string? Icon { get; set; }
    [Parameter]
    public string? IconColor { get; set; }
    [Parameter]
    public RenderFragment? ImageContent { get; set; }
    [Parameter]
    public RenderFragment? ActionsContent { get; set; }
}
