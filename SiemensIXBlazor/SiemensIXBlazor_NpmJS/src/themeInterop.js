// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
// -----------------------------------------------------------------------

export function toggleSystemTheme(themeSwitcher, useSystemTheme) {
    const colorSchema = useSystemTheme ? "system" : themeSwitcher.getMode();
    themeSwitcher.setColorSchema(colorSchema);
}
