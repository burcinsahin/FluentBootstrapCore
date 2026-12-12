using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Displays.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Display docs (https://getbootstrap.com/docs/5.2/utilities/display/).
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments:
    /// the view wraps the examples of a section in a container (Examples also has a &lt;br&gt; between the inline and block examples).
    /// </summary>
    [TestClass]
    public class DisplaysViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Displays";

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

            // DEVIATION: the container also has a <br> between the inline and the block examples.
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <div class="d-inline p-2 text-bg-primary">d-inline</div>
                  <div class="d-inline p-2 text-bg-dark">d-inline</div>
                  <br>
                  <span class="d-block p-2 text-bg-primary">d-block</span>
                  <span class="d-block p-2 text-bg-dark">d-block</span>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task HidingElements_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Hiding elements", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <div class="d-lg-none">hide on lg and wider screens</div>
                  <div class="d-none d-lg-block">hide on screens smaller than lg</div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task DisplayInPrint_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Display in print", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <div class="d-print-none">Screen Only (Hide on print only)</div>
                  <div class="d-none d-print-block">Print Only (Hide on screen only)</div>
                  <div class="d-none d-lg-block d-print-block">Hide up to large on screen, but always show on print</div>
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
