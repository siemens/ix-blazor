// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

import { getElementOrThrow } from "./elementUtils.js";

const toastHandles = new Map();
const closeToastListeners = new Map();
const containerSessions = new Map();
let nextHandle = 0;

export function listenCloseToast(dotNetReference, id) {
  const element = getElementOrThrow(id);
  removeCloseToast(id);

  const listener = (event) => {
    if (event.target !== element || closeToastListeners.get(id)?.listener !== listener) return;
    notify(dotNetReference, "CloseToast");
  };
  element.addEventListener("closeToast", listener);
  closeToastListeners.set(id, { element, listener });
}

export function removeCloseToast(id) {
  const entry = closeToastListeners.get(id);
  if (!entry) {
    return;
  }

  entry.element.removeEventListener("closeToast", entry.listener);
  closeToastListeners.delete(id);
}

export function pauseToast(id) {
  return getElementOrThrow(id).pause();
}

export function resumeToast(id) {
  return getElementOrThrow(id).resume();
}

export function isToastPaused(id) {
  return getElementOrThrow(id).isPaused();
}

function notify(reference, method, ...args) {
  try {
    Promise.resolve(reference.invokeMethodAsync(method, ...args)).catch(error => {
      console.error(`Failed to forward ${method}:`, error);
    });
  } catch (error) {
    console.error(`Failed to forward ${method}:`, error);
  }
}

function removeHandle(handle, entry) {
  toastHandles.delete(handle);
  entry.subscription?.dispose();
  entry.session.handles.delete(handle);
}

export async function showToast(dotNetReference, containerId, configJson) {
  const container = getElementOrThrow(containerId);
  const config = JSON.parse(configJson);

  if (typeof config.action === "string") {
    const action = document.createElement("div");
    action.innerHTML = config.action;
    config.action = action;
  }

  let session = containerSessions.get(containerId);
  if (!session) {
    session = { active: true, handles: new Set(), pending: 0 };
    containerSessions.set(containerId, session);
  }
  session.pending++;
  try {
    const result = await container.showToast(config);
    if (!session.active) {
      result.close();
      throw new Error(`Toast container ${containerId} was disposed`);
    }
    const handle = String(++nextHandle);
    const entry = { result, session, subscription: null };
    toastHandles.set(handle, entry);
    session.handles.add(handle);
    try {
      const subscription = result.onClose.on(value => {
        if (!session.active || toastHandles.get(handle) !== entry) return;
        removeHandle(handle, entry);
        notify(dotNetReference, "ToastClosed", handle, value ?? null);
      });
      if (toastHandles.get(handle) === entry) entry.subscription = subscription;
      else subscription.dispose();
    } catch (error) {
      removeHandle(handle, entry);
      throw error;
    }
    return handle;
  } finally {
    session.pending--;
    if (session.active && session.pending === 0 && session.handles.size === 0) {
      containerSessions.delete(containerId);
    }
  }
}

function getResult(handle) {
  const entry = toastHandles.get(handle);
  if (!entry) {
    throw new Error(`Toast handle ${handle} not found`);
  }

  return entry.result;
}

export function pause(handle) {
  return getResult(handle).pause();
}

export function resume(handle) {
  return getResult(handle).resume();
}

export function isPaused(handle) {
  return getResult(handle).isPaused();
}

export function close(handle, result) {
  return getResult(handle).close(result);
}

export function dispose(containerId) {
  const session = containerSessions.get(containerId);
  if (!session) return;
  session.active = false;
  containerSessions.delete(containerId);
  for (const handle of session.handles) {
    const entry = toastHandles.get(handle);
    if (entry) removeHandle(handle, entry);
  }
}
