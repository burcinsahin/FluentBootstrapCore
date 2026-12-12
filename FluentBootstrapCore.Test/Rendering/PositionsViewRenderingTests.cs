using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Positions.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Position docs (https://getbootstrap.com/docs/5.2/utilities/position/).
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments:
    /// the view wraps the examples of a section in a plain div and gives the containers a light background and a height.
    /// Not covered: "Examples" (the view's badge examples are marked as TODO in the view).
    /// </summary>
    [TestClass]
    public class PositionsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Positions";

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
        public async Task PositionValues_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Position values", level: 2);

            // DEVIATION: the view puts the five docs examples in a 400px high div and gives them text.
            var expected = HtmlAssert.ParseFragments("""
                <div style="height: 400px">
                  <div class="position-static">static</div>
                  <div class="position-relative">relative</div>
                  <div class="position-absolute">absolute</div>
                  <div class="position-fixed">fixed</div>
                  <div class="position-sticky">sticky</div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task ArrangeElements_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Arrange elements", level: 2);

            // DEVIATION: the container has a light background and a height of 200px, and is wrapped in a plain div.
            var expected = HtmlAssert.ParseFragments(
                "<div>" +
                "<div class=\"bg-light position-relative\" style=\"height: 200px\">" +
                Absolute("top-0 start-0") +
                Absolute("top-0 end-0") +
                Absolute("top-50 start-50") +
                Absolute("bottom-50 end-50") +
                Absolute("bottom-0 start-0") +
                Absolute("bottom-0 end-0") +
                "</div>" +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task CenterElements_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Center elements", level: 2);

            // DEVIATION: the two docs examples are in one plain div (separated by <br>), and the containers have a light
            // background and a height of 200px.
            var expected = HtmlAssert.ParseFragments(
                "<div>" +
                "<div class=\"bg-light position-relative\" style=\"height: 200px\">" +
                Absolute("top-0 start-0 translate-middle") +
                Absolute("top-0 start-50 translate-middle") +
                Absolute("top-0 start-100 translate-middle") +
                Absolute("top-50 start-0 translate-middle") +
                Absolute("top-50 start-50 translate-middle") +
                Absolute("top-50 start-100 translate-middle") +
                Absolute("top-100 start-0 translate-middle") +
                Absolute("top-100 start-50 translate-middle") +
                Absolute("top-100 start-100 translate-middle") +
                "</div>" +
                "<br>" +
                "<div class=\"bg-light position-relative\" style=\"height: 200px\">" +
                Absolute("top-0 start-0") +
                Absolute("top-0 start-50 translate-middle-x") +
                Absolute("top-0 end-0") +
                Absolute("top-50 start-0 translate-middle-y") +
                Absolute("top-50 start-50 translate-middle") +
                Absolute("top-50 end-0 translate-middle-y") +
                Absolute("bottom-0 start-0") +
                Absolute("bottom-0 start-50 translate-middle-x") +
                Absolute("bottom-0 end-0") +
                "</div>" +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        private static string Absolute(string cssClass) => $"<div class=\"position-absolute {cssClass}\"></div>";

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
