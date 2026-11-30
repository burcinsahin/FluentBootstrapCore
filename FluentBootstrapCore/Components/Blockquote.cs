using FluentBootstrapCore.Enums;
using Microsoft.AspNetCore.Html;
using System.Text.Encodings.Web;

namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// Blockquote (<c>blockquote.blockquote</c>) for quoting blocks of content from another source.
    /// A string content is wrapped in a paragraph.
    /// With a <see cref="Footer"/> the blockquote is wrapped in a <c>figure</c> followed by a
    /// <c>figcaption.blockquote-footer</c> (Bootstrap docs: Typography > Naming a source).
    /// With <see cref="FooterInside"/> the footer is rendered as <c>footer.blockquote-footer</c> inside the
    /// blockquote instead (Bootstrap docs: Card > Header and footer).
    /// </summary>
    public class Blockquote : BootstrapComponent
    {
        /// <summary>
        /// Text (or content) of the footer, e.g. "Someone famous in ".
        /// </summary>
        public object? Footer { get; set; }

        /// <summary>
        /// Title of the source, rendered as <c>cite</c> after <see cref="Footer"/>.
        /// </summary>
        public string? Cite { get; set; }

        /// <summary>
        /// Renders the footer inside the blockquote (<c>footer</c>) instead of after it in a <c>figure</c> (<c>figcaption</c>).
        /// </summary>
        public bool FooterInside { get; set; }

        public Blockquote() : base("blockquote", Css.Blockquote)
        {
        }

        public override string ToHtml()
        {
            var quote = base.ToHtml();
            // base.ToHtml has popped the blockquote from the component stack again, so the top is the real parent
            if (RenderMode == RenderMode.None || Footer == null || FooterInside)
                return quote;

            var caption = new HtmlElement("figcaption", Css.BlockquoteFooter)
            {
                Content = GetFooterContent()
            };
            var figure = new HtmlElement("figure")
            {
                Content = new HtmlString(quote + caption.ToHtml())
            };
            return figure.ToHtml();
        }

        protected override void PreBuild()
        {
            if (Content is string)
            {
                Content = new HtmlElement("p")
                {
                    Content = Content
                };
            }

            if (Footer != null && FooterInside)
            {
                var footer = new HtmlElement("footer", Css.BlockquoteFooter)
                {
                    Content = GetFooterContent()
                };
                AddChild(footer, ChildLocation.Footer);
            }

            base.PreBuild();
        }

        private object? GetFooterContent()
        {
            if (Cite == null)
                return Footer;

            var cite = new HtmlElement("cite")
            {
                Content = Cite
            };
            cite.MergeAttribute("title", Cite);

            return new HtmlString(HtmlEncoder.Default.Encode(Footer?.ToString() ?? string.Empty) + cite.ToHtml());
        }
    }
}
