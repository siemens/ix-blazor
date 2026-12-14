// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

import { getReadyElementOrThrow } from "./elementUtils.js";

export async function getListItem(id) {
    const element = await getReadyElementOrThrow(id);
    if (element.localName !== "ix-list-item") throw new TypeError("Expected ix-list-item.");
    return element;
}
