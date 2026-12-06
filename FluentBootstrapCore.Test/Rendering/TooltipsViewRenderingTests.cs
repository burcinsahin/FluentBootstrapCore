using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Tooltips.cshtml through the real MVC pipeline and compares each section that has
    /// markup with the HTML of the Bootstrap 5.2 Tooltips docs (https://getbootstrap.com/docs/5.2/components/tooltips/).
    /// Deviation in all sections: the Tooltip() extensions render the tooltip text as <c>title</c>, the docs examples
    /// use <c>data-bs-title</c> (the docs state that either works, Bootstrap's JavaScript moves title to data-bs-title).
    /// "Enable tooltips" only shows JavaScript, "Disabled elements" (under Usage) and "With an SVG" have no
    /// counterpart in the view; they are not tested.
    /// </summary>
    [TestClass]
    public class TooltipsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Tooltips";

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
        public async Task TooltipsOnLinks_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Tooltips on links");
            // Additional deviation: the docs paragraph has the docs-only class "muted", the view uses text-muted.
            var expected = HtmlAssert.ParseFragments("""
                <p class="text-muted">Placeholder text to demonstrate some <a href="#" data-bs-toggle="tooltip" title="Default tooltip">inline links</a> with tooltips. This is now just filler, no killer. Content placed here just to mimic the presence of <a href="#" data-bs-toggle="tooltip" title="Another tooltip">real text</a>. And all that just to give you an idea of how tooltips would look when used in real-world situations. So hopefully you've now seen how <a href="#" data-bs-toggle="tooltip" title="Another one here too">these tooltips on links</a> can work in practice, once you use them on <a href="#" data-bs-toggle="tooltip" title="The last tip!">your own</a> site or project.
                </p>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task CustomTooltips_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Custom tooltips");
            var expected = HtmlAssert.ParseFragments("""
                <button type="button" class="btn btn-secondary"
                        data-bs-toggle="tooltip" data-bs-placement="top"
                        data-bs-custom-class="custom-tooltip"
                        title="This top tooltip is themed via CSS variables.">
                  Custom tooltip
                </button>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Directions_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Directions");
            var expected = HtmlAssert.ParseFragments("""
                <button type="button" class="btn btn-secondary" data-bs-toggle="tooltip" data-bs-placement="top" title="Tooltip on top">
                  Tooltip on top
                </button>
                <button type="button" class="btn btn-secondary" data-bs-toggle="tooltip" data-bs-placement="right" title="Tooltip on right">
                  Tooltip on right
                </button>
                <button type="button" class="btn btn-secondary" data-bs-toggle="tooltip" data-bs-placement="bottom" title="Tooltip on bottom">
                  Tooltip on bottom
                </button>
                <button type="button" class="btn btn-secondary" data-bs-toggle="tooltip" data-bs-placement="left" title="Tooltip on left">
                  Tooltip on left
                </button>
                <button type="button" class="btn btn-secondary" data-bs-toggle="tooltip" data-bs-html="true" title="<em>Tooltip</em> <u>with</u> <b>HTML</b>">
                  Tooltip with HTML
                </button>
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

            // br separators between the examples are skipped
            return HtmlAssert.GetElementsAfterHeading(HtmlAssert.ParseDocument(html), heading, level: 3);
        }
    }
}
