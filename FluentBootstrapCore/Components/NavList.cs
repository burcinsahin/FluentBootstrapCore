using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    public class NavList : List,
        ICanCreate<NavItem>,
        INav,
        ICanCreate<NavDropdown>
    {
        public NavList() : base(ListType.Unordered)
        {
        }

        public NavStyle Style { get; set; }

        public NavLayout Layout { get; set; }

        protected override void PreBuild()
        {
            NavCss.Apply(this);
            AddCss(Css.Nav);
            if (HasParent<CardHeader>())
                NavCss.ApplyCardHeader(this);
            base.PreBuild();
        }
    }
}
