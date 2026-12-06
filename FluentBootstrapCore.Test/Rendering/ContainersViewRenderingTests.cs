using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Containers.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Containers docs (https://getbootstrap.com/docs/5.2/layout/containers/).
    /// Deviation from the docs HTML: the docs examples of the default and the fluid container only show a
    /// "Content here" placeholder, the view puts an explanatory paragraph inside.
    /// "All containers", "Sass" and "Custom containers" have no example in the view and are not tested.
    /// </summary>
    [TestClass]
    public class ContainersViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Containers";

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
        public async Task DefaultContainer_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Default container");
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <p>Default container is a responsive, fixed-width container, meaning its max-width changes at each breakpoint.</p>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task ResponsiveContainers_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Responsive containers");
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="container-sm">100% wide until small breakpoint</div>
                  <div class="container-md">100% wide until medium breakpoint</div>
                  <div class="container-lg">100% wide until large breakpoint</div>
                  <div class="container-xl">100% wide until extra large breakpoint</div>
                  <div class="container-xxl">100% wide until extra extra large breakpoint</div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task FluidContainers_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Fluid containers");
            var expected = HtmlAssert.ParseFragments("""
                <div class="container-fluid">
                  <p>Use fluid container for a full width container, spanning the entire width of the viewport.</p>
                </div>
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

            // hr separators between the sections are skipped
            return HtmlAssert.GetElementsAfterHeading(HtmlAssert.ParseDocument(html), heading, level: 2);
        }
    }
}
