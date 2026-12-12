using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Text;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Opacities.cshtml through the real MVC pipeline and compares it
    /// with the HTML of the Bootstrap 5.2 Opacity docs (https://getbootstrap.com/docs/5.2/utilities/opacity/).
    /// </summary>
    [TestClass]
    public class OpacitiesViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Opacities";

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

        [TestMethod]
        public async Task Opacity_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Opacity", level: 2);

            // DEVIATION: the docs examples are also bold (fw-bold) and have no opacity-0 example;
            // the view adds opacity-0 and does not use fw-bold.
            var expected = HtmlAssert.ParseFragments(
                "<div class=\"d-sm-flex\">" +
                Example("100") + Example("75") + Example("50") + Example("25") + Example("0") +
                "</div>");

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        private static string Example(string opacity)
            => $"<div class=\"p-3 m-2 bg-primary text-light rounded opacity-{opacity}\">{opacity}%</div>";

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
