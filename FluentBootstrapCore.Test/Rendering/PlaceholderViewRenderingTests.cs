using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Placeholders.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Placeholders docs (https://getbootstrap.com/docs/5.2/components/placeholders/).
    /// </summary>
    [TestClass]
    public class PlaceholderViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Placeholders";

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

        #region Example
        // Copied from the Bootstrap 5.2 docs, "Example" (the card and its "loading card" version).
        // The docs page lays the two cards out with the docs-only wrapper "bd-example bd-example-placeholder-cards d-flex justify-content-around";
        // only the Bootstrap classes d-flex and justify-content-around are kept here.
        // Deviations: the docs-only CSS gives the cards a width of 18rem, so it is an inline style here;
        // the images use a real picsum URL instead of "..."; LinkButton() always renders role="button";
        // Disabled() on a LinkButton also renders aria-disabled="true".
        private const string _exampleDocsHtml = """
            <div class="d-flex justify-content-around">
              <div class="card" style="width: 18rem;">
                <img src="https://picsum.photos/286/180" class="card-img-top" alt="...">

                <div class="card-body">
                  <h5 class="card-title">Card title</h5>
                  <p class="card-text">Some quick example text to build on the card title and make up the bulk of the card's content.</p>
                  <a href="#" class="btn btn-primary" role="button">Go somewhere</a>
                </div>
              </div>

              <div class="card" style="width: 18rem;" aria-hidden="true">
                <img src="https://picsum.photos/286/180" class="card-img-top" alt="...">
                <div class="card-body">
                  <h5 class="card-title placeholder-glow">
                    <span class="placeholder col-6"></span>
                  </h5>
                  <p class="card-text placeholder-glow">
                    <span class="placeholder col-7"></span>
                    <span class="placeholder col-4"></span>
                    <span class="placeholder col-4"></span>
                    <span class="placeholder col-6"></span>
                    <span class="placeholder col-8"></span>
                  </p>
                  <a href="#" tabindex="-1" class="btn btn-primary disabled placeholder col-6" role="button" aria-disabled="true"></a>
                </div>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task Example_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Example");
            var expected = HtmlAssert.ParseFragments(_exampleDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region How it works
        // Copied from the Bootstrap 5.2 docs, "How it works" example.
        // Deviations: LinkButton() always renders role="button"; Disabled() on a LinkButton also renders aria-disabled="true".
        private const string _howItWorksDocsHtml = """
            <p aria-hidden="true">
              <span class="placeholder col-6"></span>
            </p>

            <a href="#" tabindex="-1" class="btn btn-primary disabled placeholder col-4" aria-hidden="true" role="button" aria-disabled="true"></a>
            """;

        [TestMethod]
        public async Task HowItWorks_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("How it works");
            var expected = HtmlAssert.ParseFragments(_howItWorksDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Width
        // Copied from the Bootstrap 5.2 docs, "Width" example.
        private const string _widthDocsHtml = """
            <span class="placeholder col-6"></span>
            <span class="placeholder w-75"></span>
            <span class="placeholder" style="width: 25%;"></span>
            """;

        [TestMethod]
        public async Task Width_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Width");
            var expected = HtmlAssert.ParseFragments(_widthDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Color
        // Copied from the Bootstrap 5.2 docs, "Color" example.
        private const string _colorDocsHtml = """
            <span class="placeholder col-12"></span>

            <span class="placeholder col-12 bg-primary"></span>
            <span class="placeholder col-12 bg-secondary"></span>
            <span class="placeholder col-12 bg-success"></span>
            <span class="placeholder col-12 bg-danger"></span>
            <span class="placeholder col-12 bg-warning"></span>
            <span class="placeholder col-12 bg-info"></span>
            <span class="placeholder col-12 bg-light"></span>
            <span class="placeholder col-12 bg-dark"></span>
            """;

        [TestMethod]
        public async Task Color_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Color");
            var expected = HtmlAssert.ParseFragments(_colorDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Sizing
        // Copied from the Bootstrap 5.2 docs, "Sizing" example.
        private const string _sizingDocsHtml = """
            <span class="placeholder col-12 placeholder-lg"></span>
            <span class="placeholder col-12"></span>
            <span class="placeholder col-12 placeholder-sm"></span>
            <span class="placeholder col-12 placeholder-xs"></span>
            """;

        [TestMethod]
        public async Task Sizing_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Sizing");
            var expected = HtmlAssert.ParseFragments(_sizingDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Animation
        // Copied from the Bootstrap 5.2 docs, "Animation" example.
        private const string _animationDocsHtml = """
            <p class="placeholder-glow">
              <span class="placeholder col-12"></span>
            </p>

            <p class="placeholder-wave">
              <span class="placeholder col-12"></span>
            </p>
            """;

        [TestMethod]
        public async Task Animation_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Animation");
            var expected = HtmlAssert.ParseFragments(_animationDocsHtml);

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
