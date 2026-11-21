using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Extensions;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// A hidden drawer (<c>.offcanvas</c>) toggled by a button, for example a <see cref="NavbarToggler"/>.
    /// </summary>
    public class Offcanvas : BootstrapComponent,
        ICanCreate<OffcanvasHeader>,
        ICanCreate<OffcanvasBody>
    {
        public OffcanvasPlacement Placement { get; set; }

        /// <summary>
        /// Uses the <c>.text-bg-dark</c> helper (light text on a dark background).
        /// </summary>
        public bool Dark { get; set; }

        public Offcanvas(OffcanvasPlacement placement = OffcanvasPlacement.Start)
            : base("div", Css.Offcanvas)
        {
            Placement = placement;
            MergeAttribute("tabindex", "-1");
        }

        protected override void PreBuild()
        {
            AddCss(Placement.GetCssDescription());

            if (Dark)
                AddCss(Css.TextBgDark);

            base.PreBuild();
        }
    }
}
