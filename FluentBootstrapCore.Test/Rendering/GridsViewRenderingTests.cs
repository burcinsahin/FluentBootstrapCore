using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Grids.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Grid docs (https://getbootstrap.com/docs/5.2/layout/grid/).
    /// The "How it works", "Grid options", "Sass" and "Customizing the grid" sections have no markup examples
    /// and are not tested.
    /// </summary>
    [TestClass]
    public class GridsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Grids";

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

        private static string Col(string cssClass, string text) => $"""<div class="{cssClass}">{text}</div>""";

        private static string Row(string rowClass, params string[] columns) =>
            $"""<div class="{rowClass}">{string.Concat(columns)}</div>""";

        private static string Container(params string[] rows) =>
            $"""<div class="container text-center">{string.Concat(rows)}</div>""";

        [TestMethod]
        public async Task Example_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Example", level: 2);
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  {Container(Row("row", Col("col", "Column"), Col("col", "Column"), Col("col", "Column")))}
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task EqualWidth_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Equal-width", level: 3);
            var expected = HtmlAssert.ParseFragments(Container(
                Row("row", Col("col", "1 of 2"), Col("col", "2 of 2")),
                Row("row", Col("col", "1 of 3"), Col("col", "2 of 3"), Col("col", "3 of 3"))));

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task SettingOneColumnWidth_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Setting one column width", level: 3);
            var expected = HtmlAssert.ParseFragments(Container(
                Row("row", Col("col", "1 of 3"), Col("col-6", "2 of 3 (wider)"), Col("col", "3 of 3")),
                Row("row", Col("col", "1 of 3"), Col("col-5", "2 of 3 (wider)"), Col("col", "3 of 3"))));

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task VariableWidthContent_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Variable width content", level: 3);
            var expected = HtmlAssert.ParseFragments(Container(
                Row("row justify-content-md-center",
                    Col("col col-lg-2", "1 of 3"), Col("col-md-auto", "Variable width content"), Col("col col-lg-2", "3 of 3")),
                Row("row",
                    Col("col", "1 of 3"), Col("col-md-auto", "Variable width content"), Col("col col-lg-2", "3 of 3"))));

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task AllBreakpoints_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("All breakpoints", level: 3);
            var expected = HtmlAssert.ParseFragments(Container(
                Row("row", Col("col", "col"), Col("col", "col"), Col("col", "col"), Col("col", "col")),
                Row("row", Col("col-8", "col-8"), Col("col-4", "col-4"))));

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task StackedToHorizontal_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Stacked to horizontal", level: 3);
            var expected = HtmlAssert.ParseFragments(Container(
                Row("row", Col("col-sm-8", "col-sm-8"), Col("col-sm-4", "col-sm-4")),
                Row("row", Col("col-sm", "col-sm"), Col("col-sm", "col-sm"), Col("col-sm", "col-sm"))));

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task MixAndMatch_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Mix and match", level: 3);
            var expected = HtmlAssert.ParseFragments(Container(
                Row("row", Col("col-md-8", ".col-md-8"), Col("col-6 col-md-4", ".col-6 .col-md-4")),
                Row("row", Col("col-6 col-md-4", ".col-6 .col-md-4"), Col("col-6 col-md-4", ".col-6 .col-md-4"), Col("col-6 col-md-4", ".col-6 .col-md-4")),
                Row("row", Col("col-6", ".col-6"), Col("col-6", ".col-6"))));

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task RowColumns_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Row columns", level: 3);
            var column = Col("col", "Column");
            var expected = HtmlAssert.ParseFragments($"""
                {Container(Row("row row-cols-2", column, column, column, column))}
                {Container(Row("row row-cols-3", column, column, column, column))}
                {Container(Row("row row-cols-auto", column, column, column, column))}
                {Container(Row("row row-cols-4", column, column, column, column))}
                {Container(Row("row row-cols-4", column, column, Col("col-6", "Column"), column))}
                {Container(Row("row row-cols-1 row-cols-sm-2 row-cols-md-4", column, column, column, column))}
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Nesting_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Nesting", level: 2);
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <div class="container text-center">
                    <div class="row">
                      <div class="col-sm-3">Level 1: .col-sm-3</div>
                      <div class="col-sm-9">
                        <div class="row">
                          <div class="col-8 col-sm-6">Level 2: .col-8 .col-sm-6</div>
                          <div class="col-4 col-sm-6">Level 2: .col-4 .col-sm-6</div>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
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

            // br and hr separators between the examples are skipped
            return HtmlAssert.GetElementsAfterHeading(HtmlAssert.ParseDocument(html), heading, level);
        }
    }
}
