using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Figures.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Figures docs (https://getbootstrap.com/docs/5.2/content/figures/).
    /// Deviation from the docs HTML: the docs examples show src="..." and alt="..." (their live examples are
    /// placeholder images), the view uses picsum photos with the alt texts "Placeholder image N".
    /// "Figure shortcut" is a convenience of the library that renders the first docs example in one call.
    /// </summary>
    [TestClass]
    public class FiguresViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Figures";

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
        public async Task Figures_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Figures", level: 1);
            var expected = HtmlAssert.ParseFragments("""
                <figure class="figure">
                  <img src="https://picsum.photos/seed/figure1/400/300" class="figure-img img-fluid rounded" alt="Placeholder image 1">
                  <figcaption class="figure-caption">A caption for the above image.</figcaption>
                </figure>
                <figure class="figure">
                  <img src="https://picsum.photos/seed/figure2/400/300" class="figure-img img-fluid rounded" alt="Placeholder image 2">
                  <figcaption class="figure-caption text-end">A caption for the above image.</figcaption>
                </figure>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task FigureShortcut_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Figure shortcut", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <figure class="figure">
                  <img src="https://picsum.photos/seed/figure3/400/300" class="figure-img img-fluid rounded" alt="Placeholder image 3">
                  <figcaption class="figure-caption">A caption for the above image.</figcaption>
                </figure>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        private async Task<List<IElement>> GetSectionsAsync(string heading, int level)
        {
            using var client = _factory.CreateClient();
            using var response = await client.GetAsync(_viewUrl, TestContext.CancellationToken);
            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync(TestContext.CancellationToken);
            TestContext.WriteLine(html);

            // hr separators between the examples are skipped
            return HtmlAssert.GetElementsAfterHeading(HtmlAssert.ParseDocument(html), heading, level);
        }
    }
}
