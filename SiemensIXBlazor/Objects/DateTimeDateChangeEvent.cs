// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

namespace SiemensIXBlazor.Objects;

public class DateTimeDateChangeEvent
{
    public string? Value { get; set; }
    public string? From { get; set; }
    public string? To { get; set; }
        public string? IsoFrom { get; set; }
        public string? IsoTo { get; set; }
        public string? IsoTime { get; set; }
}
