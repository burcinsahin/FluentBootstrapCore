using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/ChecksRadios.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Checks and radios docs (https://getbootstrap.com/docs/5.2/forms/checks-radios/).
    /// Generated ids (input_123...) are replaced with sequential placeholders on both sides, see <see cref="HtmlAssert.NormalizeIds"/>.
    /// The expected HTML is the docs HTML; the intentional deviations are marked with "DEVIATION" comments:
    /// <list type="bullet">
    /// <item>FormCheck renders value="true" (the docs value="") and a trailing hidden input value="false" (MVC model binding).</item>
    /// <item>An indeterminate FormCheck gets the class "indeterminate" on its input; the view's script sets the indeterminate state,
    /// the docs do that in their own script.</item>
    /// <item>The view puts the examples of a section in one plain div, with <c>&lt;br&gt;</c> between some of them.</item>
    /// </list>
    /// The "Toggle buttons" h2 has no example of its own (its examples are under the h3 and h2 headings below it).
    /// </summary>
    [TestClass]
    public class ChecksRadiosViewRenderingTests
    {
        private const string _viewUrl = "/Tests/ChecksRadios";

        private static WebApplicationFactory<Program> _factory = null!;

        private int _id;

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

        #region Checks
        [TestMethod]
        public async Task Checks_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Checks", level: 2);
            var expected = HtmlAssert.ParseFragments(
                $"<div>{Check("Default checkbox")}{Check("Checked checkbox", attributes: " checked")}</div>");

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }

        [TestMethod]
        public async Task Indeterminate_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Indeterminate", level: 3);
            var expected = HtmlAssert.ParseFragments(
                $"<div>{Check("Indeterminate checkbox", inputClass: "form-check-input indeterminate")}</div>");

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }

        [TestMethod]
        public async Task DisabledChecks_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Disabled", level: 3, occurrence: 0);

            // DEVIATION: the view also has a "Disabled indeterminate checkbox" example that is not in the docs.
            var expected = HtmlAssert.ParseFragments(
                $"<div>{Check("Disabled indeterminate checkbox", inputClass: "form-check-input indeterminate", attributes: " disabled")}" +
                $"{Check("Disabled checkbox", attributes: " disabled")}" +
                $"{Check("Disabled checked checkbox", attributes: " checked disabled")}</div>");

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Radios
        [TestMethod]
        public async Task Radios_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Radios", level: 2);
            var expected = HtmlAssert.ParseFragments(
                $"<div>{Radio("Default radio", "flexRadioDefault")}" +
                $"{Radio("Default checked radio", "flexRadioDefault", attributes: " checked")}</div>");

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }

        [TestMethod]
        public async Task DisabledRadios_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Disabled", level: 3, occurrence: 1);
            var expected = HtmlAssert.ParseFragments(
                $"<div>{Radio("Disabled radio", "flexRadioDisabled", attributes: " disabled")}" +
                $"{Radio("Disabled checked radio", "flexRadioDisabled", attributes: " checked disabled")}</div>");

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Switches
        [TestMethod]
        public async Task Switches_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Switches", level: 2);
            const string switchClass = "form-check form-switch";
            var expected = HtmlAssert.ParseFragments(
                $"<div>{Check("Default switch checkbox input", switchClass, attributes: " role=\"switch\"")}" +
                $"{Check("Checked switch checkbox input", switchClass, attributes: " role=\"switch\" checked")}" +
                $"{Check("Disabled switch checkbox input", switchClass, attributes: " role=\"switch\" disabled")}" +
                $"{Check("Disabled checked switch checkbox input", switchClass, attributes: " role=\"switch\" checked disabled")}</div>");

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Default (stacked)
        [TestMethod]
        public async Task DefaultStacked_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Default (stacked)", level: 2);
            var expected = HtmlAssert.ParseFragments(
                $"<div>{Check("Default checkbox")}{Check("Disabled checkbox", attributes: " disabled")}<br>" +
                $"{Radio("Default radio", "exampleRadios", attributes: " checked", value: "option1")}" +
                $"{Radio("Second default radio", "exampleRadios", value: "option2")}" +
                $"{Radio("Disabled radio", "exampleRadios", attributes: " disabled", value: "option3")}</div>");

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Inline
        [TestMethod]
        public async Task Inline_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Inline", level: 2);
            const string inlineClass = "form-check form-check-inline";
            var expected = HtmlAssert.ParseFragments(
                $"<div>{Check("1", inlineClass, value: "option1")}" +
                $"{Check("2", inlineClass, value: "option2")}" +
                $"{Check("3 (disabled)", inlineClass, attributes: " disabled", value: "option3")}<br><br>" +
                $"{Radio("1", "inlineRadioOptions", inlineClass, value: "option1")}" +
                $"{Radio("2", "inlineRadioOptions", inlineClass, value: "option2")}" +
                $"{Radio("3 (disabled)", "inlineRadioOptions", inlineClass, attributes: " disabled", value: "option3")}</div>");

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Reverse
        [TestMethod]
        public async Task Reverse_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Reverse", level: 2);
            var expected = HtmlAssert.ParseFragments(
                $"<div>{Check("Reverse checkbox", "form-check form-check-reverse")}" +
                $"{Check("Disabled reverse checkbox", "form-check form-check-reverse", attributes: " disabled")}" +
                $"{Check("Reverse switch checkbox input", "form-check form-switch form-check-reverse", attributes: " role=\"switch\"")}</div>");

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Without labels
        [TestMethod]
        public async Task WithoutLabels_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Without labels", level: 2);

            // DEVIATION: the docs inputs have an aria-label ("..."); the view has none.
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="form-check">
                    <input class="form-check-input" type="checkbox" value="true" id="checkboxNoLabel">
                    <input type="hidden" value="false">
                  </div>
                  <div class="form-check">
                    <input class="form-check-input" type="radio" name="radioNoLabel" id="radioNoLabel1">
                  </div>
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Toggle buttons
        [TestMethod]
        public async Task CheckboxToggleButtons_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Checkbox toggle buttons", level: 3);
            var expected = HtmlAssert.ParseFragments(
                $"<div>{Toggle("checkbox", "Single toggle", "btn-primary")}" +
                $"{Toggle("checkbox", "Checked", "btn-primary", attributes: " checked")}" +
                $"{Toggle("checkbox", "Disabled", "btn-primary", attributes: " disabled")}</div>");

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }

        [TestMethod]
        public async Task RadioToggleButtons_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Radio toggle buttons", level: 2);
            var expected = HtmlAssert.ParseFragments(
                $"<div>{Toggle("radio", "Checked", "btn-secondary", "options", " checked")}" +
                $"{Toggle("radio", "Radio", "btn-secondary", "options")}" +
                $"{Toggle("radio", "Disabled", "btn-secondary", "options", " disabled")}" +
                $"{Toggle("radio", "Radio", "btn-secondary", "options")}</div>");

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }

        [TestMethod]
        public async Task OutlinedStyles_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Outlined styles", level: 2);
            var expected = HtmlAssert.ParseFragments(
                $"<div>{Toggle("checkbox", "Single toggle", "btn-outline-primary")}<br>" +
                $"{Toggle("checkbox", "Checked", "btn-outline-secondary", attributes: " checked")}<br>" +
                $"{Toggle("radio", "Checked success radio", "btn-outline-success", "options-outlined", " checked")}" +
                $"{Toggle("radio", "Danger radio", "btn-outline-danger", "options-outlined")}</div>");

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        /// <summary>A FormCheck: wrapper div, input (value="true"), label and the hidden input of the model binding.</summary>
        private string Check(string label, string wrapperClass = "form-check", string inputClass = "form-check-input",
            string attributes = "", string value = "true")
        {
            var id = $"check{++_id}";
            return $"<div class=\"{wrapperClass}\">" +
                   $"<input class=\"{inputClass}\" type=\"checkbox\" value=\"{value}\" id=\"{id}\"{attributes}>" +
                   $"<label class=\"form-check-label\" for=\"{id}\">{label}</label>" +
                   "<input type=\"hidden\" value=\"false\">" +
                   "</div>";
        }

        /// <summary>A FormRadio: wrapper div, input and label.</summary>
        private string Radio(string label, string name, string wrapperClass = "form-check", string attributes = "", string? value = null)
        {
            var id = $"radio{++_id}";
            var valueAttribute = value == null ? string.Empty : $" value=\"{value}\"";
            return $"<div class=\"{wrapperClass}\">" +
                   $"<input class=\"form-check-input\" type=\"radio\" name=\"{name}\" id=\"{id}\"{valueAttribute}{attributes}>" +
                   $"<label class=\"form-check-label\" for=\"{id}\">{label}</label>" +
                   "</div>";
        }

        /// <summary>A CheckButton or RadioButton: the btn-check input followed by its label.</summary>
        private string Toggle(string type, string label, string buttonClass, string? name = null, string attributes = "")
        {
            var id = $"toggle{++_id}";
            var nameAttribute = name == null ? string.Empty : $" name=\"{name}\"";
            return $"<input type=\"{type}\" class=\"btn-check\" id=\"{id}\"{nameAttribute} autocomplete=\"off\"{attributes}>" +
                   $"<label class=\"btn {buttonClass}\" for=\"{id}\">{label}</label>";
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
        private async Task<List<IElement>> GetSectionsAsync(string heading, int? level = null, int occurrence = 0)
        {
            var document = await GetDocumentAsync();
            return HtmlAssert.GetElementsAfterHeading(document, heading, level, occurrence);
        }
    }
}
