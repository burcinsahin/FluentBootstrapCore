using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Text;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Flexes.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Flex docs (https://getbootstrap.com/docs/5.2/utilities/flex/).
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments.
    /// General deviations (not repeated in every test): the docs examples have the docs-only helper classes
    /// (bd-highlight, mb-3 on some containers) that the view does not use, and the view wraps the examples of
    /// a section in a container (with &lt;br&gt; between some of them).
    /// </summary>
    [TestClass]
    public class FlexesViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Flexes";

        private static WebApplicationFactory<Program> _factory = null!;

        public TestContext TestContext { get; set; } = null!;

        [ClassInitialize]
        public static void ClassInitialize(TestContext _)
        {
            _factory = new TestWebApplicationFactory();
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            _factory.Dispose();
        }

        [TestMethod]
        public async Task EnableFlexBehaviors_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Enable flex behaviors", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <div class="d-flex p-2">I'm a flexbox container!</div>
                  <div class="d-inline-flex p-2">I'm an inline flexbox container!</div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Direction_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Direction", level: 2);
            var expected = HtmlAssert.ParseFragments(
                "<div class=\"container\">" +
                Flex("d-flex flex-row mb-3", NumberedItems()) +
                Flex("d-flex flex-row-reverse", NumberedItems()) +
                "<br>" +
                Flex("d-flex flex-column mb-3", NumberedItems()) +
                Flex("d-flex flex-column-reverse", NumberedItems()) +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task JustifyContent_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Justify content", level: 2);

            // DEVIATION: the view's items are bare divs (the view styles them), the docs items have p-2.
            const string items = "<div>Flex item</div><div>Flex item</div><div>Flex item</div>";
            var expected = HtmlAssert.ParseFragments(
                "<div class=\"container\">" +
                Flex("d-flex justify-content-start", items) +
                Flex("d-flex justify-content-end", items) +
                Flex("d-flex justify-content-center", items) +
                Flex("d-flex justify-content-between", items) +
                Flex("d-flex justify-content-around", items) +
                Flex("d-flex justify-content-evenly", items) +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task AlignItems_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Align items", level: 2);

            // DEVIATION: the view's items are bare divs (the view styles them), the docs items have p-2.
            const string items = "<div>Flex item</div><div>Flex item</div><div>Flex item</div>";
            var expected = HtmlAssert.ParseFragments(
                "<div class=\"container\">" +
                Flex("d-flex align-items-start", items, "height: 100px") +
                Flex("d-flex align-items-end", items, "height: 100px") +
                Flex("d-flex align-items-center", items, "height: 100px") +
                Flex("d-flex align-items-baseline", items, "height: 100px") +
                Flex("d-flex align-items-stretch", items, "height: 100px") +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task AlignSelf_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Align self", level: 2);

            // DEVIATION: the docs have five containers, each with one aligned item between two plain items;
            // the view has one container with the five aligned items.
            var expected = HtmlAssert.ParseFragments(
                "<div class=\"container\">" +
                Flex("d-flex",
                    Item("Aligned flex item", "align-self-start") +
                    Item("Aligned flex item", "align-self-end") +
                    Item("Aligned flex item", "align-self-center") +
                    Item("Aligned flex item", "align-self-baseline") +
                    Item("Aligned flex item", "align-self-stretch"),
                    "height: 100px") +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Fill_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Fill", level: 2);
            var expected = HtmlAssert.ParseFragments(
                "<div class=\"container\">" +
                Flex("d-flex",
                    Item("Flex item with a lot of content", "flex-fill") +
                    Item("Flex item", "flex-fill") +
                    Item("Flex item", "flex-fill")) +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task GrowAndShrink_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Grow and shrink", level: 2);
            var expected = HtmlAssert.ParseFragments(
                "<div class=\"container\">" +
                Flex("d-flex",
                    Item("Flex item", "flex-grow-1") +
                    Item("Flex item") +
                    Item("Third flex item")) +
                "<br>" +
                Flex("d-flex",
                    Item("Flex item", "w-100") +
                    Item("Flex item", "flex-shrink-1")) +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task AutoMargins_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Auto margins", level: 2);

            // DEVIATION: the view puts the "With align-items" examples in the same container, after an h3.
            var expected = HtmlAssert.ParseFragments(
                "<div class=\"container\">" +
                Flex("d-flex mb-3", Item("Flex item") + Item("Flex item") + Item("Flex item")) +
                Flex("d-flex mb-3", Item("Flex item", "me-auto") + Item("Flex item") + Item("Flex item")) +
                Flex("d-flex mb-3", Item("Flex item") + Item("Flex item") + Item("Flex item", "ms-auto")) +
                "<h3>With align-items</h3>" +
                Flex("d-flex align-items-start flex-column mb-3",
                    Item("Flex item", "mb-auto") + Item("Flex item") + Item("Flex item"), "height: 200px") +
                Flex("d-flex align-items-end flex-column mb-3",
                    Item("Flex item") + Item("Flex item") + Item("Flex item", "mt-auto"), "height: 200px") +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Wrap_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Wrap", level: 2);

            // DEVIATION: the three docs examples are in one container that is 750px wide.
            var expected = HtmlAssert.ParseFragments(
                "<div class=\"container\" style=\"width: 750px\">" +
                Flex("d-flex flex-nowrap", Items(5), "width: 8rem") +
                Flex("d-flex flex-wrap", Items(15)) +
                Flex("d-flex flex-wrap-reverse", Items(15)) +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Order_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Order", level: 2);
            var expected = HtmlAssert.ParseFragments(
                "<div class=\"container\">" +
                Flex("d-flex flex-nowrap",
                    Item("First flex item", "order-3") +
                    Item("Second flex item", "order-2") +
                    Item("Third flex item", "order-1")) +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task AlignContent_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Align content", level: 2);

            // DEVIATION: the six docs examples are in one container that is 750px wide, separated by <br>.
            var expected = HtmlAssert.ParseFragments(
                "<div class=\"container\" style=\"width: 750px\">" +
                Flex("d-flex flex-wrap align-content-start", Items(15), "height: 200px") + "<br>" +
                Flex("d-flex flex-wrap align-content-end", Items(15), "height: 200px") + "<br>" +
                Flex("d-flex flex-wrap align-content-center", Items(15), "height: 200px") + "<br>" +
                Flex("d-flex flex-wrap align-content-between", Items(15), "height: 200px") + "<br>" +
                Flex("d-flex flex-wrap align-content-around", Items(15), "height: 200px") + "<br>" +
                Flex("d-flex flex-wrap align-content-stretch", Items(15), "height: 200px") +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task MediaObject_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Media object", level: 2);

            // DEVIATION: picsum.photos images (the docs use placeholder images); the two examples are in one 750px wide
            // div, separated by <br>.
            const string text = "This is some content from a media component. You can replace this with any content and adjust it as needed.";
            var expected = HtmlAssert.ParseFragments(
                "<div style=\"width: 750px\">" +
                "<div class=\"d-flex\">" +
                "<div class=\"flex-shrink-0\"><img src=\"http://picsum.photos/100\" alt=\"photo\"></div>" +
                $"<div class=\"flex-grow-1 ms-3\">{text}</div>" +
                "</div>" +
                "<br>" +
                "<div class=\"d-flex align-items-center\">" +
                "<div class=\"flex-shrink-0\"><img src=\"http://picsum.photos/100\" alt=\"photo\"></div>" +
                $"<div class=\"flex-grow-1 ms-3\">{text}</div>" +
                "</div>" +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        private static string Flex(string cssClass, string items, string? style = null)
        {
            var styleAttribute = style == null ? string.Empty : $" style=\"{style}\"";
            return $"<div class=\"{cssClass}\"{styleAttribute}>{items}</div>";
        }

        private static string Item(string text, string? extraClass = null)
            => $"<div class=\"p-2{(extraClass == null ? string.Empty : " " + extraClass)}\">{text}</div>";

        private static string Items(int count)
        {
            var builder = new StringBuilder();
            for (var i = 0; i < count; i++)
                builder.Append(Item("Flex item"));
            return builder.ToString();
        }

        private static string NumberedItems()
            => Item("Flex item 1") + Item("Flex item 2") + Item("Flex item 3");

        private async Task<IDocument> GetDocumentAsync()
        {
            using var client = _factory.CreateClient();
            using var response = await client.GetAsync(_viewUrl, TestContext.CancellationToken);
            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync(TestContext.CancellationToken);
            TestContext.WriteLine(html);

            return HtmlAssert.ParseDocument(html);
        }

        /// <summary>
        /// Returns the elements that follow the heading with the given text (and level), up to the next heading.
        /// </summary>
        private async Task<List<IElement>> GetSectionsAsync(string heading, int? level = null)
        {
            var document = await GetDocumentAsync();
            return HtmlAssert.GetElementsAfterHeading(document, heading, level);
        }
    }
}
