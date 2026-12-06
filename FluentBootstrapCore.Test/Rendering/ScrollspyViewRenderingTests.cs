using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Scrollspy.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Scrollspy docs (https://getbootstrap.com/docs/5.2/components/scrollspy/).
    /// </summary>
    [TestClass]
    public class ScrollspyViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Scrollspy";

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

        #region Navbar
        // Copied from the Bootstrap 5.2 docs, "Navbar" example. The docs code shows <p>...</p>;
        // the placeholder text of the live example is used here.
        private const string _navbarDocsHtml = """
            <nav id="navbar-example2" class="navbar bg-light px-3 mb-3">
              <a class="navbar-brand" href="#">Navbar</a>
              <ul class="nav nav-pills">
                <li class="nav-item">
                  <a class="nav-link" href="#scrollspyHeading1">First</a>
                </li>
                <li class="nav-item">
                  <a class="nav-link" href="#scrollspyHeading2">Second</a>
                </li>
                <li class="nav-item dropdown">
                  <a class="nav-link dropdown-toggle" data-bs-toggle="dropdown" href="#" role="button" aria-expanded="false">Dropdown</a>
                  <ul class="dropdown-menu">
                    <li><a class="dropdown-item" href="#scrollspyHeading3">Third</a></li>
                    <li><a class="dropdown-item" href="#scrollspyHeading4">Fourth</a></li>
                    <li><hr class="dropdown-divider"></li>
                    <li><a class="dropdown-item" href="#scrollspyHeading5">Fifth</a></li>
                  </ul>
                </li>
              </ul>
            </nav>
            <div data-bs-spy="scroll" data-bs-target="#navbar-example2" data-bs-root-margin="0px 0px -40%" data-bs-smooth-scroll="true" class="scrollspy-example bg-light p-3 rounded-2" tabindex="0">
              <h4 id="scrollspyHeading1">First heading</h4>
              <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
              <h4 id="scrollspyHeading2">Second heading</h4>
              <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
              <h4 id="scrollspyHeading3">Third heading</h4>
              <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
              <h4 id="scrollspyHeading4">Fourth heading</h4>
              <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
              <h4 id="scrollspyHeading5">Fifth heading</h4>
              <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
            </div>
            """;

        [TestMethod]
        public async Task Navbar_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Navbar");
            var expected = HtmlAssert.ParseFragments(_navbarDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Nested nav
        // Copied from the Bootstrap 5.2 docs, "Nested nav" example. The docs code shows <p>...</p>;
        // the placeholder texts of the live example are used here.
        private const string _nestedNavDocsHtml = """
            <div class="row">
              <div class="col-4">
                <nav id="navbar-example3" class="h-100 flex-column align-items-stretch pe-4 border-end">
                  <nav class="nav nav-pills flex-column">
                    <a class="nav-link" href="#item-1">Item 1</a>
                    <nav class="nav nav-pills flex-column">
                      <a class="nav-link ms-3 my-1" href="#item-1-1">Item 1-1</a>
                      <a class="nav-link ms-3 my-1" href="#item-1-2">Item 1-2</a>
                    </nav>
                    <a class="nav-link" href="#item-2">Item 2</a>
                    <a class="nav-link" href="#item-3">Item 3</a>
                    <nav class="nav nav-pills flex-column">
                      <a class="nav-link ms-3 my-1" href="#item-3-1">Item 3-1</a>
                      <a class="nav-link ms-3 my-1" href="#item-3-2">Item 3-2</a>
                    </nav>
                  </nav>
                </nav>
              </div>

              <div class="col-8">
                <div data-bs-spy="scroll" data-bs-target="#navbar-example3" data-bs-smooth-scroll="true" class="scrollspy-example-2" tabindex="0">
                  <div id="item-1">
                    <h4>Item 1</h4>
                    <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                    <p>Keep in mind that the JavaScript plugin tries to pick the right element among all that may be visible. Multiple visible scrollspy targets at the same time may cause some issues.</p>
                  </div>
                  <div id="item-1-1">
                    <h5>Item 1-1</h5>
                    <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                    <p>Keep in mind that the JavaScript plugin tries to pick the right element among all that may be visible. Multiple visible scrollspy targets at the same time may cause some issues.</p>
                  </div>
                  <div id="item-1-2">
                    <h5>Item 1-2</h5>
                    <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                    <p>Keep in mind that the JavaScript plugin tries to pick the right element among all that may be visible. Multiple visible scrollspy targets at the same time may cause some issues.</p>
                  </div>
                  <div id="item-2">
                    <h4>Item 2</h4>
                    <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                    <p>Keep in mind that the JavaScript plugin tries to pick the right element among all that may be visible. Multiple visible scrollspy targets at the same time may cause some issues.</p>
                  </div>
                  <div id="item-3">
                    <h4>Item 3</h4>
                    <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                    <p>Keep in mind that the JavaScript plugin tries to pick the right element among all that may be visible. Multiple visible scrollspy targets at the same time may cause some issues.</p>
                  </div>
                  <div id="item-3-1">
                    <h5>Item 3-1</h5>
                    <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                    <p>Keep in mind that the JavaScript plugin tries to pick the right element among all that may be visible. Multiple visible scrollspy targets at the same time may cause some issues.</p>
                  </div>
                  <div id="item-3-2">
                    <h5>Item 3-2</h5>
                    <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                    <p>Keep in mind that the JavaScript plugin tries to pick the right element among all that may be visible. Multiple visible scrollspy targets at the same time may cause some issues.</p>
                  </div>
                </div>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task NestedNav_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Nested nav");
            var expected = HtmlAssert.ParseFragments(_nestedNavDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region List group
        // Copied from the Bootstrap 5.2 docs, "List group" example. The docs code shows <p>...</p>;
        // the placeholder text of the live example is used here.
        private const string _listGroupDocsHtml = """
            <div class="row">
              <div class="col-4">
                <div id="list-example" class="list-group">
                  <a class="list-group-item list-group-item-action" href="#list-item-1">Item 1</a>
                  <a class="list-group-item list-group-item-action" href="#list-item-2">Item 2</a>
                  <a class="list-group-item list-group-item-action" href="#list-item-3">Item 3</a>
                  <a class="list-group-item list-group-item-action" href="#list-item-4">Item 4</a>
                </div>
              </div>
              <div class="col-8">
                <div data-bs-spy="scroll" data-bs-target="#list-example" data-bs-smooth-scroll="true" class="scrollspy-example" tabindex="0">
                  <h4 id="list-item-1">Item 1</h4>
                  <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                  <h4 id="list-item-2">Item 2</h4>
                  <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                  <h4 id="list-item-3">Item 3</h4>
                  <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                  <h4 id="list-item-4">Item 4</h4>
                  <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                </div>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task ListGroup_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("List group");
            var expected = HtmlAssert.ParseFragments(_listGroupDocsHtml);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Simple anchors
        // Copied from the Bootstrap 5.2 docs, "Simple anchors" example. The docs code shows <p>...</p>;
        // the placeholder text of the live example is used here.
        private const string _simpleAnchorsDocsHtml = """
            <div class="row">
              <div class="col-4">
                <div id="simple-list-example" class="d-flex flex-column gap-2 simple-list-example-scrollspy text-center">
                  <a class="p-1 rounded" href="#simple-list-item-1">Item 1</a>
                  <a class="p-1 rounded" href="#simple-list-item-2">Item 2</a>
                  <a class="p-1 rounded" href="#simple-list-item-3">Item 3</a>
                  <a class="p-1 rounded" href="#simple-list-item-4">Item 4</a>
                  <a class="p-1 rounded" href="#simple-list-item-5">Item 5</a>
                </div>
              </div>
              <div class="col-8">
                <div data-bs-spy="scroll" data-bs-target="#simple-list-example" data-bs-offset="0" data-bs-smooth-scroll="true" class="scrollspy-example" tabindex="0">
                  <h4 id="simple-list-item-1">Item 1</h4>
                  <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                  <h4 id="simple-list-item-2">Item 2</h4>
                  <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                  <h4 id="simple-list-item-3">Item 3</h4>
                  <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                  <h4 id="simple-list-item-4">Item 4</h4>
                  <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                  <h4 id="simple-list-item-5">Item 5</h4>
                  <p>This is some placeholder content for the scrollspy page. Note that as you scroll down the page, the appropriate navigation link is highlighted. It's repeated throughout the component example. We keep adding some more example copy here to emphasize the scrolling and highlighting.</p>
                </div>
              </div>
            </div>
            """;

        [TestMethod]
        public async Task SimpleAnchors_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionAsync("Simple anchors");
            var expected = HtmlAssert.ParseFragments(_simpleAnchorsDocsHtml);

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
