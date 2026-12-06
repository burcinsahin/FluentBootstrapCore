using System.ComponentModel;

namespace FluentBootstrapCore.Enums
{
    public enum ListGroupItemState
    {
        [Description(Css.ListGroupItemPrimary)]
        Primary,
        [Description(Css.ListGroupItemSecondary)]
        Secondary,
        [Description(Css.ListGroupItemSuccess)]
        Success,
        [Description(Css.ListGroupItemDanger)]
        Danger,
        [Description(Css.ListGroupItemWarning)]
        Warning,
        [Description(Css.ListGroupItemInfo)]
        Info,
        [Description(Css.ListGroupItemLight)]
        Light,
        [Description(Css.ListGroupItemDark)]
        Dark
    }
}
