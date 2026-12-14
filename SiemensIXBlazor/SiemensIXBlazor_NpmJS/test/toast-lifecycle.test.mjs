// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

import { test } from "node:test";
import assert from "node:assert/strict";
import {
  showToast,
  dispose,
  close,
  pause,
} from "../../wwwroot/js/siemens-ix/interops/toastInterop.js";

function createResult() {
  let listener;
  let removed = 0;
  let closed = 0;
  const result = {
    onClose: {
      on(callback) {
        listener = callback;
        return {
          dispose() {
            removed++;
          },
        };
      },
    },
    close(value) {
      closed++;
      listener?.(value);
    },
    pause() {},
    resume() {},
    isPaused() {
      return false;
    },
  };
  return {
    result,
    emit: (value) => listener?.(value),
    get removed() {
      return removed;
    },
    get closed() {
      return closed;
    },
  };
}
function setup(containers) {
  globalThis.document = { getElementById: (id) => containers[id] ?? null };
  const calls = [];
  const reference = {
    invokeMethodAsync(...args) {
      calls.push(args);
      return Promise.resolve();
    },
  };
  return { calls, reference };
}

test("native close detaches subscription and forwards exactly once", async () => {
  const native = createResult();
  const { calls, reference } = setup({
    one: { showToast: async () => native.result },
  });
  const handle = await showToast(reference, "one", "{}");
  await close(handle, "done");
  native.emit("duplicate");
  assert.deepEqual(calls, [["ToastClosed", handle, "done"]]);
  assert.equal(native.removed, 1);
  assert.throws(() => pause(handle), /not found/);
  dispose("one");
});

test("disposal detaches only its own subscriptions and ignores late events", async () => {
  const a = createResult(),
    b = createResult();
  const { calls, reference } = setup({
    one: { showToast: async () => a.result },
    two: { showToast: async () => b.result },
  });
  await showToast(reference, "one", "{}");
  const handle = await showToast(reference, "two", "{}");
  dispose("one");
  dispose("one");
  a.emit("late");
  assert.equal(a.removed, 1);
  assert.equal(b.removed, 0);
  b.emit("ok");
  assert.deepEqual(calls, [["ToastClosed", handle, "ok"]]);
  dispose("two");
});

test("pending toast cannot register after its container is disposed", async () => {
  const native = createResult();
  let resolve;
  const { calls, reference } = setup({
    one: {
      showToast: () =>
        new Promise((r) => {
          resolve = r;
        }),
    },
  });
  const pending = showToast(reference, "one", "{}");
  dispose("one");
  resolve(native.result);
  await assert.rejects(pending, /disposed/);
  assert.equal(native.closed, 1);
  assert.deepEqual(calls, []);
});

test("a synchronous close during subscription disposes the returned subscription", async () => {
  let disposed = 0;
  const { calls, reference } = setup({
    one: {
      showToast: async () => ({
        onClose: {
          on(callback) {
            callback("early");
            return {
              dispose() {
                disposed++;
              },
            };
          },
        },
      }),
    },
  });
  const handle = await showToast(reference, "one", "{}");
  assert.deepEqual(calls, [["ToastClosed", handle, "early"]]);
  assert.equal(disposed, 1);
  dispose("one");
});
