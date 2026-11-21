namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// <c>span.navbar-text</c>: vertically centered text inside a navbar.
    /// </summary>
    public class NavbarText : BootstrapComponent
    {
        public NavbarText(object? content = null)
            : base("span", Css.NavbarText)
        {
            Content = content;
        }
    }
}
