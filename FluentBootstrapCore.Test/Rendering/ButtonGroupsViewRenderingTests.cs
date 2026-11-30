using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/ButtonGroups.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Button group docs (https://getbootstrap.com/docs/5.2/components/button-group/).
    /// </summary>
    [TestClass]
    public class ButtonGroupsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/ButtonGroups";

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

        private static string Buttons(string cssClass, params string[] texts) =>
            string.Join("\n", texts.Select(text => $"""<button type="button" class="{cssClass}">{text}</button>"""));

        private const string _dropdownLinks = """
            <ul class="dropdown-menu">
              <li><a class="dropdown-item" href="#">Dropdown link</a></li>
              <li><a class="dropdown-item" href="#">Dropdown link</a></li>
            </ul>
            """;

        private static readonly string _dropdownGroup = $"""
            <div class="btn-group" role="group">
              <button type="button" class="btn btn-primary dropdown-toggle" data-bs-toggle="dropdown" aria-expanded="false">Dropdown</button>
              {_dropdownLinks}
            </div>
            """;

        // Deviation: InputGroupText renders a <span> (as in the Input group docs), the button group docs use a <div>.
        private const string _inputGroup1 = """
            <div class="input-group">
              <span class="input-group-text" id="btnGroupAddon">@</span>
              <input type="text" class="form-control" placeholder="Input group example" aria-label="Input group example" aria-describedby="btnGroupAddon">
            </div>
            """;

        private const string _inputGroup2 = """
            <div class="input-group">
              <span class="input-group-text" id="btnGroupAddon2">@</span>
              <input type="text" class="form-control" placeholder="Input group example" aria-label="Input group example" aria-describedby="btnGroupAddon2">
            </div>
            """;

        [TestMethod]
        public async Task BasicExample_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Basic example");
            // Deviations: ButtonGroup always renders role="group", the docs' link group has none;
            // LinkButton always renders role="button" and Active() adds aria-pressed="true" instead of the docs' aria-current="page".
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="btn-group" role="group" aria-label="Basic example">
                    {Buttons("btn btn-primary", "Left", "Middle", "Right")}
                  </div>
                  <br>
                  <div class="btn-group" role="group">
                    <a href="#" class="btn btn-primary active" role="button" aria-pressed="true">Active link</a>
                    <a href="#" class="btn btn-primary" role="button">Link</a>
                    <a href="#" class="btn btn-primary" role="button">Link</a>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task MixedStyles_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Mixed styles");
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="btn-group" role="group" aria-label="Basic mixed styles example">
                    <button type="button" class="btn btn-danger">Left</button>
                    <button type="button" class="btn btn-warning">Middle</button>
                    <button type="button" class="btn btn-success">Right</button>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task OutlinedStyles_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Outlined styles");
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="btn-group" role="group" aria-label="Basic outlined example">
                    {Buttons("btn btn-outline-primary", "Left", "Middle", "Right")}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task CheckboxAndRadioButtonGroups_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Checkbox and radio button groups");
            var checks = string.Join("\n", Enumerable.Range(1, 3).Select(i => $"""
                <input type="checkbox" class="btn-check" id="btncheck{i}" autocomplete="off">
                <label class="btn btn-outline-primary" for="btncheck{i}">Checkbox {i}</label>
                """));
            var radios = string.Join("\n", Enumerable.Range(1, 3).Select(i => $"""
                <input type="radio" class="btn-check" name="btnradio" id="btnradio{i}" autocomplete="off"{(i == 1 ? " checked" : "")}>
                <label class="btn btn-outline-primary" for="btnradio{i}">Radio {i}</label>
                """));
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="btn-group" role="group" aria-label="Basic checkbox toggle button group">
                    {checks}
                  </div>
                  <br>
                  <br>
                  <div class="btn-group" role="group" aria-label="Basic radio toggle button group">
                    {radios}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task ButtonToolbar_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Button toolbar");
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="btn-toolbar" role="toolbar" aria-label="Toolbar with button groups">
                    <div class="btn-group me-2" role="group" aria-label="First group">
                      {Buttons("btn btn-primary", "1", "2", "3", "4")}
                    </div>
                    <div class="btn-group me-2" role="group" aria-label="Second group">
                      {Buttons("btn btn-secondary", "5", "6", "7")}
                    </div>
                    <div class="btn-group" role="group" aria-label="Third group">
                      {Buttons("btn btn-info", "8")}
                    </div>
                  </div>
                  <br>
                  <br>
                  <div class="btn-toolbar mb-3" role="toolbar" aria-label="Toolbar with button groups">
                    <div class="btn-group me-2" role="group" aria-label="First group">
                      {Buttons("btn btn-outline-secondary", "1", "2", "3", "4")}
                    </div>
                    {_inputGroup1}
                  </div>
                  <br>
                  <div class="btn-toolbar justify-content-between" role="toolbar" aria-label="Toolbar with button groups">
                    <div class="btn-group" role="group" aria-label="First group">
                      {Buttons("btn btn-outline-secondary", "1", "2", "3", "4")}
                    </div>
                    {_inputGroup2}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Sizing_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Sizing");
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="btn-group btn-group-lg" role="group" aria-label="Large button group">
                    {Buttons("btn btn-outline-dark", "Left", "Middle", "Right")}
                  </div>
                  <br>
                  <div class="btn-group" role="group" aria-label="Default button group">
                    {Buttons("btn btn-outline-dark", "Left", "Middle", "Right")}
                  </div>
                  <br>
                  <div class="btn-group btn-group-sm" role="group" aria-label="Small button group">
                    {Buttons("btn btn-outline-dark", "Left", "Middle", "Right")}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Nesting_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Nesting");
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="btn-group" role="group" aria-label="Button group with nested dropdown">
                    {Buttons("btn btn-primary", "1", "2")}
                    {_dropdownGroup}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task VerticalVariation_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Vertical variation");
            var radios = string.Join("\n", Enumerable.Range(1, 3).Select(i => $"""
                <input type="radio" class="btn-check" name="vbtn-radio" id="vbtn-radio{i}" autocomplete="off"{(i == 1 ? " checked" : "")}>
                <label class="btn btn-outline-danger" for="vbtn-radio{i}">Radio {i}</label>
                """));
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="btn-group-vertical" role="group" aria-label="Vertical button group">
                    {Buttons("btn btn-dark", "Button", "Button", "Button", "Button", "Button", "Button")}
                  </div>
                  <br>
                  <div class="btn-group-vertical" role="group" aria-label="Vertical button group">
                    {Buttons("btn btn-primary", "Button", "Button")}
                    {_dropdownGroup}
                    {Buttons("btn btn-primary", "Button", "Button")}
                    {_dropdownGroup}
                    {_dropdownGroup}
                    {_dropdownGroup}
                  </div>
                  <br>
                  <div class="btn-group-vertical" role="group" aria-label="Vertical radio toggle button group">
                    {radios}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        private async Task<List<IElement>> GetSectionsAsync(string heading)
        {
            using var client = _factory.CreateClient();
            using var response = await client.GetAsync(_viewUrl, TestContext.CancellationToken);
            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync(TestContext.CancellationToken);
            TestContext.WriteLine(html);

            // the view wraps each section's examples in a div; br/hr separators are skipped
            return HtmlAssert.GetElementsAfterHeading(HtmlAssert.ParseDocument(html), heading, level: 2);
        }
    }
}
