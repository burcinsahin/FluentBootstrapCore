using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    public class NavbarCollapse : BootstrapComponent,
        ICanCreate<NavbarBrand>,
        ICanCreate<NavbarNav>,
        ICanCreate<NavbarText>
    {
        public NavbarCollapse()
            : base("div", Css.Collapse, Css.NavbarCollapse)
        {
        }
    }
}