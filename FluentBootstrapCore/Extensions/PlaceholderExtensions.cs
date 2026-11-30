using FluentBootstrapCore.Components;
using FluentBootstrapCore.Enums;

namespace FluentBootstrapCore.Extensions
{
    public static class PlaceholderExtensions
    {
        /// <summary>
        /// Sets the size modifier (<c>placeholder-lg</c>, <c>placeholder-sm</c> or <c>placeholder-xs</c>).
        /// Without it the size follows the typographic style of the parent element.
        /// </summary>
        public static BootstrapContent<Placeholder> Size(this BootstrapContent<Placeholder> bootstrapContent, PlaceholderSize size)
        {
            bootstrapContent.Component.RemoveCss(Css.PlaceholderLg);
            bootstrapContent.Component.RemoveCss(Css.PlaceholderSm);
            bootstrapContent.Component.RemoveCss(Css.PlaceholderXs);
            bootstrapContent.Component.AddCss(size.GetCssDescription());
            return bootstrapContent;
        }
    }
}
