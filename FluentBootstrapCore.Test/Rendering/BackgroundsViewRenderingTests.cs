using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Backgrounds.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Background docs (https://getbootstrap.com/docs/5.2/utilities/background/).
    /// The expected HTML is the docs HTML; the only intentional deviation is that the view wraps the examples
    /// of a section in a plain div.
    /// </summary>
    [TestClass]
    public class BackgroundsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Backgrounds";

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
        public async Task BackgroundColor_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Background color", level: 2);
            var expected = HtmlAssert.ParseFragments(
                "<div>" +
                Example("p-3 mb-2 bg-primary text-white", ".bg-primary") +
                Example("p-3 mb-2 bg-secondary text-white", ".bg-secondary") +
                Example("p-3 mb-2 bg-success text-white", ".bg-success") +
                Example("p-3 mb-2 bg-danger text-white", ".bg-danger") +
                Example("p-3 mb-2 bg-warning text-dark", ".bg-warning") +
                Example("p-3 mb-2 bg-info text-dark", ".bg-info") +
                Example("p-3 mb-2 bg-light text-dark", ".bg-light") +
                Example("p-3 mb-2 bg-dark text-white", ".bg-dark") +
                Example("p-3 mb-2 bg-body text-dark", ".bg-body") +
                Example("p-3 mb-2 bg-white text-dark", ".bg-white") +
                Example("p-3 mb-2 bg-transparent text-dark", ".bg-transparent") +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task BackgroundGradient_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Background gradient", level: 2);
            var expected = HtmlAssert.ParseFragments(
                "<div>" +
                Example("p-3 mb-2 bg-primary bg-gradient text-white", ".bg-primary.bg-gradient") +
                Example("p-3 mb-2 bg-secondary bg-gradient text-white", ".bg-secondary.bg-gradient") +
                Example("p-3 mb-2 bg-success bg-gradient text-white", ".bg-success.bg-gradient") +
                Example("p-3 mb-2 bg-danger bg-gradient text-white", ".bg-danger.bg-gradient") +
                Example("p-3 mb-2 bg-warning bg-gradient text-dark", ".bg-warning.bg-gradient") +
                Example("p-3 mb-2 bg-info bg-gradient text-dark", ".bg-info.bg-gradient") +
                Example("p-3 mb-2 bg-light bg-gradient text-dark", ".bg-light.bg-gradient") +
                Example("p-3 mb-2 bg-dark bg-gradient text-white", ".bg-dark.bg-gradient") +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Opacity_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Opacity", level: 2);
            var expected = HtmlAssert.ParseFragments(
                "<div>" +
                Example("bg-success p-2 text-white", "This is default success background") +
                Example("bg-success p-2 text-white bg-opacity-75", "This is 75% opacity success background") +
                Example("bg-success p-2 text-dark bg-opacity-50", "This is 50% opacity success background") +
                Example("bg-success p-2 text-dark bg-opacity-25", "This is 25% opacity success background") +
                Example("bg-success p-2 text-dark bg-opacity-10", "This is 10% opacity success background") +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        private static string Example(string cssClass, string text) => $"<div class=\"{cssClass}\">{text}</div>";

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
