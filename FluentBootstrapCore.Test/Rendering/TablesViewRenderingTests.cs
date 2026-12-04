using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Tables.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Tables docs (https://getbootstrap.com/docs/5.2/content/tables/).
    /// "How do the variants and accented tables work?", "How nesting works" and "Sass" have no markup and are not tested.
    /// Deviation: the Table component always renders a <c>div</c> root around the <c>table</c> (that is the
    /// .table-responsive wrapper when a responsive breakpoint is set); without a breakpoint this is an attribute-less
    /// div, which is unwrapped before comparing (see <see cref="UnwrapTables"/>).
    /// </summary>
    [TestClass]
    public class TablesViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Tables";

        private static WebApplicationFactory<Program> _factory = null!;

        public TestContext TestContext { get; set; } = null!;

        private static readonly string[] sourceArray0 = ["table-responsive", "table-responsive-sm", "table-responsive-md", "table-responsive-lg", "table-responsive-xl", "table-responsive-xxl"];
        private static readonly string[] sourceArray = ["primary", "secondary", "success", "danger", "warning", "info", "light", "dark"];
        private static readonly string[] first = ["#"];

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

        private static string Attr(string name, string? value) => value == null ? "" : $" {name}=\"{value}\"";

        private static string HeadRow(params string[] headers) =>
            "<tr>" + string.Concat(headers.Select(h => $"<th scope=\"col\">{h}</th>")) + "</tr>";

        private static string Thead(string? cssClass = null) =>
            $"<thead{Attr("class", cssClass)}>{HeadRow("#", "First", "Last", "Handle")}</thead>";

        // The three rows of most docs examples; the last row either uses colspan="2" or has separate cells.
        private static string Rows(bool colspanRow = true, bool activeFirstRow = false, bool activeCell = false) => $"""
            <tr{Attr("class", activeFirstRow ? "table-active" : null)}><th scope="row">1</th><td>Mark</td><td>Otto</td><td>@mdo</td></tr>
            <tr><th scope="row">2</th><td>Jacob</td><td>Thornton</td><td>@fat</td></tr>
            {(colspanRow
                ? $"<tr><th scope=\"row\">3</th><td colspan=\"2\"{Attr("class", activeCell ? "table-active" : null)}>Larry the Bird</td><td>@twitter</td></tr>"
                : "<tr><th scope=\"row\">3</th><td>Larry</td><td>the Bird</td><td>@twitter</td></tr>")}
            """;

        private static string Tbl(
            string cssClass = "table",
            string? theadClass = null,
            string? tbodyClass = null,
            string? caption = null,
            string? tfoot = null,
            bool colspanRow = true,
            bool activeFirstRow = false,
            bool activeCell = false) => $"""
            <table class="{cssClass}">
              {(caption != null ? $"<caption>{caption}</caption>" : "")}
              {Thead(theadClass)}
              <tbody{Attr("class", tbodyClass)}>
                {Rows(colspanRow, activeFirstRow, activeCell)}
              </tbody>
              {(tfoot != null ? $"<tfoot>{tfoot}</tfoot>" : "")}
            </table>
            """;

        private static string Responsive(string wrapperClass, int headingCount)
        {
            var headers = first.Concat(Enumerable.Repeat("Heading", headingCount)).ToArray();
            string Row(int number) => $"<tr><th scope=\"row\">{number}</th>{string.Concat(Enumerable.Repeat("<td>Cell</td>", headingCount))}</tr>";
            return $"""
                <div class="{wrapperClass}">
                  <table class="table">
                    <thead>{HeadRow(headers)}</thead>
                    <tbody>{Row(1)}{Row(2)}{Row(3)}</tbody>
                  </table>
                </div>
                """;
        }

        [TestMethod]
        public async Task Overview_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Overview", level: 2);
            var expected = HtmlAssert.ParseFragments(Tbl());

            UnwrapTables(actual).ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Variants_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Variants", level: 2);
            var rows = string.Concat(sourceArray.Select(state => $"<tr class=\"table-{state}\"><th scope=\"row\">{char.ToUpperInvariant(state[0])}{state[1..]}</th><td>Cell</td><td>Cell</td></tr>"));
            var expected = HtmlAssert.ParseFragments($"""
                <table class="table">
                  <thead>{HeadRow("Class", "Heading", "Heading")}</thead>
                  <tbody>
                    <tr><th scope="row">Default</th><td>Cell</td><td>Cell</td></tr>
                    {rows}
                  </tbody>
                </table>
                """);

            UnwrapTables(actual).ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task StripedRows_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Striped rows", level: 3);
            var expected = HtmlAssert.ParseFragments(Tbl("table table-striped"));

            UnwrapTables(actual).ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task StripedColumns_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Striped columns", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                {Tbl("table table-striped-columns")}
                {Tbl("table table-dark table-striped")}
                {Tbl("table table-dark table-striped-columns")}
                {Tbl("table table-success table-striped")}
                {Tbl("table table-success table-striped-columns")}
                """);

            UnwrapTables(actual).ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task HoverableRows_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Hoverable rows", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                {Tbl("table table-hover")}
                {Tbl("table table-dark table-hover")}
                {Tbl("table table-striped table-hover")}
                """);

            UnwrapTables(actual).ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task ActiveTables_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Active tables", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                {Tbl("table", activeFirstRow: true, activeCell: true)}
                {Tbl("table table-dark", activeFirstRow: true, activeCell: true)}
                """);

            UnwrapTables(actual).ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task BorderedTables_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Bordered tables", level: 3);
            // Deviation: Border(borderColor:) always adds the "border" class together with the color class
            // (a border color is only visible with a border), the docs only use "border-primary".
            var expected = HtmlAssert.ParseFragments($"""
                {Tbl("table table-bordered")}
                {Tbl("table table-bordered border border-primary")}
                """);

            UnwrapTables(actual).ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task TablesWithoutBorders_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Tables without borders", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                {Tbl("table table-borderless")}
                {Tbl("table table-dark table-borderless")}
                """);

            UnwrapTables(actual).ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task SmallTables_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Small tables", level: 2);
            var expected = HtmlAssert.ParseFragments($"""
                {Tbl("table table-sm")}
                {Tbl("table table-dark table-sm")}
                """);

            UnwrapTables(actual).ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task TableGroupDividers_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Table group dividers", level: 2);
            var expected = HtmlAssert.ParseFragments(Tbl(tbodyClass: "table-group-divider"));

            UnwrapTables(actual).ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task VerticalAlignment_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Vertical alignment", level: 2);
            const string longText = "This here is some placeholder text, intended to take up quite a bit of vertical space, to demonstrate how the vertical alignment works in the preceding cells.";
            var expected = HtmlAssert.ParseFragments($"""
                <div class="table-responsive">
                  <table class="table align-middle">
                    <thead>
                      <tr>
                        <th scope="col" class="w-25">Heading 1</th>
                        <th scope="col" class="w-25">Heading 2</th>
                        <th scope="col" class="w-25">Heading 3</th>
                        <th scope="col" class="w-25">Heading 4</th>
                      </tr>
                    </thead>
                    <tbody>
                      <tr>
                        <td>This cell inherits <code>vertical-align: middle;</code> from the table</td>
                        <td>This cell inherits <code>vertical-align: middle;</code> from the table</td>
                        <td>This cell inherits <code>vertical-align: middle;</code> from the table</td>
                        <td>{longText}</td>
                      </tr>
                      <tr class="align-bottom">
                        <td>This cell inherits <code>vertical-align: bottom;</code> from the table row</td>
                        <td>This cell inherits <code>vertical-align: bottom;</code> from the table row</td>
                        <td>This cell inherits <code>vertical-align: bottom;</code> from the table row</td>
                        <td>{longText}</td>
                      </tr>
                      <tr>
                        <td>This cell inherits <code>vertical-align: middle;</code> from the table</td>
                        <td>This cell inherits <code>vertical-align: middle;</code> from the table</td>
                        <td class="align-top">This cell is aligned to the top.</td>
                        <td>{longText}</td>
                      </tr>
                    </tbody>
                  </table>
                </div>
                """);

            UnwrapTables(actual).ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Nesting_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Nesting", level: 2);
            var expected = HtmlAssert.ParseFragments($"""
                <table class="table table-striped">
                  <thead>{HeadRow("#", "First", "Last", "Handle")}</thead>
                  <tbody>
                    <tr><th scope="row">1</th><td>Mark</td><td>Otto</td><td>@mdo</td></tr>
                    <tr>
                      <td colspan="4">
                        <table class="table mb-0">
                          <thead>{HeadRow("Header", "Header", "Header")}</thead>
                          <tbody>
                            <tr><th scope="row">A</th><td>First</td><td>Last</td></tr>
                            <tr><th scope="row">B</th><td>First</td><td>Last</td></tr>
                            <tr><th scope="row">C</th><td>First</td><td>Last</td></tr>
                          </tbody>
                        </table>
                      </td>
                    </tr>
                    <tr><th scope="row">3</th><td>Larry</td><td>the Bird</td><td>@twitter</td></tr>
                  </tbody>
                </table>
                """);

            UnwrapTables(actual).ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task TableHead_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Table head", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                {Tbl(theadClass: "table-light", colspanRow: false)}
                {Tbl(theadClass: "table-dark", colspanRow: false)}
                """);

            UnwrapTables(actual).ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task TableFoot_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Table foot", level: 3);
            var expected = HtmlAssert.ParseFragments(Tbl(
                tfoot: "<tr><th scope=\"row\">Footer</th><td>Footer</td><td>Footer</td><td>Footer</td></tr>",
                colspanRow: false));

            UnwrapTables(actual).ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Captions_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Captions", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                {Tbl("table table-sm", caption: "List of users")}
                {Tbl("table caption-top", caption: "List of users", colspanRow: false)}
                """);

            UnwrapTables(actual).ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task AlwaysResponsive_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Always responsive", level: 3);
            var expected = HtmlAssert.ParseFragments(Responsive("table-responsive", 9));

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task BreakpointSpecific_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Breakpoint specific", level: 3);
            var expected = HtmlAssert.ParseFragments(string.Join("\n",
sourceArray0.Select(wrapper => Responsive(wrapper, 8))));

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        /// <summary>
        /// Replaces the attribute-less div that the Table component renders around a table without a
        /// responsive breakpoint (also for tables nested in cells) with the table itself.
        /// </summary>
        private static IReadOnlyList<IElement> UnwrapTables(IReadOnlyList<IElement> elements)
        {
            static bool IsWrapper(IElement e) =>
                e.TagName == "DIV" && e.Attributes.Length == 0 && e.Children.Length == 1 && e.Children[0].TagName == "TABLE";

            foreach (var wrapper in elements.SelectMany(e => e.QuerySelectorAll("div").Where(IsWrapper)).ToList())
            {
                var table = wrapper.Children[0];
                wrapper.Parent!.InsertBefore(table, wrapper);
                wrapper.Remove();
            }

            return [.. elements.Select(e => IsWrapper(e) ? e.Children[0] : e)];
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
