using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// <para>
    /// Renders Views/Home/Cards.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Card docs (https://getbootstrap.com/docs/5.2/components/card/).
    /// </para>
    /// <para>
    /// Known, intended differences from the docs HTML:
    /// - Images: the docs use <c>src="..."</c>; the view uses picsum.photos images with alt="photo".
    /// - Link buttons: <c>LinkButton</c> always renders <c>role="button"</c>, the card docs omit it.
    /// - Navigation: <c>NavItem</c> renders <c>aria-current="page"</c> for the active item; the docs use
    ///   <c>aria-current="true"</c> in the tabs example and no aria-current in the pills example.
    /// - The "Masonry" section has no example, so it is not part of the view.
    /// </para>
    /// </summary>
    [TestClass]
    public class CardsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Cards";

        private const string _cardText = "Some quick example text to build on the card title and make up the bulk of the card's content.";
        private const string _specialText = "With supporting text below as a natural lead-in to additional content.";
        private const string _imageTop = """<img src="https://picsum.photos/286/180" class="card-img-top" alt="photo">""";
        private const string _imageBottom = """<img src="https://picsum.photos/286/180" class="card-img-bottom" alt="photo">""";
        private const string _wideText = "This is a wider card with supporting text below as a natural lead-in to additional content. This content is a little bit longer.";
        private const string _lastUpdatedSmall = """<small class="text-muted">Last updated 3 mins ago</small>""";

        private static readonly (string Name, string Title)[] _colors =
        [
            ("primary", "Primary"),
            ("secondary", "Secondary"),
            ("success", "Success"),
            ("danger", "Danger"),
            ("warning", "Warning"),
            ("info", "Info"),
            ("light", "Light"),
            ("dark", "Dark")
        ];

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

        private static string LinkButton(string text) => $"""<a href="#" class="btn btn-primary" role="button">{text}</a>""";

        #region Example
        [TestMethod]
        public async Task Example_Should_MatchBootstrapDocs()
        {
            var actual = await GetWrappedSectionsAsync("Example", level: 2);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="card" style="width: 18rem;">
                  {_imageTop}
                  <div class="card-body">
                    <h5 class="card-title">Card title</h5>
                    <p class="card-text">{_cardText}</p>
                    {LinkButton("Go somewhere")}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Content types
        [TestMethod]
        public async Task Body_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Body", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <div class="card">
                  <div class="card-body">
                    This is some text within a card body.
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task TitlesTextAndLinks_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Titles, text, and links", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="card" style="width: 18rem;">
                  <div class="card-body">
                    <h5 class="card-title">Card title</h5>
                    <h6 class="card-subtitle mb-2 text-muted">Card subtitle</h6>
                    <p class="card-text">{_cardText}</p>
                    <a href="#" class="card-link">Card link</a>
                    <a href="#" class="card-link">Another link</a>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Images_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Images", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="card" style="width: 18rem;">
                  {_imageTop}
                  <div class="card-body">
                    <p class="card-text">{_cardText}</p>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task ListGroups_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("List groups", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <div class="card" style="width: 18rem;">
                  <ul class="list-group list-group-flush">
                    <li class="list-group-item">An item</li>
                    <li class="list-group-item">A second item</li>
                    <li class="list-group-item">A third item</li>
                  </ul>
                </div>

                <div class="card" style="width: 18rem;">
                  <div class="card-header">
                    Featured
                  </div>
                  <ul class="list-group list-group-flush">
                    <li class="list-group-item">An item</li>
                    <li class="list-group-item">A second item</li>
                    <li class="list-group-item">A third item</li>
                  </ul>
                </div>

                <div class="card" style="width: 18rem;">
                  <ul class="list-group list-group-flush">
                    <li class="list-group-item">An item</li>
                    <li class="list-group-item">A second item</li>
                    <li class="list-group-item">A third item</li>
                  </ul>
                  <div class="card-footer">
                    Card footer
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task KitchenSink_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Kitchen sink", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="card" style="width: 18rem;">
                  {_imageTop}
                  <div class="card-body">
                    <h5 class="card-title">Card title</h5>
                    <p class="card-text">{_cardText}</p>
                  </div>
                  <ul class="list-group list-group-flush">
                    <li class="list-group-item">An item</li>
                    <li class="list-group-item">A second item</li>
                    <li class="list-group-item">A third item</li>
                  </ul>
                  <div class="card-body">
                    <a href="#" class="card-link">Card link</a>
                    <a href="#" class="card-link">Another link</a>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task HeaderAndFooter_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Header and footer", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="card">
                  <div class="card-header">
                    Featured
                  </div>
                  <div class="card-body">
                    <h5 class="card-title">Special title treatment</h5>
                    <p class="card-text">{_specialText}</p>
                    {LinkButton("Go somewhere")}
                  </div>
                </div>

                <div class="card">
                  <h5 class="card-header">Featured</h5>
                  <div class="card-body">
                    <h5 class="card-title">Special title treatment</h5>
                    <p class="card-text">{_specialText}</p>
                    {LinkButton("Go somewhere")}
                  </div>
                </div>

                <div class="card">
                  <div class="card-header">
                    Quote
                  </div>
                  <div class="card-body">
                    <blockquote class="blockquote mb-0">
                      <p>A well-known quote, contained in a blockquote element.</p>
                      <footer class="blockquote-footer">Someone famous in <cite title="Source Title">Source Title</cite></footer>
                    </blockquote>
                  </div>
                </div>

                <div class="card text-center">
                  <div class="card-header">
                    Featured
                  </div>
                  <div class="card-body">
                    <h5 class="card-title">Special title treatment</h5>
                    <p class="card-text">{_specialText}</p>
                    {LinkButton("Go somewhere")}
                  </div>
                  <div class="card-footer text-muted">
                    2 days ago
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Sizing
        [TestMethod]
        public async Task UsingGridMarkup_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Using grid markup", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="row">
                  <div class="col-sm-6">
                    <div class="card">
                      <div class="card-body">
                        <h5 class="card-title">Special title treatment</h5>
                        <p class="card-text">{_specialText}</p>
                        {LinkButton("Go somewhere")}
                      </div>
                    </div>
                  </div>
                  <div class="col-sm-6">
                    <div class="card">
                      <div class="card-body">
                        <h5 class="card-title">Special title treatment</h5>
                        <p class="card-text">{_specialText}</p>
                        {LinkButton("Go somewhere")}
                      </div>
                    </div>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task UsingUtilities_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Using utilities", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="card w-75">
                  <div class="card-body">
                    <h5 class="card-title">Card title</h5>
                    <p class="card-text">{_specialText}</p>
                    {LinkButton("Button")}
                  </div>
                </div>

                <div class="card w-50">
                  <div class="card-body">
                    <h5 class="card-title">Card title</h5>
                    <p class="card-text">{_specialText}</p>
                    {LinkButton("Button")}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task UsingCustomCss_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Using custom CSS", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="card" style="width: 18rem;">
                  <div class="card-body">
                    <h5 class="card-title">Special title treatment</h5>
                    <p class="card-text">{_specialText}</p>
                    {LinkButton("Go somewhere")}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Text alignment
        [TestMethod]
        public async Task TextAlignment_Should_MatchBootstrapDocs()
        {
            var actual = await GetWrappedSectionsAsync("Text alignment", level: 2);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="card" style="width: 18rem;">
                  <div class="card-body">
                    <h5 class="card-title">Special title treatment</h5>
                    <p class="card-text">{_specialText}</p>
                    {LinkButton("Go somewhere")}
                  </div>
                </div>

                <div class="card text-center" style="width: 18rem;">
                  <div class="card-body">
                    <h5 class="card-title">Special title treatment</h5>
                    <p class="card-text">{_specialText}</p>
                    {LinkButton("Go somewhere")}
                  </div>
                </div>

                <div class="card text-end" style="width: 18rem;">
                  <div class="card-body">
                    <h5 class="card-title">Special title treatment</h5>
                    <p class="card-text">{_specialText}</p>
                    {LinkButton("Go somewhere")}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Navigation
        [TestMethod]
        public async Task Navigation_Should_MatchBootstrapDocs()
        {
            var actual = await GetWrappedSectionsAsync("Navigation", level: 2);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="card text-center">
                  <div class="card-header">
                    <ul class="nav nav-tabs card-header-tabs">
                      <li class="nav-item">
                        <a class="nav-link active" aria-current="page" href="#">Active</a>
                      </li>
                      <li class="nav-item">
                        <a class="nav-link" href="#">Link</a>
                      </li>
                      <li class="nav-item">
                        <a class="nav-link disabled">Disabled</a>
                      </li>
                    </ul>
                  </div>
                  <div class="card-body">
                    <h5 class="card-title">Special title treatment</h5>
                    <p class="card-text">{_specialText}</p>
                    {LinkButton("Go somewhere")}
                  </div>
                </div>

                <div class="card text-center">
                  <div class="card-header">
                    <ul class="nav nav-pills card-header-pills">
                      <li class="nav-item">
                        <a class="nav-link active" aria-current="page" href="#">Active</a>
                      </li>
                      <li class="nav-item">
                        <a class="nav-link" href="#">Link</a>
                      </li>
                      <li class="nav-item">
                        <a class="nav-link disabled">Disabled</a>
                      </li>
                    </ul>
                  </div>
                  <div class="card-body">
                    <h5 class="card-title">Special title treatment</h5>
                    <p class="card-text">{_specialText}</p>
                    {LinkButton("Go somewhere")}
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Images
        [TestMethod]
        public async Task ImageCaps_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Image caps", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="card mb-3">
                  {_imageTop}
                  <div class="card-body">
                    <h5 class="card-title">Card title</h5>
                    <p class="card-text">{_wideText}</p>
                    <p class="card-text">{_lastUpdatedSmall}</p>
                  </div>
                </div>
                <div class="card">
                  <div class="card-body">
                    <h5 class="card-title">Card title</h5>
                    <p class="card-text">{_wideText}</p>
                    <p class="card-text">{_lastUpdatedSmall}</p>
                  </div>
                  {_imageBottom}
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task ImageOverlays_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Image overlays", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="card text-bg-dark">
                  <img src="https://picsum.photos/286/180" class="card-img" alt="photo">
                  <div class="card-img-overlay">
                    <h5 class="card-title">Card title</h5>
                    <p class="card-text">{_wideText}</p>
                    <p class="card-text"><small>Last updated 3 mins ago</small></p>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Horizontal
        [TestMethod]
        public async Task Horizontal_Should_MatchBootstrapDocs()
        {
            var actual = await GetWrappedSectionsAsync("Horizontal", level: 2);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="card mb-3" style="max-width: 540px;">
                  <div class="row g-0">
                    <div class="col-md-4">
                      <img src="https://picsum.photos/180/250" class="img-fluid rounded-start" alt="photo">
                    </div>
                    <div class="col-md-8">
                      <div class="card-body">
                        <h5 class="card-title">Card title</h5>
                        <p class="card-text">{_wideText}</p>
                        <p class="card-text">{_lastUpdatedSmall}</p>
                      </div>
                    </div>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Card styles
        [TestMethod]
        public async Task BackgroundAndColor_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Background and color", level: 3);
            var expected = HtmlAssert.ParseFragments(string.Join("\n", _colors.Select(color => $"""
                <div class="card text-bg-{color.Name} mb-3" style="max-width: 18rem;">
                  <div class="card-header">Header</div>
                  <div class="card-body">
                    <h5 class="card-title">{color.Title} card title</h5>
                    <p class="card-text">{_cardText}</p>
                  </div>
                </div>
                """)));

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Border_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Border", level: 3);
            var expected = HtmlAssert.ParseFragments(string.Join("\n", _colors.Select(color =>
            {
                // The docs only set a text color on the body for these colors
                var bodyClass = color.Name is "warning" or "info" or "light" ? "card-body" : $"card-body text-{color.Name}";
                return $"""
                    <div class="card border-{color.Name} mb-3" style="max-width: 18rem;">
                      <div class="card-header">Header</div>
                      <div class="{bodyClass}">
                        <h5 class="card-title">{color.Title} card title</h5>
                        <p class="card-text">{_cardText}</p>
                      </div>
                    </div>
                    """;
            })));

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task MixinsUtilities_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Mixins utilities", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                <div class="card border-success mb-3" style="max-width: 18rem;">
                  <div class="card-header bg-transparent border-success">Header</div>
                  <div class="card-body text-success">
                    <h5 class="card-title">Success card title</h5>
                    <p class="card-text">{_cardText}</p>
                  </div>
                  <div class="card-footer bg-transparent border-success">Footer</div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Card layout
        [TestMethod]
        public async Task CardGroups_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Card groups", level: 3);
            var texts = new[]
            {
                _wideText,
                "This card has supporting text below as a natural lead-in to additional content.",
                "This is a wider card with supporting text below as a natural lead-in to additional content. This card has even longer content than the first to show that equal height action."
            };
            var expected = HtmlAssert.ParseFragments($"""
                {CardGroup(texts, footer: false)}

                {CardGroup(texts, footer: true)}
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        private static string CardGroup(string[] texts, bool footer)
        {
            var cards = string.Join("\n", texts.Select(text =>
            {
                var bottom = footer
                    ? $"""<div class="card-footer">{_lastUpdatedSmall}</div>"""
                    : string.Empty;
                var lastUpdated = footer
                    ? string.Empty
                    : $"""<p class="card-text">{_lastUpdatedSmall}</p>""";
                return $"""
                    <div class="card">
                      {_imageTop}
                      <div class="card-body">
                        <h5 class="card-title">Card title</h5>
                        <p class="card-text">{text}</p>
                        {lastUpdated}
                      </div>
                      {bottom}
                    </div>
                    """;
            }));

            return $"""<div class="card-group">{cards}</div>""";
        }

        [TestMethod]
        public async Task GridCards_Should_MatchBootstrapDocs()
        {
            // The view has explanatory paragraphs between the examples; only the examples are compared.
            var actual = (await GetSectionsAsync("Grid cards", level: 3)).Where(element => element.LocalName != "p").ToList();

            const string longText = "This is a longer card with supporting text below as a natural lead-in to additional content. This content is a little bit longer.";
            const string midText = "This is a longer card with supporting text below as a natural lead-in to additional content.";
            string[] gridTexts = [longText, longText, midText, longText];
            string[] equalHeightTexts = [longText, "This is a short card.", midText, longText];
            string[] footerTexts =
            [
                _wideText,
                "This card has supporting text below as a natural lead-in to additional content.",
                "This is a wider card with supporting text below as a natural lead-in to additional content. This card has even longer content than the first to show that equal height action."
            ];

            var expected = HtmlAssert.ParseFragments($"""
                {GridCards("row-cols-1 row-cols-md-2 g-4", gridTexts)}

                {GridCards("row-cols-1 row-cols-md-3 g-4", gridTexts)}

                {GridCards("row-cols-1 row-cols-md-3 g-4", equalHeightTexts, equalHeight: true)}

                {GridCards("row-cols-1 row-cols-md-3 g-4", footerTexts, equalHeight: true, footer: true)}
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        private static string GridCards(string rowClasses, string[] texts, bool equalHeight = false, bool footer = false)
        {
            var cardClass = equalHeight ? "card h-100" : "card";
            var cardFooter = footer ? $"""<div class="card-footer">{_lastUpdatedSmall}</div>""" : string.Empty;
            var columns = string.Join("\n", texts.Select(text => $"""
                <div class="col">
                  <div class="{cardClass}">
                    {_imageTop}
                    <div class="card-body">
                      <h5 class="card-title">Card title</h5>
                      <p class="card-text">{text}</p>
                    </div>
                    {cardFooter}
                  </div>
                </div>
                """));

            return $"""<div class="row {rowClasses}">{columns}</div>""";
        }
        #endregion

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
        /// Returns the elements that follow the heading with the given text and level, up to the next heading (without br and hr).
        /// </summary>
        private async Task<List<IElement>> GetSectionsAsync(string heading, int level)
        {
            var document = await GetDocumentAsync();
            return [.. HtmlAssert.GetElementsAfterHeading(document, heading, level).Where(element => element.LocalName is not ("br" or "hr"))];
        }

        /// <summary>
        /// For headings that are followed by a single wrapper div (the view wraps its cards in a fixed-width div):
        /// returns the children of that wrapper (without br and hr).
        /// </summary>
        private async Task<List<IElement>> GetWrappedSectionsAsync(string heading, int level)
        {
            var sections = await GetSectionsAsync(heading, level);
            var wrapper = sections.Should().ContainSingle().Subject;

            return [.. wrapper.Children.Where(element => element.LocalName is not ("br" or "hr"))];
        }
    }
}
