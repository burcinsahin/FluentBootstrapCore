using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Extensions;

namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// Loading spinner (<c>div.spinner-border</c> or <c>div.spinner-grow</c>) with <c>role="status"</c>
    /// and a visually hidden accessibility label.
    /// </summary>
    public class Spinner(bool inline = false) : BootstrapComponent(inline ? "span" : "div")
    {
        public SpinnerType Type { get; set; } = SpinnerType.Border;

        /// <summary>
        /// Visually hidden text for screen readers. Defaults to <c>"Loading..."</c>.
        /// </summary>
        public string? Label { get; set; } = "Loading...";

        /// <summary>
        /// Sets <c>aria-hidden="true"</c> and omits the visually hidden label.
        /// </summary>
        public bool AriaHidden { get; set; }

        /// <summary>
        /// Makes the spinner smaller (<c>spinner-border-sm</c> or <c>spinner-grow-sm</c>).
        /// </summary>
        public bool Small { get; set; }

        protected override void PreBuild()
        {
            AddCss(Type.GetCssDescription());
            if (Small)
                AddCss(Type == SpinnerType.Grow ? Css.SpinnerGrowSm : Css.SpinnerBorderSm);

            MergeAttribute("role", Role.Status.GetDescription());

            if (AriaHidden)
            {
                MergeAttribute("aria-hidden", "true");
            }
            else if (!string.IsNullOrEmpty(Label) && Content == null)
            {
                var span = new HtmlElement("span", Css.VisuallyHidden) { Content = Label };
                AddChild(span);
            }

            base.PreBuild();
        }
    }
}
