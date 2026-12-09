// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using SiemensIXBlazor.Enums.List;

namespace SiemensIXBlazor.Components;

internal sealed record ListDefaults(
    ListItemVariant? Variant, bool? Active, bool? Disabled, bool? Checkbox,
    bool? ActionOnHover, ListItemActionSlotAlignment? ActionSlotAlignment, bool Divider);
