using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Extensions;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    public class Navbar : BootstrapComponent,
        ICanCreate<NavbarBrand>,
        ICanCreate<NavbarCollapse>,
        ICanCreate<NavbarToggler>,
        ICanCreate<NavbarText>,
        ICanCreate<Offcanvas>
    {
        public Breakpoint? Expand { get; set; }
        public ContainerSize ContainerSize { get; set; } = ContainerSize.Fluid;
        public bool NoContainer { get; set; }

        public Navbar()
            : base("nav", Css.Navbar)
        {
        }

        protected override void PreBuild()
        {
            if (Expand.HasValue)
                AddCss($"{Css.NavbarExpand}{Expand.Value.GetHyphenatedDescription()}");
            if (!NoContainer)
            {
                var container = new Container();
                container.ClearCss();
                container.AddCss(ContainerSize.GetCssDescription());
                AddChild(container, ChildLocation.FullWrap);
            }

            base.PreBuild();
        }
    }
}