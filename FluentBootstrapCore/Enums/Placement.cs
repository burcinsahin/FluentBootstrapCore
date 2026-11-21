using System.ComponentModel;

namespace FluentBootstrapCore.Enums
{
    /// <summary>
    /// Bootstrap position helpers that pin an element to the top or bottom of the viewport or its scroll container.
    /// </summary>
    public enum Placement
    {
        [Description(Css.FixedTop)]
        FixedTop,
        [Description(Css.FixedBottom)]
        FixedBottom,
        [Description(Css.StickyTop)]
        StickyTop,
        [Description(Css.StickyBottom)]
        StickyBottom
    }
}
