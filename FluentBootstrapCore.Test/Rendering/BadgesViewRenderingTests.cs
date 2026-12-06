using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Badges.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Badge docs (https://getbootstrap.com/docs/5.2/components/badge/).
    /// </summary>
    [TestClass]
    public class BadgesViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Badges";

        private static readonly (string Name, string Class)[] _states =
        [
            ("Primary", "primary"),
            ("Secondary", "secondary"),
            ("Success", "success"),
            ("Danger", "danger"),
            ("Warning", "warning"),
            ("Info", "info"),
            ("Light", "light"),
            ("Dark", "dark")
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

        [TestMethod]
        public async Task Headings_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Headings", level: 2);
            var headings = string.Join("\n", Enumerable.Range(1, 6).Select(level =>
                $"""<h{level}>Example heading <span class="badge text-bg-secondary">New</span></h{level}>"""));

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  {headings}
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Buttons_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Buttons", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <button type="button" class="btn btn-primary">
                    Notifications <span class="badge text-bg-secondary">4</span>
                  </button>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Positioned_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Positioned", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <button type="button" class="btn btn-primary position-relative">
                    Inbox
                    <span class="position-absolute top-0 start-100 translate-middle badge rounded-pill bg-danger">
                      99+
                      <span class="visually-hidden">unread messages</span>
                    </span>
                  </button>
                  <br>
                  <br>
                  <button type="button" class="btn btn-primary position-relative">
                    Profile
                    <span class="position-absolute top-0 start-100 translate-middle p-2 bg-danger border border-light rounded-circle">
                      <span class="visually-hidden">New alerts</span>
                    </span>
                  </button>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task BackgroundColors_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Background colors", level: 2);
            var badges = string.Join("\n", _states.Select(s =>
                $"""<span class="badge text-bg-{s.Class}">{s.Name}</span>"""));

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  {badges}
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task PillBadges_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Pill badges", level: 2);
            var badges = string.Join("\n", _states.Select(s =>
                $"""<span class="badge rounded-pill text-bg-{s.Class}">{s.Name}</span>"""));

            var expected = HtmlAssert.ParseFragments($"""
                <div>
                  {badges}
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
