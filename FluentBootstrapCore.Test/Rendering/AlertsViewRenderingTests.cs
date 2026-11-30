using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Alerts.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Alerts docs (https://getbootstrap.com/docs/5.2/components/alerts/).
    /// </summary>
    [TestClass]
    public class AlertsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Alerts";

        private static readonly string[] _states = ["primary", "secondary", "success", "danger", "warning", "info", "light", "dark"];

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
        public async Task Examples_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Examples", level: 2);
            var alerts = string.Join("\n", _states.Select(s =>
                $"""<div class="alert alert-{s}" role="alert">A simple {s} alert—check it out!</div>"""));

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  {alerts}
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task LinkColor_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Link color", level: 2);
            var alerts = string.Join("\n", _states.Select(s =>
                $"""<div class="alert alert-{s}" role="alert">A simple {s} alert with <a href="#" class="alert-link">an example link</a>. Give it a click if you like.</div>"""));

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  {alerts}
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task AdditionalContent_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Additional content", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="alert alert-success" role="alert">
                    <h4 class="alert-heading">Well done!</h4>
                    <p>Aww yeah, you successfully read this important alert message. This example text is going to run a bit longer so that you can see how spacing within an alert works with this kind of content.</p>
                    <hr>
                    <p class="mb-0">Whenever you need to, be sure to use margin utilities to keep things nice and tidy.</p>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        // Deviation: Icon() renders a Bootstrap Icons <i> element (no d-flex wrapper)
        // instead of the docs' inline <svg> + wrapper <div>.
        [TestMethod]
        public async Task Icons_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Icons", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="alert alert-primary" role="alert">
                    <i class="bi bi-exclamation-triangle-fill"></i>
                    An example alert with an icon
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Dismissing_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Dismissing", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="alert alert-warning alert-dismissible fade show" role="alert">
                    <strong>Holy guacamole!</strong> You should check in on some of those fields below.
                    <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        private async Task<List<IElement>> GetSectionsAsync(string heading, int? level = null)
        {
            using var client = _factory.CreateClient();
            using var response = await client.GetAsync(_viewUrl, TestContext.CancellationToken);
            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync(TestContext.CancellationToken);
            TestContext.WriteLine(html);
            return HtmlAssert.GetElementsAfterHeading(HtmlAssert.ParseDocument(html), heading, level);
        }
    }
}
