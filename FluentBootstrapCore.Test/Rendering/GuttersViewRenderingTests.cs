using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Gutters.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Gutters docs (https://getbootstrap.com/docs/5.2/layout/gutters/).
    /// "Sass" has no markup and is not tested.
    /// </summary>
    [TestClass]
    public class GuttersViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Gutters";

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

        private static string Col(string cssClass, string text) =>
            $"""<div class="{cssClass}"><div class="p-3 border bg-light">{text}</div></div>""";

        private static string Row(string rowClass, string columnClass, string text, int count) =>
            $"""<div class="{rowClass}">{string.Concat(Enumerable.Repeat(Col(columnClass, text), count))}</div>""";

        [TestMethod]
        public async Task HorizontalGutters_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Horizontal gutters");
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="container px-4 text-center">{Row("row gx-5", "col", "Custom column padding", 2)}</div>
                  <br>
                  <div class="container overflow-hidden text-center">{Row("row gx-5", "col", "Custom column padding", 2)}</div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task VerticalGutters_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Vertical gutters");
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="container overflow-hidden text-center">{Row("row gy-5", "col-6", "Custom column padding", 4)}</div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task HorizontalAndVerticalGutters_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Horizontal & vertical gutters");
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="container text-center">{Row("row g-2", "col-6", "Custom column padding", 4)}</div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task RowColumnsGutters_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Row columns gutters");
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="container text-center">{Row("row row-cols-2 row-cols-lg-5 g-2 g-lg-3", "col", "Row column", 10)}</div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task NoGutters_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("No gutters");
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="row g-0 text-center">
                    <div class="col-sm-6 col-md-8">.col-sm-6 .col-md-8</div>
                    <div class="col-6 col-md-4">.col-6 .col-md-4</div>
                  </div>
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

            // br separators between the examples are skipped
            return HtmlAssert.GetElementsAfterHeading(HtmlAssert.ParseDocument(html), heading, level: 2);
        }
    }
}
