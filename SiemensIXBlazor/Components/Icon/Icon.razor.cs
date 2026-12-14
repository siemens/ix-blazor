// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using Microsoft.AspNetCore.Components;
using SiemensIXBlazor.Enums.Icon;

namespace SiemensIXBlazor.Components;

public partial class Icon
{
    [CascadingParameter(Name = "IXTooltipTitleIconSlot")]
    private string? TooltipSlot { get; set; }
    [Parameter]
    public string? Id { get; set; }
    [Parameter]
    public string? Name { get; set; }
    [Parameter]
    public IconSize Size { get; set; } = IconSize.Size20;
    [Parameter]
    public string? Color { get; set; }
    [Parameter]
    public bool LazyLoading { get; set; }
}
