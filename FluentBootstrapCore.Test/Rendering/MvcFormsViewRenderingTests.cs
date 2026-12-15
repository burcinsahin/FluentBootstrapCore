using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/MvcForms.cshtml through the real MVC pipeline (with the Person model of the
    /// HomeController) and checks the model bound form helpers: Input/InputFor, TextArea/TextAreaFor,
    /// Select/SelectFor, CheckBox/CheckFor, Password/PasswordFor, Submit and the form's action, method and confirm.
    /// There are no Bootstrap docs for these helpers, so the expected HTML is what the helpers have to produce for the
    /// model: names from the model expressions, the model values, Bootstrap form control markup.
    /// Generated ids (input_123...) are replaced with sequential placeholders on both sides, see <see cref="HtmlAssert.NormalizeIds"/>.
    /// </summary>
    [TestClass]
    public class MvcFormsViewRenderingTests
    {
        private const string _viewUrl = "/MvcTests/MvcForms";

        private const string _bio =
            "Tüm meslektaşları daha üst makamlara gelirken, Behzat dedektif olarak kalır. " +
            "Her zaman başını belaya soksa da, suçluları yakalamak için kendi yöntemleri vardır.";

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

        [TestMethod]
        public async Task MvcForms_Should_RenderTheModelInEveryFormVariant()
        {
            var document = await GetDocumentAsync();
            var container = document.QuerySelector("div.container-sm");
            container.Should().NotBeNull("the view renders its forms in a small responsive container");

            // Form 1: the "For" helpers (names and values come from the model expressions), required inputs.
            var formDefaultFor = Form(
                Input("Name", "Behzat", maxLength: 50, required: true) +
                Input("Surname", "Ç", maxLength: 50, required: true) +
                Input("Age", 42, "number", required: true) +
                Input("Email", "amirim4530@gmail.com", "email", required: true) +
                TextArea("Bio", maxLength: 200, required: true) +
                Select(selected: true) +
                Check() +
                Input("Password", null, "password", maxLength: 16, required: true));

            // Form 2: the helpers with explicit names, labels (used as placeholders) and values.
            var formDefault = Form(
                Input("Name", "Behzat", maxLength: 50) +
                Input("Surname", "Ç", maxLength: 50) +
                Input("Age", 42, "number") +
                Input("Email", "amirim4530@gmail.com", "email") +
                TextArea("Bio", maxLength: 200) +
                Select(selected: false) +
                Check() +
                Input("Password", null, "password", maxLength: 16, required: true));

            // Form 3: labels and a confirm message.
            var formWithLabels = Form(
                Input("Name", "Behzat", maxLength: 50, label: "Name") +
                Input("Surname", "Ç", maxLength: 50, label: "Surname") +
                TextArea("Bio", maxLength: 200, label: "Bio") +
                Select(selected: true, label: "Gender") +
                Check() +
                Input("Password", null, "password", maxLength: 16, required: true, label: "Password"),
                confirm: true);

            // Form 4: floating labels (the checkbox keeps its normal label) and a confirm message.
            var formWithFloatingLabels = Form(
                Input("Name", "Behzat", maxLength: 50, floatingLabel: "Name") +
                Input("Surname", "Ç", maxLength: 50, floatingLabel: "Surname") +
                TextArea("Bio", maxLength: 200, floatingLabel: "Bio") +
                Select(selected: true, floatingLabel: "Gender") +
                Check() +
                Input("Password", null, "password", maxLength: 16, required: true, floatingLabel: "Password"),
                confirm: true);

            var expected = HtmlAssert.ParseFragments(
                "<div class=\"container-sm\">" +
                "<h1>Form Default (For model)</h1>" + formDefaultFor + "<hr>" +
                "<h1>Form Default</h1>" + formDefault + "<hr>" +
                "<h1>Form Controls With Labels</h1>" + formWithLabels + "<hr>" +
                "<h1>Form Controls With Floating Labels</h1>" + formWithFloatingLabels + "<hr>" +
                "</div>");

            var actual = new List<IElement> { container! };
            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }

        private static string Form(string controls, bool confirm = false)
        {
            var onSubmit = confirm ? " onsubmit=\"return confirm('confirm submit?');\"" : string.Empty;
            return $"<form action=\"/Home/Submit\" method=\"Post\"{onSubmit}>{controls}" +
                   "<button class=\"btn btn-primary\" type=\"submit\">Submit</button></form>";
        }

        private string Input(string name, object? value, string type = "text", int maxLength = 0, bool required = false,
            string? label = null, string? floatingLabel = null)
        {
            var id = NextId();
            var control = $"<input type=\"{type}\" class=\"form-control\" id=\"{id}\" name=\"{name}\" placeholder=\"{name}\"" +
                          (value != null ? $" value=\"{value}\"" : string.Empty) +
                          (maxLength > 0 ? $" maxlength=\"{maxLength}\"" : string.Empty) +
                          (required ? " required" : string.Empty) + ">";
            return Wrap(control, id, string.Empty, label, floatingLabel);
        }

        private string TextArea(string name, int maxLength, bool required = false, string? label = null, string? floatingLabel = null)
        {
            var id = NextId();
            var control = $"<textarea class=\"form-control\" id=\"{id}\" name=\"{name}\" placeholder=\"{name}\" maxlength=\"{maxLength}\"" +
                          (required ? " required" : string.Empty) + $">{_bio}</textarea>";
            return Wrap(control, id, string.Empty, label, floatingLabel);
        }

        private string Select(bool selected, string? label = null, string? floatingLabel = null)
        {
            var id = NextId();
            var control = $"<select class=\"form-select\" id=\"{id}\" name=\"Gender\">" +
                          $"<option value=\"1\"{(selected ? " selected" : string.Empty)}>Male</option>" +
                          "<option value=\"2\">Female</option></select>";
            return Wrap(control, id, "mb-3", label, floatingLabel);
        }

        private string Check()
        {
            var id = NextId();
            return "<div class=\"form-check\">" +
                   $"<input class=\"form-check-input\" type=\"checkbox\" value=\"true\" id=\"{id}\" name=\"Married\" checked>" +
                   $"<label class=\"form-check-label\" for=\"{id}\">Married</label>" +
                   "<input type=\"hidden\" name=\"Married\" value=\"false\">" +
                   "</div>";
        }

        /// <summary>The wrapper div of a form control, with its (floating) label when it has one.</summary>
        private static string Wrap(string control, string id, string wrapperClass, string? label, string? floatingLabel)
        {
            if (floatingLabel != null)
            {
                var floatingClass = (wrapperClass + " form-floating").Trim();
                return $"<div class=\"{floatingClass}\">{control}<label for=\"{id}\">{floatingLabel}</label></div>";
            }

            var classAttribute = wrapperClass.Length > 0 ? $" class=\"{wrapperClass}\"" : string.Empty;
            if (label != null)
                return $"<div{classAttribute}><label class=\"form-label\" for=\"{id}\">{label}</label>{control}</div>";

            return $"<div{classAttribute}>{control}</div>";
        }

        private string NextId() => $"mvc{++_id}";

        private async Task<IDocument> GetDocumentAsync()
        {
            using var client = _factory.CreateClient();
            using var response = await client.GetAsync(_viewUrl, TestContext.CancellationToken);
            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync(TestContext.CancellationToken);
            TestContext.WriteLine(html);

            return HtmlAssert.ParseDocument(html);
        }
    }
}
