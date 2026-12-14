namespace FluentBootstrapCore.Interfaces
{
    public interface IButton :
        IHtmlComponent,
        ICanHaveIcon,
        ICanHaveBadge,
        IButtonState,
        IButtonOutlineState;
}