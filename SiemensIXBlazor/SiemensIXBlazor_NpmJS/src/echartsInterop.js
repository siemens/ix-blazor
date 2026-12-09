// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
// -----------------------------------------------------------------------

function disposeChartState(chartState, window) {
    const errors = [];

    try {
        chartState.themeDisposer?.dispose();
    } catch (error) {
        errors.push(error);
    }

    try {
        if (chartState.resizeListener) {
            window.removeEventListener("resize", chartState.resizeListener);
        }
    } catch (error) {
        errors.push(error);
    }

    try {
        if (!chartState.chart.isDisposed()) {
            chartState.chart.dispose();
        }
    } catch (error) {
        errors.push(error);
    }

    if (errors.length === 1) {
        throw errors[0];
    }

    if (errors.length > 1) {
        throw new AggregateError(errors, "Chart cleanup failed.");
    }
}

export function createEChartsInterop({
    window,
    getElementOrThrow,
    loadECharts,
    registerTheme,
    resolveEChartThemeName,
    themeSwitcher,
}) {
    const charts = new Map();

    function disposeChart(id) {
        const chartState = charts.get(id);
        if (!chartState) {
            return;
        }

        disposeChartState(chartState, window);
        charts.delete(id);
    }

    async function initializeChart(id, options) {
        disposeChart(id);
        let chartState;

        try {
            const element = getElementOrThrow(id);
            const echarts = await loadECharts();
            const parsedOptions = JSON.parse(options);

            registerTheme(echarts);

            if (parsedOptions.series) {
                parsedOptions.series.forEach(series => {
                    if (series.equation && series.equation.z && typeof series.equation.z === 'string') {
                        series.equation.z = eval('(' + series.equation.z + ')');
                    }
                });
            }

            chartState = {
                chart: echarts.init(element, resolveEChartThemeName()),
                themeDisposer: null,
                resizeListener: null,
            };
            chartState.chart.setOption(parsedOptions);

            chartState.themeDisposer = themeSwitcher.themeChanged.on(() => {
                if (chartState.chart.isDisposed()) {
                    return;
                }
                chartState.chart.dispose();
                chartState.chart = echarts.init(element, resolveEChartThemeName());
                chartState.chart.setOption(parsedOptions);
            });

            chartState.resizeListener = () => {
                if (!chartState.chart.isDisposed()) {
                    chartState.chart.resize();
                }
            };
            window.addEventListener("resize", chartState.resizeListener);
            charts.set(id, chartState);
        } catch (error) {
            if (chartState) {
                try {
                    disposeChartState(chartState, window);
                } catch (cleanupError) {
                    throw new AggregateError(
                        [error, cleanupError],
                        "Chart initialization and cleanup both failed."
                    );
                }
            }

            throw error;
        }
    }

    return { initializeChart, disposeChart };
}
