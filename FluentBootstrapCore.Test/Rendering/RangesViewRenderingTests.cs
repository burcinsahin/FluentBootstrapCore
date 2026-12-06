using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Ranges.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Range docs (https://getbootstrap.com/docs/5.2/forms/range/).
    /// Generated ids (input_123...) are replaced with sequential placeholders on both sides, see <see cref="HtmlAssert.NormalizeIds"/>.
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments:
    /// FormRange always renders its own wrapper div around the label and the input, the docs show them bare,
    /// and the view wraps the example in a form (Overview) or a plain div (the other sections).
    /// </summary>
    [TestClass]
    public class RangesViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Ranges";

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

        #region Overview
        [TestMethod]
        public async Task Overview_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Overview", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <form>
                  <div>
                    <label for="customRange1" class="form-label">Example range input</label>
                    <input type="range" class="form-range" id="customRange1">
                  </div>
                </form>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Disabled
        [TestMethod]
        public async Task Disabled_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Disabled", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div>
                    <label for="disabledRange" class="form-label">Disabled range</label>
                    <input type="range" class="form-range" id="disabledRange" disabled>
                  </div>
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Min and max
        [TestMethod]
        public async Task MinAndMax_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Min and max", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div>
                    <label for="customRange2" class="form-label">Example range</label>
                    <input type="range" class="form-range" min="0" max="5" id="customRange2">
                  </div>
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Steps
        [TestMethod]
        public async Task Steps_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Steps", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div>
                    <label for="customRange3" class="form-label">Example range</label>
                    <input type="range" class="form-range" min="0" max="5" step="0.5" id="customRange3">
                  </div>
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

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
