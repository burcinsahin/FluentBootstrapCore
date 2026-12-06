using FluentBootstrapCore.Components;
using FluentBootstrapCore.Enums;
using System;

namespace FluentBootstrapCore.Extensions
{
    public static class TypographyExtensions
    {
        public static BootstrapContent<ListItem> ListItem<TComponent>(this ComponentBuilder<TComponent> builder, object? content = null)
            where TComponent : List
        {
            var listItem = new ListItem() { Content = content };

            if (builder.Component.Type == ListType.Inline)
                listItem.Inline = true;

            return new BootstrapContent<ListItem>(builder.HtmlHelper, listItem);
        }

        /// <summary>
        /// Display heading: a larger, slightly more opinionated heading style (<c>display-1</c> to <c>display-6</c>).
        /// </summary>
        public static BootstrapContent<Heading> DisplayHeading(this BootstrapContent<Heading> content, byte level)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(level, (byte)1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(level, (byte)6);
            content.Component.AddCss($"display-{level}");
            return content;
        }

        public static BootstrapContent<Container> AlignText(this BootstrapContent<Container> content, TextAlign alignment)
        {
            content.Component.AddCss(alignment.GetCssDescription());
            return content;
        }

        #region Blockquote
        /// <summary>
        /// Adds a footer to the blockquote, e.g. <c>Footer("Someone famous in ", cite: "Source Title")</c>.
        /// By default the blockquote is wrapped in a figure and the footer is a figcaption after it;
        /// with <paramref name="inside"/> the footer is rendered inside the blockquote.
        /// </summary>
        public static BootstrapContent<Blockquote> Footer(this BootstrapContent<Blockquote> content, object footer, string? cite = null, bool inside = false)
        {
            content.Component.Footer = footer;
            content.Component.Cite = cite;
            content.Component.FooterInside = inside;
            return content;
        }
        #endregion

        #region Image
        public static BootstrapContent<Image> Fluid(this BootstrapContent<Image> content)
        {
            content.Component.Fluid = true;
            return content;
        }

        public static BootstrapContent<Image> Thumbnail(this BootstrapContent<Image> content)
        {
            content.Component.Thumbnail = true;
            return content;
        }
        #endregion
    }
}
