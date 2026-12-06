using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Spinners.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Spinners docs (https://getbootstrap.com/docs/5.2/components/spinners/).
    /// </summary>
    [TestClass]
    public class SpinnerViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Spinners";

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

        #region Border spinner
        // Copied from the Bootstrap 5.2 docs, "Border spinner" example.
        private const string _borderSpinnerDocsHtml = """
            <div class="spinner-border" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            """;

        [TestMethod]
        public async Task BorderSpinner_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Border spinner", 2);
            var expected = HtmlAssert.ParseFragments(_borderSpinnerDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // Copied from the Bootstrap 5.2 docs, "Colors" example.
        private const string _colorsDocsHtml = """
            <div class="spinner-border text-primary" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-border text-secondary" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-border text-success" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-border text-danger" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-border text-warning" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-border text-info" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-border text-light" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-border text-dark" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            """;

        [TestMethod]
        public async Task Colors_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Colors", 3);
            var expected = HtmlAssert.ParseFragments(_colorsDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Growing spinner
        // Copied from the Bootstrap 5.2 docs, "Growing spinner" examples.
        private const string _growingSpinnerDocsHtml = """
            <div class="spinner-grow" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-grow text-primary" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-grow text-secondary" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-grow text-success" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-grow text-danger" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-grow text-warning" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-grow text-info" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-grow text-light" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-grow text-dark" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            """;

        [TestMethod]
        public async Task GrowingSpinner_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Growing spinner", 2);
            var expected = HtmlAssert.ParseFragments(_growingSpinnerDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Alignment
        // Copied from the Bootstrap 5.2 docs, "Margin" example.
        private const string _marginDocsHtml = """
            <div class="spinner-border m-5" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            """;

        [TestMethod]
        public async Task Margin_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Margin", 3);
            var expected = HtmlAssert.ParseFragments(_marginDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // Copied from the Bootstrap 5.2 docs, "Placement -> Flex" examples.
        private const string _flexDocsHtml = """
            <div class="d-flex justify-content-center">
              <div class="spinner-border" role="status">
                <span class="visually-hidden">Loading...</span>
              </div>
            </div>
            <div class="d-flex align-items-center">
              <strong>Loading...</strong>
              <div class="spinner-border ms-auto" role="status" aria-hidden="true"></div>
            </div>
            """;

        [TestMethod]
        public async Task Flex_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Flex", 4);
            var expected = HtmlAssert.ParseFragments(_flexDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // Copied from the Bootstrap 5.2 docs, "Placement -> Floats" example.
        private const string _floatsDocsHtml = """
            <div class="clearfix">
              <div class="spinner-border float-end" role="status">
                <span class="visually-hidden">Loading...</span>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task Floats_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Floats", 4);
            var expected = HtmlAssert.ParseFragments(_floatsDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // Copied from the Bootstrap 5.2 docs, "Placement -> Text align" example.
        private const string _textAlignDocsHtml = """
            <div class="text-center">
              <div class="spinner-border" role="status">
                <span class="visually-hidden">Loading...</span>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task TextAlign_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Text align", 4);
            var expected = HtmlAssert.ParseFragments(_textAlignDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Size
        // Copied from the Bootstrap 5.2 docs, "Size" examples.
        private const string _sizeDocsHtml = """
            <div class="spinner-border spinner-border-sm" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-grow spinner-grow-sm" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-border" style="width: 3rem; height: 3rem;" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            <div class="spinner-grow" style="width: 3rem; height: 3rem;" role="status">
              <span class="visually-hidden">Loading...</span>
            </div>
            """;

        [TestMethod]
        public async Task Size_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Size", 2);
            var expected = HtmlAssert.ParseFragments(_sizeDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Buttons
        // Copied from the Bootstrap 5.2 docs, "Buttons" examples.
        private const string _buttonsDocsHtml = """
            <button class="btn btn-primary" type="button" disabled>
              <span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>
              <span class="visually-hidden">Loading...</span>
            </button>
            <button class="btn btn-primary" type="button" disabled>
              <span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>
              Loading...
            </button>
            <button class="btn btn-primary" type="button" disabled>
              <span class="spinner-grow spinner-grow-sm" role="status" aria-hidden="true"></span>
              <span class="visually-hidden">Loading...</span>
            </button>
            <button class="btn btn-primary" type="button" disabled>
              <span class="spinner-grow spinner-grow-sm" role="status" aria-hidden="true"></span>
              Loading...
            </button>
            """;

        [TestMethod]
        public async Task Buttons_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Buttons", 2);
            var expected = HtmlAssert.ParseFragments(_buttonsDocsHtml);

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

        private async Task<List<IElement>> GetSectionAsync(string heading, int? level = null)
        {
            var document = await GetDocumentAsync();
            return HtmlAssert.GetElementsAfterHeading(document, heading, level);
        }
    }
}
