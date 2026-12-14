// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

import { createListenerRegistry } from "./listenerRegistry.js";
import { getElement, getElementOrThrow } from "./elementUtils.js";

function createElement(tag, props, children = []) {
  const element = document.createElement(tag);
  Object.assign(element, props);
  children.forEach((child) => element.appendChild(child));
  return element;
}

const nodeRemovedListeners = createListenerRegistry("tree-node-removed");

export function listenNodeRemoved(caller, id) {
  const element = getElementOrThrow(id);
  const listener = (event) => {
    const nodeIds = Array.isArray(event.detail)
      ? event.detail
          .map((node) => node?.getAttribute?.('data-tree-node-id'))
          .filter((nodeId) => typeof nodeId === 'string' && nodeId.length > 0)
      : [];

    if (nodeIds.length === 0) return;

    caller.invokeMethodAsync('NodeRemoved', { nodeIds });
  };

  return nodeRemovedListeners.add(element, 'nodeRemoved', listener);
}

export function removeNodeRemovedListener(listenerId) {
  nodeRemovedListeners.remove(listenerId);
}

function defaultRenderer(_, item, __, context, update) {
  const treeItem = createElement('ix-tree-item', {});
  let icon;
  const apply = (node, currentContext) => {
    const itemContext = currentContext[node.id] ?? { isExpanded: false, isSelected: false };
    treeItem.text = node.data?.name;
    treeItem.hasChildren = node.hasChildren;
    treeItem.context = itemContext;
    treeItem.disabled = Boolean(node.disabled || itemContext?.isDisabled);
    const name = node.data?.icon;
    if (name) {
      if (!icon) {
        icon = createElement('ix-icon', {});
        icon.style.marginRight = '0.5rem';
        treeItem.appendChild(icon);
      }
      icon.name = name;
    } else if (icon) {
      icon.remove();
      icon = undefined;
    }
  };
  apply(item, context);
  update(apply);
  return treeItem;
}

export async function setTreeRenderer(id, modulePath, exportName = 'renderItem') {
  const element = getElementOrThrow(id);
  let renderer = defaultRenderer;
  if (modulePath) {
    const module = await import(new URL(modulePath, document.baseURI).href);
    renderer = module[exportName];
    if (typeof renderer !== 'function') {
      throw new TypeError(`Tree renderer export ${exportName} is not a function.`);
    }
  }
  element.renderItem = renderer;
  await element.refreshTree?.({ force: true });
}

export function setTreeModel(id, treeModel) {
  const element = getElementOrThrow(id);
  element.renderItem ??= defaultRenderer;
  element.model = JSON.parse(treeModel);
}

export function setTreeContext(id, treeContext) {
  const element = getElementOrThrow(id);
  element.context = JSON.parse(treeContext);
}

export function setToggleOnItemClick(id, value) {
  const element = getElementOrThrow(id);
  element.toggleOnItemClick = value;
}

export function setTreeItemContext(id, context) {
  const element = getElementOrThrow(id);
  element.context = context ? JSON.parse(context) : undefined;
}

export function setTreeItemProperty(id, propertyName, propertyValue) {
  const element = getElementOrThrow(id);
  element[propertyName] = propertyValue;
}

export async function refreshTree(id, options = { force: false }) {
  const element = getElementOrThrow(id);
  if (typeof element.refreshTree === 'function') {
    await element.refreshTree(options);
  }
}

export async function markItemsAsDirty(id, itemIdentifiers) {
  const element = getElement(id);
  if (element && typeof element.markItemsAsDirty === 'function') {
    await element.markItemsAsDirty(itemIdentifiers);
  }
}
