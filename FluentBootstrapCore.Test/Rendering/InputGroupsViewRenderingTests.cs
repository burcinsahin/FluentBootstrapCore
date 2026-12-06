using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/InputGroups.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Input group docs (https://getbootstrap.com/docs/5.2/forms/input-group/).
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments.
    /// The view's "Select" and "File input" sections are the docs' "Custom select" and "Custom file input" examples.
    /// </summary>
    [TestClass]
    public class InputGroupsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/InputGroups";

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

        #region Basic example
        [TestMethod]
        public async Task BasicExample_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Basic example", level: 2);

            // DEVIATION: the docs vanity URL example also has aria-describedby="basic-addon3 basic-addon4" and
            // <div class="form-text" id="basic-addon4">Example help text goes outside the input group.</div> after the group;
            // the view has neither.
            var expected = HtmlAssert.ParseFragments("""
                <div class="input-group mb-3">
                  <span class="input-group-text" id="basic-addon1">@</span>
                  <input type="text" class="form-control" placeholder="Username" aria-label="Username" aria-describedby="basic-addon1">
                </div>

                <div class="input-group mb-3">
                  <input type="text" class="form-control" placeholder="Recipient's username" aria-label="Recipient's username" aria-describedby="basic-addon2">
                  <span class="input-group-text" id="basic-addon2">@example.com</span>
                </div>

                <label for="basic-url" class="form-label">Your vanity URL</label>
                <div class="input-group mb-3">
                  <span class="input-group-text" id="basic-addon3">https://example.com/users/</span>
                  <input type="text" class="form-control" id="basic-url" aria-describedby="basic-addon3">
                </div>

                <div class="input-group mb-3">
                  <span class="input-group-text">$</span>
                  <input type="text" class="form-control" aria-label="Amount (to the nearest dollar)">
                  <span class="input-group-text">.00</span>
                </div>

                <div class="input-group mb-3">
                  <input type="text" class="form-control" placeholder="Username" aria-label="Username">
                  <span class="input-group-text">@</span>
                  <input type="text" class="form-control" placeholder="Server" aria-label="Server">
                </div>

                <div class="input-group">
                  <span class="input-group-text">With textarea</span>
                  <textarea class="form-control" aria-label="With textarea"></textarea>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Wrapping
        [TestMethod]
        public async Task Wrapping_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Wrapping", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div class="input-group flex-nowrap">
                  <span class="input-group-text" id="addon-wrapping">@</span>
                  <input type="text" class="form-control" placeholder="Username" aria-label="Username" aria-describedby="addon-wrapping">
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Sizing
        [TestMethod]
        public async Task Sizing_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Sizing", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div class="input-group input-group-sm mb-3">
                  <span class="input-group-text" id="inputGroup-sizing-sm">Small</span>
                  <input type="text" class="form-control" aria-label="Sizing example input" aria-describedby="inputGroup-sizing-sm">
                </div>

                <div class="input-group mb-3">
                  <span class="input-group-text" id="inputGroup-sizing-default">Default</span>
                  <input type="text" class="form-control" aria-label="Sizing example input" aria-describedby="inputGroup-sizing-default">
                </div>

                <div class="input-group input-group-lg">
                  <span class="input-group-text" id="inputGroup-sizing-lg">Large</span>
                  <input type="text" class="form-control" aria-label="Sizing example input" aria-describedby="inputGroup-sizing-lg">
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Checkboxes and radios
        [TestMethod]
        public async Task CheckboxesAndRadios_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Checkboxes and radios", level: 2);

            // DEVIATION: InputGroupText renders a span (the docs use a div here) and the checkbox and radio
            // have no value="" attribute.
            var expected = HtmlAssert.ParseFragments("""
                <div class="input-group mb-3">
                  <span class="input-group-text">
                    <input class="form-check-input mt-0" type="checkbox" aria-label="Checkbox for following text input">
                  </span>
                  <input type="text" class="form-control" aria-label="Text input with checkbox">
                </div>

                <div class="input-group">
                  <span class="input-group-text">
                    <input class="form-check-input mt-0" type="radio" aria-label="Radio button for following text input">
                  </span>
                  <input type="text" class="form-control" aria-label="Text input with radio button">
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Multiple inputs
        [TestMethod]
        public async Task MultipleInputs_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Multiple inputs", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div class="input-group">
                  <span class="input-group-text">First and last name</span>
                  <input type="text" aria-label="First name" class="form-control">
                  <input type="text" aria-label="Last name" class="form-control">
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Multiple addons
        [TestMethod]
        public async Task MultipleAddons_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Multiple addons", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div class="input-group mb-3">
                  <span class="input-group-text">$</span>
                  <span class="input-group-text">0.00</span>
                  <input type="text" class="form-control" aria-label="Dollar amount (with dot and two decimal places)">
                </div>

                <div class="input-group">
                  <input type="text" class="form-control" aria-label="Dollar amount (with dot and two decimal places)">
                  <span class="input-group-text">$</span>
                  <span class="input-group-text">0.00</span>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Button addons
        [TestMethod]
        public async Task ButtonAddons_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Button addons", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div class="input-group mb-3">
                  <button class="btn btn-outline-secondary" type="button" id="button-addon1">Button</button>
                  <input type="text" class="form-control" placeholder="" aria-label="Example text with button addon" aria-describedby="button-addon1">
                </div>

                <div class="input-group mb-3">
                  <input type="text" class="form-control" placeholder="Recipient's username" aria-label="Recipient's username" aria-describedby="button-addon2">
                  <button class="btn btn-outline-secondary" type="button" id="button-addon2">Button</button>
                </div>

                <div class="input-group mb-3">
                  <button class="btn btn-outline-secondary" type="button">Button</button>
                  <button class="btn btn-outline-secondary" type="button">Button</button>
                  <input type="text" class="form-control" placeholder="" aria-label="Example text with two button addons">
                </div>

                <div class="input-group">
                  <input type="text" class="form-control" placeholder="Recipient's username" aria-label="Recipient's username with two button addons">
                  <button class="btn btn-outline-secondary" type="button">Button</button>
                  <button class="btn btn-outline-secondary" type="button">Button</button>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Buttons with dropdowns
        [TestMethod]
        public async Task ButtonsWithDropdowns_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Buttons with dropdowns", level: 2);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="input-group mb-3">
                  {_dropdownToggle}
                  {Menu()}
                  <input type="text" class="form-control" aria-label="Text input with dropdown button">
                </div>

                <div class="input-group mb-3">
                  <input type="text" class="form-control" aria-label="Text input with dropdown button">
                  {_dropdownToggle}
                  {Menu(alignEnd: true)}
                </div>

                <div class="input-group">
                  {_dropdownToggle}
                  {Menu(actionSuffix: " before")}
                  <input type="text" class="form-control" aria-label="Text input with 2 dropdown buttons">
                  {_dropdownToggle}
                  {Menu(alignEnd: true)}
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Segmented buttons
        [TestMethod]
        public async Task SegmentedButtons_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Segmented buttons", level: 2);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="input-group mb-3">
                  <button type="button" class="btn btn-outline-secondary">Action</button>
                  {_splitToggle}
                  {Menu()}
                  <input type="text" class="form-control" aria-label="Text input with segmented dropdown button">
                </div>

                <div class="input-group">
                  <input type="text" class="form-control" aria-label="Text input with segmented dropdown button">
                  <button type="button" class="btn btn-outline-secondary">Action</button>
                  {_splitToggle}
                  {Menu(alignEnd: true)}
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Select
        [TestMethod]
        public async Task Select_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Select", level: 2);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="input-group mb-3">
                  <label class="input-group-text" for="inputGroupSelect01">Options</label>
                  <select class="form-select" id="inputGroupSelect01">
                    {_selectOptions}
                  </select>
                </div>

                <div class="input-group mb-3">
                  <select class="form-select" id="inputGroupSelect02">
                    {_selectOptions}
                  </select>
                  <label class="input-group-text" for="inputGroupSelect02">Options</label>
                </div>

                <div class="input-group mb-3">
                  <button class="btn btn-outline-secondary" type="button">Button</button>
                  <select class="form-select" id="inputGroupSelect03" aria-label="Example select with button addon">
                    {_selectOptions}
                  </select>
                </div>

                <div class="input-group">
                  <select class="form-select" id="inputGroupSelect04" aria-label="Example select with button addon">
                    {_selectOptions}
                  </select>
                  <button class="btn btn-outline-secondary" type="button">Button</button>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region File input
        [TestMethod]
        public async Task FileInput_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("File input", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div class="input-group mb-3">
                  <label class="input-group-text" for="inputGroupFile01">Upload</label>
                  <input type="file" class="form-control" id="inputGroupFile01">
                </div>

                <div class="input-group mb-3">
                  <input type="file" class="form-control" id="inputGroupFile02">
                  <label class="input-group-text" for="inputGroupFile02">Upload</label>
                </div>

                <div class="input-group mb-3">
                  <button class="btn btn-outline-secondary" type="button" id="inputGroupFileAddon03">Button</button>
                  <input type="file" class="form-control" id="inputGroupFile03" aria-describedby="inputGroupFileAddon03" aria-label="Upload">
                </div>

                <div class="input-group">
                  <input type="file" class="form-control" id="inputGroupFile04" aria-describedby="inputGroupFileAddon04" aria-label="Upload">
                  <button class="btn btn-outline-secondary" type="button" id="inputGroupFileAddon04">Button</button>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        private const string _dropdownToggle =
            """<button class="btn btn-outline-secondary dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">Dropdown</button>""";

        private const string _splitToggle =
            """<button type="button" class="btn btn-outline-secondary dropdown-toggle dropdown-toggle-split" data-bs-toggle="dropdown" aria-expanded="false"><span class="visually-hidden">Toggle Dropdown</span></button>""";

        private const string _selectOptions =
            """<option selected>Choose...</option><option value="1">One</option><option value="2">Two</option><option value="3">Three</option>""";

        private static string Menu(bool alignEnd = false, string actionSuffix = "")
        {
            var cssClass = alignEnd ? "dropdown-menu dropdown-menu-end" : "dropdown-menu";
            return $"""
                <ul class="{cssClass}">
                  <li><a class="dropdown-item" href="#">Action{actionSuffix}</a></li>
                  <li><a class="dropdown-item" href="#">Another action{actionSuffix}</a></li>
                  <li><a class="dropdown-item" href="#">Something else here</a></li>
                  <li><hr class="dropdown-divider"></li>
                  <li><a class="dropdown-item" href="#">Separated link</a></li>
                </ul>
                """;
        }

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
