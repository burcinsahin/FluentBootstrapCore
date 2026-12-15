using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Shadows.cshtml through the real MVC pipeline and compares it
    /// with the HTML of the Bootstrap 5.2 Shadows docs (https://getbootstrap.com/docs/5.2/utilities/shadows/).
    /// The expected HTML is the docs HTML; the only intentional deviation is that the view wraps the examples in a plain div.
    /// </summary>
    [TestClass]
    public class ShadowsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Shadows";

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
        public async Task Examples_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Examples", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="shadow-none p-3 mb-5 bg-light rounded">No shadow</div>
                  <div class="shadow-sm p-3 mb-5 bg-body rounded">Small shadow</div>
                  <div class="shadow p-3 mb-5 bg-body rounded">Regular shadow</div>
                  <div class="shadow-lg p-3 mb-5 bg-body rounded">Larger shadow</div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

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
