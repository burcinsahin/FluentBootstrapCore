using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/ListGroups.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 List group docs (https://getbootstrap.com/docs/5.2/components/list-group/).
    /// The "CSS" and "JavaScript behavior" sections of the docs have no example in the view and are not tested.
    /// </summary>
    [TestClass]
    public class ListGroupsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/ListGroups";

        private static readonly string[] _contexts = ["primary", "secondary", "success", "danger", "warning", "info", "light", "dark"];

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

        private static string Items(string cssClass, params string[] texts) =>
            string.Join("\n", texts.Select(text => $"""<li class="{cssClass}">{text}</li>"""));

        private static readonly string[] _fiveItems = ["An item", "A second item", "A third item", "A fourth item", "And a fifth one"];

        [TestMethod]
        public async Task BasicExample_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Basic example");
            var expected = HtmlAssert.ParseFragments($"""
                <ul class="list-group">
                  {Items("list-group-item", _fiveItems)}
                </ul>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task ActiveItems_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Active items");
            var expected = HtmlAssert.ParseFragments("""
                <ul class="list-group">
                  <li class="list-group-item active" aria-current="true">An active item</li>
                  <li class="list-group-item">A second item</li>
                  <li class="list-group-item">A third item</li>
                  <li class="list-group-item">A fourth item</li>
                  <li class="list-group-item">And a fifth one</li>
                </ul>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task DisabledItems_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Disabled items");
            var expected = HtmlAssert.ParseFragments("""
                <ul class="list-group">
                  <li class="list-group-item disabled" aria-disabled="true">A disabled item</li>
                  <li class="list-group-item">A second item</li>
                  <li class="list-group-item">A third item</li>
                  <li class="list-group-item">A fourth item</li>
                  <li class="list-group-item">And a fifth one</li>
                </ul>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task LinksAndButtons_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Links and buttons");
            var expected = HtmlAssert.ParseFragments("""
                <div class="list-group">
                  <a href="#" class="list-group-item list-group-item-action active" aria-current="true">
                    The current link item
                  </a>
                  <a href="#" class="list-group-item list-group-item-action">A second link item</a>
                  <a href="#" class="list-group-item list-group-item-action">A third link item</a>
                  <a href="#" class="list-group-item list-group-item-action">A fourth link item</a>
                  <a class="list-group-item list-group-item-action disabled">A disabled link item</a>
                </div>

                <div class="list-group">
                  <button type="button" class="list-group-item list-group-item-action active" aria-current="true">
                    The current button
                  </button>
                  <button type="button" class="list-group-item list-group-item-action">A second button item</button>
                  <button type="button" class="list-group-item list-group-item-action">A third button item</button>
                  <button type="button" class="list-group-item list-group-item-action">A fourth button item</button>
                  <button type="button" class="list-group-item list-group-item-action" disabled>A disabled button item</button>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Flush_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Flush");
            var expected = HtmlAssert.ParseFragments($"""
                <ul class="list-group list-group-flush">
                  {Items("list-group-item", _fiveItems)}
                </ul>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Numbered_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Numbered");
            const string customItem = """
                <li class="list-group-item d-flex justify-content-between align-items-start">
                  <div class="ms-2 me-auto">
                    <div class="fw-bold">Subheading</div>
                    Content for list item
                  </div>
                  <span class="badge bg-primary rounded-pill">14</span>
                </li>
                """;
            var expected = HtmlAssert.ParseFragments($"""
                <ol class="list-group list-group-numbered">
                  {Items("list-group-item", "A list item", "A list item", "A list item")}
                </ol>

                <ol class="list-group list-group-numbered">
                  {customItem}
                  {customItem}
                  {customItem}
                </ol>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Horizontal_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Horizontal");
            var classes = new[]
            {
                "list-group-horizontal",
                "list-group-horizontal-sm",
                "list-group-horizontal-md",
                "list-group-horizontal-lg",
                "list-group-horizontal-xl",
                "list-group-horizontal-xxl"
            };
            var expected = HtmlAssert.ParseFragments(string.Join("\n", classes.Select(cssClass => $"""
                <ul class="list-group {cssClass}">
                  {Items("list-group-item", "An item", "A second item", "A third item")}
                </ul>
                """)));

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task ContextualClasses_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Contextual classes");
            var items = string.Join("\n", _contexts.Select(context =>
                $"""<li class="list-group-item list-group-item-{context}">A simple {context} list group item</li>"""));
            var links = string.Join("\n", _contexts.Select(context =>
                $"""<a href="#" class="list-group-item list-group-item-action list-group-item-{context}">A simple {context} list group item</a>"""));
            var expected = HtmlAssert.ParseFragments($"""
                <ul class="list-group">
                  <li class="list-group-item">A simple default list group item</li>
                  {items}
                </ul>

                <div class="list-group">
                  <a href="#" class="list-group-item list-group-item-action">A simple default list group item</a>
                  {links}
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task WithBadges_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("With badges");
            var expected = HtmlAssert.ParseFragments("""
                <ul class="list-group">
                  <li class="list-group-item d-flex justify-content-between align-items-center">
                    A list item
                    <span class="badge bg-primary rounded-pill">14</span>
                  </li>
                  <li class="list-group-item d-flex justify-content-between align-items-center">
                    A second list item
                    <span class="badge bg-primary rounded-pill">2</span>
                  </li>
                  <li class="list-group-item d-flex justify-content-between align-items-center">
                    A third list item
                    <span class="badge bg-primary rounded-pill">1</span>
                  </li>
                </ul>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task CustomContent_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Custom content");
            var expected = HtmlAssert.ParseFragments("""
                <div class="list-group">
                  <a href="#" class="list-group-item list-group-item-action active" aria-current="true">
                    <div class="d-flex w-100 justify-content-between">
                      <h5 class="mb-1">List group item heading</h5>
                      <small>3 days ago</small>
                    </div>
                    <p class="mb-1">Some placeholder content in a paragraph.</p>
                    <small>And some small print.</small>
                  </a>
                  <a href="#" class="list-group-item list-group-item-action">
                    <div class="d-flex w-100 justify-content-between">
                      <h5 class="mb-1">List group item heading</h5>
                      <small class="text-muted">3 days ago</small>
                    </div>
                    <p class="mb-1">Some placeholder content in a paragraph.</p>
                    <small class="text-muted">And some muted small print.</small>
                  </a>
                  <a href="#" class="list-group-item list-group-item-action">
                    <div class="d-flex w-100 justify-content-between">
                      <h5 class="mb-1">List group item heading</h5>
                      <small class="text-muted">3 days ago</small>
                    </div>
                    <p class="mb-1">Some placeholder content in a paragraph.</p>
                    <small class="text-muted">And some muted small print.</small>
                  </a>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task CheckboxesAndRadios_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Checkboxes and radios");
            var expected = HtmlAssert.ParseFragments("""
                <ul class="list-group">
                  <li class="list-group-item">
                    <input class="form-check-input me-1" type="checkbox" value="" id="firstCheckbox">
                    <label class="form-check-label" for="firstCheckbox">First checkbox</label>
                  </li>
                  <li class="list-group-item">
                    <input class="form-check-input me-1" type="checkbox" value="" id="secondCheckbox">
                    <label class="form-check-label" for="secondCheckbox">Second checkbox</label>
                  </li>
                  <li class="list-group-item">
                    <input class="form-check-input me-1" type="checkbox" value="" id="thirdCheckbox">
                    <label class="form-check-label" for="thirdCheckbox">Third checkbox</label>
                  </li>
                </ul>

                <ul class="list-group">
                  <li class="list-group-item">
                    <input class="form-check-input me-1" type="radio" name="listGroupRadio" value="" id="firstRadio" checked>
                    <label class="form-check-label" for="firstRadio">First radio</label>
                  </li>
                  <li class="list-group-item">
                    <input class="form-check-input me-1" type="radio" name="listGroupRadio" value="" id="secondRadio">
                    <label class="form-check-label" for="secondRadio">Second radio</label>
                  </li>
                  <li class="list-group-item">
                    <input class="form-check-input me-1" type="radio" name="listGroupRadio" value="" id="thirdRadio">
                    <label class="form-check-label" for="thirdRadio">Third radio</label>
                  </li>
                </ul>

                <ul class="list-group">
                  <li class="list-group-item">
                    <input class="form-check-input me-1" type="checkbox" value="" id="firstCheckboxStretched">
                    <label class="form-check-label stretched-link" for="firstCheckboxStretched">First checkbox</label>
                  </li>
                  <li class="list-group-item">
                    <input class="form-check-input me-1" type="checkbox" value="" id="secondCheckboxStretched">
                    <label class="form-check-label stretched-link" for="secondCheckboxStretched">Second checkbox</label>
                  </li>
                  <li class="list-group-item">
                    <input class="form-check-input me-1" type="checkbox" value="" id="thirdCheckboxStretched">
                    <label class="form-check-label stretched-link" for="thirdCheckboxStretched">Third checkbox</label>
                  </li>
                </ul>
                """.Replace(" value=\"\"", string.Empty)); // deviation: the library does not render the docs' empty value attribute

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        private async Task<List<IElement>> GetSectionsAsync(string heading)
        {
            using var client = _factory.CreateClient();
            using var response = await client.GetAsync(_viewUrl, TestContext.CancellationToken);
            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync(TestContext.CancellationToken);
            TestContext.WriteLine(html);

            // hr separators between the examples of a section are skipped by GetElementsAfterHeading
            return HtmlAssert.GetElementsAfterHeading(HtmlAssert.ParseDocument(html), heading, level: 2);
        }
    }
}
