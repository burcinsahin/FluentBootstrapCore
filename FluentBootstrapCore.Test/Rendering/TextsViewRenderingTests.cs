using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Texts.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Text docs (https://getbootstrap.com/docs/5.2/utilities/text/).
    /// The expected HTML is the docs HTML; the intentional deviations are marked
    /// with "DEVIATION" comments. General deviation: the view wraps the examples of a section in a plain div.
    /// </summary>
    [TestClass]
    public class TextsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Texts";

        private const string _longParagraph =
            "This is a long paragraph written to show how the line-height of an element is affected by our utilities. " +
            "Classes are applied to the element itself or sometimes the parent element. " +
            "These classes can be customized as needed with our utility API.";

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
        public async Task TextAlignment_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Text alignment", level: 2);
            var expected = HtmlAssert.ParseFragments(
                "<div>" +
                P("text-start", "Start aligned text on all viewport sizes.") +
                P("text-center", "Center aligned text on all viewport sizes.") +
                P("text-end", "End aligned text on all viewport sizes.") +
                P("text-sm-start", "Start aligned text on viewports sized SM (small) or wider.") +
                P("text-md-start", "Start aligned text on viewports sized MD (medium) or wider.") +
                P("text-lg-start", "Start aligned text on viewports sized LG (large) or wider.") +
                P("text-xl-start", "Start aligned text on viewports sized XL (extra-large) or wider.") +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task TextWrappingAndOverflow_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Text wrapping and overflow", level: 2);

            // DEVIATION: the two docs examples are in one plain div, separated by <br>.
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="badge bg-primary text-wrap" style="width: 6rem;">This text should wrap.</div>
                  <br>
                  <div class="text-nowrap bg-light border" style="width: 8rem;">This text should overflow the parent.</div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task WordBreak_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Word break", level: 2);

            // DEVIATION: the view's div is 800px wide (the docs 200px) and its paragraph is a longer run of "m"s,
            // so the text is taken from the rendered paragraph.
            var text = actual.Single().QuerySelector("p")!.TextContent;
            var expected = HtmlAssert.ParseFragments(
                $"<div style=\"width: 800px\"><p class=\"text-break\">{text}</p></div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task TextTransform_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Text transform", level: 2);
            var expected = HtmlAssert.ParseFragments(
                "<div>" +
                P("text-lowercase", "Lowercased text.") +
                P("text-uppercase", "Uppercased text.") +
                P("text-capitalize", "CapiTaliZed text.") +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task FontSize_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Font size", level: 2);
            var expected = HtmlAssert.ParseFragments(
                "<div>" +
                P("fs-1", ".fs-1 text") + P("fs-2", ".fs-2 text") + P("fs-3", ".fs-3 text") +
                P("fs-4", ".fs-4 text") + P("fs-5", ".fs-5 text") + P("fs-6", ".fs-6 text") +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task FontWeightAndItalics_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Font weight and italics", level: 2);
            var expected = HtmlAssert.ParseFragments(
                "<div>" +
                P("fw-bold", "Bold text.") +
                P("fw-bolder", "Bolder weight text (relative to the parent element).") +
                P("fw-semibold", "Semibold weight text.") +
                P("fw-normal", "Normal weight text.") +
                P("fw-light", "Light weight text.") +
                P("fw-lighter", "Lighter weight text (relative to the parent element).") +
                P("fst-italic", "Italic text.") +
                P("fst-normal", "Text with normal font style") +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task LineHeight_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Line height", level: 2);
            var expected = HtmlAssert.ParseFragments(
                "<div>" +
                P("lh-1", _longParagraph) + P("lh-sm", _longParagraph) +
                P("lh-base", _longParagraph) + P("lh-lg", _longParagraph) +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Monospace_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Monospace", level: 2);
            var expected = HtmlAssert.ParseFragments(
                "<div>" + P("font-monospace", "This is in monospace") + "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task ResetColor_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Reset color", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <p class="text-muted">Muted text with a <a href="#" class="text-reset">reset link</a>.</p>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task TextDecoration_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Text decoration", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <p class="text-decoration-underline">This text has a line underneath it.</p>
                  <p class="text-decoration-line-through">This text has a line going through it.</p>
                  <a href="#" class="text-decoration-none">This link has its text decoration removed</a>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        private static string P(string cssClass, string text) => $"<p class=\"{cssClass}\">{text}</p>";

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
