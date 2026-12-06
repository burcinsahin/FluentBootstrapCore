using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Typography.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Typography docs (https://getbootstrap.com/docs/5.2/content/typography/).
    /// "Global settings", "Text utilities", "Responsive font sizes" and "Sass" have no markup examples
    /// and are not tested.
    /// </summary>
    [TestClass]
    public class TypographyViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Typography";

        private const string _quote = "A well-known quote, contained in a blockquote element.";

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
        public async Task Headings_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Headings", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <h1>h1. Bootstrap heading</h1>
                  <h2>h2. Bootstrap heading</h2>
                  <h3>h3. Bootstrap heading</h3>
                  <h4>h4. Bootstrap heading</h4>
                  <h5>h5. Bootstrap heading</h5>
                  <h6>h6. Bootstrap heading</h6>
                </div>
                <div>
                  <p class="h1">h1. Bootstrap heading</p>
                  <p class="h2">h2. Bootstrap heading</p>
                  <p class="h3">h3. Bootstrap heading</p>
                  <p class="h4">h4. Bootstrap heading</p>
                  <p class="h5">h5. Bootstrap heading</p>
                  <p class="h6">h6. Bootstrap heading</p>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task CustomizingHeadings_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Customizing headings", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <h3>
                    Fancy display heading
                    <small class="text-muted">With faded secondary text</small>
                  </h3>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task DisplayHeadings_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Display headings", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <h1 class="display-1">Display 1</h1>
                  <h1 class="display-2">Display 2</h1>
                  <h1 class="display-3">Display 3</h1>
                  <h1 class="display-4">Display 4</h1>
                  <h1 class="display-5">Display 5</h1>
                  <h1 class="display-6">Display 6</h1>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Lead_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Lead", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <p class="lead">
                    This is a lead paragraph. It stands out from regular paragraphs.
                  </p>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task InlineTextElements_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Inline text elements", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <p>You can use the mark tag to <mark>highlight</mark> text.</p>
                  <p><del>This line of text is meant to be treated as deleted text.</del></p>
                  <p><s>This line of text is meant to be treated as no longer accurate.</s></p>
                  <p><ins>This line of text is meant to be treated as an addition to the document.</ins></p>
                  <p><u>This line of text will render as underlined.</u></p>
                  <p><small>This line of text is meant to be treated as fine print.</small></p>
                  <p><strong>This line rendered as bold text.</strong></p>
                  <p><em>This line rendered as italicized text.</em></p>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Abbreviations_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Abbreviations", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <p><abbr title="attribute">attr</abbr></p>
                  <p><abbr title="HyperText Markup Language" class="initialism">HTML</abbr></p>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Blockquotes_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Blockquotes", level: 2);
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <blockquote class="blockquote">
                    <p>{_quote}</p>
                  </blockquote>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task NamingASource_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Naming a source", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <figure>
                    <blockquote class="blockquote">
                      <p>{_quote}</p>
                    </blockquote>
                    <figcaption class="blockquote-footer">
                      Someone famous in <cite title="Source Title">Source Title</cite>
                    </figcaption>
                  </figure>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Alignment_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Alignment", level: 3);
            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  <figure class="text-center">
                    <blockquote class="blockquote">
                      <p>{_quote}</p>
                    </blockquote>
                    <figcaption class="blockquote-footer">
                      Someone famous in <cite title="Source Title">Source Title</cite>
                    </figcaption>
                  </figure>
                  <figure class="text-end">
                    <blockquote class="blockquote">
                      <p>{_quote}</p>
                    </blockquote>
                    <figcaption class="blockquote-footer">
                      Someone famous in <cite title="Source Title">Source Title</cite>
                    </figcaption>
                  </figure>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Unstyled_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Unstyled", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <ul class="list-unstyled">
                    <li>This is a list.</li>
                    <li>It appears completely unstyled.</li>
                    <li>Structurally, it's still a list.</li>
                    <li>However, this style only applies to immediate child elements.</li>
                    <li>Nested lists:
                      <ul>
                        <li>are unaffected by this style</li>
                        <li>will still show a bullet</li>
                        <li>and have appropriate left margin</li>
                      </ul>
                    </li>
                    <li>This may still come in handy in some situations.</li>
                  </ul>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Inline_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Inline", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <ul class="list-inline">
                    <li class="list-inline-item">This is a list item.</li>
                    <li class="list-inline-item">And another one.</li>
                    <li class="list-inline-item">But they're displayed inline.</li>
                  </ul>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task DescriptionListAlignment_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Description list alignment", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <dl class="row">
                    <dt class="col-sm-3">Description lists</dt>
                    <dd class="col-sm-9">A description list is perfect for defining terms.</dd>

                    <dt class="col-sm-3">Term</dt>
                    <dd class="col-sm-9">
                      <p>Definition for the term.</p>
                      <p>And some more placeholder definition text.</p>
                    </dd>

                    <dt class="col-sm-3">Another term</dt>
                    <dd class="col-sm-9">This definition is short, so no extra paragraphs or anything.</dd>

                    <dt class="col-sm-3 text-truncate">Truncated term is truncated</dt>
                    <dd class="col-sm-9">This can be useful when space is tight. Adds an ellipsis at the end.</dd>

                    <dt class="col-sm-3">Nesting</dt>
                    <dd class="col-sm-9">
                      <dl class="row">
                        <dt class="col-sm-4">Nested definition list</dt>
                        <dd class="col-sm-8">I heard you like definition lists. Let me put a definition list inside your definition list.</dd>
                      </dl>
                    </dd>
                  </dl>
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

            // hr separators between the examples are skipped
            return HtmlAssert.GetElementsAfterHeading(HtmlAssert.ParseDocument(html), heading, level);
        }
    }
}
