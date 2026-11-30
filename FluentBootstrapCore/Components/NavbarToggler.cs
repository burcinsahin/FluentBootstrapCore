using FluentBootstrapCore.Enums;

namespace FluentBootstrapCore.Components
{
    public class NavbarToggler : BootstrapComponent
    {
        public NavbarToggler(string? targetId, NavbarTogglerTarget target = NavbarTogglerTarget.Collapse)
            : base("button", Css.NavbarToggler)
        {
            MergeAttribute("type", "button");
            MergeAttribute("data-bs-target", $"#{targetId}");
            MergeAttribute("aria-controls", targetId);

            if (target == NavbarTogglerTarget.Offcanvas)
            {
                MergeAttribute("data-bs-toggle", "offcanvas");
            }
            else
            {
                MergeAttribute("data-bs-toggle", "collapse");
                MergeAttribute("aria-expanded", false);
                MergeAttribute("aria-label", "Toggle navigation");
            }
        }

        protected override void PreBuild()
        {
            var span = new HtmlElement("span", Css.NavbarTogglerIcon);
            AddChild(span);
            base.PreBuild();
        }
    }
}
