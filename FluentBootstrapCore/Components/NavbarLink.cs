using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Extensions;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// With <paramref name="inList"/> the link is rendered as <c>li.nav-item &gt; a.nav-link</c>,
    /// otherwise as a plain <c>a.nav-link</c> (for <see cref="NavbarNavType.Div"/>).
    /// </summary>
    public class NavbarLink(bool inList = true) : BootstrapComponent(inList ? "li" : "a", inList ? Css.NavItem : Css.NavLink),
        ILink,
        ICanBeActive,
        ICanBeDisabled
    {
        public string? Href { get; set; }
        public bool Active { get; set; }
        public LinkTarget? Target { get; set; }
        public bool Disabled { get; set; }

        protected override void PreBuild()
        {
            if (inList)
            {
                var link = new Link
                {
                    Content = Content,
                    Href = Href,
                    Target = Target
                };

                link.AddCss(Css.NavLink);
                ApplyState(link);

                Content = link;
            }
            else
            {
                if (Href != null)
                    MergeAttribute("href", Href);

                if (Target.HasValue)
                    MergeAttribute("target", Target.GetDescription());

                ApplyState(this);
            }

            base.PreBuild();
        }

        private void ApplyState(BootstrapComponent component)
        {
            if (Active)
            {
                component.AddCss(Css.Active);
                component.MergeAttribute("aria-current", "page");
            }

            if (Disabled)
                component.AddCss(Css.Disabled);
        }
    }
}
