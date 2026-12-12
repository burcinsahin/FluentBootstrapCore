using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Floats.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Float docs (https://getbootstrap.com/docs/5.2/utilities/float/).
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments:
    /// the view wraps the examples of a section in a container.
    /// </summary>
    [TestClass]
    public class FloatsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Floats";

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
        public async Task Overview_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Overview", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <div class="float-start">Float start on all viewport sizes</div><br>
                  <div class="float-end">Float end on all viewport sizes</div><br>
                  <div class="float-none">Don't float on all viewport sizes</div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Responsive_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Responsive", level: 2);

            // DEVIATION: the docs example also has float-xxl-start ("Float start on viewports sized XXL
            // (extra-extra-large) or wider"); the view stops at XL.
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <div class="float-sm-start">Float start on viewports sized SM (small) or wider</div><br>
                  <div class="float-md-start">Float start on viewports sized MD (medium) or wider</div><br>
                  <div class="float-lg-start">Float start on viewports sized LG (large) or wider</div><br>
                  <div class="float-xl-start">Float start on viewports sized XL (extra-large) or wider</div>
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
