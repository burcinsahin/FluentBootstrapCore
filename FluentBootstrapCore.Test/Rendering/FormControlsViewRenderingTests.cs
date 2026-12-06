using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/FormControls.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Form controls docs (https://getbootstrap.com/docs/5.2/forms/form-control/).
    /// Generated ids (input_123...) are replaced with sequential placeholders on both sides, see <see cref="HtmlAssert.NormalizeIds"/>.
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments.
    /// Not covered: "Datalists" (the view has no example yet) and the second "Readonly plain text" example (inline form).
    /// </summary>
    [TestClass]
    public class FormControlsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/FormControls";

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

        #region Example
        [TestMethod]
        public async Task Example_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Example", level: 2);

            // DEVIATION: the docs show the two controls without a form; the view wraps them in a form.
            var expected = HtmlAssert.ParseFragments("""
                <form>
                  <div class="mb-3">
                    <label for="exampleFormControlInput1" class="form-label">Email address</label>
                    <input type="email" class="form-control" id="exampleFormControlInput1" placeholder="name@example.com">
                  </div>
                  <div class="mb-3">
                    <label for="exampleFormControlTextarea1" class="form-label">Example textarea</label>
                    <textarea class="form-control" id="exampleFormControlTextarea1" rows="3"></textarea>
                  </div>
                </form>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Sizing
        [TestMethod]
        public async Task Sizing_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Sizing", level: 2);

            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <input class="form-control form-control-lg" type="text" placeholder=".form-control-lg" aria-label=".form-control-lg example">
                  <input class="form-control" type="text" placeholder="Default input" aria-label="default input example">
                  <input class="form-control form-control-sm" type="text" placeholder=".form-control-sm" aria-label=".form-control-sm example">
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Disabled
        [TestMethod]
        public async Task Disabled_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Disabled", level: 2);

            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <input class="form-control" type="text" placeholder="Disabled input" aria-label="Disabled input example" disabled>
                  <input class="form-control" type="text" value="Disabled readonly input" aria-label="Disabled input example" disabled readonly>
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Readonly
        [TestMethod]
        public async Task Readonly_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Readonly", level: 2);

            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <input class="form-control" type="text" value="Readonly input here..." aria-label="readonly input example" readonly>
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Readonly plain text
        [TestMethod]
        public async Task ReadonlyPlainText_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Readonly plain text", level: 2);

            // DEVIATION: the view wraps the two rows in a plain div.
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="mb-3 row">
                    <label for="staticEmail" class="col-sm-2 col-form-label">Email</label>
                    <div class="col-sm-10">
                      <input type="text" readonly class="form-control-plaintext" id="staticEmail" value="email@example.com">
                    </div>
                  </div>
                  <div class="mb-3 row">
                    <label for="inputPassword" class="col-sm-2 col-form-label">Password</label>
                    <div class="col-sm-10">
                      <input type="password" class="form-control" id="inputPassword">
                    </div>
                  </div>
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region File input
        [TestMethod]
        public async Task FileInput_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("File input", level: 2);

            // DEVIATION: the view wraps the five examples in a plain div.
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="mb-3">
                    <label for="formFile" class="form-label">Default file input example</label>
                    <input class="form-control" type="file" id="formFile">
                  </div>
                  <div class="mb-3">
                    <label for="formFileMultiple" class="form-label">Multiple files input example</label>
                    <input class="form-control" type="file" id="formFileMultiple" multiple>
                  </div>
                  <div class="mb-3">
                    <label for="formFileDisabled" class="form-label">Disabled file input example</label>
                    <input class="form-control" type="file" id="formFileDisabled" disabled>
                  </div>
                  <div class="mb-3">
                    <label for="formFileSm" class="form-label">Small file input example</label>
                    <input class="form-control form-control-sm" id="formFileSm" type="file">
                  </div>
                  <div>
                    <label for="formFileLg" class="form-label">Large file input example</label>
                    <input class="form-control form-control-lg" id="formFileLg" type="file">
                  </div>
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Color
        [TestMethod]
        public async Task Color_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Color", level: 2);

            // DEVIATION: the docs show the label and input without a wrapper. FormInput always renders its own
            // wrapper div and the view wraps it in a plain div.
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div>
                    <label for="exampleColorInput" class="form-label">Color picker</label>
                    <input type="color" class="form-control form-control-color" id="exampleColorInput" value="#563d7c" title="Choose your color">
                  </div>
                </div>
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
