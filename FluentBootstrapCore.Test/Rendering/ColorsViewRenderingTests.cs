using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Colors.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Colors docs (https://getbootstrap.com/docs/5.2/utilities/colors/).
    /// The expected HTML is the docs HTML; the only intentional deviation is that the view wraps the examples
    /// of a section in a container.
    /// </summary>
    [TestClass]
    public class ColorsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Colors";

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
        public async Task Colors_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Colors", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <p class="text-primary">.text-primary</p>
                  <p class="text-secondary">.text-secondary</p>
                  <p class="text-success">.text-success</p>
                  <p class="text-danger">.text-danger</p>
                  <p class="text-warning bg-dark">.text-warning</p>
                  <p class="text-info bg-dark">.text-info</p>
                  <p class="text-light bg-dark">.text-light</p>
                  <p class="text-dark">.text-dark</p>
                  <p class="text-body">.text-body</p>
                  <p class="text-muted">.text-muted</p>
                  <p class="text-white bg-dark">.text-white</p>
                  <p class="text-black-50">.text-black-50</p>
                  <p class="text-white-50 bg-dark">.text-white-50</p>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Opacity_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Opacity", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <div class="text-primary">This is default primary text</div>
                  <div class="text-primary text-opacity-75">This is 75% opacity primary text</div>
                  <div class="text-primary text-opacity-50">This is 50% opacity primary text</div>
                  <div class="text-primary text-opacity-25">This is 25% opacity primary text</div>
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
