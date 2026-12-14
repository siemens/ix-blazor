// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

import assert from "node:assert/strict";
import test from "node:test";
import * as interop from "../../wwwroot/js/siemens-ix/interops/baseJsInterop.js";

function host(localName) {
  const element = Object.assign(new EventTarget(), {
    id: "navigation",
    localName,
    nodeType: 1,
  });
  globalThis.document = {
    getElementById: (id) => (id === element.id ? element : null),
  };
  const calls = [];
  const caller = {
    invokeMethodAsync: (...args) => {
      calls.push(args);
      return Promise.resolve();
    },
  };
  return { element, caller, calls };
}

test("Breadcrumb forwards nextClick's native UI event and typed item", () => {
  const { element, caller, calls } = host("ix-breadcrumb");
  const listener = interop.listenEvent(
    caller,
    element.id,
    "nextClick",
    "Next",
    true,
    { hostOnly: true },
  );
  try {
    const event = Object.assign(new Event("click"), {
      clientX: 12,
      clientY: 20,
      button: 0,
    });
    const item = { breadcrumbKey: "next", label: "Next page" };
    element.dispatchEvent(
      new CustomEvent("nextClick", { detail: { event, item } }),
    );
    assert.equal(calls.length, 1);
    assert.equal(calls[0][0], "Next");
    assert.deepEqual(calls[0][1].item, item);
    assert.equal(calls[0][1].event.type, "click");
    assert.equal(calls[0][1].event.clientX, 12);
  } finally {
    interop.removeEventListener(listener);
  }
});

test("Breadcrumb and Pagination collection values remain native arrays", async () => {
  const { element } = host("ix-breadcrumb");
  await interop.setElementProperty(element.id, "nextItems", [
    { breadcrumbKey: "next", label: "Next" },
  ]);
  assert.equal(element.nextItems[0].breadcrumbKey, "next");
  await interop.setElementProperty(element.id, "nextItems", []);
  assert.deepEqual(element.nextItems, []);
  await interop.setElementProperty(
    element.id,
    "itemCountOptions",
    [10, 15, 20],
  );
  assert.deepEqual(element.itemCountOptions, [10, 15, 20]);
});

test("Group and Pagination notifications respect native cancellation", async () => {
  const { element, caller, calls } = host("ix-group");
  const listeners = [
    "expandedChanged",
    "selectGroup",
    "selectItem",
    "pageSelected",
  ].map((name) =>
    interop.listenEvent(caller, element.id, name, name, true, {
      hostOnly: true,
      ignoreCanceled: true,
    }),
  );
  try {
    element.addEventListener("expandedChanged", (event) =>
      event.preventDefault(),
    );
    element.addEventListener("pageSelected", (event) => event.preventDefault());
    element.dispatchEvent(
      new CustomEvent("expandedChanged", { detail: true, cancelable: true }),
    );
    element.dispatchEvent(
      new CustomEvent("selectGroup", { detail: false, cancelable: true }),
    );
    element.dispatchEvent(
      new CustomEvent("selectItem", { detail: 2, cancelable: true }),
    );
    element.dispatchEvent(
      new CustomEvent("pageSelected", { detail: 3, cancelable: true }),
    );
    await new Promise((resolve) => setTimeout(resolve, 20));
    assert.deepEqual(calls, [
      ["selectGroup", false],
      ["selectItem", 2],
    ]);
  } finally {
    listeners.forEach(interop.removeEventListener);
  }
});
