// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

const validityKeys = [
  "badInput", "customError", "patternMismatch", "rangeOverflow", "rangeUnderflow",
  "stepMismatch", "tooLong", "tooShort", "typeMismatch", "valid", "valueMissing",
];

const eventKeys = [
  "type", "bubbles", "cancelable", "composed", "defaultPrevented", "eventPhase",
  "isTrusted", "timeStamp", "detail", "screenX", "screenY", "clientX", "clientY",
  "offsetX", "offsetY", "pageX", "pageY", "movementX", "movementY", "button",
  "buttons", "ctrlKey", "shiftKey", "altKey", "metaKey", "key", "code", "location",
  "repeat", "isComposing", "pointerId", "pointerType", "isPrimary", "pressure",
];

export function projectValidityState(value) {
  const result = {};
  for (const key of validityKeys) {
    result[key] = value[key];
  }
  const isPlain = Object.getPrototypeOf(value) === Object.prototype || Object.getPrototypeOf(value) === null;
  return isPlain ? { ...value, ...result } : result;
}

function isElement(value) {
  return value?.nodeType === 1 && typeof value.localName === "string";
}

function projectTarget(value) {
  if (!isElement(value)) return null;
  return {
    id: value.id || null,
    tagName: value.localName,
    ...(value.tabKey === undefined ? {} : { tabKey: value.tabKey }),
  };
}

function isEvent(value) {
  return typeof value?.type === "string" && typeof value.preventDefault === "function"
    && typeof value.stopPropagation === "function";
}

export function projectEventDetail(value, ancestors = new Set()) {
  if (value == null) return value;
  if (typeof value !== "object") return value;
  if (isElement(value)) return projectTarget(value);
  if (ancestors.has(value)) return null;
  ancestors.add(value);
  try {
    if (isEvent(value)) {
      const result = {};
      for (const key of eventKeys) {
        if (value[key] !== undefined) result[key] = projectEventDetail(value[key], ancestors);
      }
      for (const key of ["target", "currentTarget", "relatedTarget"]) {
        if (key in value) result[key] = projectTarget(value[key]);
      }
      return result;
    }
    if (validityKeys.every(key => typeof value[key] === "boolean")) {
      return projectValidityState(value);
    }
    if (Array.isArray(value)) return value.map(item => projectEventDetail(item, ancestors));
    if (typeof value.toJSON === "function") return projectEventDetail(value.toJSON(), ancestors);
    return Object.fromEntries(Object.entries(value).map(([key, item]) =>
      [key, projectEventDetail(item, ancestors)]));
  } finally {
    ancestors.delete(value);
  }
}

export function createEventForwarder(caller, element, callbackName, includeDetail = true, options = {}) {
  let active = true;
  const pending = new Set();
  const { hostOnly = false, ownedByHost = false, preventDefault = false, ignoreCanceled = false } = options ?? {};
  const notify = (args) => {
    if (!active) return;
    try {
      Promise.resolve(caller.invokeMethodAsync(callbackName, ...args)).catch(error => {
        if (active) console.error(`Failed to forward ${callbackName}:`, error);
      });
    } catch (error) {
      if (active) console.error(`Failed to forward ${callbackName}:`, error);
    }
  };
  return {
    listener(event) {
      if (!active) return;
      const origin = event.composedPath?.()[0] ?? event.target;
      if (hostOnly && origin !== element) return;
      if (ownedByHost && origin !== element && origin?.closest?.(element.localName) !== element) return;
      if (event.cancelable && (preventDefault === true ||
          (typeof preventDefault === "function" && preventDefault(event) === true))) {
        event.preventDefault();
      }
      const args = includeDetail ? [projectEventDetail(event.detail) ?? null] : [];
      if (ignoreCanceled) {
        const timer = setTimeout(() => {
          pending.delete(timer);
          if (!event.defaultPrevented) notify(args);
        }, 0);
        pending.add(timer);
      } else {
        notify(args);
      }
    },
    dispose() {
      active = false;
      for (const timer of pending) clearTimeout(timer);
      pending.clear();
    },
  };
}
