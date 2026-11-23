using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// A page of a <see cref="Pagination"/>: <c>&lt;li class="page-item"&gt;</c> with an <c>a.page-link</c> (or <c>span.page-link</c>).
    /// </summary>
    public class PageItem : BootstrapComponent, ICanBeActive, ICanBeDisabled
    {
        public bool Active { get; set; }
        public bool Disabled { get; set; }

        /// <summary>
        /// Href of the page link. A disabled item is rendered without href, as in the Bootstrap docs.
        /// </summary>
        public string? Href { get; set; } = "#";

        /// <summary>
        /// Renders the page link as a <c>span</c> instead of an <c>a</c>, to remove click functionality and keyboard focus
        /// (the Bootstrap docs do this for the active and disabled items).
        /// </summary>
        public bool Span { get; set; }

        /// <summary>
        /// aria-label of the page link, for links that only contain an icon or symbol (e.g. "Previous").
        /// </summary>
        public string? AriaLabel { get; set; }

        public PageItem()
            : base("li", Css.PageItem)
        {
        }

        protected override void PreBuild()
        {
            if (Active)
            {
                AddCss(Css.Active);
                MergeAttribute("aria-current", "page");
            }

            if (Disabled)
                AddCss(Css.Disabled);

            SingleComponent pageLink;
            if (Span)
            {
                pageLink = new HtmlElement("span", Css.PageLink) { Content = Content };
            }
            else
            {
                var link = new Link
                {
                    Content = Content,
                    Href = Disabled ? null : Href
                };
                link.AddCss(Css.PageLink);
                pageLink = link;
            }

            if (AriaLabel != null)
                pageLink.MergeAttribute("aria-label", AriaLabel);

            Content = pageLink;

            base.PreBuild();
        }
    }
}
