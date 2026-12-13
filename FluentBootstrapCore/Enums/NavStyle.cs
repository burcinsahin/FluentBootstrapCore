using System.ComponentModel;

namespace FluentBootstrapCore.Enums
{
    public enum NavStyle
    {
        Default,
        [Description(Css.NavTabs)]
        Tabs,
        [Description(Css.NavPills)]
        Pills
    }
}
