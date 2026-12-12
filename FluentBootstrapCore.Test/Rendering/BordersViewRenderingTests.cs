using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Borders.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Borders docs (https://getbootstrap.com/docs/5.2/utilities/borders/).
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments:
    /// the view wraps the examples of a section in a plain div (with h3 headings in Border and Radius),
    /// uses picsum.photos images for the radius examples, and has extra examples in "Color" that are not in the docs.
    /// </summary>
    [TestClass]
    public class BordersViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Borders";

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
        public async Task Border_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Border", level: 2);

            // DEVIATION: the view separates the additive and subtractive examples with h3 headings.
            var expected = HtmlAssert.ParseFragments(
                "<div>" +
                "<h3>Additive</h3>" +
                Span("border") + Span("border-top") + Span("border-end") + Span("border-bottom") + Span("border-start") +
                "<h3>Subtractive</h3>" +
                Span("border border-0") + Span("border border-top-0") + Span("border border-end-0") +
                Span("border border-bottom-0") + Span("border border-start-0") +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Color_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Color", level: 2);

            // DEVIATION: after the docs examples (the spans) the view has extra examples (a form input, a heading and
            // an info box) that are not in the docs, so only the spans of the container are compared.
            var spans = actual.Single().Children.Where(c => c.LocalName == "span").ToList();
            var expected = HtmlAssert.ParseFragments(
                Span("border border-primary") + Span("border border-secondary") + Span("border border-success") +
                Span("border border-danger") + Span("border border-warning") + Span("border border-info") +
                Span("border border-light") + Span("border border-dark") + Span("border border-white"));

            spans.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Opacity_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Opacity", level: 2);
            var expected = HtmlAssert.ParseFragments(
                "<div>" +
                $"<div class=\"border border-success p-2 mb-2\">This is default success border</div>" +
                $"<div class=\"border border-success p-2 mb-2 border-opacity-75\">This is 75% opacity success border</div>" +
                $"<div class=\"border border-success p-2 mb-2 border-opacity-50\">This is 50% opacity success border</div>" +
                $"<div class=\"border border-success p-2 mb-2 border-opacity-25\">This is 25% opacity success border</div>" +
                $"<div class=\"border border-success p-2 border-opacity-10\">This is 10% opacity success border</div>" +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Width_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Width", level: 2);
            var expected = HtmlAssert.ParseFragments(
                "<div>" +
                Span("border border-1") + Span("border border-2") + Span("border border-3") +
                Span("border border-4") + Span("border border-5") +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Radius_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Radius", level: 2);

            // DEVIATION: picsum.photos images (the docs use placeholder images) and an h3 heading before the sizes.
            var expected = HtmlAssert.ParseFragments(
                "<div>" +
                Image("rounded", "http://picsum.photos/75") +
                Image("rounded-top", "http://picsum.photos/75") +
                Image("rounded-end", "http://picsum.photos/75") +
                Image("rounded-bottom", "http://picsum.photos/75") +
                Image("rounded-start", "http://picsum.photos/75") +
                Image("rounded-circle", "http://picsum.photos/75") +
                Image("rounded-pill", "http://picsum.photos/150/75") +
                "<h3>Sizes</h3>" +
                Image("rounded-0", "http://picsum.photos/75") +
                Image("rounded-1", "http://picsum.photos/75") +
                Image("rounded-2", "http://picsum.photos/75") +
                Image("rounded-3", "http://picsum.photos/75") +
                Image("rounded-4", "http://picsum.photos/75") +
                Image("rounded-5", "http://picsum.photos/75") +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        private static string Span(string cssClass) => $"<span class=\"{cssClass}\"></span>";

        private static string Image(string cssClass, string src) => $"<img src=\"{src}\" class=\"{cssClass}\" alt=\"photo\">";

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
