// SPDX-FileCopyrightText: 2026 Siemens AG
// SPDX-License-Identifier: MIT

import { getElementOrThrow, getReadyElementOrThrow } from "./elementUtils.js";
import { createEventForwarder } from "./eventUtils.js";

const listeners = new Map();

export function attachEvent(dotNetReference, elementId, eventName, callbackName, preventDefault = false) {
  const element = getElementOrThrow(elementId);
  detachEvent(elementId, eventName);
  const forwarder = createEventForwarder(dotNetReference, element, callbackName, true,
    { hostOnly: true, preventDefault });
  element.addEventListener(eventName, forwarder.listener);
  let entries = listeners.get(elementId);
  if (!entries) listeners.set(elementId, entries = new Map());
  entries.set(eventName, { element, forwarder });
}

export function detachEvent(elementId, eventName) {
  const entries = listeners.get(elementId);
  const entry = entries?.get(eventName);
  if (!entry) return;
  entry.forwarder.dispose();
  entry.element.removeEventListener(eventName, entry.forwarder.listener);
  entries.delete(eventName);
  if (!entries.size) listeners.delete(elementId);
}

export function detachEvents(elementId) {
  for (const name of listeners.get(elementId)?.keys() ?? []) detachEvent(elementId, name);
}

export async function setProperty(elementId, propertyName, value) {
  (await getReadyElementOrThrow(elementId))[propertyName] = value;
}

export async function setReference(elementId, propertyName, value) {
  await setProperty(elementId, propertyName, value ?? undefined);
}

export async function updatePosition(elementId) {
  await (await getReadyElementOrThrow(elementId)).updatePosition();
}

export async function showAt(elementId, x, y) {
  await (await getReadyElementOrThrow(elementId)).showAt(x, y);
}
