// -----------------------------------------------------------------------
// SPDX-FileCopyrightText: 2024 Siemens AG
//
// SPDX-License-Identifier: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
//  -----------------------------------------------------------------------

using Bunit;
using SiemensIXBlazor.Components;
using SiemensIXBlazor.Enums.Breadcrumb;

namespace SiemensIXBlazor.Tests
{
    public class BreadcrumbItemTests : TestContextBase
    {
        [Fact]
        public void BreadcrumbItemRendersWithoutCrashing()
        {
            // Arrange
            var cut = Render<BreadcrumbItem>(parameters => parameters
                .Add(p => p.BreadcrumbKey, "test-key"));

            // Assert
            cut.MarkupMatches("<ix-breadcrumb-item breadcrumb-key='test-key' target='_self'></ix-breadcrumb-item>");
        }

        [Fact]
        public void AllPropertiesAreSetCorrectly()
        {
            // Arrange
            var cut = Render<BreadcrumbItem>(parameters => parameters
                .Add(p => p.BreadcrumbKey, "test-key")
                .Add(p => p.Icon, "testIcon")
                .Add(p => p.Label, "testLabel")
                .Add(p => p.Href, "/test")
                .Add(p => p.Target, BreadcrumbTarget._blank)
                .Add(p => p.Rel, "testRel"));

            // Assert
            cut.MarkupMatches(@"
                <ix-breadcrumb-item breadcrumb-key='test-key' icon='testIcon'
                                    label='testLabel' 
                                    href='/test'
                                    target='_blank'
                                    rel='testRel'>
                </ix-breadcrumb-item>");
        }
        [Fact]
        public void RendersDefaultLabelSlot()
        {
            var cut = Render<BreadcrumbItem>(p => p.Add(x => x.BreadcrumbKey, "key")
                .Add(x => x.ChildContent, builder => builder.AddMarkupContent(0, "<strong>Custom label</strong>")));
            Assert.Equal("Custom label", cut.Find("ix-breadcrumb-item > strong").TextContent);
        }
    }
}
