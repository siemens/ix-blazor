// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

import { createListenerRegistry } from "./listenerRegistry.js";
import { getElementOrThrow, getReadyElementOrThrow } from "./elementUtils.js";
import { createEventForwarder, projectValidityState } from "./eventUtils.js";

const eventListeners = createListenerRegistry("base-listener");

export function listenEvent(caller, elementId, eventName, functionName, includeDetail = true, options = {}) {
  const element = getElementOrThrow(elementId);
  const forwarder = createEventForwarder(caller, element, functionName, includeDetail, options);
  return eventListeners.add(element, eventName, forwarder.listener, forwarder.dispose);
}

export function removeEventListener(listenerId) {
  eventListeners.remove(listenerId);
}

export async function setElementProperty(elementId, propertyName, propertyValue) {
  const element = await getReadyElementOrThrow(elementId);
  element[propertyName] = propertyValue;
}

async function tooltipReady(element) {
  if (element?.localName !== "ix-tooltip") throw new Error("Expected an ix-tooltip element");
  if (!element.isConnected) return false;
  if (typeof element.componentOnReady === "function") await element.componentOnReady();
  return element.isConnected;
}

export async function setTooltipTarget(element, target) {
  if (!await tooltipReady(element)) return;
  element.for = target;
  const body = element.ownerDocument.body;
  const marker = element.ownerDocument.createComment("ix-blazor tooltip target updated");
  body.appendChild(marker);
  marker.remove();
}

export async function setTooltipHideDelay(element, delay) {
  if (!await tooltipReady(element)) return;
  element.hideDelay = delay ?? undefined;
}

export async function clearElementProperty(elementId, propertyName) {
  const element = await getReadyElementOrThrow(elementId);
  element[propertyName] = undefined;
}

export async function invokeElementMethod(elementId, methodName, ...args) {
  const element = await getReadyElementOrThrow(elementId);
  if (typeof element[methodName] !== "function") {
    throw new Error(`Method ${methodName} not found on element ${elementId}`);
  }

  const result = await element[methodName](...args);
  if (methodName === "getValidityState" && result != null) {
    return projectValidityState(result);
  }

  return result;
}

export async function invokeMethod(elementId, methodName, ...args) {
  return await invokeElementMethod(elementId, methodName, ...args);
}

export async function invokeVoidMethod(elementId, methodName, ...args) {
  await invokeElementMethod(elementId, methodName, ...args);
}
