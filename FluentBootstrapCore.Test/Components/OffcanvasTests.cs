using AngleSharp.Dom;
using FluentBootstrapCore.Components;
using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Extensions;
using FluentBootstrapCore.Test.Rendering;

namespace FluentBootstrapCore.Test.Components
{
    /// <summary>
    /// Unit tests for the parts of the offcanvas components that the docs-based rendering tests
    /// (<see cref="OffCanvasViewRenderingTests"/>) do not reach: edge cases of the title id convention,
    /// the responsive class and the trigger extension.
    /// </summary>
    [TestClass]
    public class OffcanvasTests
    {
        [TestInitialize]
        public void ResetComponentStack()
        {
            // The component stack is thread-static; make sure no test starts with a stack left over by another one
            ComponentStackManager.ComponentStack = null;
        }

        #region Title id / aria-labelledby
        [TestMethod]
        public void TitleId_WithoutId_Should_NotRenderAriaLabelledby()
        {
            var element = Render(new Offcanvas());

            element.GetAttribute("aria-labelledby").Should().BeNull();
        }

        [TestMethod]
        public void TitleId_WithId_Should_DefaultToIdWithLabelSuffix()
        {
            var element = Render(new Offcanvas { Id = "demo" });

            element.GetAttribute("aria-labelledby").Should().Be("demoLabel");
        }

        [TestMethod]
        public void TitleId_Explicit_Should_OverrideDefault()
        {
            var element = Render(new Offcanvas { Id = "demo", TitleId = "custom" });

            element.GetAttribute("aria-labelledby").Should().Be("custom");
        }

        [TestMethod]
        public void AriaLabelledbyAttribute_Explicit_Should_WinOverDerivedValue()
        {
            var offcanvas = new Offcanvas { Id = "demo" };
            offcanvas.MergeAttribute("aria-labelledby", "fromAttribute");

            var element = Render(offcanvas);

            element.GetAttribute("aria-labelledby").Should().Be("fromAttribute");
        }

        [TestMethod]
        public void Header_WithoutParent_Should_RenderTitleWithoutId()
        {
            var header = Render(new OffcanvasHeader("Title"));

            header.QuerySelector("h5")!.GetAttribute("id").Should().BeNull();
        }

        [TestMethod]
        public void Header_InsideOffcanvasWithId_Should_UseDerivedTitleId()
        {
            var offcanvas = new Offcanvas { Id = "demo" };

            var header = Render(RenderInside(offcanvas, new OffcanvasHeader("Title")));

            header.QuerySelector("h5")!.GetAttribute("id").Should().Be("demoLabel");
        }

        [TestMethod]
        public void Header_InsideOffcanvasWithTitleId_Should_UseThatTitleId()
        {
            var offcanvas = new Offcanvas { Id = "demo", TitleId = "custom" };

            var header = Render(RenderInside(offcanvas, new OffcanvasHeader("Title")));

            header.QuerySelector("h5")!.GetAttribute("id").Should().Be("custom");
        }

        [TestMethod]
        public void Header_TitleIdExplicit_Should_WinOverParent()
        {
            var offcanvas = new Offcanvas { Id = "demo" };

            var header = Render(RenderInside(offcanvas, new OffcanvasHeader("Title") { TitleId = "own" }));

            header.QuerySelector("h5")!.GetAttribute("id").Should().Be("own");
        }
        #endregion

        #region Responsive
        [TestMethod]
        public void Responsive_Should_ReplaceOffcanvasClassWithBreakpointClass()
        {
            var element = Render(new Offcanvas(OffcanvasPlacement.End, Breakpoint.Large));

            element.ClassList.ToArray().Should().BeEquivalentTo(new[] { "offcanvas-lg", "offcanvas-end" });
        }

        [TestMethod]
        public void Responsive_Default_Should_KeepOffcanvasClass()
        {
            var element = Render(new Offcanvas(OffcanvasPlacement.Start, Breakpoint.Default));

            element.ClassList.ToArray().Should().BeEquivalentTo(new[] { "offcanvas", "offcanvas-start" });
        }

        [TestMethod]
        [DataRow("demo")]
        [DataRow("#demo")]
        public void Header_DismissTarget_Should_RenderTargetWithHash(string dismissTarget)
        {
            var header = Render(new OffcanvasHeader("Title") { DismissTarget = dismissTarget });

            header.QuerySelector("button")!.GetAttribute("data-bs-target").Should().Be("#demo");
        }

        [TestMethod]
        public void Header_WithoutDismissTarget_Should_NotRenderDataBsTarget()
        {
            var header = Render(new OffcanvasHeader("Title"));

            header.QuerySelector("button")!.GetAttribute("data-bs-target").Should().BeNull();
        }
        #endregion

        #region Trigger extension
        [TestMethod]
        [DataRow("demo")]
        [DataRow("#demo")]
        public void Trigger_Button_WithId_Should_UseDataBsTargetAndDerivedAriaControls(string target)
        {
            var button = CreateButton().Offcanvas(target);

            var element = Render(button.Component);

            element.GetAttribute("data-bs-toggle").Should().Be("offcanvas");
            element.GetAttribute("data-bs-target").Should().Be("#demo");
            element.GetAttribute("aria-controls").Should().Be("demo");
        }

        [TestMethod]
        public void Trigger_Button_WithClassSelector_Should_UseSelectorWithoutAriaControls()
        {
            var button = CreateButton().Offcanvas(".menu");

            var element = Render(button.Component);

            element.GetAttribute("data-bs-toggle").Should().Be("offcanvas");
            element.GetAttribute("data-bs-target").Should().Be(".menu");
            element.GetAttribute("aria-controls").Should().BeNull();
        }

        [TestMethod]
        public void Trigger_Button_WithClassSelectorAndControls_Should_RenderAriaControls()
        {
            var button = CreateButton().Offcanvas(".menu", "menuPanel");

            var element = Render(button.Component);

            element.GetAttribute("data-bs-target").Should().Be(".menu");
            element.GetAttribute("aria-controls").Should().Be("menuPanel");
        }

        [TestMethod]
        public void Trigger_LinkButton_WithId_Should_SetHrefInsteadOfDataBsTarget()
        {
            var linkButton = new BootstrapContent<LinkButton>(TestHtmlHelper.CreateHelper(), new LinkButton { Content = "Open" })
                .Offcanvas("demo");

            var element = Render(linkButton.Component);

            element.GetAttribute("href").Should().Be("#demo");
            element.GetAttribute("data-bs-target").Should().BeNull();
            element.GetAttribute("aria-controls").Should().Be("demo");
        }

        [TestMethod]
        public void Trigger_LinkButton_WithClassSelector_Should_UseDataBsTarget()
        {
            var linkButton = new BootstrapContent<LinkButton>(TestHtmlHelper.CreateHelper(), new LinkButton { Content = "Open" })
                .Offcanvas(".menu");

            var element = Render(linkButton.Component);

            element.GetAttribute("data-bs-target").Should().Be(".menu");
            element.GetAttribute("aria-controls").Should().BeNull();
        }
        #endregion

        private static BootstrapContent<Button> CreateButton() =>
            new(TestHtmlHelper.CreateHelper(), new Button { Content = "Toggle" });

        private static IElement Render(SingleComponent component) => HtmlAssert.ParseFragment(component.ToHtml());

        private static IElement Render(string html) => HtmlAssert.ParseFragment(html);

        /// <summary>
        /// Renders <paramref name="child"/> while <paramref name="parent"/> is on the component stack, like a child
        /// created inside the <c>using</c> block of its parent.
        /// </summary>
        private static string RenderInside(SingleComponent parent, SingleComponent child)
        {
            ComponentStackManager.Use(TestHtmlHelper.CreateHelper());
            try
            {
                ComponentStackManager.ComponentStack!.Push(parent);
                return child.ToHtml();
            }
            finally
            {
                // The stack is thread-static: do not leak it into other tests running on this thread
                ComponentStackManager.ComponentStack = null;
            }
        }
    }
}
