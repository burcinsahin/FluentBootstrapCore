using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/FormValidations.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Validation docs (https://getbootstrap.com/docs/5.2/forms/validation/).
    /// The ids are the ones of the view (the view uses a few ids that differ from the docs), so they are compared as they are.
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments:
    /// <list type="bullet">
    /// <item>Wrapper div: FormInput renders its own wrapper div (and FormSelect a div.mb-3) inside the grid column, the docs have none.</item>
    /// <item>Feedback ids: the valid/invalid feedback of FormInput, FormSelect and FormCheck gets the id {input id}_valid / {input id}_invalid,
    /// and a control in the valid state is linked to its valid feedback with aria-describedby (the docs add no ids there).</item>
    /// <item>FormCheck renders value="true" (the docs value="") and a trailing hidden input (MVC model binding).</item>
    /// <item>Select options come from a SelectList, so the second option has value="1" (the docs option has no value).</item>
    /// </list>
    /// </summary>
    [TestClass]
    public class FormValidationsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/FormValidations";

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

        #region Custom styles
        [TestMethod]
        public async Task CustomStyles_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Custom styles", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <form class="row g-3 needs-validation" novalidate>
                  <div class="col-md-4">
                    <div>
                      <label for="validationCustom01" class="form-label">First name</label>
                      <input type="text" class="form-control" id="validationCustom01" value="Mark" required>
                      <div class="valid-feedback" id="validationCustom01_valid">
                        Looks good!
                      </div>
                    </div>
                  </div>
                  <div class="col-md-4">
                    <div>
                      <label for="validationCustom02" class="form-label">Last name</label>
                      <input type="text" class="form-control" id="validationCustom02" value="Otto" required>
                      <div class="valid-feedback" id="validationCustom02_valid">
                        Looks good!
                      </div>
                    </div>
                  </div>
                  <div class="col-md-4">
                    <label for="validationCustomUsername" class="form-label">Username</label>
                    <div class="input-group has-validation">
                      <span class="input-group-text" id="inputGroupPrepend">@</span>
                      <input type="text" class="form-control" id="validationCustomUsername" aria-describedby="inputGroupPrepend" required>
                      <div class="invalid-feedback">
                        Please choose a username.
                      </div>
                    </div>
                  </div>
                  <div class="col-md-6">
                    <div>
                      <label for="validationCustom03" class="form-label">City</label>
                      <input type="text" class="form-control" id="validationCustom03" required>
                      <div class="invalid-feedback" id="validationCustom03_invalid">
                        Please provide a valid city.
                      </div>
                    </div>
                  </div>
                  <div class="col-md-3">
                    <div class="mb-3">
                      <label for="validationCustom04" class="form-label">State</label>
                      <select class="form-select" id="validationCustom04" required>
                        <option selected disabled value="">Choose...</option>
                        <option value="1">...</option>
                      </select>
                      <div class="invalid-feedback" id="validationCustom04_invalid">
                        Please select a valid state.
                      </div>
                    </div>
                  </div>
                  <div class="col-md-3">
                    <div>
                      <label for="validationCustom05" class="form-label">Zip</label>
                      <input type="text" class="form-control" id="validationCustom05" required>
                      <div class="invalid-feedback" id="validationCustom05_invalid">
                        Please provide a valid zip.
                      </div>
                    </div>
                  </div>
                  <div class="col-12">
                    <div class="form-check">
                      <input class="form-check-input" type="checkbox" value="true" id="invalidCheck" required>
                      <label class="form-check-label" for="invalidCheck">
                        Agree to terms and conditions
                      </label>
                      <div class="invalid-feedback" id="invalidCheck_invalid">
                        You must agree before submitting.
                      </div>
                      <input type="hidden" value="false">
                    </div>
                  </div>
                  <div class="col-12">
                    <button class="btn btn-primary" type="submit">Submit form</button>
                  </div>
                </form>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Browser default validation
        [TestMethod]
        public async Task BrowserDefaultValidation_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Browser default validation", level: 2);

            // DEVIATION: the view uses the id validationCheck, the docs invalidCheck2.
            var expected = HtmlAssert.ParseFragments("""
                <form class="row g-3">
                  <div class="col-md-4">
                    <div>
                      <label for="validationDefault01" class="form-label">First name</label>
                      <input type="text" class="form-control" id="validationDefault01" value="Mark" required>
                    </div>
                  </div>
                  <div class="col-md-4">
                    <div>
                      <label for="validationDefault02" class="form-label">Last name</label>
                      <input type="text" class="form-control" id="validationDefault02" value="Otto" required>
                    </div>
                  </div>
                  <div class="col-md-4">
                    <label for="validationDefaultUsername" class="form-label">Username</label>
                    <div class="input-group">
                      <span class="input-group-text" id="inputGroupPrepend2">@</span>
                      <input type="text" class="form-control" id="validationDefaultUsername" aria-describedby="inputGroupPrepend2" required>
                    </div>
                  </div>
                  <div class="col-md-6">
                    <div>
                      <label for="validationDefault03" class="form-label">City</label>
                      <input type="text" class="form-control" id="validationDefault03" required>
                    </div>
                  </div>
                  <div class="col-md-3">
                    <div class="mb-3">
                      <label for="validationDefault04" class="form-label">State</label>
                      <select class="form-select" id="validationDefault04" required>
                        <option selected disabled value="">Choose...</option>
                        <option value="1">...</option>
                      </select>
                    </div>
                  </div>
                  <div class="col-md-3">
                    <div>
                      <label for="validationDefault05" class="form-label">Zip</label>
                      <input type="text" class="form-control" id="validationDefault05" required>
                    </div>
                  </div>
                  <div class="col-12">
                    <div class="form-check">
                      <input class="form-check-input" type="checkbox" value="true" id="validationCheck" required>
                      <label class="form-check-label" for="validationCheck">
                        Agree to terms and conditions
                      </label>
                      <input type="hidden" value="false">
                    </div>
                  </div>
                  <div class="col-12">
                    <button class="btn btn-primary" type="submit">Submit form</button>
                  </div>
                </form>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Server side
        [TestMethod]
        public async Task ServerSide_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Server side", level: 2);

            // DEVIATION: the view uses the id validationServer06, the docs invalidCheck3, and the invalid feedback ids are
            // {input id}_invalid instead of {input id}Feedback (see the class summary).
            var expected = HtmlAssert.ParseFragments("""
                <form class="row g-3">
                  <div class="col-md-4">
                    <div>
                      <label for="validationServer01" class="form-label">First name</label>
                      <input type="text" class="form-control is-valid" id="validationServer01" value="Mark" required aria-describedby="validationServer01_valid">
                      <div class="valid-feedback" id="validationServer01_valid">
                        Looks good!
                      </div>
                    </div>
                  </div>
                  <div class="col-md-4">
                    <div>
                      <label for="validationServer02" class="form-label">Last name</label>
                      <input type="text" class="form-control is-valid" id="validationServer02" value="Otto" required aria-describedby="validationServer02_valid">
                      <div class="valid-feedback" id="validationServer02_valid">
                        Looks good!
                      </div>
                    </div>
                  </div>
                  <div class="col-md-4">
                    <label for="validationServerUsername" class="form-label">Username</label>
                    <div class="input-group has-validation">
                      <span class="input-group-text" id="inputGroupPrepend3">@</span>
                      <input type="text" class="form-control is-invalid" id="validationServerUsername" aria-describedby="inputGroupPrepend3 validationServerUsernameFeedback" required>
                      <div id="validationServerUsernameFeedback" class="invalid-feedback">
                        Please choose a username.
                      </div>
                    </div>
                  </div>
                  <div class="col-md-6">
                    <div>
                      <label for="validationServer03" class="form-label">City</label>
                      <input type="text" class="form-control is-invalid" id="validationServer03" aria-describedby="validationServer03_invalid" required>
                      <div id="validationServer03_invalid" class="invalid-feedback">
                        Please provide a valid city.
                      </div>
                    </div>
                  </div>
                  <div class="col-md-3">
                    <div class="mb-3">
                      <label for="validationServer04" class="form-label">State</label>
                      <select class="form-select is-invalid" id="validationServer04" aria-describedby="validationServer04_invalid" required>
                        <option selected disabled value="">Choose...</option>
                        <option value="1">...</option>
                      </select>
                      <div id="validationServer04_invalid" class="invalid-feedback">
                        Please select a valid state.
                      </div>
                    </div>
                  </div>
                  <div class="col-md-3">
                    <div>
                      <label for="validationServer05" class="form-label">Zip</label>
                      <input type="text" class="form-control is-invalid" id="validationServer05" aria-describedby="validationServer05_invalid" required>
                      <div id="validationServer05_invalid" class="invalid-feedback">
                        Please provide a valid zip.
                      </div>
                    </div>
                  </div>
                  <div class="col-12">
                    <div class="form-check">
                      <input class="form-check-input is-invalid" type="checkbox" value="true" id="validationServer06" aria-describedby="validationServer06_invalid" required>
                      <label class="form-check-label" for="validationServer06">
                        Agree to terms and conditions
                      </label>
                      <div id="validationServer06_invalid" class="invalid-feedback">
                        You must agree before submitting.
                      </div>
                      <input type="hidden" value="false">
                    </div>
                  </div>
                  <div class="col-12">
                    <button class="btn btn-primary" type="submit">Submit form</button>
                  </div>
                </form>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Checkboxes and radios
        [TestMethod]
        public async Task CheckboxesAndRadios_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Checkboxes and radios", level: 2);

            // DEVIATION: the docs example also has a select (aria-label="select example"); the view has none.
            // DEVIATION: the docs file input is bare with an aria-label; the view has a visually hidden label,
            // FormInput renders its own wrapper div and the feedback id (see the class summary).
            var expected = HtmlAssert.ParseFragments("""
                <form class="was-validated">
                  <div class="form-check mb-3">
                    <input type="checkbox" class="form-check-input" id="validationFormCheck1" value="true" required>
                    <label class="form-check-label" for="validationFormCheck1">Check this checkbox</label>
                    <div class="invalid-feedback" id="validationFormCheck1_invalid">Example invalid feedback text</div>
                    <input type="hidden" value="false">
                  </div>

                  <div class="form-check">
                    <input type="radio" class="form-check-input" id="validationFormCheck2" name="radio-stacked" required>
                    <label class="form-check-label" for="validationFormCheck2">Toggle this radio</label>
                  </div>
                  <div class="form-check mb-3">
                    <input type="radio" class="form-check-input" id="validationFormCheck3" name="radio-stacked" required>
                    <label class="form-check-label" for="validationFormCheck3">Or toggle this other radio</label>
                    <div class="invalid-feedback" id="validationFormCheck3_invalid">More example invalid feedback text</div>
                  </div>

                  <div class="mb-3">
                    <label class="visually-hidden" for="validationFile">File example</label>
                    <div>
                      <input type="file" class="form-control" id="validationFile" required>
                      <div class="invalid-feedback" id="validationFile_invalid">Example invalid form file feedback</div>
                    </div>
                  </div>

                  <div class="mb-3">
                    <button class="btn btn-primary" type="submit" disabled>Submit form</button>
                  </div>
                </form>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Tooltips
        [TestMethod]
        public async Task Tooltips_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Tooltips", level: 2);

            // DEVIATION: FormInput and FormSelect add position-relative to their own wrapper too (besides the column).
            var expected = HtmlAssert.ParseFragments("""
                <form class="row g-3 needs-validation" novalidate>
                  <div class="col-md-4 position-relative">
                    <div class="position-relative">
                      <label for="validationTooltip01" class="form-label">First name</label>
                      <input type="text" class="form-control" id="validationTooltip01" value="Mark" required>
                      <div class="valid-tooltip" id="validationTooltip01_valid">
                        Looks good!
                      </div>
                    </div>
                  </div>
                  <div class="col-md-4 position-relative">
                    <div class="position-relative">
                      <label for="validationTooltip02" class="form-label">Last name</label>
                      <input type="text" class="form-control" id="validationTooltip02" value="Otto" required>
                      <div class="valid-tooltip" id="validationTooltip02_valid">
                        Looks good!
                      </div>
                    </div>
                  </div>
                  <div class="col-md-4 position-relative">
                    <label for="validationTooltipUsername" class="form-label">Username</label>
                    <div class="input-group has-validation">
                      <span class="input-group-text" id="validationTooltipUsernamePrepend">@</span>
                      <input type="text" class="form-control" id="validationTooltipUsername" aria-describedby="validationTooltipUsernamePrepend" required>
                      <div class="invalid-tooltip">
                        Please choose a unique and valid username.
                      </div>
                    </div>
                  </div>
                  <div class="col-md-6 position-relative">
                    <div class="position-relative">
                      <label for="validationTooltip03" class="form-label">City</label>
                      <input type="text" class="form-control" id="validationTooltip03" required>
                      <div class="invalid-tooltip" id="validationTooltip03_invalid">
                        Please provide a valid city.
                      </div>
                    </div>
                  </div>
                  <div class="col-md-3 position-relative">
                    <div class="mb-3 position-relative">
                      <label for="validationTooltip04" class="form-label">State</label>
                      <select class="form-select" id="validationTooltip04" required>
                        <option selected disabled value="">Choose...</option>
                        <option value="1">...</option>
                      </select>
                      <div class="invalid-tooltip" id="validationTooltip04_invalid">
                        Please select a valid state.
                      </div>
                    </div>
                  </div>
                  <div class="col-md-3 position-relative">
                    <div class="position-relative">
                      <label for="validationTooltip05" class="form-label">Zip</label>
                      <input type="text" class="form-control" id="validationTooltip05" required>
                      <div class="invalid-tooltip" id="validationTooltip05_invalid">
                        Please provide a valid zip.
                      </div>
                    </div>
                  </div>
                  <div class="col-12">
                    <button class="btn btn-primary" type="submit">Submit form</button>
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
        /// Script elements (the validation starter script at the end of the view) are not part of the docs examples.
        /// </summary>
        private async Task<List<IElement>> GetSectionsAsync(string heading, int? level = null)
        {
            var document = await GetDocumentAsync();
            var sections = HtmlAssert.GetElementsAfterHeading(document, heading, level);
            sections.RemoveAll(e => e.LocalName == "script");
            return sections;
        }
    }
}
