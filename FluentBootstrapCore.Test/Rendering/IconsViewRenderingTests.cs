using AngleSharp.Dom;
using FluentBootstrapCore.Enums;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Reflection;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Renders Views/Home/Icons.cshtml through the real MVC pipeline. The view lists every <see cref="IconType"/>,
    /// so instead of comparing it with docs HTML (the Bootstrap Icons usage is <c>&lt;i class="bi bi-alarm"&gt;&lt;/i&gt;</c>)
    /// the test checks that every icon renders as exactly that markup, that each icon type is rendered exactly once,
    /// and that no icon is missing from the view.
    /// </summary>
    [TestClass]
    public class IconsViewRenderingTests
    {
        private const string _viewUrl = "/Tests/Icons";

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
        public async Task Icons_Should_RenderEveryIconTypeAsBootstrapIcon()
        {
            var document = await GetDocumentAsync();
            var icons = document.QuerySelectorAll("i").ToList();

            // Every icon is a bare <i class="bi bi-name"></i>: one class attribute, two classes, no content.
            icons.Should().OnlyContain(icon =>
                icon.Attributes.Length == 1 &&
                icon.ClassList.Length == 2 &&
                icon.ClassList.Contains("bi") &&
                icon.ChildNodes.Length == 0);

            var actual = icons.Select(icon => icon.ClassList.Single(c => c != "bi")).ToList();
            var expected = Enum.GetValues<IconType>().Select(type => "bi-" + GetDescription(type)).ToList();

            actual.Should().OnlyHaveUniqueItems("every icon type is listed once in the view");
            actual.Should().BeEquivalentTo(expected, "the view lists every icon type");
        }

        private static string GetDescription(IconType type)
            => typeof(IconType).GetField(type.ToString())!.GetCustomAttribute<System.ComponentModel.DescriptionAttribute>()!.Description;

        private async Task<IDocument> GetDocumentAsync()
        {
            using var client = _factory.CreateClient();
            using var response = await client.GetAsync(_viewUrl, TestContext.CancellationToken);
            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync(TestContext.CancellationToken);

            return HtmlAssert.ParseDocument(html);
        }
    }
}
