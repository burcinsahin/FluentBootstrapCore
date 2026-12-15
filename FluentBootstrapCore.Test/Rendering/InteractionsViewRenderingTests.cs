using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Interactions.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Interactions docs (https://getbootstrap.com/docs/5.2/utilities/interactions/).
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments:
    /// the view wraps the examples of a section in a container.
    /// </summary>
    [TestClass]
    public class InteractionsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Interactions";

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
        public async Task TextSelection_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Text selection", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <p class="user-select-all">This paragraph will be entirely selected when clicked by the user.</p>
                  <p class="user-select-auto">This paragraph has default select behavior.</p>
                  <p class="user-select-none">This paragraph will not be selectable when clicked by the user.</p>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task PointerEvents_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Pointer events", level: 2);

            // DEVIATION: the docs links that can not be clicked also have tabindex="-1" aria-disabled="true"
            // (keyboard and screen reader users); the view's links only have the pe-none class (or inherit it).
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <p><a href="#" class="pe-none">This link</a> can not be clicked.</p>
                  <p><a href="#" class="pe-auto">This link</a> can be clicked (this is default behavior).</p>
                  <p class="pe-none"><a href="#">This link</a> can not be clicked because the <code>pointer-events</code> property is inherited from its parent. However, <a href="#" class="pe-auto">this link</a> has a <code>pe-auto</code> class and can be clicked.</p>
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
