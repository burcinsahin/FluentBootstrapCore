using System.ComponentModel;

namespace FluentBootstrapCore.Enums
{
    public enum PlaceholderSize
    {
        /// <summary>
        /// Larger than the typographic style of the parent element
        /// </summary>
        [Description(Css.PlaceholderLg)]
        Large,
        /// <summary>
        /// Smaller than the typographic style of the parent element
        /// </summary>
        [Description(Css.PlaceholderSm)]
        Small,
        /// <summary>
        /// Extra small
        /// </summary>
        [Description(Css.PlaceholderXs)]
        ExtraSmall
    }
}
