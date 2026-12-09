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
import * as interop from "../../wwwroot/js/siemens-ix/interops/baseJsInterop.js";
import {
  createEventForwarder,
  projectEventDetail,
} from "../../wwwroot/js/siemens-ix/interops/eventUtils.js";

function createHost(id = "host", localName = "ix-input") {
  const element = Object.assign(new EventTarget(), {
    id,
    localName,
    nodeType: 1,
  });
  const elements = new Map([[id, element]]);
  globalThis.document = { getElementById: (key) => elements.get(key) ?? null };
  const calls = [];
  const caller = {
    invokeMethodAsync: (...args) => {
      calls.push(args);
      return Promise.resolve();
    },
  };
  return { element, elements, calls, caller };
}

const flush = () => new Promise((resolve) => setTimeout(resolve, 10));

const validity = {
  badInput: false,
  customError: false,
  patternMismatch: false,
  rangeOverflow: false,
  rangeUnderflow: false,
  stepMismatch: false,
  tooLong: false,
  tooShort: false,
  typeMismatch: false,
  valid: false,
  valueMissing: true,
};

function nativeValidity() {
  return Object.create(
    Object.fromEntries(
      Object.entries(validity).map(([key, value]) => [key, value]),
    ),
  );
}

test("all native method paths forward arguments, preserve this, and await results", async () => {
  const { element } = createHost();
  const calls = [];
  element.showAt = async function (...args) {
    await Promise.resolve();
    assert.equal(this, element);
    calls.push(args);
    return args;
  };
  assert.deepEqual(
    await interop.invokeElementMethod(element.id, "showAt", 10, 20),
    [10, 20],
  );
  assert.deepEqual(
    await interop.invokeMethod(element.id, "showAt", false, null, [1, 2]),
    [false, null, [1, 2]],
  );
  assert.equal(
    await interop.invokeVoidMethod(element.id, "showAt", 30, 40),
    undefined,
  );
  assert.deepEqual(calls, [
    [10, 20],
    [false, null, [1, 2]],
    [30, 40],
  ]);
});

test("native object results are returned by identity for Blazor reference marshalling", async () => {
  const { element } = createHost();
  const nativeInput = { focus() {}, nodeType: 1, localName: "input" };
  element.getNativeInputElement = async () => nativeInput;
  assert.equal(
    await interop.invokeElementMethod(element.id, "getNativeInputElement"),
    nativeInput,
  );
  assert.equal(
    await interop.invokeMethod(element.id, "getNativeInputElement"),
    nativeInput,
  );
});

test("missing methods, missing elements and native rejections remain errors", async () => {
  const { element } = createHost();
  element.fail = async () => {
    throw new Error("native failure");
  };
  await assert.rejects(
    interop.invokeElementMethod(element.id, "missing"),
    /Method missing not found/,
  );
  await assert.rejects(
    interop.invokeMethod("missing", "showAt"),
    /Element with ID missing not found/,
  );
  await assert.rejects(
    interop.invokeVoidMethod(element.id, "fail"),
    /native failure/,
  );
});

test("properties preserve false, zero, empty strings, null and explicit undefined", async () => {
  const { element } = createHost();
  const ref = { nodeType: 1, id: "anchor", localName: "button" };
  for (const value of [ref, [ref], "#anchor", false, 0, "", null]) {
    await interop.setElementProperty(element.id, "anchor", value);
    assert.equal(element.anchor, value);
  }
  await interop.clearElementProperty(element.id, "anchor");
  assert.equal(element.anchor, undefined);
  assert.equal(Object.hasOwn(element, "anchor"), true);
});

test("method and property access waits for Stencil readiness when available", async () => {
  const { element } = createHost();
  let ready;
  element.componentOnReady = () =>
    new Promise((resolve) => {
      ready = resolve;
    });
  const assignment = interop.setElementProperty(element.id, "value", false);
  assert.equal(element.value, undefined);
  ready();
  await assignment;
  assert.equal(element.value, false);
});

test("a replaced element is not mutated after awaiting readiness", async () => {
  const { element, elements } = createHost();
  let ready;
  element.componentOnReady = () =>
    new Promise((resolve) => {
      ready = resolve;
    });
  const assignment = interop.setElementProperty(element.id, "value", 3);
  elements.set(element.id, new EventTarget());
  ready();
  await assert.rejects(assignment, /changed while awaiting readiness/);
  assert.equal(element.value, undefined);
});

test("validity getter and native validity events project non-enumerable fields", async () => {
  const { element, calls, caller } = createHost();
  element.getValidityState = async () => nativeValidity();
  assert.deepEqual(
    await interop.invokeMethod(element.id, "getValidityState"),
    validity,
  );
  const listener = interop.listenEvent(
    caller,
    element.id,
    "validityStateChange",
    "Changed",
  );
  element.dispatchEvent(
    new CustomEvent("validityStateChange", { detail: nativeValidity() }),
  );
  assert.deepEqual(calls, [["Changed", validity]]);
  interop.removeEventListener(listener);
  assert.deepEqual(
    projectEventDetail({ ...validity, invalidReason: "required" }),
    { ...validity, invalidReason: "required" },
  );
  assert.deepEqual(
    projectEventDetail({ patternMismatch: true, invalidReason: "format" }),
    { patternMismatch: true, invalidReason: "format" },
  );
});

test("native mouse and keyboard details and DOM identity survive projection", () => {
  const { element } = createHost("tab", "ix-tab-item");
  element.tabKey = "first";
  const nativeEvent = new Event("keydown", { cancelable: true });
  Object.assign(nativeEvent, { key: "Delete", code: "Delete", ctrlKey: true });
  Object.defineProperty(nativeEvent, "target", { value: element });
  const detail = projectEventDetail({ tabKey: "first", nativeEvent });
  assert.equal(detail.tabKey, "first");
  assert.equal(detail.nativeEvent.key, "Delete");
  assert.equal(detail.nativeEvent.ctrlKey, true);
  assert.deepEqual(detail.nativeEvent.target, {
    id: "tab",
    tagName: "ix-tab-item",
    tabKey: "first",
  });
  const mouse = Object.assign(new Event("click"), {
    clientX: 12,
    clientY: 34,
    button: 0,
  });
  assert.equal(projectEventDetail(mouse).clientX, 12);
  const cyclic = { element };
  cyclic.self = cyclic;
  assert.doesNotThrow(() => JSON.stringify(projectEventDetail(cyclic)));
  assert.deepEqual(projectEventDetail(["x", false, null, 0]), [
    "x",
    false,
    null,
    0,
  ]);
});

test("default notifications do not cancel; opt-in cancellation is synchronous", () => {
  const { element, caller, calls } = createHost();
  let listener = interop.listenEvent(caller, element.id, "change", "Changed");
  assert.equal(
    element.dispatchEvent(
      new CustomEvent("change", { detail: 3, cancelable: true }),
    ),
    true,
  );
  interop.removeEventListener(listener);
  listener = interop.listenEvent(
    caller,
    element.id,
    "change",
    "Changed",
    true,
    { preventDefault: true },
  );
  const event = new CustomEvent("change", { detail: 4, cancelable: true });
  assert.equal(element.dispatchEvent(event), false);
  assert.equal(event.defaultPrevented, true);
  assert.deepEqual(calls, [
    ["Changed", 3],
    ["Changed", 4],
  ]);
  const nonCancelable = new CustomEvent("change", { detail: 5 });
  assert.equal(element.dispatchEvent(nonCancelable), true);
  interop.removeEventListener(listener);
});

test("a synchronous JavaScript predicate can selectively cancel", () => {
  const { element, caller } = createHost();
  const listener = interop.listenEvent(
    caller,
    element.id,
    "change",
    "Changed",
    true,
    {
      preventDefault: (event) => event.detail === 1,
    },
  );
  assert.equal(
    element.dispatchEvent(
      new CustomEvent("change", { cancelable: true, detail: 1 }),
    ),
    false,
  );
  assert.equal(
    element.dispatchEvent(
      new CustomEvent("change", { cancelable: true, detail: 2 }),
    ),
    true,
  );
  interop.removeEventListener(listener);
});

test("canceled events can be ignored even when a later listener vetoes", async () => {
  const { element, caller, calls } = createHost();
  const listener = interop.listenEvent(
    caller,
    element.id,
    "change",
    "Changed",
    true,
    { ignoreCanceled: true },
  );
  element.addEventListener("change", (event) => {
    if (event.detail === 1) event.preventDefault();
  });
  element.dispatchEvent(
    new CustomEvent("change", { cancelable: true, detail: 1 }),
  );
  element.dispatchEvent(
    new CustomEvent("change", { cancelable: true, detail: 2 }),
  );
  await flush();
  assert.deepEqual(calls, [["Changed", 2]]);
  interop.removeEventListener(listener);
});

test("listener removal is idempotent and drops deferred notifications", async () => {
  const { element, caller, calls } = createHost();
  const first = interop.listenEvent(
    caller,
    element.id,
    "change",
    "Deferred",
    true,
    { ignoreCanceled: true },
  );
  const second = interop.listenEvent(
    caller,
    element.id,
    "change",
    "Immediate",
    false,
  );
  element.dispatchEvent(new CustomEvent("change", { detail: 1 }));
  interop.removeEventListener(first);
  interop.removeEventListener(first);
  await flush();
  element.dispatchEvent(new CustomEvent("change", { detail: 2 }));
  assert.deepEqual(calls, [["Immediate"], ["Immediate"]]);
  interop.removeEventListener(second);
});

test("host-only and owned delegation reject nested component events", () => {
  const { element, caller, calls } = createHost("tabs", "ix-tabs");
  const innerTabs = { localName: "ix-tabs" };
  const ownTab = { closest: () => element };
  const nestedTab = { closest: () => innerTabs };
  const forwardHost = createEventForwarder(caller, element, "Host", true, {
    hostOnly: true,
  });
  const forwardOwned = createEventForwarder(caller, element, "Owned", true, {
    ownedByHost: true,
  });
  for (const [origin, detail] of [
    [element, "host"],
    [ownTab, "own"],
    [nestedTab, "nested"],
  ]) {
    const event = { target: origin, composedPath: () => [origin], detail };
    forwardHost.listener(event);
    forwardOwned.listener(event);
  }
  assert.deepEqual(calls, [
    ["Host", "host"],
    ["Owned", "host"],
    ["Owned", "own"],
  ]);
});

test("tooltip object targets notify the v6 native DOM observer without private methods", async () => {
  const { element } = createHost("tooltip", "ix-tooltip");
  element.isConnected = true;
  const observed = [];
  const body = {
    appendChild(marker) {
      observed.push(["append", marker, element.for]);
    },
  };
  element.ownerDocument = {
    body,
    createComment() {
      return {
        remove() {
          observed.push(["remove", this]);
        },
      };
    },
  };
  const a = { nodeType: 1, localName: "button", id: "a" };
  const b = { nodeType: 1, localName: "button", id: "b" };
  await interop.setTooltipTarget(element, a);
  await interop.setTooltipTarget(element, [a, b]);
  assert.deepEqual(element.for, [a, b]);
  assert.equal(observed.length, 4);
  assert.equal(observed[0][2], a);
  assert.deepEqual(observed[2][2], [a, b]);
  assert.equal(observed[0][1], observed[1][1]);
  await assert.rejects(
    interop.setTooltipTarget(null, a),
    /Expected an ix-tooltip/,
  );
});

test("tooltip target assignment waits for readiness and ignores stale keyed elements", async () => {
  const { element } = createHost("tooltip", "ix-tooltip");
  element.isConnected = true;
  let ready;
  element.componentOnReady = () =>
    new Promise((resolve) => {
      ready = resolve;
    });
  const pending = interop.setTooltipTarget(element, { id: "a" });
  element.isConnected = false;
  ready();
  await pending;
  assert.equal(element.for, undefined);
});

test("tooltip delay preserves zero and restores native fallback", async () => {
  const { element } = createHost("tooltip", "ix-tooltip");
  element.isConnected = true;
  await interop.setTooltipHideDelay(element, 0);
  assert.equal(element.hideDelay, 0);
  await interop.setTooltipHideDelay(element, null);
  assert.equal(element.hideDelay, undefined);
});
