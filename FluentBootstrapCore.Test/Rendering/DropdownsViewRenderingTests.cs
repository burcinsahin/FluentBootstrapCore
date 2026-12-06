using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Globalization;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Dropdowns.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Dropdown docs (https://getbootstrap.com/docs/5.2/components/dropdowns/).
    /// The "CSS" and "JavaScript behavior" sections have no example in the view and are not tested.
    /// The "Forms" section is not tested because the library generates dynamic input ids
    /// that cannot be matched against static expected HTML.
    /// </summary>
    [TestClass]
    public class DropdownsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Dropdowns";

        private static readonly string[] _states = ["primary", "secondary", "success", "info", "warning", "danger"];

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

        // ── Helpers ───────────────────────────────────────────────────────────

        /// <summary>Capitalizes the first letter using invariant culture (avoids Turkish i/İ issue).</summary>
        private static string Capitalize(string s) =>
            char.ToUpper(s[0], CultureInfo.InvariantCulture) + s[1..];

        private static string DropdownItems(params string[] texts) =>
            string.Join("\n", texts.Select(t =>
                $"""<li><a class="dropdown-item" href="#">{t}</a></li>"""));

        /// <summary>
        /// Renders N items followed by a divider and one final "last" item.
        /// Call as: DropdownItemsWithDivider("Action", "Another action", "Something else here", "Separated link")
        /// </summary>
        private static string DropdownItemsWithDivider(params string[] texts)
        {
            var regular = texts.Take(texts.Length - 1)
                               .Select(t => $"""<li><a class="dropdown-item" href="#">{t}</a></li>""");
            var last = $"""<li><a class="dropdown-item" href="#">{texts[^1]}</a></li>""";
            return string.Join("\n", regular) +
                   "\n" + """<li><hr class="dropdown-divider"></li>""" +
                   "\n" + last;
        }

        private static string StandardMenu(params string[] texts) => $"""
            <ul class="dropdown-menu">
              {DropdownItems(texts)}
            </ul>
            """;

        private static string ThreeActionMenuWithDivider() =>
            $"""
            <ul class="dropdown-menu">
              {DropdownItemsWithDivider("Action", "Another action", "Something else here", "Separated link")}
            </ul>
            """;

        // ── Single button ─────────────────────────────────────────────────────

        [TestMethod]
        public async Task SingleButton_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Single button", level: 3);

            var coloredGroups = string.Join("\n", _states.Select(s => $"""
                <div class="btn-group" role="group">
                  <button type="button" class="btn btn-{s} dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">{Capitalize(s)}</button>
                  {ThreeActionMenuWithDivider()}
                </div>
                """));

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="dropdown">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Dropdown button</button>
                    {StandardMenu("Action", "Another action", "Something else here")}
                  </div>
                  <br>
                  <div class="dropdown">
                    <a class="btn btn-secondary dropdown-toggle" href="#" role="button" data-bs-toggle="dropdown" aria-expanded="false">Dropdown link</a>
                    {StandardMenu("Action", "Another action", "Something else here")}
                  </div>
                  <br>
                  {coloredGroups}
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Split button ──────────────────────────────────────────────────────

        [TestMethod]
        public async Task SplitButton_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Split button", level: 3);

            var groups = string.Join("\n", _states.Select(s => $"""
                <div class="btn-group" role="group">
                  <button type="button" class="btn btn-{s}">{Capitalize(s)}</button>
                  <button type="button" class="btn btn-{s} dropdown-toggle dropdown-toggle-split" data-bs-toggle="dropdown" aria-expanded="false">
                    <span class="visually-hidden">Toggle Dropdown</span>
                  </button>
                  {ThreeActionMenuWithDivider()}
                </div>
                """));

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  {groups}
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Sizing ────────────────────────────────────────────────────────────

        [TestMethod]
        public async Task Sizing_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Sizing", level: 2);

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary btn-lg dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Large button</button>
                    {ThreeActionMenuWithDivider()}
                  </div>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary btn-lg">Large split button</button>
                    <button type="button" class="btn btn-secondary btn-lg dropdown-toggle dropdown-toggle-split" data-bs-toggle="dropdown" aria-expanded="false">
                      <span class="visually-hidden">Toggle Dropdown</span>
                    </button>
                    {ThreeActionMenuWithDivider()}
                  </div>
                  <br>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary btn-sm dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Small button</button>
                    {ThreeActionMenuWithDivider()}
                  </div>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary btn-sm">Small split button</button>
                    <button type="button" class="btn btn-secondary btn-sm dropdown-toggle dropdown-toggle-split" data-bs-toggle="dropdown" aria-expanded="false">
                      <span class="visually-hidden">Toggle Dropdown</span>
                    </button>
                    {ThreeActionMenuWithDivider()}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Dark dropdowns ────────────────────────────────────────────────────

        [TestMethod]
        public async Task DarkDropdowns_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Dark dropdowns", level: 2);

            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="dropdown">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Dropdown button</button>
                    <ul class="dropdown-menu dropdown-menu-dark">
                      <li><a class="dropdown-item active" aria-current="true" href="#">Action</a></li>
                      <li><a class="dropdown-item" href="#">Another action</a></li>
                      <li><a class="dropdown-item" href="#">Something else here</a></li>
                      <li><hr class="dropdown-divider"></li>
                      <li><a class="dropdown-item" href="#">Separated link</a></li>
                    </ul>
                  </div>
                  <br>
                  <nav class="navbar navbar-expand-lg navbar-dark bg-dark">
                    <div class="container-fluid">
                      <a class="navbar-brand" href="#">Navbar</a>
                      <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNavDarkDropdown" aria-controls="navbarNavDarkDropdown" aria-expanded="false" aria-label="Toggle navigation">
                        <span class="navbar-toggler-icon"></span>
                      </button>
                      <div class="collapse navbar-collapse" id="navbarNavDarkDropdown">
                        <ul class="navbar-nav">
                          <li class="nav-item dropdown">
                            <a class="nav-link dropdown-toggle" href="#" role="button" data-bs-toggle="dropdown" aria-expanded="false">Dropdown</a>
                            <ul class="dropdown-menu dropdown-menu-dark">
                              <li><a class="dropdown-item" href="#">Action</a></li>
                              <li><a class="dropdown-item" href="#">Another action</a></li>
                              <li><a class="dropdown-item" href="#">Something else here</a></li>
                            </ul>
                          </li>
                        </ul>
                      </div>
                    </div>
                  </nav>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Directions: Centered ──────────────────────────────────────────────

        [TestMethod]
        public async Task Centered_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Centered", level: 3);

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="dropdown-center">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Centered dropdown</button>
                    {StandardMenu("Action", "Action two", "Action three")}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Directions: Dropup ────────────────────────────────────────────────

        [TestMethod]
        public async Task Dropup_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Dropup", level: 3);

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="btn-group dropup" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Dropup</button>
                    {ThreeActionMenuWithDivider()}
                  </div>
                  <div class="btn-group dropup" role="group">
                    <button type="button" class="btn btn-secondary">Split dropup</button>
                    <button type="button" class="btn btn-secondary dropdown-toggle dropdown-toggle-split" data-bs-toggle="dropdown" aria-expanded="false">
                      <span class="visually-hidden">Toggle Dropdown</span>
                    </button>
                    {ThreeActionMenuWithDivider()}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Directions: Dropup centered ───────────────────────────────────────

        [TestMethod]
        public async Task DropupCentered_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Dropup centered", level: 3);

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="dropup-center dropup">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Centered dropup</button>
                    {StandardMenu("Action", "Action two", "Action three")}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Directions: Dropend ───────────────────────────────────────────────

        [TestMethod]
        public async Task Dropend_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Dropend", level: 3);

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="btn-group dropend" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Dropend</button>
                    {ThreeActionMenuWithDivider()}
                  </div>
                  <div class="btn-group dropend" role="group">
                    <button type="button" class="btn btn-secondary">Split dropend</button>
                    <button type="button" class="btn btn-secondary dropdown-toggle dropdown-toggle-split" data-bs-toggle="dropdown" aria-expanded="false">
                      <span class="visually-hidden">Toggle Dropend</span>
                    </button>
                    {ThreeActionMenuWithDivider()}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Directions: Dropstart ─────────────────────────────────────────────

        [TestMethod]
        public async Task Dropstart_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Dropstart", level: 3);

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="btn-group dropstart" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Dropstart</button>
                    {ThreeActionMenuWithDivider()}
                  </div>
                  <div class="btn-group dropstart" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle dropdown-toggle-split" data-bs-toggle="dropdown" aria-expanded="false">
                      <span class="visually-hidden">Toggle Dropstart</span>
                    </button>
                    {ThreeActionMenuWithDivider()}
                    <button type="button" class="btn btn-secondary">Split dropstart</button>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Menu items: Button items and non-interactive text ─────────────────

        [TestMethod]
        public async Task MenuItems_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Menu items", level: 2);

            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="dropdown">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Dropdown</button>
                    <ul class="dropdown-menu">
                      <li><button class="dropdown-item" type="button">Action</button></li>
                      <li><button class="dropdown-item" type="button">Another action</button></li>
                      <li><button class="dropdown-item" type="button">Something else here</button></li>
                    </ul>
                  </div>
                </div>
                <div>
                  <ul class="dropdown-menu d-block position-static">
                    <li><span class="dropdown-item-text">Dropdown item text</span></li>
                    <li><a class="dropdown-item" href="#">Action</a></li>
                    <li><a class="dropdown-item" href="#">Another action</a></li>
                    <li><a class="dropdown-item" href="#">Something else here</a></li>
                  </ul>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Menu items: Active ────────────────────────────────────────────────

        [TestMethod]
        public async Task ActiveMenuItem_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Active", level: 3);

            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <ul class="dropdown-menu d-block position-static">
                    <li><a class="dropdown-item" href="#">Regular link</a></li>
                    <li><a class="dropdown-item active" aria-current="true" href="#">Active link</a></li>
                    <li><a class="dropdown-item" href="#">Another link</a></li>
                  </ul>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Menu items: Disabled ──────────────────────────────────────────────

        [TestMethod]
        public async Task DisabledMenuItem_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Disabled", level: 3);

            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <ul class="dropdown-menu d-block position-static">
                    <li><a class="dropdown-item" href="#">Regular link</a></li>
                    <li><a class="dropdown-item disabled">Disabled link</a></li>
                    <li><a class="dropdown-item" href="#">Another link</a></li>
                  </ul>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Menu alignment ────────────────────────────────────────────────────

        [TestMethod]
        public async Task MenuAlignment_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Menu alignment", level: 2);

            const string buttonItems = """
                <li><button class="dropdown-item" type="button">Action</button></li>
                <li><button class="dropdown-item" type="button">Another action</button></li>
                <li><button class="dropdown-item" type="button">Something else here</button></li>
                """;

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Right-aligned menu example</button>
                    <ul class="dropdown-menu dropdown-menu-end">
                      {buttonItems}
                    </ul>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Responsive alignment ──────────────────────────────────────────────

        [TestMethod]
        public async Task ResponsiveAlignment_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Responsive alignment", level: 3);

            const string buttonItems = """
                <li><button class="dropdown-item" type="button">Action</button></li>
                <li><button class="dropdown-item" type="button">Another action</button></li>
                <li><button class="dropdown-item" type="button">Something else here</button></li>
                """;

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false" data-bs-display="static">Left-aligned but right aligned when large screen</button>
                    <ul class="dropdown-menu dropdown-menu-lg-end">
                      {buttonItems}
                    </ul>
                  </div>
                  <br>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false" data-bs-display="static">Right-aligned but left aligned when large screen</button>
                    <ul class="dropdown-menu dropdown-menu-end dropdown-menu-lg-start">
                      {buttonItems}
                    </ul>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Alignment options ─────────────────────────────────────────────────

        [TestMethod]
        public async Task AlignmentOptions_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Alignment options", level: 3);

            const string menuItems = """
                <li><a class="dropdown-item" href="#">Menu item</a></li>
                <li><a class="dropdown-item" href="#">Menu item</a></li>
                <li><a class="dropdown-item" href="#">Menu item</a></li>
                """;

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Dropdown</button>
                    <ul class="dropdown-menu">{menuItems}</ul>
                  </div>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Right-aligned menu</button>
                    <ul class="dropdown-menu dropdown-menu-end">{menuItems}</ul>
                  </div>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false" data-bs-display="static">Left-aligned, right-aligned lg</button>
                    <ul class="dropdown-menu dropdown-menu-lg-end">{menuItems}</ul>
                  </div>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false" data-bs-display="static">Right-aligned, left-aligned lg</button>
                    <ul class="dropdown-menu dropdown-menu-end dropdown-menu-lg-start">{menuItems}</ul>
                  </div>
                  <div class="btn-group dropstart" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Dropstart</button>
                    <ul class="dropdown-menu">{menuItems}</ul>
                  </div>
                  <div class="btn-group dropend" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Dropend</button>
                    <ul class="dropdown-menu">{menuItems}</ul>
                  </div>
                  <div class="btn-group dropup" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Dropup</button>
                    <ul class="dropdown-menu">{menuItems}</ul>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Menu content: Headers ─────────────────────────────────────────────

        [TestMethod]
        public async Task Headers_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Headers", level: 3);

            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <ul class="dropdown-menu d-block position-static">
                    <li><h6 class="dropdown-header">Dropdown header</h6></li>
                    <li><a class="dropdown-item" href="#">Action</a></li>
                    <li><a class="dropdown-item" href="#">Another action</a></li>
                  </ul>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Menu content: Dividers ────────────────────────────────────────────

        [TestMethod]
        public async Task Dividers_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Dividers", level: 3);

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <ul class="dropdown-menu d-block position-static">
                    {DropdownItemsWithDivider("Action", "Another action", "Something else here", "Separated link")}
                  </ul>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Menu content: Text ────────────────────────────────────────────────

        [TestMethod]
        public async Task Text_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Text", level: 3);

            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="dropdown-menu d-block position-static p-4 text-muted" style="max-width:200px">
                    <p>Some example text that's free-flowing within the dropdown menu.</p>
                    <p class="mb-0">And this is more example text.</p>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Dropdown options ──────────────────────────────────────────────────

        [TestMethod]
        public async Task DropdownOptions_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Dropdown options", level: 2);

            const string menuItems = """
                <li><a class="dropdown-item" href="#">Action</a></li>
                <li><a class="dropdown-item" href="#">Another action</a></li>
                <li><a class="dropdown-item" href="#">Something else here</a></li>
                """;

            const string menuItemsWithDivider = menuItems +
                "\n<li><hr class=\"dropdown-divider\"></li>" +
                "\n<li><a class=\"dropdown-item\" href=\"#\">Separated link</a></li>";

            var expected = HtmlAssert.ParseFragments($"""
                <div class="d-flex">
                  <div class="dropdown me-1">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false" data-bs-offset="10,20">Offset</button>
                    <ul class="dropdown-menu">
                      {menuItems}
                    </ul>
                  </div>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary">Reference</button>
                    <button type="button" class="btn btn-secondary dropdown-toggle dropdown-toggle-split" data-bs-toggle="dropdown" aria-expanded="false" data-bs-reference="parent">
                      <span class="visually-hidden">Toggle Dropdown</span>
                    </button>
                    <ul class="dropdown-menu">
                      {menuItemsWithDivider}
                    </ul>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Auto close behavior ───────────────────────────────────────────────

        [TestMethod]
        public async Task AutoCloseBehavior_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Auto close behavior", level: 3);

            const string menuItems = """
                <li><a class="dropdown-item" href="#">Menu item</a></li>
                <li><a class="dropdown-item" href="#">Menu item</a></li>
                <li><a class="dropdown-item" href="#">Menu item</a></li>
                """;

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false" data-bs-auto-close="true">Default dropdown</button>
                    <ul class="dropdown-menu">{menuItems}</ul>
                  </div>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false" data-bs-auto-close="inside">Clickable outside</button>
                    <ul class="dropdown-menu">{menuItems}</ul>
                  </div>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false" data-bs-auto-close="outside">Clickable inside</button>
                    <ul class="dropdown-menu">{menuItems}</ul>
                  </div>
                  <div class="btn-group" role="group">
                    <button type="button" class="btn btn-secondary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false" data-bs-auto-close="false">Manual close</button>
                    <ul class="dropdown-menu">{menuItems}</ul>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // ── Infrastructure ────────────────────────────────────────────────────

        private async Task<List<IElement>> GetSectionsAsync(string heading, int? level = null)
        {
            using var client = _factory.CreateClient();
            using var response = await client.GetAsync(_viewUrl, TestContext.CancellationToken);
            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync(TestContext.CancellationToken);
            TestContext.WriteLine(html);
            return HtmlAssert.GetElementsAfterHeading(HtmlAssert.ParseDocument(html), heading, level);
        }
    }
}
