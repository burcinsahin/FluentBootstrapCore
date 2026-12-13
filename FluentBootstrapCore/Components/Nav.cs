using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    public class Nav : BootstrapComponent,
        INav,
        ICanCreate<NavLink>
    {
        public Nav() : base("nav", Css.Nav)
        {
        }

        public NavStyle Style { get; set; }

        public NavLayout Layout { get; set; }

        protected override void PreBuild()
        {
            NavCss.Apply(this);
            if (HasParent<CardHeader>())
                NavCss.ApplyCardHeader(this);
            base.PreBuild();
        }
    }
}
