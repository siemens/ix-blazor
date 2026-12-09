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
using SiemensIXBlazor.Enums.Spinner;
using Xunit;

namespace SiemensIXBlazor.Tests
{
    public class SpinnerTests : TestContextBase
    {
        [Fact]
        public void SpinnerRendersCorrectly()
        {
            // Arrange
            var cut = Render<Spinner>(parameters => parameters
                .Add(p => p.Size, "xxl")
                .Add(p => p.Variant, SpinnerVariant.primary)
                .Add(p => p.Style, "color: red;")
                .Add(p => p.Class, "test-class")
            );

            // Assert
            cut.MarkupMatches("<ix-spinner size=\"xxl\" variant=\"primary\" style=\"color: red;\" class=\"test-class\"></ix-spinner>");
        }

        [Theory]
        [InlineData("xxs")]
        [InlineData("xs")]
        [InlineData("sm")]
        [InlineData("md")]
        [InlineData("xxl")]
        public void RendersSupportedSize(string size)
        {
            var cut = Render<Spinner>(parameters => parameters.Add(p => p.Size, size));
            Assert.Equal(size, cut.Find("ix-spinner").GetAttribute("size"));
        }

        [Fact]
        public void DefaultSizeMatchesOfficialValue()
        {
            var cut = Render<Spinner>();
            Assert.Equal("md", cut.Instance.Size);
            Assert.Equal("md", cut.Find("ix-spinner").GetAttribute("size"));
        }

        [Fact]
        public void SecondaryVariantRendersOfficialValue()
        {
            var cut = Render<Spinner>(parameters => parameters.Add(p => p.Variant, SpinnerVariant.secondary));

            Assert.Equal("secondary", cut.Find("ix-spinner").GetAttribute("variant"));
        }
    }
}
