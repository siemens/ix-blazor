// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

import { createListenerRegistry } from "./listenerRegistry.js";
import { getElement } from "./elementUtils.js";

const listeners = createListenerRegistry("file-upload-listener");

export function fileUploadEventHandler(
  caller,
  elementId,
  eventName,
  functionName
) {
  const element = getElement(elementId);

  if (!element) {
    console.error(`Element with id ${elementId} not found.`);
    return;
  }

  let active = true;
  const readers = new Set();
  const listener = (e) => {
    const files = e.detail;
    if (!active || e.target !== element || files == null) return;

    const filePromises = Array.from(files).map((file) => {
      return new Promise((resolve, reject) => {
        const reader = new FileReader();
        readers.add(reader);
        reader.onloadend = () => {
          readers.delete(reader);
          if (!active) { resolve(null); return; }
          try {
            const base64Data = reader.result.split(",")[1];
            resolve({
              name: file.name,
              size: file.size,
              type: file.type,
              data: base64Data,
            });
          } catch (error) {
            reject(error);
          }
        };
        reader.onabort = () => { readers.delete(reader); resolve(null); };
        reader.onerror = (error) => {
          readers.delete(reader);
          console.error(`Error reading file ${file.name}:`, error);
          reject(error);
        };
        reader.readAsDataURL(file);
      });
    });

    Promise.all(filePromises)
      .then((fileDataArray) => {
        if (active) return caller.invokeMethodAsync(functionName, fileDataArray);
      })
      .catch((error) => {
        if (active) console.error("Error processing files:", error);
      });
  };

  return listeners.add(element, eventName, listener, () => {
    active = false;
    for (const reader of readers) {
      if (reader.readyState === 1) reader.abort();
    }
    readers.clear();
  });
}

export function removeFileUploadEventHandler(listenerId) {
  listeners.remove(listenerId);
}

export function setFilesToUpload(elementId, files) {
  const element = getElement(elementId);

  if (!element || typeof element.setFilesToUpload !== "function") {
    throw new Error(`Upload element with id ${elementId} not found.`);
  }

  return element.setFilesToUpload(files);
}
