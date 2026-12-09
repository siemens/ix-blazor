// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
// -----------------------------------------------------------------------

import assert from "node:assert/strict";
import test from "node:test";
import { toggleSystemTheme } from "../src/themeInterop.js";

test("system theme selection follows the OS schema and can be frozen to the current mode", () => {
  const calls = [];
  const themeSwitcher = {
    getMode: () => "dark",
    setColorSchema: (schema) => calls.push(schema),
  };

  toggleSystemTheme(themeSwitcher, true);
  toggleSystemTheme(themeSwitcher, false);

  assert.deepEqual(calls, ["system", "dark"]);
});
