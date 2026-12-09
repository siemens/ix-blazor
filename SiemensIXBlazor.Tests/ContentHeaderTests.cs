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
using SiemensIXBlazor.Components;
using SiemensIXBlazor.Components.Avatar;

namespace SiemensIXBlazor.Tests
{
    public class ContentHeaderTests : TestContextBase
    {
        [Fact]
        public void ContentHeaderRendersWithoutCrashing()
        {
            // Arrange
            var cut = Render<ContentHeader>(parameters =>
            {
                parameters.Add(p => p.Id, "testId");
                parameters.Add(p => p.HasBackButton, true);
                parameters.Add(p => p.HeaderSubTitle, "testHeaderSubTitle");
                parameters.Add(p => p.HeaderTitle, "testHeaderTitle");
                parameters.Add(p => p.Variant, Enums.ContentHeader.ContentHeaderVariant.primary);
            });

            // Assert
            cut.MarkupMatches("<ix-content-header id=\"testId\" has-back-button=\"true\" header-title=\"testHeaderTitle\" header-subtitle=\"testHeaderSubTitle\" variant=\"primary\" aria-label-more-actions=\"More actions\" text-overflow=\"wrap\"></ix-content-header>");
        }

        [Fact]
        public void ContentHeaderRendersChildContent()
        {
            // Arrange
            var expectedContent = "Expected content";

            // Act
            var cut = Render<ContentHeader>(parameters => parameters
                .Add(p => p.ChildContent, builder =>
                {
                    builder.AddContent(0, expectedContent);
                }));

            // Assert
            Assert.Contains(expectedContent, cut.Markup);
        }

        [Fact]
        public void ContentHeaderRendersHeaderSlot()
        {
            // Arrange
            var expectedHeaderContent = "Header content";

            // Act
            var cut = Render<ContentHeader>(parameters => parameters
                .Add(p => p.HeaderContent, builder =>
                {
                    builder.AddContent(0, expectedHeaderContent);
                }));

            // Assert
            Assert.Contains("slot=\"header\"", cut.Markup);
            Assert.Contains(expectedHeaderContent, cut.Markup);
        }

        [Fact]
        public void ContentHeaderDoesNotRenderHeaderSlotWhenNull()
        {
            // Arrange & Act
            var cut = Render<ContentHeader>((Action<Bunit.ComponentParameterCollectionBuilder<ContentHeader>>)(_ => { }));

            // Assert
            Assert.DoesNotContain("slot=\"header\"", cut.Markup);
        }

        [Fact]
        public void BackButtonClickedEventTriggeredCorrectly()
        {
            // Arrange
            var eventTriggered = false;
            var cut = Render<ContentHeader>(parameters => parameters.Add(p => p.BackButtonClickedEvent, EventCallback.Factory.Create(this, () => eventTriggered = true)));

            // Act
            cut.Instance.BackButtonClickedEvent.InvokeAsync(true);

            // Assert
            Assert.True(eventTriggered);
        }

        [Fact]
        public void SecondaryActionsAreDirectNativeButtons()
        {
            var cut = Render<ContentHeader>(p => p.Add(x => x.Id, "header")
                .Add(x => x.TextOverflow, Enums.ContentHeader.ContentHeaderTextOverflow.ellipsis)
                .Add(x => x.AriaLabelMoreActions, "Other actions")
                .Add(x => x.SecondaryActionsContent, builder =>
                {
                    builder.OpenComponent<Button>(0);
                    builder.AddAttribute(1, nameof(Button.ChildContent), (RenderFragment)(child => child.AddContent(0, "Save")));
                    builder.CloseComponent();
                    builder.OpenComponent<IconButton>(2);
                    builder.AddAttribute(3, nameof(IconButton.Icon), "add");
                    builder.AddAttribute(4, nameof(IconButton.UserAttributes), new Dictionary<string, object> { ["aria-label"] = "Add" });
                    builder.CloseComponent();
                }));
            Assert.Equal("ellipsis", cut.Find("ix-content-header").GetAttribute("text-overflow"));
            Assert.Equal("Other actions", cut.Find("ix-content-header").GetAttribute("aria-label-more-actions"));
            Assert.Equal("Save", cut.Find("ix-content-header > ix-button[slot='secondary-actions']").TextContent);
            Assert.Equal("Add", cut.Find("ix-content-header > ix-icon-button[slot='secondary-actions']").GetAttribute("aria-label"));
        }

        [Fact]
        public void ContentForwardsHostAttributesAndHeaderSlot()
        {
            var cut = Render<Content>(p => p
                .Add(x => x.UserAttributes, new Dictionary<string, object> { ["id"] = "main-content" })
                .Add(x => x.HeaderContent, b => b.AddContent(0, "Header"))
                .Add(x => x.ChildContent, b => b.AddContent(0, "Body")));
            Assert.Equal("Header", cut.Find("ix-content#main-content > [slot='header']").TextContent);
            Assert.Contains("Body", cut.Find("ix-content").TextContent);
        }
    }
}
