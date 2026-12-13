using System.ComponentModel;

namespace FluentBootstrapCore.Enums
{
    public enum NavLayout
    {
        Default,
        [Description(Css.NavFill)]
        Fill,
        [Description(Css.NavJustified)]
        Justified
    }
}
