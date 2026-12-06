using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/FormLayouts.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Form layout docs (https://getbootstrap.com/docs/5.2/forms/layout/).
    /// All ids of the view are explicit, so they are compared as they are (no id normalization).
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments:
    /// <list type="bullet">
    /// <item>FormCheck renders value="true" and a trailing hidden input (MVC model binding).</item>
    /// <item>Select(name, ...) renders the name attribute, the docs selects have none.</item>
    /// <item>InputGroupText renders a span (like the Input group docs), the layout docs use a div.</item>
    /// </list>
    /// The "Layout" h2 has no example of its own (its examples are under "Utilities").
    /// </summary>
    [TestClass]
    public class FormLayoutsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/FormLayouts";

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

        #region Utilities
        [TestMethod]
        public async Task Utilities_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Utilities", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <div class="mb-3">
                  <label for="formGroupExampleInput" class="form-label">Example label</label>
                  <input type="text" class="form-control" id="formGroupExampleInput" placeholder="Example input placeholder">
                </div>
                <div class="mb-3">
                  <label for="formGroupExampleInput2" class="form-label">Another label</label>
                  <input type="text" class="form-control" id="formGroupExampleInput2" placeholder="Another input placeholder">
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Form grid
        [TestMethod]
        public async Task FormGrid_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Form grid", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <div class="row">
                  <div class="col">
                    <input type="text" class="form-control" placeholder="First name" aria-label="First name">
                  </div>
                  <div class="col">
                    <input type="text" class="form-control" placeholder="Last name" aria-label="Last name">
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Gutters
        [TestMethod]
        public async Task Gutters_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Gutters", level: 3);

            // DEVIATION: FormCheck (value="true" + hidden input) and Select (name attribute), see the class summary.
            var expected = HtmlAssert.ParseFragments("""
                <div class="row g-3">
                  <div class="col">
                    <input type="text" class="form-control" placeholder="First name" aria-label="First name">
                  </div>
                  <div class="col">
                    <input type="text" class="form-control" placeholder="Last name" aria-label="Last name">
                  </div>
                </div>

                <form class="row g-3">
                  <div class="col-md-6">
                    <label for="inputEmail4" class="form-label">Email</label>
                    <input type="email" class="form-control" id="inputEmail4">
                  </div>
                  <div class="col-md-6">
                    <label for="inputPassword4" class="form-label">Password</label>
                    <input type="password" class="form-control" id="inputPassword4">
                  </div>
                  <div class="col-12">
                    <label for="inputAddress" class="form-label">Address</label>
                    <input type="text" class="form-control" id="inputAddress" placeholder="1234 Main St">
                  </div>
                  <div class="col-12">
                    <label for="inputAddress2" class="form-label">Address 2</label>
                    <input type="text" class="form-control" id="inputAddress2" placeholder="Apartment, studio, or floor">
                  </div>
                  <div class="col-md-6">
                    <label for="inputCity" class="form-label">City</label>
                    <input type="text" class="form-control" id="inputCity">
                  </div>
                  <div class="col-md-4">
                    <label for="inputState" class="form-label">State</label>
                    <select id="inputState" class="form-select" name="state">
                      <option selected>Choose...</option>
                      <option>...</option>
                    </select>
                  </div>
                  <div class="col-md-2">
                    <label for="inputZip" class="form-label">Zip</label>
                    <input type="text" class="form-control" id="inputZip">
                  </div>
                  <div class="col-12">
                    <div class="form-check">
                      <input class="form-check-input" type="checkbox" id="gridCheck" value="true">
                      <label class="form-check-label" for="gridCheck">
                        Check me out
                      </label>
                      <input type="hidden" value="false">
                    </div>
                  </div>
                  <div class="col-12">
                    <button type="submit" class="btn btn-primary">Sign in</button>
                  </div>
                </form>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Horizontal form
        [TestMethod]
        public async Task HorizontalForm_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Horizontal form", level: 3);

            // DEVIATION: FormCheck (value="true" + hidden input), see the class summary.
            // DEVIATION: the docs add the "disabled" class to the wrapper of the disabled radio; the view only disables the input.
            var expected = HtmlAssert.ParseFragments("""
                <form>
                  <div class="row mb-3">
                    <label for="inputEmail3" class="col-sm-2 col-form-label">Email</label>
                    <div class="col-sm-10">
                      <input type="email" class="form-control" id="inputEmail3">
                    </div>
                  </div>
                  <div class="row mb-3">
                    <label for="inputPassword3" class="col-sm-2 col-form-label">Password</label>
                    <div class="col-sm-10">
                      <input type="password" class="form-control" id="inputPassword3">
                    </div>
                  </div>
                  <fieldset class="row mb-3">
                    <legend class="col-form-label col-sm-2 pt-0">Radios</legend>
                    <div class="col-sm-10">
                      <div class="form-check">
                        <input class="form-check-input" type="radio" name="gridRadios" id="gridRadios1" value="option1" checked>
                        <label class="form-check-label" for="gridRadios1">
                          First radio
                        </label>
                      </div>
                      <div class="form-check">
                        <input class="form-check-input" type="radio" name="gridRadios" id="gridRadios2" value="option2">
                        <label class="form-check-label" for="gridRadios2">
                          Second radio
                        </label>
                      </div>
                      <div class="form-check">
                        <input class="form-check-input" type="radio" name="gridRadios" id="gridRadios3" value="option3" disabled>
                        <label class="form-check-label" for="gridRadios3">
                          Third disabled radio
                        </label>
                      </div>
                    </div>
                  </fieldset>
                  <div class="row mb-3">
                    <div class="col-sm-10 offset-sm-2">
                      <div class="form-check">
                        <input class="form-check-input" type="checkbox" id="gridCheck1" value="true">
                        <label class="form-check-label" for="gridCheck1">
                          Example checkbox
                        </label>
                        <input type="hidden" value="false">
                      </div>
                    </div>
                  </div>
                  <button type="submit" class="btn btn-primary">Sign in</button>
                </form>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Horizontal form label sizing
        [TestMethod]
        public async Task HorizontalFormLabelSizing_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Horizontal form label sizing", level: 4);
            var expected = HtmlAssert.ParseFragments("""
                <div class="row mb-3">
                  <label for="colFormLabelSm" class="col-sm-2 col-form-label col-form-label-sm">Email</label>
                  <div class="col-sm-10">
                    <input type="email" class="form-control form-control-sm" id="colFormLabelSm" placeholder="col-form-label-sm">
                  </div>
                </div>
                <div class="row mb-3">
                  <label for="colFormLabel" class="col-sm-2 col-form-label">Email</label>
                  <div class="col-sm-10">
                    <input type="email" class="form-control" id="colFormLabel" placeholder="col-form-label">
                  </div>
                </div>
                <div class="row">
                  <label for="colFormLabelLg" class="col-sm-2 col-form-label col-form-label-lg">Email</label>
                  <div class="col-sm-10">
                    <input type="email" class="form-control form-control-lg" id="colFormLabelLg" placeholder="col-form-label-lg">
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Column sizing
        [TestMethod]
        public async Task ColumnSizing_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Column sizing", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <div class="row g-3">
                  <div class="col-sm-7">
                    <input type="text" class="form-control" placeholder="City" aria-label="City">
                  </div>
                  <div class="col-sm">
                    <input type="text" class="form-control" placeholder="State" aria-label="State">
                  </div>
                  <div class="col-sm">
                    <input type="text" class="form-control" placeholder="Zip" aria-label="Zip">
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Auto-sizing
        [TestMethod]
        public async Task AutoSizing_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Auto-sizing", level: 3);

            // DEVIATION: input group addon is a span, FormCheck (value="true" + hidden input) and Select (name attribute),
            // see the class summary.
            var expected = HtmlAssert.ParseFragments("""
                <form class="row gy-2 gx-3 align-items-center">
                  <div class="col-auto">
                    <label class="visually-hidden" for="autoSizingInput">Name</label>
                    <input type="text" class="form-control" id="autoSizingInput" placeholder="Jane Doe">
                  </div>
                  <div class="col-auto">
                    <label class="visually-hidden" for="autoSizingInputGroup">Username</label>
                    <div class="input-group">
                      <span class="input-group-text">@</span>
                      <input type="text" class="form-control" id="autoSizingInputGroup" placeholder="Username">
                    </div>
                  </div>
                  <div class="col-auto">
                    <label class="visually-hidden" for="autoSizingSelect">Preference</label>
                    <select class="form-select" id="autoSizingSelect" name="preference">
                      <option selected>Choose...</option>
                      <option value="1">One</option>
                      <option value="2">Two</option>
                      <option value="3">Three</option>
                    </select>
                  </div>
                  <div class="col-auto">
                    <div class="form-check">
                      <input class="form-check-input" type="checkbox" id="autoSizingCheck" value="true">
                      <label class="form-check-label" for="autoSizingCheck">
                        Remember me
                      </label>
                      <input type="hidden" value="false">
                    </div>
                  </div>
                  <div class="col-auto">
                    <button type="submit" class="btn btn-primary">Submit</button>
                  </div>
                </form>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Inline forms
        [TestMethod]
        public async Task InlineForms_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Inline forms", level: 3);

            // DEVIATION: input group addon is a span, FormCheck (value="true" + hidden input) and Select (name attribute),
            // see the class summary.
            var expected = HtmlAssert.ParseFragments("""
                <form class="row row-cols-lg-auto g-3 align-items-center">
                  <div class="col-12">
                    <label class="visually-hidden" for="inlineFormInputGroupUsername">Username</label>
                    <div class="input-group">
                      <span class="input-group-text">@</span>
                      <input type="text" class="form-control" id="inlineFormInputGroupUsername" placeholder="Username">
                    </div>
                  </div>
                  <div class="col-12">
                    <label class="visually-hidden" for="inlineFormSelectPref">Preference</label>
                    <select class="form-select" id="inlineFormSelectPref" name="preference">
                      <option selected>Choose...</option>
                      <option value="1">One</option>
                      <option value="2">Two</option>
                      <option value="3">Three</option>
                    </select>
                  </div>
                  <div class="col-12">
                    <div class="form-check">
                      <input class="form-check-input" type="checkbox" id="inlineFormCheck" value="true">
                      <label class="form-check-label" for="inlineFormCheck">
                        Remember me
                      </label>
                      <input type="hidden" value="false">
                    </div>
                  </div>
                  <div class="col-12">
                    <button type="submit" class="btn btn-primary">Submit</button>
                  </div>
                </form>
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
