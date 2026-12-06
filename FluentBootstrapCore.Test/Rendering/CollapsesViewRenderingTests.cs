using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Collapses.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Collapse docs (https://getbootstrap.com/docs/5.2/components/collapse/).
    /// </summary>
    [TestClass]
    public class CollapsesViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Collapses";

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
        public async Task Example_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Example");
            var expected = HtmlAssert.ParseFragments("""
                <p>
                  <a class="btn btn-primary" data-bs-toggle="collapse" href="#collapseExample" role="button" aria-expanded="false" aria-controls="collapseExample">
                    Link with href
                  </a>
                  <button class="btn btn-primary" type="button" data-bs-toggle="collapse" data-bs-target="#collapseExample" aria-expanded="false" aria-controls="collapseExample">
                    Button with data-bs-target
                  </button>
                </p>
                <div class="collapse" id="collapseExample">
                  <div class="card card-body">
                    Some placeholder content for the collapse component. This panel is hidden by default but revealed when the user activates the relevant trigger.
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Horizontal_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Horizontal");
            var expected = HtmlAssert.ParseFragments("""
                <p>
                  <button class="btn btn-primary" type="button" data-bs-toggle="collapse" data-bs-target="#collapseWidthExample" aria-expanded="false" aria-controls="collapseWidthExample">
                    Toggle width collapse
                  </button>
                </p>
                <div style="min-height: 120px;">
                  <div class="collapse collapse-horizontal" id="collapseWidthExample">
                    <div class="card card-body" style="width: 300px;">
                      This is some placeholder content for a horizontal collapse. It's hidden by default and shown when triggered.
                    </div>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task MultipleTargets_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Multiple targets");
            var expected = HtmlAssert.ParseFragments("""
                <p>
                  <a class="btn btn-primary" data-bs-toggle="collapse" href="#multiCollapseExample1" role="button" aria-expanded="false" aria-controls="multiCollapseExample1">Toggle first element</a>
                  <button class="btn btn-primary" type="button" data-bs-toggle="collapse" data-bs-target="#multiCollapseExample2" aria-expanded="false" aria-controls="multiCollapseExample2">Toggle second element</button>
                  <button class="btn btn-primary" type="button" data-bs-toggle="collapse" data-bs-target=".multi-collapse" aria-expanded="false" aria-controls="multiCollapseExample1 multiCollapseExample2">Toggle both elements</button>
                </p>
                <div class="row">
                  <div class="col">
                    <div class="collapse multi-collapse" id="multiCollapseExample1">
                      <div class="card card-body">
                        Some placeholder content for the first collapse component of this multi-collapse example. This panel is hidden by default but revealed when the user activates the relevant trigger.
                      </div>
                    </div>
                  </div>
                  <div class="col">
                    <div class="collapse multi-collapse" id="multiCollapseExample2">
                      <div class="card card-body">
                        Some placeholder content for the second collapse component of this multi-collapse example. This panel is hidden by default but revealed when the user activates the relevant trigger.
                      </div>
                    </div>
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

            // hr separators between the sections are skipped
            return HtmlAssert.GetElementsAfterHeading(HtmlAssert.ParseDocument(html), heading, level: 2);
        }
    }
}
