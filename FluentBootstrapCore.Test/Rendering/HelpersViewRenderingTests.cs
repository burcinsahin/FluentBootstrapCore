using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Helpers.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Helpers docs (https://getbootstrap.com/docs/5.2/helpers/).
    /// Every section is an h1 followed by a container; the h2 headings of a section are inside the container,
    /// so the whole container is compared. The expected HTML is the docs HTML; the intentional deviations
    /// are marked with "DEVIATION" comments:
    /// the view wraps the examples of a section in a container (and, for some, in a plain div).
    /// The view's images are picsum.photos images (the docs use placeholder images).
    /// </summary>
    [TestClass]
    public class HelpersViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Helpers";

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

        #region Clearfix
        [TestMethod]
        public async Task Clearfix_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Clearfix");
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <div class="bg-info clearfix">
                    <button type="button" class="btn btn-secondary float-start">Example Button floated left</button>
                    <button type="button" class="btn btn-secondary float-end">Example Button floated right</button>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Color & background
        [TestMethod]
        public async Task ColorAndBackground_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Color & background");

            // DEVIATION: the view puts the two docs examples (overview, with components) in one container, with
            // headings and separators, and the two <br> after the badges.
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <h2>Overview</h2>
                  <div class="text-bg-primary p-3">Primary with contrasting color</div>
                  <div class="text-bg-secondary p-3">Secondary with contrasting color</div>
                  <div class="text-bg-success p-3">Success with contrasting color</div>
                  <div class="text-bg-danger p-3">Danger with contrasting color</div>
                  <div class="text-bg-warning p-3">Warning with contrasting color</div>
                  <div class="text-bg-info p-3">Info with contrasting color</div>
                  <div class="text-bg-light p-3">Light with contrasting color</div>
                  <div class="text-bg-dark p-3">Dark with contrasting color</div>
                  <hr>
                  <h2>With components</h2>
                  <span class="badge text-bg-primary">Primary</span>
                  <span class="badge text-bg-info">Info</span>
                  <br>
                  <br>
                  <div class="card text-bg-primary mb-3" style="max-width: 18rem;">
                    <div class="card-header">Header</div>
                    <div class="card-body">
                      <p class="card-text">Some quick example text to build on the card title and make up the bulk of the card's content.</p>
                    </div>
                  </div>
                  <div class="card text-bg-info mb-3" style="max-width: 18rem;">
                    <div class="card-header">Header</div>
                    <div class="card-body">
                      <p class="card-text">Some quick example text to build on the card title and make up the bulk of the card's content.</p>
                    </div>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Colored links
        [TestMethod]
        public async Task ColoredLinks_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Colored links");
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <a href="#" class="link-primary">Primary link</a>
                  <a href="#" class="link-secondary">Secondary link</a>
                  <a href="#" class="link-success">Success link</a>
                  <a href="#" class="link-danger">Danger link</a>
                  <a href="#" class="link-warning">Warning link</a>
                  <a href="#" class="link-info">Info link</a>
                  <a href="#" class="link-light">Light link</a>
                  <a href="#" class="link-dark">Dark link</a>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Position
        [TestMethod]
        public async Task Position_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Position");
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <div class="fixed-top">fixed-top</div>
                  <div class="fixed-bottom">fixed-bottom</div>
                  <div class="sticky-top">sticky-top</div>
                  <div class="sticky-bottom">sticky-bottom</div>
                  <div class="sticky-sm-top">Stick to the top on viewports sized SM (small) or wider</div>
                  <div class="sticky-md-top">Stick to the top on viewports sized MD (medium) or wider</div>
                  <div class="sticky-lg-top">Stick to the top on viewports sized LG (large) or wider</div>
                  <div class="sticky-xl-top">Stick to the top on viewports sized XL (extra-large) or wider</div>
                  <div class="sticky-xxl-top">Stick to the top on viewports sized XXL (extra-extra-large) or wider</div>
                  <div class="sticky-sm-bottom">Stick to the bottom on viewports sized SM (small) or wider</div>
                  <div class="sticky-md-bottom">Stick to the bottom on viewports sized MD (medium) or wider</div>
                  <div class="sticky-lg-bottom">Stick to the bottom on viewports sized LG (large) or wider</div>
                  <div class="sticky-xl-bottom">Stick to the bottom on viewports sized XL (extra-large) or wider</div>
                  <div class="sticky-xxl-bottom">Stick to the bottom on viewports sized XXL (extra-extra-large) or wider</div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Ratio
        [TestMethod]
        public async Task Ratio_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Ratio");

            // DEVIATION: the view gives the aspect ratio examples a background (bg-info bg-gradient) and puts
            // the aspect ratio and custom ratio examples in a 640px wide div.
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <h2>Example</h2>
                  <div class="ratio ratio-16x9">
                    <iframe src="https://www.youtube.com/embed/zpOULjyy-n8?rel=0" title="YouTube video" allowfullscreen></iframe>
                  </div>
                  <hr>
                  <h2>Aspect ratios</h2>
                  <div style="width: 640px">
                    <div class="bg-info bg-gradient ratio ratio-1x1"><div>1x1</div></div>
                    <div class="bg-info bg-gradient ratio ratio-4x3"><div>4x3</div></div>
                    <div class="bg-info bg-gradient ratio ratio-16x9"><div>16x9</div></div>
                    <div class="bg-info bg-gradient ratio ratio-21x9"><div>21x9</div></div>
                  </div>
                  <hr>
                  <h2>Custom ratios</h2>
                  <div style="width: 640px">
                    <div class="bg-info ratio" style="--bs-aspect-ratio: 50%;"><div>2x1</div></div>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Stacks
        [TestMethod]
        public async Task Stacks_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Stacks");

            // DEVIATION: the docs form example has a bare input (me-auto, aria-label); FormInput renders its own
            // wrapper div (which gets me-auto) and an id, and has no aria-label.
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <h2>Vertical</h2>
                  <div class="vstack gap-3">
                    <div class="bg-light border">First item</div>
                    <div class="bg-light border">Second item</div>
                    <div class="bg-light border">Third item</div>
                  </div>
                  <h2>Horizontal</h2>
                  <div class="hstack gap-3">
                    <div class="bg-light border">First item</div>
                    <div class="bg-light border">Second item</div>
                    <div class="bg-light border">Third item</div>
                  </div>
                  <div class="hstack gap-3">
                    <div class="bg-light border">First item</div>
                    <div class="bg-light border ms-auto">Second item</div>
                    <div class="bg-light border">Third item</div>
                  </div>
                  <div class="hstack gap-3">
                    <div class="bg-light border">First item</div>
                    <div class="bg-light border ms-auto">Second item</div>
                    <div class="vr"></div>
                    <div class="bg-light border">Third item</div>
                  </div>
                  <h2>Examples</h2>
                  <div class="vstack gap-2 col-md-5 mx-auto">
                    <button type="button" class="btn btn-secondary">Save changes</button>
                    <button type="button" class="btn btn-outline-secondary">Cancel</button>
                  </div>
                  <br>
                  <div class="hstack gap-3">
                    <div class="me-auto">
                      <input class="form-control" type="text" placeholder="Add your item here..." id="stackInput">
                    </div>
                    <button type="button" class="btn btn-secondary">Submit</button>
                    <div class="vr"></div>
                    <button type="button" class="btn btn-outline-danger">Reset</button>
                  </div>
                </div>
                """);

            actual.NormalizeIds().ShouldBeHtmlEquivalentTo(expected.NormalizeIds());
        }
        #endregion

        #region Stretched link
        [TestMethod]
        public async Task StretchedLink_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Stretched link");

            // DEVIATION: picsum.photos images with alt="photo" (the docs use placeholder images), the link button has
            // role="button" (LinkButton always renders it, like the docs Buttons examples), and the view puts the
            // docs examples (card, custom component, columns, identifying the containing block) in one container.
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <div class="card" style="width: 18rem;">
                    <img src="http://picsum.photos/200" alt="photo" class="card-img-top">
                    <div class="card-body">
                      <h5 class="card-title">Card with stretched link</h5>
                      <p class="card-text">Some quick example text to build on the card title and make up the bulk of the card's content.</p>
                      <a href="#" class="btn btn-primary stretched-link" role="button">Go somewhere</a>
                    </div>
                  </div>
                  <br>
                  <div class="d-flex position-relative">
                    <img src="http://picsum.photos/200" alt="photo" class="flex-shrink-0 me-3">
                    <div>
                      <h5 class="mt-0">Custom component with stretched link</h5>
                      <p>This is some placeholder content for the custom component. It is intended to mimic what some real-world content would look like, and we're using it here to give the component a bit of body and size.</p>
                      <a href="#" class="stretched-link">Go somewhere</a>
                    </div>
                  </div>
                  <br>
                  <div class="row g-0 bg-light position-relative">
                    <div class="col-md-6 mb-md-0 p-md-4">
                      <img src="http://picsum.photos/200" alt="photo" class="w-100">
                    </div>
                    <div class="col-md-6 p-4 ps-md-0">
                      <h5 class="mt-0">Columns with stretched link</h5>
                      <p>Another instance of placeholder content for this other custom component. It is intended to mimic what some real-world content would look like, and we're using it here to give the component a bit of body and size.</p>
                      <a href="#" class="stretched-link">Go somewhere</a>
                    </div>
                  </div>
                  <hr>
                  <h2>Identifying the containing block</h2>
                  <div class="card" style="width: 18rem;">
                    <img src="http://picsum.photos/200" alt="photo" class="card-img-top">
                    <div class="card-body">
                      <h5 class="card-title">Card with stretched links</h5>
                      <p class="card-text">Some quick example text to build on the card title and make up the bulk of the card's content.</p>
                      <p class="card-text">
                        <a href="#" class="stretched-link text-danger" style="position: relative;">Stretched link will not work here, because <code>position: relative</code> is added to the link</a>
                      </p>
                      <p class="card-text bg-light" style="transform: rotate(0);">
                        This <a href="#" class="text-warning stretched-link">stretched link</a> will only be spread over the <code>p</code>-tag, because a transform is applied to it.
                      </p>
                    </div>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Text truncation
        [TestMethod]
        public async Task TextTruncation_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Text truncation");
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <div class="row">
                    <div class="col-2 text-truncate">This text is quite long, and will be truncated once displayed.</div>
                  </div>
                  <span class="d-inline-block text-truncate" style="max-width: 150px;">This text is quite long, and will be truncated once displayed.</span>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Vertical rule
        [TestMethod]
        public async Task VerticalRule_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Vertical rule");
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <h2>Example</h2>
                  <div class="vr"></div>
                  <br>
                  <div class="d-flex" style="height: 200px;">
                    <div class="vr"></div>
                  </div>
                  <hr>
                  <h2>With stacks</h2>
                  <div class="hstack gap-3">
                    <div class="bg-light border">First item</div>
                    <div class="bg-light border ms-auto">Second item</div>
                    <div class="vr"></div>
                    <div class="bg-light border">Third item</div>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }
        #endregion

        #region Visually hidden
        [TestMethod]
        public async Task VisuallyHidden_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Visually hidden");
            var expected = HtmlAssert.ParseFragments("""
                <div class="container">
                  <h2 class="visually-hidden">Title for screen readers</h2>
                  <a class="visually-hidden-focusable" href="#content">Skip to main content</a>
                  <div class="visually-hidden-focusable">A container with a <a href="#">focusable element</a>.</div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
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
        /// Returns the elements that follow the h1 with the given text, up to the next heading (the section's container).
        /// </summary>
        private async Task<List<IElement>> GetSectionsAsync(string heading)
        {
            var document = await GetDocumentAsync();
            return HtmlAssert.GetElementsAfterHeading(document, heading, level: 1);
        }
    }
}
