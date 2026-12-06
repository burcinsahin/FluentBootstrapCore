using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/CloseButtons.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Close button docs (https://getbootstrap.com/docs/5.2/components/close-button/).
    /// </summary>
    [TestClass]
    public class CloseButtonsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/CloseButtons";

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
        public async Task Example_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Example");
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <button type="button" class="btn-close" aria-label="Close"></button>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task DisabledState_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Disabled state");
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <button type="button" class="btn-close" disabled aria-label="Close"></button>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task WhiteVariant_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("White variant");
            // Deviation: the docs page gives the example a dark background with its own example CSS,
            // here the wrapper div uses the bg-dark and p-3 utilities.
            var expected = HtmlAssert.ParseFragments("""
                <div class="bg-dark p-3">
                  <button type="button" class="btn-close btn-close-white" aria-label="Close"></button>
                  <button type="button" class="btn-close btn-close-white" disabled aria-label="Close"></button>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        private async Task<List<IElement>> GetSectionsAsync(string heading)
        {
            using var client = _factory.CreateClient();
            using var response = await client.GetAsync(_viewUrl, TestContext.CancellationToken);
            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync(TestContext.CancellationToken);
            TestContext.WriteLine(html);

            // hr separators between the sections are skipped
            return HtmlAssert.GetElementsAfterHeading(HtmlAssert.ParseDocument(html), heading, level: 2);
        }
    }
}
