using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using System.Text.RegularExpressions;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Helpers for comparing rendered HTML with the HTML of the Bootstrap docs.
    /// The comparison is structural: class order, attribute order and whitespace are ignored.
    /// </summary>
    internal static partial class HtmlAssert
    {
        public static IDocument ParseDocument(string html) => new HtmlParser().ParseDocument(html);

        /// <summary>
        /// Parses an HTML fragment (e.g. a snippet copied from the Bootstrap docs) and returns its single root element.
        /// </summary>
        public static IElement ParseFragment(string html)
        {
            var document = new HtmlParser().ParseDocument($"<body>{html}</body>");
            return document.Body!.Children.Single();
        }

        /// <summary>
        /// Returns the element that follows the <c>h2</c> with the given text (the example rendered under that heading).
        /// </summary>
        public static IElement GetElementAfterHeading(IDocument document, string heading)
        {
            var h2 = document.QuerySelectorAll("h2").FirstOrDefault(h => h.TextContent.Trim() == heading);
            h2.Should().NotBeNull($"the page must contain the heading '{heading}'");
            var element = h2!.NextElementSibling;
            element.Should().NotBeNull($"an element must follow the heading '{heading}'");
            return element!;
        }

        /// <summary>
        /// Parses an HTML snippet (e.g. several examples copied from the Bootstrap docs) and returns all its root elements.
        /// </summary>
        public static List<IElement> ParseFragments(string html)
        {
            var document = new HtmlParser().ParseDocument($"<body>{html}</body>");
            return [.. document.Body!.Children];
        }

        /// <summary>
        /// Returns the elements that follow the heading with the given text, up to the next heading.
        /// <c>hr</c> and <c>br</c> separators between the examples are skipped.
        /// Pass <paramref name="level"/> (1-6) when the same heading text is used at different levels,
        /// and <paramref name="occurrence"/> (0-based) when the same heading text is used more than once.
        /// </summary>
        public static List<IElement> GetElementsAfterHeading(IDocument document, string heading, int? level = null, int occurrence = 0)
        {
            var selector = level.HasValue ? $"h{level.Value}" : "h1,h2,h3,h4,h5,h6";
            var start = document.QuerySelectorAll(selector).Where(h => h.TextContent.Trim() == heading).Skip(occurrence).FirstOrDefault();
            start.Should().NotBeNull($"the page must contain the heading '{heading}'");

            var result = new List<IElement>();
            for (var element = start!.NextElementSibling; element != null && !IsHeading(element); element = element.NextElementSibling)
            {
                // Separators between the examples of a section are not part of the docs HTML
                if (element.LocalName is "hr" or "br")
                    continue;

                result.Add(element);
            }

            result.Should().NotBeEmpty($"elements must follow the heading '{heading}'");
            return result;
        }

        /// <summary>
        /// Fails with the list of all differences if the two element lists are not structurally equivalent.
        /// </summary>
        public static void ShouldBeHtmlEquivalentTo(this IReadOnlyList<IElement> actual, IReadOnlyList<IElement> expected)
        {
            var differences = new List<string>();
            if (actual.Count != expected.Count)
            {
                differences.Add($"{actual.Count} elements but expected {expected.Count}");
            }
            else
            {
                for (var i = 0; i < actual.Count; i++)
                    Compare(actual[i], expected[i], $"[{i}]/{actual[i].LocalName}", differences);
            }

            differences.Should().BeEmpty(
                $"rendered HTML must match the expected HTML.{Environment.NewLine}Actual:{Environment.NewLine}{string.Join(Environment.NewLine, actual.Select(a => a.OuterHtml))}");
        }

        private static bool IsHeading(IElement element) => element.LocalName.Length == 2 && element.LocalName[0] == 'h' && char.IsDigit(element.LocalName[1]);

        /// <summary>
        /// Fails with the list of all differences if the two elements are not structurally equivalent.
        /// </summary>
        public static void ShouldBeHtmlEquivalentTo(this IElement actual, IElement expected)
        {
            var differences = new List<string>();
            Compare(actual, expected, $"/{actual.LocalName}", differences);
            differences.Should().BeEmpty(
                $"rendered HTML must match the expected HTML.{Environment.NewLine}Actual:{Environment.NewLine}{actual.OuterHtml}");
        }

        private static void Compare(IElement actual, IElement expected, string path, List<string> differences)
        {
            if (actual.LocalName != expected.LocalName)
            {
                differences.Add($"{path}: tag <{actual.LocalName}> but expected <{expected.LocalName}>");
                return;
            }

            var actualClasses = actual.ClassList.OrderBy(c => c, StringComparer.Ordinal).ToArray();
            var expectedClasses = expected.ClassList.OrderBy(c => c, StringComparer.Ordinal).ToArray();
            if (!actualClasses.SequenceEqual(expectedClasses))
                differences.Add($"{path}: class '{string.Join(' ', actualClasses)}' but expected '{string.Join(' ', expectedClasses)}'");

            var actualAttributes = GetAttributes(actual);
            var expectedAttributes = GetAttributes(expected);
            foreach (var name in actualAttributes.Keys.Union(expectedAttributes.Keys).Order(StringComparer.Ordinal))
            {
                actualAttributes.TryGetValue(name, out var actualValue);
                expectedAttributes.TryGetValue(name, out var expectedValue);
                if (actualValue != expectedValue)
                    differences.Add($"{path}: attribute {name}={Format(actualValue)} but expected {Format(expectedValue)}");
            }

            var actualNodes = GetMeaningfulNodes(actual);
            var expectedNodes = GetMeaningfulNodes(expected);
            if (actualNodes.Count != expectedNodes.Count)
            {
                differences.Add($"{path}: {actualNodes.Count} child nodes but expected {expectedNodes.Count}");
                return;
            }

            for (var i = 0; i < actualNodes.Count; i++)
            {
                var a = actualNodes[i];
                var e = expectedNodes[i];
                switch (a, e)
                {
                    case (IElement ae, IElement ee):
                        Compare(ae, ee, $"{path}/{ae.LocalName}[{i}]", differences);
                        break;
                    case (IText at, IText et):
                        var actualText = NormalizeText(at.Data);
                        var expectedText = NormalizeText(et.Data);
                        if (actualText != expectedText)
                            differences.Add($"{path}[{i}]: text '{actualText}' but expected '{expectedText}'");
                        break;
                    default:
                        differences.Add($"{path}[{i}]: node type {a.NodeType} but expected {e.NodeType}");
                        break;
                }
            }
        }

        private static Dictionary<string, string> GetAttributes(IElement element) =>
            element.Attributes
                .Where(a => a.Name != "class")
                .ToDictionary(a => a.Name, a => a.Name == "style" ? NormalizeStyle(a.Value) : a.Value);

        /// <summary>
        /// Normalizes spacing and the trailing semicolon, so <c>background-color: #fff;</c> equals <c>background-color:#fff</c>.
        /// </summary>
        private static string NormalizeStyle(string style) =>
            string.Join(";", style
                .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(declaration => string.Join(":", declaration.Split(':', 2, StringSplitOptions.TrimEntries))));

        /// <summary>
        /// Returns a copy of the element without its children, to compare only the element itself.
        /// </summary>
        public static IElement WithoutChildren(IElement element) => (IElement)element.Clone(false);

        private static readonly string[] _idReferenceAttributes =
            ["for", "aria-controls", "aria-labelledby", "aria-describedby", "data-bs-target", "data-bs-parent"];

        /// <summary>
        /// Replaces the ids of the elements (and the attributes that refer to them: for, aria-controls,
        /// aria-labelledby, aria-describedby, data-bs-target, data-bs-parent) with sequential placeholders in order
        /// of appearance, so generated ids can be compared with the fixed ids of the Bootstrap docs.
        /// Call it on both the actual and the expected elements. The elements are modified in place.
        /// </summary>
        public static IReadOnlyList<IElement> NormalizeIds(this IReadOnlyList<IElement> elements)
        {
            var all = elements.SelectMany(e => e.DescendantsAndSelf<IElement>()).ToList();
            var map = new Dictionary<string, string>();
            foreach (var element in all)
            {
                var id = element.Id;
                if (!string.IsNullOrEmpty(id) && !map.ContainsKey(id))
                    map[id] = $"id{map.Count + 1}";
            }

            foreach (var element in all)
            {
                if (!string.IsNullOrEmpty(element.Id))
                    element.Id = map[element.Id];

                foreach (var name in _idReferenceAttributes)
                {
                    var value = element.GetAttribute(name);
                    if (value == null)
                        continue;

                    var hash = value.StartsWith('#') ? "#" : string.Empty;
                    if (map.TryGetValue(value[hash.Length..], out var normalized))
                        element.SetAttribute(name, hash + normalized);
                }
            }

            return elements;
        }

        private static List<INode> GetMeaningfulNodes(IElement element) =>
            [.. element.ChildNodes.Where(n => n is IElement || (n is IText t && !string.IsNullOrWhiteSpace(t.Data)))];

        private static string NormalizeText(string text) => WhitespaceRegex().Replace(text.Trim(), " ");

        private static string Format(string? value) => value == null ? "(missing)" : $"'{value}'";

        [GeneratedRegex(@"\s+")]
        private static partial Regex WhitespaceRegex();
    }
}
