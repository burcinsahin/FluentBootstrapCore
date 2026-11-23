using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Paginations.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Pagination docs (https://getbootstrap.com/docs/5.2/components/pagination/).
    /// </summary>
    [TestClass]
    public class PaginationViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Paginations";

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
        // Copied from the Bootstrap 5.2 docs, "Overview" example.
        private const string _overviewDocsHtml = """
            <nav aria-label="Page navigation example">
              <ul class="pagination">
                <li class="page-item"><a class="page-link" href="#">Previous</a></li>
                <li class="page-item"><a class="page-link" href="#">1</a></li>
                <li class="page-item"><a class="page-link" href="#">2</a></li>
                <li class="page-item"><a class="page-link" href="#">3</a></li>
                <li class="page-item"><a class="page-link" href="#">Next</a></li>
              </ul>
            </nav>
            """;

        [TestMethod]
        public async Task Overview_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Overview");
            var expected = HtmlAssert.ParseFragments(_overviewDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Working with icons
        // Copied from the Bootstrap 5.2 docs, "Working with icons" example.
        private const string _workingWithIconsDocsHtml = """
            <nav aria-label="Page navigation example">
              <ul class="pagination">
                <li class="page-item">
                  <a class="page-link" href="#" aria-label="Previous">
                    <span aria-hidden="true">&laquo;</span>
                  </a>
                </li>
                <li class="page-item"><a class="page-link" href="#">1</a></li>
                <li class="page-item"><a class="page-link" href="#">2</a></li>
                <li class="page-item"><a class="page-link" href="#">3</a></li>
                <li class="page-item">
                  <a class="page-link" href="#" aria-label="Next">
                    <span aria-hidden="true">&raquo;</span>
                  </a>
                </li>
              </ul>
            </nav>
            """;

        [TestMethod]
        public async Task WorkingWithIcons_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Working with icons");
            var expected = HtmlAssert.ParseFragments(_workingWithIconsDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Disabled and active states
        // Copied from the Bootstrap 5.2 docs, "Disabled and active states" (both examples: anchors and spans).
        private const string _disabledAndActiveStatesDocsHtml = """
            <nav aria-label="...">
              <ul class="pagination">
                <li class="page-item disabled">
                  <a class="page-link">Previous</a>
                </li>
                <li class="page-item"><a class="page-link" href="#">1</a></li>
                <li class="page-item active" aria-current="page">
                  <a class="page-link" href="#">2</a>
                </li>
                <li class="page-item"><a class="page-link" href="#">3</a></li>
                <li class="page-item">
                  <a class="page-link" href="#">Next</a>
                </li>
              </ul>
            </nav>

            <nav aria-label="...">
              <ul class="pagination">
                <li class="page-item disabled">
                  <span class="page-link">Previous</span>
                </li>
                <li class="page-item"><a class="page-link" href="#">1</a></li>
                <li class="page-item active" aria-current="page">
                  <span class="page-link">2</span>
                </li>
                <li class="page-item"><a class="page-link" href="#">3</a></li>
                <li class="page-item">
                  <a class="page-link" href="#">Next</a>
                </li>
              </ul>
            </nav>
            """;

        [TestMethod]
        public async Task DisabledAndActiveStates_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Disabled and active states");
            var expected = HtmlAssert.ParseFragments(_disabledAndActiveStatesDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Sizing
        // Copied from the Bootstrap 5.2 docs, "Sizing" (large and small).
        private const string _sizingDocsHtml = """
            <nav aria-label="...">
              <ul class="pagination pagination-lg">
                <li class="page-item active" aria-current="page">
                  <span class="page-link">1</span>
                </li>
                <li class="page-item"><a class="page-link" href="#">2</a></li>
                <li class="page-item"><a class="page-link" href="#">3</a></li>
              </ul>
            </nav>

            <nav aria-label="...">
              <ul class="pagination pagination-sm">
                <li class="page-item active" aria-current="page">
                  <span class="page-link">1</span>
                </li>
                <li class="page-item"><a class="page-link" href="#">2</a></li>
                <li class="page-item"><a class="page-link" href="#">3</a></li>
              </ul>
            </nav>
            """;

        [TestMethod]
        public async Task Sizing_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Sizing");
            var expected = HtmlAssert.ParseFragments(_sizingDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Alignment
        // Copied from the Bootstrap 5.2 docs, "Alignment" (justify-content-center and justify-content-end).
        private const string _alignmentDocsHtml = """
            <nav aria-label="Page navigation example">
              <ul class="pagination justify-content-center">
                <li class="page-item disabled">
                  <a class="page-link">Previous</a>
                </li>
                <li class="page-item"><a class="page-link" href="#">1</a></li>
                <li class="page-item"><a class="page-link" href="#">2</a></li>
                <li class="page-item"><a class="page-link" href="#">3</a></li>
                <li class="page-item">
                  <a class="page-link" href="#">Next</a>
                </li>
              </ul>
            </nav>

            <nav aria-label="Page navigation example">
              <ul class="pagination justify-content-end">
                <li class="page-item disabled">
                  <a class="page-link">Previous</a>
                </li>
                <li class="page-item"><a class="page-link" href="#">1</a></li>
                <li class="page-item"><a class="page-link" href="#">2</a></li>
                <li class="page-item"><a class="page-link" href="#">3</a></li>
                <li class="page-item">
                  <a class="page-link" href="#">Next</a>
                </li>
              </ul>
            </nav>
            """;

        [TestMethod]
        public async Task Alignment_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Alignment");
            var expected = HtmlAssert.ParseFragments(_alignmentDocsHtml);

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
        /// Returns the elements that follow the h2 heading with the given text, up to the next heading.
        /// </summary>
        private async Task<List<IElement>> GetSectionAsync(string heading)
        {
            var document = await GetDocumentAsync();
            return HtmlAssert.GetElementsAfterHeading(document, heading, 2);
        }
    }
}
