using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Extensions;

namespace FluentBootstrapCore.Components
{
    public class Alert : BootstrapComponent
    {
        public bool Dismissible { get; set; }
        public string? Heading { get; set; }
        public AlertState State { get; set; }
        public IconType? IconType { get; set; }

        public Alert()
            : base("div", Css.Alert)
        {
            State = AlertState.Primary;
        }

        protected override void PreBuild()
        {
            AddCss(State.GetCssDescription());
            MergeAttribute("role", Role.Alert.GetCssDescription());

            if (Heading != null)
            {
                var h4 = new HtmlElement("h4", Css.AlertHeading);
                h4.AppendContent(Heading);
                AddChild(h4, ChildLocation.Header);
            }
            if (IconType.HasValue)
            {
                var icon = new Icon(IconType.Value);
                AddChild(icon, ChildLocation.Header);
            }
            if (Dismissible)
            {
                AddCss(Css.AlertDismissible, Css.Fade, Css.Show);
                var button = new HtmlElement("button", Css.BtnClose);
                button.MergeAttribute("type", "button");
                button.MergeAttribute("data-bs-dismiss", "alert");
                button.MergeAttribute("aria-label", "Close");
                AddChild(button, ChildLocation.Footer);
            }

            base.PreBuild();
        }
    }
}