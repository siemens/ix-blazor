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
import { createEChartsInterop } from "../src/echartsInterop.js";

function createHarness({ setOption = () => {} } = {}) {
  const calls = [];
  let disposed = false;
  const chart = {
    setOption,
    isDisposed: () => disposed,
    dispose: () => {
      calls.push("chart.dispose");
      disposed = true;
    },
    resize: () => calls.push("chart.resize"),
  };
  const interop = createEChartsInterop({
    window: {
      addEventListener: (...args) =>
        calls.push(["window.addEventListener", ...args]),
      removeEventListener: (...args) =>
        calls.push(["window.removeEventListener", ...args]),
    },
    getElementOrThrow: (id) => ({ id }),
    loadECharts: async () => ({
      init: (...args) => {
        calls.push(["echarts.init", ...args]);
        return chart;
      },
    }),
    registerTheme: () => calls.push("registerTheme"),
    resolveEChartThemeName: () => "light",
    themeSwitcher: {
      themeChanged: {
        on: () => ({ dispose: () => calls.push("theme.dispose") }),
      },
    },
  });

  return { calls, chart, interop };
}

test("ECharts initialization disposes its chart and rethrows setOption errors", async () => {
  const failure = new Error("invalid chart options");
  const { calls, chart, interop } = createHarness({
    setOption: () => {
      throw failure;
    },
  });

  await assert.rejects(
    interop.initializeChart("chart", "{}"),
    (error) => error === failure,
  );

  assert.equal(chart.isDisposed(), true);
  assert.deepEqual(
    calls.filter((call) => call === "chart.dispose"),
    ["chart.dispose"],
  );
  assert.doesNotThrow(() => interop.disposeChart("chart"));
});

test("ECharts successful initialization registers and disposes its chart", async () => {
  const { calls, interop } = createHarness();

  await interop.initializeChart("chart", '{"title":{"text":"Ready"}}');
  interop.disposeChart("chart");

  assert.deepEqual(
    calls.map((call) => (Array.isArray(call) ? call[0] : call)),
    [
      "registerTheme",
      "echarts.init",
      "window.addEventListener",
      "theme.dispose",
      "window.removeEventListener",
      "chart.dispose",
    ],
  );
});
