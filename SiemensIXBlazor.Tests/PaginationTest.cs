// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Moq;
using SiemensIXBlazor.Components.Pagination;

namespace SiemensIXBlazor.Tests
{
    public class PaginationTests : TestContextBase
    {
        [Fact]
        public void PaginationRendersCorrectly()
        {
            // Arrange
            var cut = Render<Pagination>(parameters =>
                {
                    parameters.Add(p => p.Id, "testId");
                    parameters.Add(p => p.ItemCount, 15);
                    parameters.Add(p => p.SelectedPage, 1);
                    parameters.Add(p => p.HideItemCount, true);
                    parameters.Add(p => p.AriaLabelPageSelection, "testAriaLabelPageSelection");
                }
            );
            // Assert
            cut.MarkupMatches("<ix-pagination id=\"testId\" item-count=\"15\" selected-page=\"1\" hide-item-count=\"true\" aria-label-page-selection=\"testAriaLabelPageSelection\" i18n-items=\"Items\" i18n-of=\"of\" i18n-page=\"Page\" aria-label-jump-backward=\"Jump backward to {page}\" aria-label-jump-forward=\"Jump forward to {page}\" i18n-pagination=\"Pagination\"></ix-pagination>");
        }

        [Fact]
        public async Task ItemCountChangedEventWorks()
        {
            // Arrange
            var itemCount = 0;
            var cut = Render<Components.Pagination.Pagination>(parameters => parameters
                .Add(p => p.Id, "pagination")
                .Add(p => p.ItemCountChangedEvent, EventCallback.Factory.Create(this, (int count) => itemCount = count))
            );

            // Act
            await cut.Instance.ItemCountChanged(20);

            // Assert
            Assert.Equal(20, itemCount);
        }

        [Fact]
        public async Task PageSelectedEventWorks()
        {
            // Arrange
            var selectedPage = 0;
            var cut = Render<Components.Pagination.Pagination>(parameters => parameters
                .Add(p => p.Id, "pagination")
                .Add(p => p.PageSelectedEvent, EventCallback.Factory.Create(this, (int page) => selectedPage = page))
            );

            // Act
            await cut.Instance.PageSelected(2);

            // Assert
            Assert.Equal(2, selectedPage);
        }

        [Fact]
        public void ItemCountOptionsIsNullByDefault()
        {
            // Arrange & Act
            var cut = Render<Components.Pagination.Pagination>(parameters =>
                parameters.Add(p => p.Id, "testId")
            );

            // Assert
            Assert.Null(cut.Instance.ItemCountOptions);
            Assert.DoesNotContain("item-count-options", cut.Markup);
        }

        [Fact]
        public async Task ItemCountOptionsUseNativeArrayAndRestoreDefaults()
        {
            // Arrange & Act
            var cut = Render<Components.Pagination.Pagination>(parameters =>
            {
                parameters.Add(p => p.Id, "testId");
                parameters.Add(p => p.ItemCountOptions, new[] { 15, 25, 50 });
            });

            // Assert
            var element = cut.Find("ix-pagination");
            Assert.False(element.HasAttribute("item-count-options"));
            var module = Mock.Get(await Services.GetRequiredService<IJSRuntime>().InvokeAsync<IJSObjectReference>("import", "unused"));
            cut.Render(p => p.Add(x => x.ItemCountOptions, new[] { 10, 100 }));
            cut.Render(p => p.Add(x => x.ItemCountOptions, (int[]?)null));
            cut.WaitForAssertion(() =>
            {
                var calls = module.Invocations.Where(x => Equals(x.Arguments[0], "setElementProperty"))
                    .Select(x => Assert.IsType<int[]>(Assert.IsType<object[]>(x.Arguments[1])[2])).ToArray();
                Assert.Equal(3, calls.Length);
                Assert.Equal(new[] { 15, 25, 50 }, calls[0]);
                Assert.Equal(new[] { 10, 100 }, calls[1]);
                Assert.Equal(new[] { 10, 15, 20, 40, 100 }, calls[2]);
            });
        }
        [Fact]
        public async Task SelectedPageBindingAndLocalization()
        {
            var selected = 0;
            var cut = Render<Pagination>(p => p.Add(x => x.Id, "pages")
                .Add(x => x.AriaLabelJumpBackward, "Back to {page}")
                .Add(x => x.AriaLabelJumpForward, "Forward to {page}")
                .Add(x => x.I18nPagination, "Pages")
                .Add(x => x.SelectedPageChanged, EventCallback.Factory.Create<int>(this, value => selected = value)));
            var element = cut.Find("ix-pagination");
            Assert.Equal("Back to {page}", element.GetAttribute("aria-label-jump-backward"));
            Assert.Equal("Forward to {page}", element.GetAttribute("aria-label-jump-forward"));
            Assert.Equal("Pages", element.GetAttribute("i18n-pagination"));
            await cut.InvokeAsync(() => cut.Instance.PageSelected(3));
            Assert.Equal(3, selected);
            Assert.Equal(3, cut.Instance.SelectedPage);
        }
    }
}
