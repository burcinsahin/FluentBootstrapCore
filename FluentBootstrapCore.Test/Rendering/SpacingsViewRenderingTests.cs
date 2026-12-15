using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Spacings.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Spacing docs (https://getbootstrap.com/docs/5.2/utilities/spacing/).
    /// The expected HTML is the docs HTML; the only intentional deviation is that the view wraps the examples of a
    /// section in a plain div.
    /// </summary>
    [TestClass]
    public class SpacingsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Spacings";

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
        public async Task HorizontalCentering_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Horizontal centering", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="mx-auto" style="width: 200px;">Centered element</div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Gap_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Gap", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="d-grid gap-3">
                    <div class="p-2 bg-light border">Grid item 1</div>
                    <div class="p-2 bg-light border">Grid item 2</div>
                    <div class="p-2 bg-light border">Grid item 3</div>
                  </div>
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
