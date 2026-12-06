using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/OffCanvas.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Offcanvas docs (https://getbootstrap.com/docs/5.2/components/offcanvas/).
    /// A section gets its test when it is converted to the fluent API.
    /// </summary>
    [TestClass]
    public class OffCanvasViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Offcanvas";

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

        #region Offcanvas components
        // Copied from the Bootstrap 5.2 docs, "Offcanvas components" example.
        private const string _offcanvasComponentsDocsHtml = """
            <div class="offcanvas offcanvas-start show" tabindex="-1" id="offcanvas" aria-labelledby="offcanvasLabel">
              <div class="offcanvas-header">
                <h5 class="offcanvas-title" id="offcanvasLabel">Offcanvas</h5>
                <button type="button" class="btn-close" data-bs-dismiss="offcanvas" aria-label="Close"></button>
              </div>
              <div class="offcanvas-body">
                Content for the offcanvas goes here. You can place just about any Bootstrap component or custom elements here.
              </div>
            </div>
            """;

        [TestMethod]
        public async Task OffcanvasComponents_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Offcanvas components", 3);
            var expected = HtmlAssert.ParseFragments(_offcanvasComponentsDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Live demo
        // Copied from the Bootstrap 5.2 docs, "Live demo" example.
        // Deviation: the docs omit aria-expanded on the dropdown toggle; DropdownToggle() always renders aria-expanded="false"
        // (Bootstrap's JavaScript manages the attribute anyway), so it is added to the expected HTML.
        private const string _liveDemoDocsHtml = """
            <a class="btn btn-primary" data-bs-toggle="offcanvas" href="#offcanvasExample" role="button" aria-controls="offcanvasExample">
              Link with href
            </a>
            <button class="btn btn-primary" type="button" data-bs-toggle="offcanvas" data-bs-target="#offcanvasExample" aria-controls="offcanvasExample">
              Button with data-bs-target
            </button>

            <div class="offcanvas offcanvas-start" tabindex="-1" id="offcanvasExample" aria-labelledby="offcanvasExampleLabel">
              <div class="offcanvas-header">
                <h5 class="offcanvas-title" id="offcanvasExampleLabel">Offcanvas</h5>
                <button type="button" class="btn-close" data-bs-dismiss="offcanvas" aria-label="Close"></button>
              </div>
              <div class="offcanvas-body">
                <div>
                  Some text as placeholder. In real life you can have the elements you have chosen. Like, text, images, lists, etc.
                </div>
                <div class="dropdown mt-3">
                  <button class="btn btn-secondary dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">
                    Dropdown button
                  </button>
                  <ul class="dropdown-menu">
                    <li><a class="dropdown-item" href="#">Action</a></li>
                    <li><a class="dropdown-item" href="#">Another action</a></li>
                    <li><a class="dropdown-item" href="#">Something else here</a></li>
                  </ul>
                </div>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task LiveDemo_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Live demo", 3);
            var expected = HtmlAssert.ParseFragments(_liveDemoDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Body scrolling
        // Copied from the Bootstrap 5.2 docs, "Body scrolling" example.
        private const string _bodyScrollingDocsHtml = """
            <button class="btn btn-primary" type="button" data-bs-toggle="offcanvas" data-bs-target="#offcanvasScrolling" aria-controls="offcanvasScrolling">Enable body scrolling</button>

            <div class="offcanvas offcanvas-start" data-bs-scroll="true" data-bs-backdrop="false" tabindex="-1" id="offcanvasScrolling" aria-labelledby="offcanvasScrollingLabel">
              <div class="offcanvas-header">
                <h5 class="offcanvas-title" id="offcanvasScrollingLabel">Offcanvas with body scrolling</h5>
                <button type="button" class="btn-close" data-bs-dismiss="offcanvas" aria-label="Close"></button>
              </div>
              <div class="offcanvas-body">
                <p>Try scrolling the rest of the page to see this option in action.</p>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task BodyScrolling_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Body scrolling", 3);
            var expected = HtmlAssert.ParseFragments(_bodyScrollingDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Body scrolling and backdrop
        // Copied from the Bootstrap 5.2 docs, "Body scrolling and backdrop" example.
        private const string _bodyScrollingAndBackdropDocsHtml = """
            <button class="btn btn-primary" type="button" data-bs-toggle="offcanvas" data-bs-target="#offcanvasWithBothOptions" aria-controls="offcanvasWithBothOptions">Enable both scrolling &amp; backdrop</button>

            <div class="offcanvas offcanvas-start" data-bs-scroll="true" tabindex="-1" id="offcanvasWithBothOptions" aria-labelledby="offcanvasWithBothOptionsLabel">
              <div class="offcanvas-header">
                <h5 class="offcanvas-title" id="offcanvasWithBothOptionsLabel">Backdrop with scrolling</h5>
                <button type="button" class="btn-close" data-bs-dismiss="offcanvas" aria-label="Close"></button>
              </div>
              <div class="offcanvas-body">
                <p>Try scrolling the rest of the page to see this option in action.</p>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task BodyScrollingAndBackdrop_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Body scrolling and backdrop", 3);
            var expected = HtmlAssert.ParseFragments(_bodyScrollingAndBackdropDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Static backdrop
        // Copied from the Bootstrap 5.2 docs, "Static backdrop" example.
        private const string _staticBackdropDocsHtml = """
            <button class="btn btn-primary" type="button" data-bs-toggle="offcanvas" data-bs-target="#staticBackdrop" aria-controls="staticBackdrop">
              Toggle static offcanvas
            </button>

            <div class="offcanvas offcanvas-start" data-bs-backdrop="static" tabindex="-1" id="staticBackdrop" aria-labelledby="staticBackdropLabel">
              <div class="offcanvas-header">
                <h5 class="offcanvas-title" id="staticBackdropLabel">Offcanvas</h5>
                <button type="button" class="btn-close" data-bs-dismiss="offcanvas" aria-label="Close"></button>
              </div>
              <div class="offcanvas-body">
                <div>
                  I will not close if you click outside of me.
                </div>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task StaticBackdrop_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Static backdrop", 3);
            var expected = HtmlAssert.ParseFragments(_staticBackdropDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Dark offcanvas
        // Copied from the Bootstrap 5.2 docs, "Dark offcanvas" example.
        // Deviation: the docs have data-bs-dismiss="offcanvasDark" on the close button, which is a typo in the docs
        // (the value must be "offcanvas"); the white close button renders the correct value.
        private const string _darkOffcanvasDocsHtml = """
            <div class="offcanvas offcanvas-start show text-bg-dark" tabindex="-1" id="offcanvasDark" aria-labelledby="offcanvasDarkLabel">
              <div class="offcanvas-header">
                <h5 class="offcanvas-title" id="offcanvasDarkLabel">Offcanvas</h5>
                <button type="button" class="btn-close btn-close-white" data-bs-dismiss="offcanvas" aria-label="Close"></button>
              </div>
              <div class="offcanvas-body">
                <p>Place offcanvas content here.</p>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task DarkOffcanvas_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Dark offcanvas", 2);
            var expected = HtmlAssert.ParseFragments(_darkOffcanvasDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Responsive
        // Copied from the Bootstrap 5.2 docs, "Responsive" example.
        // Deviation: the docs' alert has no role attribute; Alert always renders role="alert", so it is added to the expected HTML.
        private const string _responsiveDocsHtml = """
            <button class="btn btn-primary d-lg-none" type="button" data-bs-toggle="offcanvas" data-bs-target="#offcanvasResponsive" aria-controls="offcanvasResponsive">Toggle offcanvas</button>

            <div class="alert alert-info d-none d-lg-block" role="alert">Resize your browser to show the responsive offcanvas toggle.</div>

            <div class="offcanvas-lg offcanvas-end" tabindex="-1" id="offcanvasResponsive" aria-labelledby="offcanvasResponsiveLabel">
              <div class="offcanvas-header">
                <h5 class="offcanvas-title" id="offcanvasResponsiveLabel">Responsive offcanvas</h5>
                <button type="button" class="btn-close" data-bs-dismiss="offcanvas" data-bs-target="#offcanvasResponsive" aria-label="Close"></button>
              </div>
              <div class="offcanvas-body">
                <p class="mb-0">This is content within an <code>.offcanvas-lg</code>.</p>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task Responsive_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Responsive", 2);
            var expected = HtmlAssert.ParseFragments(_responsiveDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Placement
        // Copied from the Bootstrap 5.2 docs, "Placement" example (top, right, bottom).
        private const string _placementDocsHtml = """
            <button class="btn btn-primary" type="button" data-bs-toggle="offcanvas" data-bs-target="#offcanvasTop" aria-controls="offcanvasTop">Toggle top offcanvas</button>

            <div class="offcanvas offcanvas-top" tabindex="-1" id="offcanvasTop" aria-labelledby="offcanvasTopLabel">
              <div class="offcanvas-header">
                <h5 class="offcanvas-title" id="offcanvasTopLabel">Offcanvas top</h5>
                <button type="button" class="btn-close" data-bs-dismiss="offcanvas" aria-label="Close"></button>
              </div>
              <div class="offcanvas-body">
                ...
              </div>
            </div>

            <button class="btn btn-primary" type="button" data-bs-toggle="offcanvas" data-bs-target="#offcanvasRight" aria-controls="offcanvasRight">Toggle right offcanvas</button>

            <div class="offcanvas offcanvas-end" tabindex="-1" id="offcanvasRight" aria-labelledby="offcanvasRightLabel">
              <div class="offcanvas-header">
                <h5 class="offcanvas-title" id="offcanvasRightLabel">Offcanvas right</h5>
                <button type="button" class="btn-close" data-bs-dismiss="offcanvas" aria-label="Close"></button>
              </div>
              <div class="offcanvas-body">
                ...
              </div>
            </div>

            <button class="btn btn-primary" type="button" data-bs-toggle="offcanvas" data-bs-target="#offcanvasBottom" aria-controls="offcanvasBottom">Toggle bottom offcanvas</button>

            <div class="offcanvas offcanvas-bottom" tabindex="-1" id="offcanvasBottom" aria-labelledby="offcanvasBottomLabel">
              <div class="offcanvas-header">
                <h5 class="offcanvas-title" id="offcanvasBottomLabel">Offcanvas bottom</h5>
                <button type="button" class="btn-close" data-bs-dismiss="offcanvas" aria-label="Close"></button>
              </div>
              <div class="offcanvas-body small">
                ...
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
