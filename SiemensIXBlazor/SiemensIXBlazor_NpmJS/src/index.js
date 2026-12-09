// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

import { defineCustomElements } from "@siemens/ix/loader";
import "@siemens/ix-echarts";
import { registerTheme, resolveEChartThemeName } from "@siemens/ix-echarts";
import { showModalLoading, themeSwitcher } from "@siemens/ix";
import { defineCustomElements as ixIconsDefineCustomElements } from "@siemens/ix-icons/loader";
import { createEChartsInterop } from "./echartsInterop.js";
import { toggleSystemTheme as setSystemThemeMode } from "./themeInterop.js";

import * as modalInterop from "../../wwwroot/js/siemens-ix/interops/modalInterop.js";
import { projectEventDetail } from "../../wwwroot/js/siemens-ix/interops/eventUtils.js";

let echartsPromise;

function loadECharts() {
    if (!echartsPromise) {
        echartsPromise = import("echarts").then((echarts) => {
            window.echarts = echarts;
            return echarts;
        }, (error) => {
            echartsPromise = undefined;
            throw error;
        });
    }

    return echartsPromise;
}

function getElement(id) {
    return document.getElementById(id);
}

function getElementOrThrow(id) {
    const element = getElement(id);
    if (!element) {
        throw new Error(`Element with id '${id}' not found`);
    }
    return element;
}

const chartInterop = createEChartsInterop({
    window,
    getElementOrThrow,
    loadECharts,
    registerTheme,
    resolveEChartThemeName,
    themeSwitcher,
});

window.siemensIXInterop = {
    async initialize() {
        await ixIconsDefineCustomElements(window, {
            resourcesUrl: "./_content/Siemens.IX.Blazor/"
        });

        await defineCustomElements();
    },
    modal: {
        ...modalInterop,
        showLoading(options) {
            return showModalLoading(options);
        },
    },

    modalHeader: {
        attach(id, dotnetReference) {
            const el = getElementOrThrow(id);

            this.detach(id);
            const closeClick = (event) =>
                dotnetReference.invokeMethodAsync('CloseClick', projectEventDetail(event.detail));
            el.addEventListener('closeClick', closeClick);
            el.__siemensIxModalHeaderListeners = { closeClick };
        },
        detach(id) {
            const el = getElement(id);
            const listeners = el?.__siemensIxModalHeaderListeners;
            if (!el || !listeners) {
                return;
            }

            el.removeEventListener('closeClick', listeners.closeClick);
            delete el.__siemensIxModalHeaderListeners;
        },
    },

    initializeChart: chartInterop.initializeChart,
    disposeChart: chartInterop.disposeChart,

    setTheme(theme, colorSchema) {
        themeSwitcher.setTheme(theme, colorSchema);
    },

    setColorSchema(colorSchema) {
        themeSwitcher.setColorSchema(colorSchema);
    },

    toggleTheme() {
        themeSwitcher.toggleMode();
    },

    toggleSystemTheme(useSystemTheme) {
        setSystemThemeMode(themeSwitcher, useSystemTheme);
    },

};

(async () => {
    await siemensIXInterop.initialize();
})();
