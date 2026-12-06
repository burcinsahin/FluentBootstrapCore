using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Columns.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Columns docs (https://getbootstrap.com/docs/5.2/layout/columns/).
    /// Deviations from the docs HTML:
    /// the vertical alignment examples have the extra class "vertical-example" (it gives the rows a minimum height
    /// so that the alignment is visible; the docs use their own example CSS for this);
    /// the "Standalone column classes" examples are wrapped in a div with a fixed width of 800px and use an https
    /// picsum photo with the alt text "photo" instead of src="..." and alt="...".
    /// "How they work" has no markup and is not tested.
    /// </summary>
    [TestClass]
    public class ColumnsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Columns";

        private const string _three = "One of three columns";

        private const string _two = "One of two columns";

        private const string _break = "<div class=\"w-100\"></div>";

        private const string _breakFromMedium = "<div class=\"w-100 d-none d-md-block\"></div>";

        private static WebApplicationFactory<Program> _factory = null!;

        public TestContext TestContext { get; set; } = null!;

        private static readonly string[] sourceArray = ["start", "center", "end", "around", "between", "evenly"];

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

        private static string Container(string containerClass, params string[] rows) =>
            $"""<div class="{containerClass}">{string.Concat(rows)}</div>""";

        private static string TextCenter(params string[] rows) => Container("container text-center", rows);

        [TestMethod]
        public async Task VerticalAlignment_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Vertical alignment", level: 3);
            static string ThreeColumns(string rowClass) => Row(rowClass, Col("col", _three), Col("col", _three), Col("col", _three));
            var expected = HtmlAssert.ParseFragments($"""
                {Container("container vertical-example text-center",
                    ThreeColumns("row align-items-start"), ThreeColumns("row align-items-center"), ThreeColumns("row align-items-end"))}
                {Container("container vertical-example text-center",
                    Row("row", Col("col align-self-start", _three), Col("col align-self-center", _three), Col("col align-self-end", _three)))}
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task HorizontalAlignment_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Horizontal alignment", level: 3);
            var rows = sourceArray.Select(justify => Row($"row justify-content-{justify}", Col("col-4", _two), Col("col-4", _two)))
                .ToArray();
            var expected = HtmlAssert.ParseFragments(TextCenter(rows));

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task ColumnWrapping_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Column wrapping", level: 3);
            var expected = HtmlAssert.ParseFragments(TextCenter(
                Row("row",
                    Col("col-9", ".col-9"),
                    Col("col-4", ".col-4<br>Since 9 + 4 = 13 &gt; 12, this 4-column-wide div gets wrapped onto a new line as one contiguous unit."),
                    Col("col-6", ".col-6<br>Subsequent columns continue along the new line."))));

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task ColumnBreaks_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Column breaks", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                {TextCenter(Row("row",
                    Col("col-6 col-sm-3", ".col-6 .col-sm-3"),
                    Col("col-6 col-sm-3", ".col-6 .col-sm-3"),
                    _break,
                    Col("col-6 col-sm-3", ".col-6 .col-sm-3"),
                    Col("col-6 col-sm-3", ".col-6 .col-sm-3")))}
                {TextCenter(Row("row",
                    Col("col-6 col-sm-4", ".col-6 .col-sm-4"),
                    Col("col-6 col-sm-4", ".col-6 .col-sm-4"),
                    _breakFromMedium,
                    Col("col-6 col-sm-4", ".col-6 .col-sm-4"),
                    Col("col-6 col-sm-4", ".col-6 .col-sm-4")))}
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task OrderClasses_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Order classes", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                {TextCenter(Row("row",
                    Col("col", "First in DOM, no order applied"),
                    Col("col order-5", "Second in DOM, with a larger order"),
                    Col("col order-1", "Third in DOM, with an order of 1")))}
                {TextCenter(Row("row",
                    Col("col order-last", "First in DOM, ordered last"),
                    Col("col", "Second in DOM, unordered"),
                    Col("col order-first", "Third in DOM, ordered first")))}
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task OffsetClasses_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Offset classes", level: 4);
            var expected = HtmlAssert.ParseFragments($"""
                {TextCenter(
                    Row("row", Col("col-md-4", ".col-md-4"), Col("col-md-4 offset-md-4", ".col-md-4 .offset-md-4")),
                    Row("row", Col("col-md-3 offset-md-3", ".col-md-3 .offset-md-3"), Col("col-md-3 offset-md-3", ".col-md-3 .offset-md-3")),
                    Row("row", Col("col-md-6 offset-md-3", ".col-md-6 .offset-md-3")))}
                {TextCenter(
                    Row("row",
                        Col("col-sm-5 col-md-6", ".col-sm-5 .col-md-6"),
                        Col("col-sm-5 offset-sm-2 col-md-6 offset-md-0", ".col-sm-5 .offset-sm-2 .col-md-6 .offset-md-0")),
                    Row("row",
                        Col("col-sm-6 col-md-5 col-lg-6", ".col-sm-6 .col-md-5 .col-lg-6"),
                        Col("col-sm-6 col-md-5 offset-md-2 col-lg-6 offset-lg-0", ".col-sm-6 .col-md-5 .offset-md-2 .col-lg-6 .offset-lg-0")))}
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task MarginUtilities_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Margin utilities", level: 4);
            var expected = HtmlAssert.ParseFragments(TextCenter(
                Row("row", Col("col-md-4", ".col-md-4"), Col("col-md-4 ms-auto", ".col-md-4 .ms-auto")),
                Row("row", Col("col-md-3 ms-md-auto", ".col-md-3 .ms-md-auto"), Col("col-md-3 ms-md-auto", ".col-md-3 .ms-md-auto")),
                Row("row", Col("col-auto me-auto", ".col-auto .me-auto"), Col("col-auto", ".col-auto"))));

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task StandaloneColumnClasses_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Standalone column classes", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div style="width: 800px;">
                  <div class="col-3 bg-light p-3 border">.col-3: width of 25%</div>
                  <div class="col-sm-9 bg-light p-3 border">.col-sm-9: width of 75% above sm breakpoint</div>
                  <br>
                  <div class="clearfix">
                    <img src="https://picsum.photos/100" class="col-md-6 float-md-end mb-3 ms-md-3" alt="photo">
                    <p>A paragraph of placeholder text. We're using it here to show the use of the clearfix class. We're adding quite a few meaningless phrases here to demonstrate how the columns interact here with the floated image.</p>
                    <p>As you can see the paragraphs gracefully wrap around the floated image. Now imagine how this would look with some actual content in here, rather than just this boring placeholder text that goes on and on, but actually conveys no tangible information at. It simply takes up space and should not really be read.</p>
                    <p>And yet, here you are, still persevering in reading this placeholder text, hoping for some more insights, or some hidden easter egg of content. A joke, perhaps. Unfortunately, there's none of that here.</p>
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
