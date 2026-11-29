using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Navs.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Navs and tabs docs (https://getbootstrap.com/docs/5.2/components/navs-tabs/).
    /// The "JavaScript behavior" examples (tab panes) are not part of the view and are not tested here.
    /// </summary>
    [TestClass]
    public class NavsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Navs";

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

        #region Base nav
        [TestMethod]
        public async Task BaseNav_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Base nav", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <ul class="nav">
                  <li class="nav-item">
                    <a class="nav-link active" aria-current="page" href="#">Active</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link disabled">Disabled</a>
                  </li>
                </ul>

                <nav class="nav">
                  <a class="nav-link active" aria-current="page" href="#">Active</a>
                  <a class="nav-link" href="#">Link</a>
                  <a class="nav-link" href="#">Link</a>
                  <a class="nav-link disabled">Disabled</a>
                </nav>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Horizontal alignment
        [TestMethod]
        public async Task HorizontalAlignment_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Horizontal alignment", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <ul class="nav justify-content-center">
                  <li class="nav-item">
                    <a class="nav-link active" aria-current="page" href="#">Active</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link disabled">Disabled</a>
                  </li>
                </ul>

                <ul class="nav justify-content-end">
                  <li class="nav-item">
                    <a class="nav-link active" aria-current="page" href="#">Active</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link disabled">Disabled</a>
                  </li>
                </ul>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Vertical
        [TestMethod]
        public async Task Vertical_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Vertical", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <ul class="nav flex-column">
                  <li class="nav-item">
                    <a class="nav-link active" aria-current="page" href="#">Active</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link disabled">Disabled</a>
                  </li>
                </ul>

                <nav class="nav flex-column">
                  <a class="nav-link active" aria-current="page" href="#">Active</a>
                  <a class="nav-link" href="#">Link</a>
                  <a class="nav-link" href="#">Link</a>
                  <a class="nav-link disabled">Disabled</a>
                </nav>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Tabs
        [TestMethod]
        public async Task Tabs_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Tabs", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <ul class="nav nav-tabs">
                  <li class="nav-item">
                    <a class="nav-link active" aria-current="page" href="#">Active</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link disabled">Disabled</a>
                  </li>
                </ul>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Pills
        [TestMethod]
        public async Task Pills_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Pills", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <ul class="nav nav-pills">
                  <li class="nav-item">
                    <a class="nav-link active" aria-current="page" href="#">Active</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link disabled">Disabled</a>
                  </li>
                </ul>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Fill and justify
        [TestMethod]
        public async Task FillAndJustify_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Fill and justify", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <ul class="nav nav-pills nav-fill">
                  <li class="nav-item">
                    <a class="nav-link active" aria-current="page" href="#">Active</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Much longer nav link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link disabled">Disabled</a>
                  </li>
                </ul>

                <nav class="nav nav-pills nav-fill">
                  <a class="nav-link active" aria-current="page" href="#">Active</a>
                  <a class="nav-link" href="#">Much longer nav link</a>
                  <a class="nav-link" href="#">Link</a>
                  <a class="nav-link disabled">Disabled</a>
                </nav>

                <ul class="nav nav-pills nav-justified">
                  <li class="nav-item">
                    <a class="nav-link active" aria-current="page" href="#">Active</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Much longer nav link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link disabled">Disabled</a>
                  </li>
                </ul>

                <nav class="nav nav-pills nav-justified">
                  <a class="nav-link active" aria-current="page" href="#">Active</a>
                  <a class="nav-link" href="#">Much longer nav link</a>
                  <a class="nav-link" href="#">Link</a>
                  <a class="nav-link disabled">Disabled</a>
                </nav>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Working with flex utilities
        [TestMethod]
        public async Task WorkingWithFlexUtilities_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Working with flex utilities", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <nav class="nav nav-pills flex-column flex-sm-row">
                  <a class="flex-sm-fill text-sm-center nav-link active" aria-current="page" href="#">Active</a>
                  <a class="flex-sm-fill text-sm-center nav-link" href="#">Longer nav link</a>
                  <a class="flex-sm-fill text-sm-center nav-link" href="#">Link</a>
                  <a class="flex-sm-fill text-sm-center nav-link disabled">Disabled</a>
                </nav>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Using dropdowns
        [TestMethod]
        public async Task TabsWithDropdowns_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Tabs with dropdowns", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <ul class="nav nav-tabs">
                  <li class="nav-item">
                    <a class="nav-link active" aria-current="page" href="#">Active</a>
                  </li>
                  <li class="nav-item dropdown">
                    <a class="nav-link dropdown-toggle" data-bs-toggle="dropdown" href="#" role="button" aria-expanded="false">Dropdown</a>
                    <ul class="dropdown-menu">
                      <li><a class="dropdown-item" href="#">Action</a></li>
                      <li><a class="dropdown-item" href="#">Another action</a></li>
                      <li><a class="dropdown-item" href="#">Something else here</a></li>
                      <li><hr class="dropdown-divider"></li>
                      <li><a class="dropdown-item" href="#">Separated link</a></li>
                    </ul>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link disabled">Disabled</a>
                  </li>
                </ul>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task PillsWithDropdowns_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Pills with dropdowns", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <ul class="nav nav-pills">
                  <li class="nav-item">
                    <a class="nav-link active" aria-current="page" href="#">Active</a>
                  </li>
                  <li class="nav-item dropdown">
                    <a class="nav-link dropdown-toggle" data-bs-toggle="dropdown" href="#" role="button" aria-expanded="false">Dropdown</a>
                    <ul class="dropdown-menu">
                      <li><a class="dropdown-item" href="#">Action</a></li>
                      <li><a class="dropdown-item" href="#">Another action</a></li>
                      <li><a class="dropdown-item" href="#">Something else here</a></li>
                      <li><hr class="dropdown-divider"></li>
                      <li><a class="dropdown-item" href="#">Separated link</a></li>
                    </ul>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link" href="#">Link</a>
                  </li>
                  <li class="nav-item">
                    <a class="nav-link disabled">Disabled</a>
                  </li>
                </ul>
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
