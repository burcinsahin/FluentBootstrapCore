using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    public class NavbarNav(NavbarNavType type = NavbarNavType.List)
        : BootstrapComponent(type == NavbarNavType.List ? "ul" : "div", Css.NavbarNav),
        ICanCreate<NavbarLink>,
        ICanCreate<NavDropdown>
    {
        public NavbarNavType Type { get; } = type;
    }
}
