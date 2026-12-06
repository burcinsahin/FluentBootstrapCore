using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/FloatingLabels.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Floating labels docs (https://getbootstrap.com/docs/5.2/forms/floating-labels/).
    /// Generated ids (input_123...) are replaced with sequential placeholders on both sides, see <see cref="HtmlAssert.NormalizeIds"/>.
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments.
    /// Not covered: the docs "Validation" and the input group "has-validation" examples (the view has none).
    /// </summary>
    [TestClass]
    public class FloatingLabelsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/FloatingLabels";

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

            // DEVIATION: the view puts the docs examples (basic, with value, invalid) in one plain div, separated by <br>.
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="form-floating mb-3">
                    <input type="email" class="form-control" id="floatingInput" placeholder="name@example.com">
                    <label for="floatingInput">Email address</label>
                  </div>
                  <div class="form-floating">
                    <input type="password" class="form-control" id="floatingPassword" placeholder="Password">
                    <label for="floatingPassword">Password</label>
                  </div>
                  <br>
                  <div class="form-floating">
                    <input type="email" class="form-control" id="floatingInputValue" placeholder="name@example.com" value="test@example.com">
                    <label for="floatingInputValue">Input with value</label>
                  </div>
                  <br>
                  <div class="form-floating">
                    <input type="email" class="form-control is-invalid" id="floatingInputInvalid" placeholder="name@example.com" value="test@example.com">
                    <label for="floatingInputInvalid">Invalid input</label>
                  </div>
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Textareas
        [TestMethod]
        public async Task Textareas_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Textareas", level: 2);

            // DEVIATION: the two docs examples are in one plain div, separated by <br>.
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="form-floating">
                    <textarea class="form-control" placeholder="Leave a comment here" id="floatingTextarea"></textarea>
                    <label for="floatingTextarea">Comments</label>
                  </div>
                  <br>
                  <div class="form-floating">
                    <textarea class="form-control" placeholder="Leave a comment here" id="floatingTextarea2" style="height: 100px"></textarea>
                    <label for="floatingTextarea2">Comments</label>
                  </div>
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Selects
        [TestMethod]
        public async Task Selects_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Selects", level: 2);

            // DEVIATION: FormSelect always adds mb-3 to its wrapper, the docs example has only form-floating.
            // DEVIATION: the first option comes from a SelectList (dictionary), so it has value="0".
            // DEVIATION: the docs select has aria-label="Floating label select example"; the view has none.
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="form-floating mb-3">
                    <select class="form-select" id="floatingSelect">
                      <option value="0" selected>Open this select menu</option>
                      <option value="1">One</option>
                      <option value="2">Two</option>
                      <option value="3">Three</option>
                    </select>
                    <label for="floatingSelect">Works with selects</label>
                  </div>
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Readonly plaintext
        [TestMethod]
        public async Task ReadonlyPlaintext_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Readonly plaintext", level: 2);

            // DEVIATION: the two docs examples are in one plain div.
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="form-floating mb-3">
                    <input type="email" readonly class="form-control-plaintext" id="floatingEmptyPlaintextInput" placeholder="name@example.com">
                    <label for="floatingEmptyPlaintextInput">Empty input</label>
                  </div>
                  <div class="form-floating">
                    <input type="email" readonly class="form-control-plaintext" id="floatingPlaintextInput" placeholder="name@example.com" value="name@example.com">
                    <label for="floatingPlaintextInput">Input with plaintext</label>
                  </div>
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Input groups
        [TestMethod]
        public async Task InputGroups_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Input groups", level: 2);

            // DEVIATION: the view wraps the example in a plain div.
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="input-group mb-3">
                    <span class="input-group-text">@</span>
                    <div class="form-floating">
                      <input type="text" class="form-control" id="floatingInputGroup1" placeholder="Username">
                      <label for="floatingInputGroup1">Username</label>
                    </div>
                  </div>
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Layout
        [TestMethod]
        public async Task Layout_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Layout", level: 2);

            // DEVIATION: the view wraps the example in a plain div.
            // DEVIATION: FormSelect always adds mb-3 to its wrapper, the first option has value="0" (see Selects).
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="row g-2">
                    <div class="col-md">
                      <div class="form-floating">
                        <input type="email" class="form-control" id="floatingInputGrid" placeholder="name@example.com" value="mdo@example.com">
                        <label for="floatingInputGrid">Email address</label>
                      </div>
                    </div>
                    <div class="col-md">
                      <div class="form-floating mb-3">
                        <select class="form-select" id="floatingSelectGrid">
                          <option value="0" selected>Open this select menu</option>
                          <option value="1">One</option>
                          <option value="2">Two</option>
                          <option value="3">Three</option>
                        </select>
                        <label for="floatingSelectGrid">Works with selects</label>
                      </div>
                    </div>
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
