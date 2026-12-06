using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Buttons.cshtml through the real MVC pipeline and compares each section
    /// with the HTML of the Bootstrap 5.2 Buttons docs (https://getbootstrap.com/docs/5.2/components/buttons/).
    /// </summary>
    [TestClass]
    public class ButtonsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Buttons";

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
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <button type="button" class="btn btn-primary">Primary</button>
                  <button type="button" class="btn btn-secondary">Secondary</button>
                  <button type="button" class="btn btn-success">Success</button>
                  <button type="button" class="btn btn-danger">Danger</button>
                  <button type="button" class="btn btn-warning">Warning</button>
                  <button type="button" class="btn btn-info">Info</button>
                  <button type="button" class="btn btn-light">Light</button>
                  <button type="button" class="btn btn-dark">Dark</button>
                  <button type="button" class="btn btn-link">Link</button>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task ButtonTags_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Button tags", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <a class="btn btn-primary" href="#" role="button">Link</a>
                  <button class="btn btn-primary" type="submit">Button</button>
                  <input class="btn btn-primary" type="button" value="Input">
                  <input class="btn btn-primary" type="submit" value="Submit">
                  <input class="btn btn-primary" type="reset" value="Reset">
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task OutlineButtons_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Outline buttons", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <button type="button" class="btn btn-outline-primary">Primary</button>
                  <button type="button" class="btn btn-outline-secondary">Secondary</button>
                  <button type="button" class="btn btn-outline-success">Success</button>
                  <button type="button" class="btn btn-outline-danger">Danger</button>
                  <button type="button" class="btn btn-outline-warning">Warning</button>
                  <button type="button" class="btn btn-outline-info">Info</button>
                  <button type="button" class="btn btn-outline-light">Light</button>
                  <button type="button" class="btn btn-outline-dark">Dark</button>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task Sizes_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Sizes", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <button type="button" class="btn btn-primary btn-lg">Large button</button>
                  <button type="button" class="btn btn-secondary btn-lg">Large button</button>
                  <br>
                  <br>
                  <button type="button" class="btn btn-primary btn-sm">Small button</button>
                  <button type="button" class="btn btn-secondary btn-sm">Small button</button>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task DisabledState_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Disabled state", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <button type="button" class="btn btn-primary" disabled>Primary button</button>
                  <button type="button" class="btn btn-secondary" disabled>Button</button>
                  <button type="button" class="btn btn-outline-primary" disabled>Primary button</button>
                  <button type="button" class="btn btn-outline-secondary" disabled>Button</button>
                  <br>
                  <br>
                  <a class="btn btn-primary disabled" role="button" aria-disabled="true">Primary link</a>
                  <a class="btn btn-secondary disabled" role="button" aria-disabled="true">Link</a>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task LinkFunctionalityCaveat_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Link functionality caveat", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <a href="#" class="btn btn-primary disabled" tabindex="-1" role="button" aria-disabled="true">Primary link</a>
                  <a href="#" class="btn btn-secondary disabled" tabindex="-1" role="button" aria-disabled="true">Link</a>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task BlockButtons_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Block buttons", level: 2);
            var expected = HtmlAssert.ParseFragments("""
                <div>
                  <div class="d-grid gap-2">
                    <button class="btn btn-primary" type="button">Button</button>
                    <button class="btn btn-primary" type="button">Button</button>
                  </div>
                  <br>
                  <div class="d-grid gap-2 d-md-block">
                    <button class="btn btn-primary" type="button">Button</button>
                    <button class="btn btn-primary" type="button">Button</button>
                  </div>
                  <br>
                  <div class="d-grid gap-2 col-6 mx-auto">
                    <button class="btn btn-primary" type="button">Button</button>
                    <button class="btn btn-primary" type="button">Button</button>
                  </div>
                  <br>
                  <div class="d-grid gap-2 d-md-flex justify-content-md-end">
                    <button class="btn btn-primary me-md-2" type="button">Button</button>
                    <button class="btn btn-primary" type="button">Button</button>
                  </div>
                </div>
                """);

            actual.ShouldBeHtmlEquivalentTo(expected);
        }

        [TestMethod]
        public async Task ToggleStates_Should_MatchBootstrapDocs()
        {
            var actual = await GetSectionsAsync("Toggle states", level: 3);
            var expected = HtmlAssert.ParseFragments("""
                <button type="button" class="btn btn-primary" data-bs-toggle="button">Toggle button</button>
                <button type="button" class="btn btn-primary active" data-bs-toggle="button" aria-pressed="true">Active toggle button</button>
                <button type="button" class="btn btn-primary" disabled data-bs-toggle="button">Disabled toggle button</button>
                <a href="#" class="btn btn-primary" role="button" data-bs-toggle="button">Toggle link</a>
                <a href="#" class="btn btn-primary active" role="button" data-bs-toggle="button" aria-pressed="true">Active toggle link</a>
                <a class="btn btn-primary disabled" role="button" aria-disabled="true" data-bs-toggle="button">Disabled toggle link</a>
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
