using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Extensions;
using Microsoft.AspNetCore.Html;
using System.Globalization;

namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// Progress bar (<c>div.progress-bar</c>) that indicates the progress so far.
    /// Inside a <see cref="Progress"/> it is rendered as is; used on its own it wraps itself in a <c>div.progress</c>.
    /// </summary>
    public class ProgressBar : BootstrapComponent
    {
        public int Value { get; set; }
        public int Min { get; set; } = 0;
        public int Max { get; set; } = 100;

        /// <summary>
        /// Accessible name of the progress bar (<c>aria-label</c>)
        /// </summary>
        public string? AriaLabel { get; set; }

        /// <summary>
        /// When true (default) the width is written as an inline percentage style; set to false when a width utility class is used instead.
        /// </summary>
        public bool WidthFromValue { get; set; } = true;

        /// <summary>
        /// Applies a stripe via CSS gradient over the progress bar's background color (<c>progress-bar-striped</c>).
        /// </summary>
        public bool Striped { get; set; }

        /// <summary>
        /// Animates the stripes right to left via CSS3 animations (<c>progress-bar-animated</c>).
        /// Also implies <see cref="Striped"/>.
        /// </summary>
        public bool Animated { get; set; }

        public ProgressBar() : base("div", Css.ProgressBar)
        {
        }

        public override string ToHtml()
        {
            var bar = base.ToHtml();
            // base.ToHtml has popped the bar from the component stack again, so the top is the real parent
            if (RenderMode == RenderMode.None || HasParent<Progress>())
                return bar;

            var wrapper = new Progress { Content = new HtmlString(bar) };
            return wrapper.ToHtml();
        }

        protected override void PreBuild()
        {
            MergeAttribute("role", Role.ProgressBar.GetDescription());
            if (AriaLabel != null)
                MergeAttribute("aria-label", AriaLabel);

            if (WidthFromValue && Value > Min && Max > Min)
            {
                var percent = (Value - Min) * 100d / (Max - Min);
                MergeStyle("width", $"{percent.ToString("0.###", CultureInfo.InvariantCulture)}%");
            }

            MergeAttribute("aria-valuenow", Value);
            MergeAttribute("aria-valuemin", Min);
            MergeAttribute("aria-valuemax", Max);

            if (Striped || Animated)
                AddCss(Css.ProgressBarStriped);

            if (Animated)
                AddCss(Css.ProgressBarAnimated);

            base.PreBuild();
        }
    }
}
