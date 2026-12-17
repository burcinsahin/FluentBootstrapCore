using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Overflows.cshtml through the real MVC pipeline and compares it
    /// with the HTML of the Bootstrap 5.2 Overflow docs (https://getbootstrap.com/docs/5.2/utilities/overflow/).
    /// </summary>
    [TestClass]
    public class OverflowsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Overflows";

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
        public async Task Overflow_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Overflow", level: 1);

            // DEVIATION: the view puts the four docs examples side by side in a d-md-flex div and gives the first three
            // mb-3.
            var expected = HtmlAssert.ParseFragments("""
                <div class="d-md-flex">
                  <div class="overflow-auto p-3 mb-3 bg-light" style="max-height: 100px; max-width: 260px;">This is an example of using <code>.overflow-auto</code> on an element with set width and height dimensions. By design, this content will vertically scroll.</div>
                  <div class="overflow-hidden p-3 mb-3 bg-light" style="max-height: 100px; max-width: 260px;">This is an example of using <code>.overflow-hidden</code> on an element with set width and height dimensions.</div>
                  <div class="overflow-visible p-3 mb-3 bg-light" style="max-height: 100px; max-width: 260px;">This is an example of using <code>.overflow-visible</code> on an element with set width and height dimensions.</div>
                  <div class="overflow-scroll p-3 bg-light" style="max-height: 100px; max-width: 260px;">This is an example of using <code>.overflow-scroll</code> on an element with set width and height dimensions.</div>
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
