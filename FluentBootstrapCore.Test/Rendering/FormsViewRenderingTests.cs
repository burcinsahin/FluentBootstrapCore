using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Forms.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Forms overview docs (https://getbootstrap.com/docs/5.2/forms/overview/).
    /// Generated ids (input_123...) are replaced with sequential placeholders on both sides, see <see cref="HtmlAssert.NormalizeIds"/>.
    /// The expected HTML is the docs HTML; the only intentional deviations are marked with "DEVIATION" comments.
    /// </summary>
    [TestClass]
    public class FormsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Forms";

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

        #region Overview
        [TestMethod]
        public async Task Overview_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Overview", level: 2);

            // DEVIATION: FormCheck always renders the MVC model binding companions of a checkbox:
            // value="true" on the checkbox and a trailing <input type="hidden" value="false">.
            var expected = HtmlAssert.ParseFragments("""
                <form>
                  <div class="mb-3">
                    <label for="exampleInputEmail1" class="form-label">Email address</label>
                    <input type="email" class="form-control" id="exampleInputEmail1" aria-describedby="emailHelp">
                    <div id="emailHelp" class="form-text">We'll never share your email with anyone else.</div>
                  </div>
                  <div class="mb-3">
                    <label for="exampleInputPassword1" class="form-label">Password</label>
                    <input type="password" class="form-control" id="exampleInputPassword1">
                  </div>
                  <div class="mb-3 form-check">
                    <input type="checkbox" class="form-check-input" id="exampleCheck1" value="true">
                    <label class="form-check-label" for="exampleCheck1">Check me out</label>
                    <input type="hidden" value="false">
                  </div>
                  <button type="submit" class="btn btn-primary">Submit</button>
                </form>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Form text
        [TestMethod]
        public async Task FormText_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Form text", level: 2);

            // DEVIATION: the docs show the label, input and help text without a wrapper.
            // FormInput always renders its own wrapper div and the view wraps it in a plain div.
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div>
                    <label for="inputPassword5" class="form-label">Password</label>
                    <input type="password" id="inputPassword5" class="form-control" aria-describedby="passwordHelpBlock">
                    <div id="passwordHelpBlock" class="form-text">
                      Your password must be 8-20 characters long, contain letters and numbers, and must not contain spaces, special characters, or emoji.
                    </div>
                  </div>
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Disabled forms
        [TestMethod]
        public async Task DisabledForms_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Disabled forms", level: 2);

            // DEVIATION: the view has no <legend> ("Disabled fieldset example"), so it is not expected here.
            // DEVIATION: the select option comes from a SelectList, so it has value="0" (the docs option has no value).
            // DEVIATION: FormCheck renders value="true" and the trailing hidden input (see Overview).
            var expected = HtmlAssert.ParseFragments("""
                <form>
                  <fieldset disabled>
                    <div class="mb-3">
                      <label for="disabledTextInput" class="form-label">Disabled input</label>
                      <input type="text" id="disabledTextInput" class="form-control" placeholder="Disabled input">
                    </div>
                    <div class="mb-3">
                      <label for="disabledSelect" class="form-label">Disabled select menu</label>
                      <select id="disabledSelect" class="form-select">
                        <option value="0">Disabled select</option>
                      </select>
                    </div>
                    <div class="mb-3">
                      <div class="form-check">
                        <input class="form-check-input" type="checkbox" id="disabledFieldsetCheck" value="true" disabled>
                        <label class="form-check-label" for="disabledFieldsetCheck">
                          Can't check this
                        </label>
                        <input type="hidden" value="false">
                      </div>
                    </div>
                    <button type="submit" class="btn btn-primary">Submit</button>
                  </fieldset>
                </form>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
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
