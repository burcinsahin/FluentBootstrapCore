using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/VerticalAligns.cshtml through the real MVC pipeline and compares it
    /// with the HTML of the Bootstrap 5.2 Vertical alignment docs
    /// (https://getbootstrap.com/docs/5.2/utilities/vertical-align/).
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments.
    /// </summary>
    [TestClass]
    public class VerticalAlignsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/VerticalAligns";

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
        public async Task VerticalAlignment_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Vertical alignment", level: 2);

            // DEVIATION: the view puts the inline examples in a plain div, and the Table component renders a wrapper div
            // (which gets the height style) and the class "table" around its table (the docs table is bare with the
            // height style on the table itself).
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <span class="align-baseline">baseline</span>
                  <span class="align-top">top</span>
                  <span class="align-middle">middle</span>
                  <span class="align-bottom">bottom</span>
                  <span class="align-text-top">text-top</span>
                  <span class="align-text-bottom">text-bottom</span>
                </div>
                <div style="height: 100px;">
                  <table class="table">
                    <tbody>
                      <tr>
                        <td class="align-baseline">baseline</td>
                        <td class="align-top">top</td>
                        <td class="align-middle">middle</td>
                        <td class="align-bottom">bottom</td>
                        <td class="align-text-top">text-top</td>
                        <td class="align-text-bottom">text-bottom</td>
                      </tr>
                    </tbody>
                  </table>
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
