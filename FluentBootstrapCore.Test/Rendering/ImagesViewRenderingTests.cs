using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Images.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Images docs (https://getbootstrap.com/docs/5.2/content/images/).
    /// Deviations from the docs HTML: the docs examples show src="..." and alt="..." (their live examples are
    /// placeholder images), the view uses picsum photos with the alt text "photo". The addresses are https because a
    /// browser blocks an http image in a picture's source element on an https page (no automatic upgrade there);
    /// the floated images of "Aligning images" are wrapped in a div.clearfix so that the following content is
    /// not affected by the floats.
    /// </summary>
    [TestClass]
    public class ImagesViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Images";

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
        public async Task ResponsiveImages_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Responsive images");
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <img src="https://picsum.photos/400" class="img-fluid" alt="photo">
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task ImageThumbnails_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Image thumbnails");
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <img src="https://picsum.photos/200" class="img-thumbnail" alt="photo">
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task AligningImages_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Aligning images");
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="clearfix">
                    <img src="https://picsum.photos/200" class="rounded float-start" alt="photo">
                    <img src="https://picsum.photos/200" class="rounded float-end" alt="photo">
                  </div>
                </div>
                <div>
                  <img src="https://picsum.photos/200" class="rounded mx-auto d-block" alt="photo">
                </div>
                <div class="text-center">
                  <img src="https://picsum.photos/200" class="rounded" alt="photo">
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Picture_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Picture");
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <picture>
                    <source srcset="https://picsum.photos/400.webp" type="image/webp">
                    <img src="https://picsum.photos/400" class="img-fluid img-thumbnail" alt="photo">
                  </picture>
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

            // hr separators between the examples are skipped
            return HtmlAssert.GetElementsAfterHeading(HtmlAssert.ParseDocument(html), heading, level: 2);
        }
    }
}
