using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Sizings.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Sizing docs (https://getbootstrap.com/docs/5.2/utilities/sizing/).
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments.
    /// General deviations: the view gives the examples background classes (bg-secondary, bg-light, bg-info) instead of
    /// the docs' inline background-color styles, puts the examples of a section in a container (separated by &lt;br&gt;),
    /// and uses text and an image for the max-width and max-height examples.
    /// </summary>
    [TestClass]
    public class SizingsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Sizings";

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
        public async Task RelativeToTheParent_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Relative to the parent", level: 2);

            // DEVIATION: the max-width example uses an image (mw-100) in a 200px wide div, the docs use a text div.
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <div>
                    <div class="p-3 bg-secondary w-25">Width 25%</div>
                    <div class="p-3 bg-secondary w-50">Width 50%</div>
                    <div class="p-3 bg-secondary w-75">Width 75%</div>
                    <div class="p-3 bg-secondary w-100">Width 100%</div>
                    <div class="p-3 bg-secondary w-auto">Width auto</div>
                  </div>
                  <br>
                  <div class="bg-light" style="height: 100px">
                    <div class="d-inline-block bg-secondary h-25" style="width: 120px">Height 25%</div>
                    <div class="d-inline-block bg-secondary h-50" style="width: 120px">Height 50%</div>
                    <div class="d-inline-block bg-secondary h-75" style="width: 120px">Height 75%</div>
                    <div class="d-inline-block bg-secondary h-100" style="width: 120px">Height 100%</div>
                    <div class="d-inline-block bg-secondary h-auto" style="width: 120px">Height auto</div>
                  </div>
                  <br>
                  <div style="width: 200px">
                    <img src="https://picsum.photos/300" alt="photo" class="mw-100">
                  </div>
                  <br>
                  <div class="bg-light" style="height: 100px">
                    <div class="bg-info mh-100" style="width: 100px; height: 200px">Max-height 100%</div>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task RelativeToTheViewport_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Relative to the viewport", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <div class="bg-info min-vw-100">Min-width 100vw</div>
                  <br>
                  <div class="bg-info min-vh-100">Min-height 100vh</div>
                  <br>
                  <div class="bg-info vw-100">Width 100vw</div>
                  <br>
                  <div class="bg-info vh-100">Height 100vh</div>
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
