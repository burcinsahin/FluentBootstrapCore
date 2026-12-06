using FluentBootstrapCore.Components;

namespace FluentBootstrapCore.Extensions
{
    public static class SpinnerExtensions
    {
        /// <summary>
        /// Sets the visually hidden text for screen readers (default: <c>"Loading..."</c>).
        /// Pass <c>null</c> or empty string to omit the visually hidden span.
        /// </summary>
        public static BootstrapContent<Spinner> Label(this BootstrapContent<Spinner> bootstrapContent, string? label)
        {
            bootstrapContent.Component.Label = label;
            return bootstrapContent;
        }

        /// <summary>
        /// Sets <c>aria-hidden="true"</c> and omits the visually hidden label.
        /// </summary>
        public static BootstrapContent<Spinner> AriaHidden(this BootstrapContent<Spinner> bootstrapContent, bool value = true)
        {
            bootstrapContent.Component.AriaHidden = value;
            return bootstrapContent;
        }

        /// <summary>
        /// Makes the spinner smaller (<c>spinner-border-sm</c> or <c>spinner-grow-sm</c>).
        /// </summary>
        public static BootstrapContent<Spinner> Small(this BootstrapContent<Spinner> bootstrapContent, bool value = true)
        {
            bootstrapContent.Component.Small = value;
            return bootstrapContent;
        }
    }
}
