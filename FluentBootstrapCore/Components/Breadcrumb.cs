using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// Breadcrumb as in the Bootstrap docs: a <c>&lt;nav aria-label="breadcrumb"&gt;</c> element that wraps the
    /// <c>&lt;ol class="breadcrumb"&gt;</c> list of <see cref="BreadcrumbItem"/>s.
    /// Utilities, attributes and the divider custom property are applied to the nav.
    /// </summary>
    public class Breadcrumb : BootstrapComponent,
        ICanCreate<BreadcrumbItem>
    {
        public Breadcrumb()
            : base("nav")
        {
        }

        protected override void PreBuild()
        {
            MergeAttribute("aria-label", "breadcrumb");
            AddChild(new HtmlElement("ol", Css.Breadcrumb), ChildLocation.FullWrap);
            base.PreBuild();
        }
    }
}
