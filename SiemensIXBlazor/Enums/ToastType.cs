// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using System.Runtime.Serialization;

namespace SiemensIXBlazor.Enums
{
    public enum ToastType
    {
        [EnumMember(Value = "base")]
        Base,
        [EnumMember(Value = "danger")]
        Danger,
        [EnumMember(Value = "warning")]
        Warning,
        [EnumMember(Value = "caution")]
        Caution,
        [EnumMember(Value = "information")]
        Information,
        [EnumMember(Value = "critical")]
        Critical,
        [EnumMember(Value = "success")]
        Success,
        [EnumMember(Value = "error")]
        Error
    }
}
