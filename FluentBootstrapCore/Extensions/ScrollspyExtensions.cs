using FluentBootstrapCore.Components;

namespace FluentBootstrapCore.Extensions
{
    public static class ScrollspyExtensions
    {
        /// <summary>
        /// Turns the element into a scrollspy (<c>data-bs-spy="scroll"</c>) for the nav with the given id (with or without '#') or selector.
        /// </summary>
        public static BootstrapContent<TComponent> Scrollspy<TComponent>(
            this BootstrapContent<TComponent> bootstrapContent,
            string target,
            string? rootMargin = null,
            bool smoothScroll = false,
            int? offset = null)
            where TComponent : SingleComponent
        {
            var selector = target.StartsWith('#') || target.StartsWith('.') ? target : $"#{target}";
            var component = bootstrapContent.Component;

            component.MergeAttribute("data-bs-spy", "scroll");
            component.MergeAttribute("data-bs-target", selector);
            if (rootMargin != null)
                component.MergeAttribute("data-bs-root-margin", rootMargin);
            if (smoothScroll)
                component.MergeAttribute("data-bs-smooth-scroll", true);
            if (offset.HasValue)
                component.MergeAttribute("data-bs-offset", offset.Value);

            return bootstrapContent;
        }
    }
}
