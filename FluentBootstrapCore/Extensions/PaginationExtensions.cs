using FluentBootstrapCore.Components;

namespace FluentBootstrapCore.Extensions
{
    public static class PaginationExtensions
    {
        #region Pagination
        public static BootstrapContent<Pagination> AddPageItem(this BootstrapContent<Pagination> bootstrapContent, string? href, object? content, bool active = false, bool disabled = false)
        {
            var pageItem = new PageItem
            {
                Href = href,
                Content = content,
                Active = active,
                Disabled = disabled
            };
            bootstrapContent.Component.AddChild(pageItem);
            return bootstrapContent;
        }
        #endregion

        #region PageItem
        public static BootstrapContent<PageItem> PageItem(this ComponentBuilder<Pagination> builder, object? content)
        {
            var pageItem = new PageItem
            {
                Content = content
            };
            return new BootstrapContent<PageItem>(builder.HtmlHelper, pageItem);
        }

        public static BootstrapContent<PageItem> Link(this BootstrapContent<PageItem> bootstrapContent, string? href, object? content)
        {
            bootstrapContent.Component.Href = href;
            bootstrapContent.Component.Content = content;
            return bootstrapContent;
        }

        public static BootstrapContent<PageItem> Href(this BootstrapContent<PageItem> bootstrapContent, string? href)
        {
            bootstrapContent.Component.Href = href;
            return bootstrapContent;
        }

        /// <summary>
        /// Renders the page link as a span (no click functionality, no keyboard focus).
        /// </summary>
        public static BootstrapContent<PageItem> AsSpan(this BootstrapContent<PageItem> bootstrapContent, bool value = true)
        {
            bootstrapContent.Component.Span = value;
            return bootstrapContent;
        }

        /// <summary>
        /// Sets the aria-label of the page link (not of the list item), e.g. for links that only contain an icon.
        /// </summary>
        public static BootstrapContent<PageItem> AriaLabel(this BootstrapContent<PageItem> bootstrapContent, string label)
        {
            bootstrapContent.Component.AriaLabel = label;
            return bootstrapContent;
        }
        #endregion
    }
}
