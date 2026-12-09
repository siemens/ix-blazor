// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using Microsoft.AspNetCore.Components;
using SiemensIXBlazor.Enums.Breadcrumb;

namespace SiemensIXBlazor.Components
{
    public partial class BreadcrumbItem
    {
        [Parameter, EditorRequired]
        public string BreadcrumbKey { get; set; } = string.Empty;
        [Parameter]
        public string? Icon { get; set; }
        [Parameter]
        public string? Label { get; set; }
        [Parameter]
        public string? Href { get; set; }
        [Parameter]
        public BreadcrumbTarget Target { get; set; } = BreadcrumbTarget._self;
        [Parameter]
        public string? Rel { get; set; }
        [Parameter]
        public RenderFragment? ChildContent { get; set; }
    }
}
