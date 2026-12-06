using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/ProgressBars.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Progress docs (https://getbootstrap.com/docs/5.2/components/progress/).
    /// </summary>
    [TestClass]
    public class ProgressBarViewRenderingTests
    {
        private const string _viewUrl = "/Tests/ProgressBars";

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

        #region How it works
        // Copied from the Bootstrap 5.2 docs, "How it works" (the five examples and the width utility example).
        private const string _howItWorksDocsHtml = """
            <div class="progress">
              <div class="progress-bar" role="progressbar" aria-label="Basic example" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            <div class="progress">
              <div class="progress-bar" role="progressbar" aria-label="Basic example" style="width: 25%" aria-valuenow="25" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            <div class="progress">
              <div class="progress-bar" role="progressbar" aria-label="Basic example" style="width: 50%" aria-valuenow="50" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            <div class="progress">
              <div class="progress-bar" role="progressbar" aria-label="Basic example" style="width: 75%" aria-valuenow="75" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            <div class="progress">
              <div class="progress-bar" role="progressbar" aria-label="Basic example" style="width: 100%" aria-valuenow="100" aria-valuemin="0" aria-valuemax="100"></div>
            </div>

            <div class="progress">
              <div class="progress-bar w-75" role="progressbar" aria-label="Basic example" aria-valuenow="75" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            """;

        [TestMethod]
        public async Task HowItWorks_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("How it works");
            var expected = HtmlAssert.ParseFragments(_howItWorksDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Labels
        // Copied from the Bootstrap 5.2 docs, "Labels" example.
        private const string _labelsDocsHtml = """
            <div class="progress">
              <div class="progress-bar" role="progressbar" aria-label="Example with label" style="width: 25%;" aria-valuenow="25" aria-valuemin="0" aria-valuemax="100">25%</div>
            </div>
            """;

        [TestMethod]
        public async Task Labels_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Labels");
            var expected = HtmlAssert.ParseFragments(_labelsDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Height
        // Copied from the Bootstrap 5.2 docs, "Height" example.
        private const string _heightDocsHtml = """
            <div class="progress" style="height: 1px;">
              <div class="progress-bar" role="progressbar" aria-label="Example 1px high" style="width: 25%;" aria-valuenow="25" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            <div class="progress" style="height: 20px;">
              <div class="progress-bar" role="progressbar" aria-label="Example 20px high" style="width: 25%;" aria-valuenow="25" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            """;

        [TestMethod]
        public async Task Height_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Height");
            var expected = HtmlAssert.ParseFragments(_heightDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Backgrounds
        // Copied from the Bootstrap 5.2 docs, "Backgrounds" example.
        private const string _backgroundsDocsHtml = """
            <div class="progress">
              <div class="progress-bar bg-success" role="progressbar" aria-label="Success example" style="width: 25%" aria-valuenow="25" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            <div class="progress">
              <div class="progress-bar bg-info" role="progressbar" aria-label="Info example" style="width: 50%" aria-valuenow="50" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            <div class="progress">
              <div class="progress-bar bg-warning" role="progressbar" aria-label="Warning example" style="width: 75%" aria-valuenow="75" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            <div class="progress">
              <div class="progress-bar bg-danger" role="progressbar" aria-label="Danger example" style="width: 100%" aria-valuenow="100" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            """;

        [TestMethod]
        public async Task Backgrounds_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Backgrounds");
            var expected = HtmlAssert.ParseFragments(_backgroundsDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Multiple bars
        // Copied from the Bootstrap 5.2 docs, "Multiple bars" example.
        private const string _multipleBarsDocsHtml = """
            <div class="progress">
              <div class="progress-bar" role="progressbar" aria-label="Segment one" style="width: 15%" aria-valuenow="15" aria-valuemin="0" aria-valuemax="100"></div>
              <div class="progress-bar bg-success" role="progressbar" aria-label="Segment two" style="width: 30%" aria-valuenow="30" aria-valuemin="0" aria-valuemax="100"></div>
              <div class="progress-bar bg-info" role="progressbar" aria-label="Segment three" style="width: 20%" aria-valuenow="20" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            """;

        [TestMethod]
        public async Task MultipleBars_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Multiple bars");
            var expected = HtmlAssert.ParseFragments(_multipleBarsDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Striped
        // Copied from the Bootstrap 5.2 docs, "Striped" example.
        private const string _stripedDocsHtml = """
            <div class="progress">
              <div class="progress-bar progress-bar-striped" role="progressbar" aria-label="Default striped example" style="width: 10%" aria-valuenow="10" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            <div class="progress">
              <div class="progress-bar progress-bar-striped bg-success" role="progressbar" aria-label="Success striped example" style="width: 25%" aria-valuenow="25" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            <div class="progress">
              <div class="progress-bar progress-bar-striped bg-info" role="progressbar" aria-label="Info striped example" style="width: 50%" aria-valuenow="50" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            <div class="progress">
              <div class="progress-bar progress-bar-striped bg-warning" role="progressbar" aria-label="Warning striped example" style="width: 75%" aria-valuenow="75" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            <div class="progress">
              <div class="progress-bar progress-bar-striped bg-danger" role="progressbar" aria-label="Danger striped example" style="width: 100%" aria-valuenow="100" aria-valuemin="0" aria-valuemax="100"></div>
            </div>
            """;

        [TestMethod]
        public async Task Striped_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Striped");
            var expected = HtmlAssert.ParseFragments(_stripedDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Animated stripes
        // Copied from the Bootstrap 5.2 docs, "Animated stripes" example.
        private const string _animatedStripesDocsHtml = """
            <div class="progress">
              <div class="progress-bar progress-bar-striped progress-bar-animated" role="progressbar" aria-label="Animated striped example" aria-valuenow="75" aria-valuemin="0" aria-valuemax="100" style="width: 75%"></div>
            </div>
            """;

        [TestMethod]
        public async Task AnimatedStripes_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Animated stripes");
            var expected = HtmlAssert.ParseFragments(_animatedStripesDocsHtml);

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
