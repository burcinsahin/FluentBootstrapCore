using FluentBootstrapCore.Components;
using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Extensions
{
    public static class ProgressExtensions
    {
        public static BootstrapContent<ProgressBar> ProgressBar<TComponent>(this ComponentBuilder<TComponent> builder)
            where TComponent : BootstrapComponent, ICanCreate<ProgressBar>
        {
            var progressBar = new ProgressBar();
            return new BootstrapContent<ProgressBar>(builder.HtmlHelper, progressBar);
        }

        /// <summary>
        /// Sets <c>aria-valuenow</c> and the inline percentage width (omitted when the value equals the minimum).
        /// </summary>
        public static BootstrapContent<ProgressBar> Value(this BootstrapContent<ProgressBar> bootstrapContent, int value)
        {
            bootstrapContent.Component.Value = value;
            return bootstrapContent;
        }

        /// <summary>
        /// Sets <c>aria-valuenow</c> and uses a width utility class (e.g. <c>w-75</c>) instead of an inline style.
        /// </summary>
        public static BootstrapContent<ProgressBar> Value(this BootstrapContent<ProgressBar> bootstrapContent, int value, Width width)
        {
            bootstrapContent.Component.Value = value;
            bootstrapContent.Component.WidthFromValue = false;
            bootstrapContent.Component.AddCss(width.GetCssDescription());
            return bootstrapContent;
        }

        /// <summary>
        /// Sets the accessible name (<c>aria-label</c>).
        /// </summary>
        public static BootstrapContent<ProgressBar> AriaLabel(this BootstrapContent<ProgressBar> bootstrapContent, string label)
        {
            bootstrapContent.Component.AriaLabel = label;
            return bootstrapContent;
        }

        /// <summary>
        /// Applies stripes via CSS gradient over the progress bar's background color (<c>progress-bar-striped</c>).
        /// </summary>
        public static BootstrapContent<ProgressBar> Striped(this BootstrapContent<ProgressBar> bootstrapContent, bool striped = true)
        {
            bootstrapContent.Component.Striped = striped;
            return bootstrapContent;
        }

        /// <summary>
        /// Animates the stripes right to left via CSS3 animations (<c>progress-bar-animated</c>).
        /// </summary>
        public static BootstrapContent<ProgressBar> Animated(this BootstrapContent<ProgressBar> bootstrapContent, bool animated = true)
        {
            bootstrapContent.Component.Animated = animated;
            return bootstrapContent;
        }
    }
}
