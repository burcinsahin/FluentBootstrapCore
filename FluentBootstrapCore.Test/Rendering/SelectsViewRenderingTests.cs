using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Selects.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Select docs (https://getbootstrap.com/docs/5.2/forms/select/).
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments:
    /// <list type="bullet">
    /// <item>The options come from a SelectList (dictionary), so the first option has value="0" (the docs option has no value).</item>
    /// <item>The view wraps the examples in a form (Default) or a plain div (Sizing, Disabled), the docs show the selects bare.</item>
    /// </list>
    /// </summary>
    [TestClass]
    public class SelectsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Selects";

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

        #region Default
        [TestMethod]
        public async Task Default_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Default", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <form>
                  <select class="form-select" aria-label="Default select example">
                    <option value="0" selected>Open this select menu</option>
                    <option value="1">One</option>
                    <option value="2">Two</option>
                    <option value="3">Three</option>
                  </select>
                </form>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Sizing
        [TestMethod]
        public async Task Sizing_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Sizing", level: 2);

            // DEVIATION: the view separates the selects with <br> (the docs show them as separate examples).
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <select class="form-select form-select-lg mb-3" aria-label=".form-select-lg example">
                    <option value="0" selected>Open this select menu</option>
                    <option value="1">One</option>
                    <option value="2">Two</option>
                    <option value="3">Three</option>
                  </select>
                  <br>
                  <select class="form-select form-select-sm" aria-label=".form-select-sm example">
                    <option value="0" selected>Open this select menu</option>
                    <option value="1">One</option>
                    <option value="2">Two</option>
                    <option value="3">Three</option>
                  </select>
                  <br>
                  <select class="form-select" multiple aria-label="multiple select example">
                    <option value="0" selected>Open this select menu</option>
                    <option value="1">One</option>
                    <option value="2">Two</option>
                    <option value="3">Three</option>
                  </select>
                  <br>
                  <select class="form-select" size="3" aria-label="size 3 select example">
                    <option value="0" selected>Open this select menu</option>
                    <option value="1">One</option>
                    <option value="2">Two</option>
                    <option value="3">Three</option>
                  </select>
                  <br>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Disabled
        [TestMethod]
        public async Task Disabled_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Disabled", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <select class="form-select" aria-label="Disabled select example" disabled>
                    <option value="0" selected>Open this select menu</option>
                    <option value="1">One</option>
                    <option value="2">Two</option>
                    <option value="3">Three</option>
                  </select>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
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
