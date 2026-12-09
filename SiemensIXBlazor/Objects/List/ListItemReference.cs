// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using System.Text.Json.Serialization;

namespace SiemensIXBlazor.Objects.List;

public sealed class ListItemReference
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }
    [JsonPropertyName("tagName")]
    public string? TagName { get; set; }
}
