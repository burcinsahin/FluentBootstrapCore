using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Popovers.cshtml through the real MVC pipeline and compares each section that has
    /// markup with the HTML of the Bootstrap 5.2 Popovers docs (https://getbootstrap.com/docs/5.2/components/popovers/).
    /// "Enable popovers" and "Custom container" only show JavaScript and are not tested.
    /// </summary>
    [TestClass]
    public class PopoversViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Popovers";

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
        public async Task LiveDemo_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Live demo");
            var expected = HtmlAssert.ParseFragments("""
                <button type="button" class="btn btn-lg btn-danger" data-bs-toggle="popover" data-bs-title="Popover title" data-bs-content="And here's some amazing content. It's very engaging. Right?">Click to toggle popover</button>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task FourDirections_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Four directions");
            var expected = HtmlAssert.ParseFragments("""
                <button type="button" class="btn btn-secondary" data-bs-container="body" data-bs-toggle="popover" data-bs-placement="top" data-bs-content="Top popover">
                  Popover on top
                </button>
                <button type="button" class="btn btn-secondary" data-bs-container="body" data-bs-toggle="popover" data-bs-placement="right" data-bs-content="Right popover">
                  Popover on right
                </button>
                <button type="button" class="btn btn-secondary" data-bs-container="body" data-bs-toggle="popover" data-bs-placement="bottom" data-bs-content="Bottom popover">
                  Popover on bottom
                </button>
                <button type="button" class="btn btn-secondary" data-bs-container="body" data-bs-toggle="popover" data-bs-placement="left" data-bs-content="Left popover">
                  Popover on left
                </button>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task CustomPopovers_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Custom popovers");
            var expected = HtmlAssert.ParseFragments("""
                <button type="button" class="btn btn-secondary"
                        data-bs-toggle="popover" data-bs-placement="right"
                        data-bs-custom-class="custom-popover"
                        data-bs-title="Custom popover"
                        data-bs-content="This popover is themed via CSS variables.">
                  Custom popover
                </button>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task DismissOnNextClick_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Dismiss on next click");
            var expected = HtmlAssert.ParseFragments("""
                <a tabindex="0" class="btn btn-lg btn-danger" role="button" data-bs-toggle="popover" data-bs-trigger="focus" data-bs-title="Dismissible popover" data-bs-content="And here's some amazing content. It's very engaging. Right?">Dismissible popover</a>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task DisabledElements_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Disabled elements");
            var expected = HtmlAssert.ParseFragments("""
                <span class="d-inline-block" tabindex="0" data-bs-toggle="popover" data-bs-trigger="hover focus" data-bs-content="Disabled popover">
                  <button class="btn btn-primary" type="button" disabled>Disabled button</button>
                </span>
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

            return HtmlAssert.GetElementsAfterHeading(HtmlAssert.ParseDocument(html), heading, level: 3);
        }
    }
}
