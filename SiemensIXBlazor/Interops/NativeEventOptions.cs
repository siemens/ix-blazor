// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using System.Text.Json.Serialization;

namespace SiemensIXBlazor.Interops;

public sealed class NativeEventOptions
{
    [JsonPropertyName("hostOnly")]
    public bool HostOnly { get; init; }

    [JsonPropertyName("ownedByHost")]
    public bool OwnedByHost { get; init; }

    [JsonPropertyName("preventDefault")]
    public bool PreventDefault { get; init; }

    [JsonPropertyName("ignoreCanceled")]
    public bool IgnoreCanceled { get; init; }
}
