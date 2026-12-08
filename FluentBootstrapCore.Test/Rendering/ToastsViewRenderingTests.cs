using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Toasts.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Toasts docs (https://getbootstrap.com/docs/5.2/components/toasts/).
    /// A section gets its test when it is converted to the fluent API.
    /// </summary>
    [TestClass]
    public class ToastsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Toasts";

        // The docs use src="..." for the header image; the view uses a small inline svg so that the image is visible.
        private const string _toastImage = "data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='20' height='20'%3E%3Crect width='100%25' height='100%25' fill='%23007aff'/%3E%3C/svg%3E";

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

        #region Basic
        // Copied from the Bootstrap 5.2 docs, "Basic" example.
        // Deviations: the docs' rendered example has the "show" class (otherwise the toast stays hidden),
        // and the image source is the inline svg of the view instead of "...".
        private const string _basicDocsHtml = $"""
            <div class="toast show" role="alert" aria-live="assertive" aria-atomic="true">
              <div class="toast-header">
                <img src="{_toastImage}" class="rounded me-2" alt="...">
                <strong class="me-auto">Bootstrap</strong>
                <small>11 mins ago</small>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
              </div>
              <div class="toast-body">
                Hello, world! This is a toast message.
              </div>
            </div>
            """;

        [TestMethod]
        public async Task Basic_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Basic", 3);
            var expected = HtmlAssert.ParseFragments(_basicDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Live example
        // Copied from the Bootstrap 5.2 docs, "Live example" example.
        // Deviation: the image source is the inline svg of the view instead of "...".
        private const string _liveExampleDocsHtml = $"""
            <button type="button" class="btn btn-primary" id="liveToastBtn">Show live toast</button>

            <div class="toast-container position-fixed bottom-0 end-0 p-3">
              <div id="liveToast" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
                <div class="toast-header">
                  <img src="{_toastImage}" class="rounded me-2" alt="...">
                  <strong class="me-auto">Bootstrap</strong>
                  <small>11 mins ago</small>
                  <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
                </div>
                <div class="toast-body">
                  Hello, world! This is a toast message.
                </div>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task LiveExample_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Live example", 3);
            var expected = HtmlAssert.ParseFragments(_liveExampleDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Translucent
        // Copied from the Bootstrap 5.2 docs, "Translucent" example.
        // Deviations: the docs' rendered example has the "show" class, and the image source is the inline svg of the view instead of "...".
        // The toast is wrapped in a dark box (the docs show it on a dark background), because the translucent
        // background is only visible on a non-white background.
        private const string _translucentDocsHtml = $"""
            <div class="bg-dark p-3">
              <div class="toast show" role="alert" aria-live="assertive" aria-atomic="true">
                <div class="toast-header">
                  <img src="{_toastImage}" class="rounded me-2" alt="...">
                  <strong class="me-auto">Bootstrap</strong>
                  <small class="text-muted">11 mins ago</small>
                  <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
                </div>
                <div class="toast-body">
                  Hello, world! This is a toast message.
                </div>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task Translucent_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Translucent", 3);
            var expected = HtmlAssert.ParseFragments(_translucentDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Stacking
        // Copied from the Bootstrap 5.2 docs, "Stacking" example.
        // Deviations: the docs' rendered example has the "show" class, and the image source is the inline svg of the view instead of "...".
        private const string _stackingDocsHtml = $"""
            <div class="toast-container position-static">
              <div class="toast show" role="alert" aria-live="assertive" aria-atomic="true">
                <div class="toast-header">
                  <img src="{_toastImage}" class="rounded me-2" alt="...">
                  <strong class="me-auto">Bootstrap</strong>
                  <small class="text-muted">just now</small>
                  <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
                </div>
                <div class="toast-body">
                  See? Just like this.
                </div>
              </div>

              <div class="toast show" role="alert" aria-live="assertive" aria-atomic="true">
                <div class="toast-header">
                  <img src="{_toastImage}" class="rounded me-2" alt="...">
                  <strong class="me-auto">Bootstrap</strong>
                  <small class="text-muted">2 seconds ago</small>
                  <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
                </div>
                <div class="toast-body">
                  Heads up, toasts will stack automatically
                </div>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task Stacking_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Stacking", 3);
            var expected = HtmlAssert.ParseFragments(_stackingDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Custom content
        // Copied from the Bootstrap 5.2 docs, "Custom content" examples (two examples; the hr that separates them in the view is skipped by the section helper).
        // Deviation: the docs' rendered examples have the "show" class.
        private const string _customContentDocsHtml = """
            <div class="toast align-items-center show" role="alert" aria-live="assertive" aria-atomic="true">
              <div class="d-flex">
                <div class="toast-body">
                  Hello, world! This is a toast message.
                </div>
                <button type="button" class="btn-close me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
              </div>
            </div>
            <div class="toast show" role="alert" aria-live="assertive" aria-atomic="true">
              <div class="toast-body">
                Hello, world! This is a toast message.
                <div class="mt-2 pt-2 border-top">
                  <button type="button" class="btn btn-primary btn-sm">Take action</button>
                  <button type="button" class="btn btn-secondary btn-sm" data-bs-dismiss="toast">Close</button>
                </div>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task CustomContent_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Custom content", 3);
            var expected = HtmlAssert.ParseFragments(_customContentDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Color schemes
        // Copied from the Bootstrap 5.2 docs, "Color schemes" example.
        // Deviation: the docs' rendered example has the "show" class.
        private const string _colorSchemesDocsHtml = """
            <div class="toast align-items-center text-bg-primary border-0 show" role="alert" aria-live="assertive" aria-atomic="true">
              <div class="d-flex">
                <div class="toast-body">
                  Hello, world! This is a toast message.
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task ColorSchemes_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Color schemes", 3);
            var expected = HtmlAssert.ParseFragments(_colorSchemesDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Placement
        // Copied from the Bootstrap 5.2 docs, "Placement" examples (the hr's between the examples in the view are skipped by the section helper).
        // Deviations: the docs' rendered examples have the "show" class; the image source is the inline svg of the view instead of "...";
        // the toast of the first example is a bare div.toast in the docs, while the Toast component always renders role/aria-live/aria-atomic;
        // the examples are wrapped in div.bd-example-toasts (min-height), which is the docs' preview box;
        // the docs' code comments are not part of the HTML.
        private const string _placementDocsHtml = $"""
            <form>
              <div class="mb-3">
                <label for="selectToastPlacement">Toast placement</label>
                <select class="form-select mt-2" id="selectToastPlacement">
                  <option value="" selected>Select a position...</option>
                  <option value="top-0 start-0">Top left</option>
                  <option value="top-0 start-50 translate-middle-x">Top center</option>
                  <option value="top-0 end-0">Top right</option>
                  <option value="top-50 start-0 translate-middle-y">Middle left</option>
                  <option value="top-50 start-50 translate-middle">Middle center</option>
                  <option value="top-50 end-0 translate-middle-y">Middle right</option>
                  <option value="bottom-0 start-0">Bottom left</option>
                  <option value="bottom-0 start-50 translate-middle-x">Bottom center</option>
                  <option value="bottom-0 end-0">Bottom right</option>
                </select>
              </div>
            </form>
            <div aria-live="polite" aria-atomic="true" class="bg-dark position-relative bd-example-toasts">
              <div class="toast-container p-3" id="toastPlacement">
                <div class="toast show" role="alert" aria-live="assertive" aria-atomic="true">
                  <div class="toast-header">
                    <img src="{_toastImage}" class="rounded me-2" alt="...">
                    <strong class="me-auto">Bootstrap</strong>
                    <small>11 mins ago</small>
                  </div>
                  <div class="toast-body">
                    Hello, world! This is a toast message.
                  </div>
                </div>
              </div>
            </div>
            <div class="bd-example-toasts p-0">
              <div aria-live="polite" aria-atomic="true" class="position-relative">
                <div class="toast-container top-0 end-0 p-3">
                  <div class="toast show" role="alert" aria-live="assertive" aria-atomic="true">
                    <div class="toast-header">
                      <img src="{_toastImage}" class="rounded me-2" alt="...">
                      <strong class="me-auto">Bootstrap</strong>
                      <small class="text-muted">just now</small>
                      <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
                    </div>
                    <div class="toast-body">
                      See? Just like this.
                    </div>
                  </div>

                  <div class="toast show" role="alert" aria-live="assertive" aria-atomic="true">
                    <div class="toast-header">
                      <img src="{_toastImage}" class="rounded me-2" alt="...">
                      <strong class="me-auto">Bootstrap</strong>
                      <small class="text-muted">2 seconds ago</small>
                      <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
                    </div>
                    <div class="toast-body">
                      Heads up, toasts will stack automatically
                    </div>
                  </div>
                </div>
              </div>
            </div>
            <div class="bd-example-toasts p-0 d-flex">
              <div aria-live="polite" aria-atomic="true" class="d-flex justify-content-center align-items-center w-100">
                <div class="toast show" role="alert" aria-live="assertive" aria-atomic="true">
                  <div class="toast-header">
                    <img src="{_toastImage}" class="rounded me-2" alt="...">
                    <strong class="me-auto">Bootstrap</strong>
                    <small>11 mins ago</small>
                    <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
                  </div>
                  <div class="toast-body">
                    Hello, world! This is a toast message.
                  </div>
                </div>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task Placement_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Placement", 2);
            var expected = HtmlAssert.ParseFragments(_placementDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Accessibility
        // Copied from the Bootstrap 5.2 docs, "Accessibility" example (the toast that stays until it is dismissed).
        // Deviations: the docs' rendered example has the "show" class, and the image source is the inline svg of the view instead of "...".
        private const string _accessibilityDocsHtml = $"""
            <div role="alert" aria-live="assertive" aria-atomic="true" class="toast show" data-bs-autohide="false">
              <div class="toast-header">
                <img src="{_toastImage}" class="rounded me-2" alt="...">
                <strong class="me-auto">Bootstrap</strong>
                <small>11 mins ago</small>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
              </div>
              <div class="toast-body">
                Hello, world! This is a toast message.
              </div>
            </div>
            """;

        [TestMethod]
        public async Task Accessibility_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Accessibility", 2);
            var expected = HtmlAssert.ParseFragments(_accessibilityDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        private async Task<IDocument> GetDocumentAsync(string? url = null)
        {
            using var client = _factory.CreateClient();
            using var response = await client.GetAsync(url ?? _viewUrl, TestContext.CancellationToken);
            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync(TestContext.CancellationToken);
            TestContext.WriteLine(html);

            return HtmlAssert.ParseDocument(html);
        }

        /// <summary>
        /// Returns the elements that follow the heading with the given text and level, up to the next heading.
        /// </summary>
        private async Task<List<IElement>> GetSectionAsync(string heading, int level)
        {
            var document = await GetDocumentAsync();
            return HtmlAssert.GetElementsAfterHeading(document, heading, level);
        }
    }
}
