using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Visibilities.cshtml through the real MVC pipeline and compares it
    /// with the HTML of the Bootstrap 5.2 Visibility docs (https://getbootstrap.com/docs/5.2/utilities/visibility/).
    /// The expected HTML is the docs HTML; the only intentional deviation is that the view wraps the examples in a plain div.
    /// </summary>
    [TestClass]
    public class VisibilitiesViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Visibilities";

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
        public async Task Visibility_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Visibility", level: 1);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="visible">.visible</div>
                  <div class="invisible">.invisible</div>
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
