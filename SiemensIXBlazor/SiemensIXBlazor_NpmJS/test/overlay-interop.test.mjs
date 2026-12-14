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
import * as dropdown from "../../wwwroot/js/siemens-ix/interops/dropdownInterop.js";
import * as modal from "../../wwwroot/js/siemens-ix/interops/modalInterop.js";

function setup(...ids) {
  const elements = new Map(
    ids.map((id) => [
      id,
      Object.assign(new EventTarget(), {
        id,
        localName: "ix-modal",
        nodeType: 1,
      }),
    ]),
  );
  globalThis.document = { getElementById: (id) => elements.get(id) ?? null };
  return elements;
}

test("dropdown forwards coordinates and replaces or clears object properties", async () => {
  const element = setup("dropdown").get("dropdown");
  element.showAt = async (...args) => {
    element.coordinates = args;
  };
  await dropdown.showAt("dropdown", 10.5, 25);
  assert.deepEqual(element.coordinates, [10.5, 25]);
  const anchor = { x: 1, y: 2 };
  await dropdown.setReference("dropdown", "anchorPosition", anchor);
  assert.equal(element.anchorPosition, anchor);
  await dropdown.setReference("dropdown", "anchorPosition", null);
  assert.equal(element.anchorPosition, undefined);
  await dropdown.setProperty("dropdown", "closeBehavior", false);
  assert.equal(element.closeBehavior, false);
});

test("dropdown replaces cancellation policy and detaches after DOM removal", () => {
  const elements = setup("dropdown");
  const element = elements.get("dropdown");
  const calls = [];
  const caller = {
    invokeMethodAsync: (...args) => {
      calls.push(args);
      return Promise.resolve();
    },
  };
  dropdown.attachEvent(caller, "dropdown", "showChange", "Changed", true);
  const blocked = new CustomEvent("showChange", {
    detail: true,
    cancelable: true,
  });
  assert.equal(element.dispatchEvent(blocked), false);
  dropdown.attachEvent(caller, "dropdown", "showChange", "Changed", false);
  assert.equal(
    element.dispatchEvent(
      new CustomEvent("showChange", { detail: false, cancelable: true }),
    ),
    true,
  );
  elements.delete("dropdown");
  dropdown.detachEvents("dropdown");
  element.dispatchEvent(new CustomEvent("showChange", { detail: true }));
  assert.deepEqual(calls, [
    ["Changed", true],
    ["Changed", false],
  ]);
});

test("modal instances route vetoes and results by id and suppress duplicate completion", async () => {
  const elements = setup("a", "b");
  const a = elements.get("a"),
    b = elements.get("b");
  const calls = [];
  const caller = {
    invokeMethodAsync: async (...args) => {
      calls.push(args);
      return args[1] === "b";
    },
  };
  await modal.attach("a", caller);
  await modal.attach("b", caller);
  assert.equal(await a.beforeDismiss("blocked"), false);
  assert.equal(await b.beforeDismiss("allowed"), true);
  b.dispatchEvent(new CustomEvent("dialogClose", { detail: 42 }));
  b.dispatchEvent(new CustomEvent("dialogDismiss", { detail: 43 }));
  a.dispatchEvent(new CustomEvent("dialogDismiss", { detail: "a" }));
  assert.deepEqual(calls, [
    ["BeforeDismiss", "a", "blocked"],
    ["BeforeDismiss", "b", "allowed"],
    ["DialogClose", "b", 42],
    ["DialogDismiss", "a", "a"],
  ]);
  modal.detach("a");
  modal.detach("b");
});

test("modal detach works after DOM removal and invalidates pending beforeDismiss", async () => {
  const elements = setup("a");
  const a = elements.get("a");
  let resolve;
  const calls = [];
  await modal.attach("a", {
    invokeMethodAsync: (...args) => {
      calls.push(args);
      return new Promise((r) => {
        resolve = r;
      });
    },
  });
  const pending = a.beforeDismiss("reason");
  elements.delete("a");
  modal.detach("a");
  resolve(true);
  assert.equal(await pending, false);
  assert.equal(a.beforeDismiss, undefined);
  a.dispatchEvent(new CustomEvent("dialogDismiss", { detail: "late" }));
  assert.equal(calls.length, 1);
});
