// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

import { getReadyElementOrThrow } from "./elementUtils.js";
import { projectEventDetail } from "./eventUtils.js";

const registrations = new Map();

export async function show(id) {
  await (await getReadyElementOrThrow(id)).showModal();
}
export async function close(id, reason) {
  await (await getReadyElementOrThrow(id)).closeModal(reason);
}
export async function dismiss(id, reason) {
  await (await getReadyElementOrThrow(id)).dismissModal(reason);
}

export async function attach(id, caller) {
  const element = await getReadyElementOrThrow(id);
  detach(id);
  const registration = { element, active: true, completed: false };
  const beforeDismiss = async reason => {
    if (!registration.active || registration.completed) return false;
    try {
      const allowed = await caller.invokeMethodAsync("BeforeDismiss", id, projectEventDetail(reason) ?? null);
      return registration.active && !registration.completed && allowed === true;
    } catch (error) {
      if (registration.active) console.error("Modal dismissal callback failed:", error);
      return false;
    }
  };
  const notify = (name, event) => {
    if (!registration.active || registration.completed || (event.composedPath?.()[0] ?? event.target) !== element) return;
    registration.completed = true;
    Promise.resolve(caller.invokeMethodAsync(name, id, projectEventDetail(event.detail) ?? null)).catch(error => {
      if (registration.active) console.error("Modal completion callback failed:", error);
    });
  };
  registration.beforeDismiss = beforeDismiss;
  registration.dialogClose = event => notify("DialogClose", event);
  registration.dialogDismiss = event => notify("DialogDismiss", event);
  registrations.set(id, registration);
  element.beforeDismiss = beforeDismiss;
  element.addEventListener("dialogClose", registration.dialogClose);
  element.addEventListener("dialogDismiss", registration.dialogDismiss);
}

export function detach(id) {
  const registration = registrations.get(id);
  if (!registration) return;
  registrations.delete(id);
  registration.active = false;
  const { element, beforeDismiss, dialogClose, dialogDismiss } = registration;
  element.removeEventListener("dialogClose", dialogClose);
  element.removeEventListener("dialogDismiss", dialogDismiss);
  if (element.beforeDismiss === beforeDismiss) element.beforeDismiss = undefined;
}
