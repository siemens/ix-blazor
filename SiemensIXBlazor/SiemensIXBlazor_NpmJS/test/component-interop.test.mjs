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
import * as tree from "../../wwwroot/js/siemens-ix/interops/treeInterop.js";
import * as slider from "../../wwwroot/js/siemens-ix/interops/sliderInterop.js";
import * as upload from "../../wwwroot/js/siemens-ix/interops/fileUploadInterop.js";
import * as base from "../../wwwroot/js/siemens-ix/interops/baseJsInterop.js";
import { getListItem } from "../../wwwroot/js/siemens-ix/interops/listInterop.js";

const flush = () => new Promise((resolve) => setTimeout(resolve, 10));
function element(localName, id = "host") {
  const host = Object.assign(new EventTarget(), { localName, id, nodeType: 1 });
  globalThis.document = { getElementById: (key) => (key === id ? host : null) };
  return host;
}
function caller() {
  const calls = [];
  return {
    calls,
    reference: {
      invokeMethodAsync: (...args) => {
        calls.push(args);
        return Promise.resolve();
      },
    },
  };
}

test("Tree default renderer updates text, icon, children and context without replacing the item", () => {
  const host = element("ix-tree");
  document.createElement = (tag) => ({
    localName: tag,
    style: {},
    children: [],
    appendChild(child) {
      this.children.push(child);
      child.remove = () => {
        this.children = this.children.filter((x) => x !== child);
      };
    },
  });
  tree.setTreeModel(
    host.id,
    JSON.stringify({ root: { id: "root", data: { name: "Initial" } } }),
  );
  let update;
  const node = {
    id: "node",
    data: { name: "First", icon: "add" },
    hasChildren: true,
  };
  const context = { node: { isSelected: false, isExpanded: true } };
  const item = host.renderItem(0, node, [node], context, (cb) => {
    update = cb;
  });
  assert.equal(item.text, "First");
  assert.equal(item.children[0].name, "add");
  update(
    { ...node, data: { name: "Second", icon: "edit" }, hasChildren: false },
    { node: { isDisabled: true } },
  );
  assert.equal(item.text, "Second");
  assert.equal(item.children[0].name, "edit");
  assert.equal(item.hasChildren, false);
  assert.equal(item.disabled, true);
  update({ ...node, data: { name: "Third" } }, context);
  assert.equal(item.children.length, 0);
  assert.equal(item.disabled, false);
});

test("Tree custom module renderer remains installed across model updates and can be reset", async () => {
  const host = element("ix-tree");
  document.baseURI = "https://example.invalid/";
  let refreshed = 0;
  host.refreshTree = async () => {
    refreshed++;
  };
  const url =
    "data:text/javascript,export function renderItem(){return 'custom';}";
  await tree.setTreeRenderer(host.id, url);
  const renderer = host.renderItem;
  assert.equal(renderer(), "custom");
  tree.setTreeModel(host.id, '{"root":{"id":"root"}}');
  assert.equal(host.renderItem, renderer);
  await tree.setTreeRenderer(host.id, null);
  assert.notEqual(host.renderItem, renderer);
  assert.equal(refreshed, 2);
});

test("Slider markers support replacement, empty arrays and explicit clearing", () => {
  const host = element("ix-slider");
  slider.setMarker(host.id, [1, 2]);
  assert.deepEqual(host.marker, [1, 2]);
  slider.setMarker(host.id, []);
  assert.deepEqual(host.marker, []);
  slider.setMarker(host.id, null);
  assert.equal(host.marker, undefined);
});

test("Slider notifications wait for native cancellation and are detached", async () => {
  const host = element("ix-slider");
  const { calls, reference } = caller();
  const handle = slider.listenEvent(
    reference,
    host.id,
    "valueChange",
    "ValueChanged",
  );
  host.addEventListener("valueChange", (e) => {
    if (e.detail === 1) e.preventDefault();
  });
  host.dispatchEvent(
    new CustomEvent("valueChange", { detail: 1, cancelable: true }),
  );
  host.dispatchEvent(
    new CustomEvent("valueChange", { detail: 2, cancelable: true }),
  );
  await flush();
  assert.deepEqual(calls, [["ValueChanged", 2]]);
  slider.removeEventListener(handle);
  host.dispatchEvent(new CustomEvent("valueChange", { detail: 3 }));
  await flush();
  assert.equal(calls.length, 1);
});

test("Native clear and ISO time methods preserve return values and await native implementation", async () => {
  const host = element("ix-number-input");
  host.value = 8;
  host.clear = async () => {
    await Promise.resolve();
    host.value = undefined;
  };
  host.getCurrentIsoTime = async () => "14:20:00.000";
  await base.invokeElementMethod(host.id, "clear");
  assert.equal(host.value, undefined);
  assert.equal(
    await base.invokeElementMethod(host.id, "getCurrentIsoTime"),
    "14:20:00.000",
  );
});

test("List order event projects identity and indices; selectedChange preserves false", async () => {
  const host = element("ix-list");
  const { calls, reference } = caller();
  const item = { nodeType: 1, localName: "ix-list-item", id: "item-2" };
  const order = base.listenEvent(
    reference,
    host.id,
    "itemOrderChange",
    "Order",
  );
  host.dispatchEvent(
    new CustomEvent("itemOrderChange", {
      detail: { item, oldIndex: 1, newIndex: 0 },
    }),
  );
  assert.deepEqual(calls, [
    [
      "Order",
      {
        item: { id: "item-2", tagName: "ix-list-item" },
        oldIndex: 1,
        newIndex: 0,
      },
    ],
  ]);
  base.removeEventListener(order);
  const nativeItem = element("ix-list-item", "item-2");
  assert.equal(await getListItem(nativeItem.id), nativeItem);
  const selection = base.listenEvent(
    reference,
    nativeItem.id,
    "selectedChange",
    "Selected",
  );
  nativeItem.dispatchEvent(
    new CustomEvent("selectedChange", { detail: false }),
  );
  assert.deepEqual(calls[1], ["Selected", false]);
  base.removeEventListener(selection);
});

test("Upload forwards an empty file array", async () => {
  const host = element("ix-upload");
  const { calls, reference } = caller();
  const handle = upload.fileUploadEventHandler(
    reference,
    host.id,
    "filesChanged",
    "FilesChanged",
  );
  host.dispatchEvent(new CustomEvent("filesChanged", { detail: [] }));
  await flush();
  assert.deepEqual(calls, [["FilesChanged", []]]);
  upload.removeFileUploadEventHandler(handle);
});

test("Upload transfers metadata and content and suppresses late reads after disposal", async () => {
  const host = element("ix-upload");
  const { calls, reference } = caller();
  const original = globalThis.FileReader;
  const pending = [];
  globalThis.FileReader = class {
    readAsDataURL() {
      this.readyState = 1;
      pending.push(this);
    }
    abort() {
      this.readyState = 2;
      this.onabort?.();
    }
    complete() {
      this.readyState = 2;
      this.result = "data:text/plain;base64,aGk=";
      this.onloadend?.();
    }
  };
  try {
    const handle = upload.fileUploadEventHandler(
      reference,
      host.id,
      "filesChanged",
      "FilesChanged",
    );
    const file = { name: "hi.txt", size: 2, type: "text/plain" };
    host.dispatchEvent(new CustomEvent("filesChanged", { detail: [file] }));
    pending[0].complete();
    await flush();
    assert.deepEqual(calls, [["FilesChanged", [{ ...file, data: "aGk=" }]]]);
    host.dispatchEvent(new CustomEvent("filesChanged", { detail: [file] }));
    upload.removeFileUploadEventHandler(handle);
    pending[1].complete();
    await flush();
    assert.equal(calls.length, 1);
  } finally {
    globalThis.FileReader = original;
  }
});
