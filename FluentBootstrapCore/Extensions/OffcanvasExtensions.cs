using FluentBootstrapCore.Components;
using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Extensions
{
    public static class OffcanvasExtensions
    {
        public static BootstrapContent<Offcanvas> Offcanvas<TComponent>(
            this ComponentBuilder<TComponent> builder,
            OffcanvasPlacement placement = OffcanvasPlacement.Start,
            Breakpoint? responsive = null)
            where TComponent : BootstrapComponent, ICanCreate<Offcanvas>
        {
            var offcanvas = new Offcanvas(placement, responsive);
            return new BootstrapContent<Offcanvas>(builder.HtmlHelper, offcanvas);
        }

        public static BootstrapContent<OffcanvasHeader> OffcanvasHeader<TComponent>(this ComponentBuilder<TComponent> builder, object? title = null)
            where TComponent : BootstrapComponent, ICanCreate<OffcanvasHeader>
        {
            var header = new OffcanvasHeader(title);
            return new BootstrapContent<OffcanvasHeader>(builder.HtmlHelper, header);
        }

        public static BootstrapContent<OffcanvasBody> OffcanvasBody<TComponent>(this ComponentBuilder<TComponent> builder, object? content = null)
            where TComponent : BootstrapComponent, ICanCreate<OffcanvasBody>
        {
            var body = new OffcanvasBody(content);
            return new BootstrapContent<OffcanvasBody>(builder.HtmlHelper, body);
        }

        /// <summary>
        /// Sets the responsive breakpoint (e.g. <see cref="Breakpoint.Large"/> for <c>.offcanvas-lg</c>).
        /// </summary>
        public static BootstrapContent<Offcanvas> Responsive(this BootstrapContent<Offcanvas> bootstrapContent, Breakpoint breakpoint)
        {
            bootstrapContent.Component.Responsive = breakpoint;
            return bootstrapContent;
        }

        /// <summary>
        /// Shows the offcanvas (<c>.show</c>).
        /// </summary>
        public static BootstrapContent<Offcanvas> Show(this BootstrapContent<Offcanvas> bootstrapContent, bool show = true)
        {
            bootstrapContent.Component.Show = show;
            return bootstrapContent;
        }

        /// <summary>
        /// Uses the <c>.text-bg-dark</c> helper (light text on a dark background).
        /// </summary>
        public static BootstrapContent<Offcanvas> Dark(this BootstrapContent<Offcanvas> bootstrapContent)
        {
            bootstrapContent.Component.Dark = true;
            return bootstrapContent;
        }

        /// <summary>
        /// Allows scrolling the <c>&lt;body&gt;</c> while the offcanvas is open (<c>data-bs-scroll="true"</c>).
        /// </summary>
        public static BootstrapContent<Offcanvas> Scroll(this BootstrapContent<Offcanvas> bootstrapContent, bool scroll = true)
        {
            bootstrapContent.Component.Scroll = scroll;
            return bootstrapContent;
        }

        /// <summary>
        /// Sets the backdrop behavior (<c>data-bs-backdrop</c>): visible, hidden or static (does not close the offcanvas when clicked).
        /// </summary>
        public static BootstrapContent<Offcanvas> Backdrop(this BootstrapContent<Offcanvas> bootstrapContent, OffcanvasBackdrop backdrop)
        {
            bootstrapContent.Component.Backdrop = backdrop;
            return bootstrapContent;
        }

        /// <summary>
        /// Sets the id of the title, for the <c>aria-labelledby</c> attribute of the offcanvas.
        /// </summary>
        public static BootstrapContent<OffcanvasHeader> TitleId(this BootstrapContent<OffcanvasHeader> bootstrapContent, string titleId)
        {
            bootstrapContent.Component.TitleId = titleId;
            return bootstrapContent;
        }

        /// <summary>
        /// Overrides the id of the title (default: <c>{Id}Label</c>), used for the <c>aria-labelledby</c> attribute of the offcanvas
        /// and for the id of the title in its <see cref="OffcanvasHeader"/>.
        /// </summary>
        public static BootstrapContent<Offcanvas> TitleId(this BootstrapContent<Offcanvas> bootstrapContent, string titleId)
        {
            bootstrapContent.Component.TitleId = titleId;
            return bootstrapContent;
        }

        /// <summary>
        /// Uses the white close button (for dark offcanvas).
        /// </summary>
        public static BootstrapContent<OffcanvasHeader> White(this BootstrapContent<OffcanvasHeader> bootstrapContent, bool white = true)
        {
            bootstrapContent.Component.White = white;
            return bootstrapContent;
        }

        /// <summary>
        /// Sets the <c>data-bs-target</c> of the header close button (used by responsive offcanvas).
        /// </summary>
        public static BootstrapContent<OffcanvasHeader> DismissTarget(this BootstrapContent<OffcanvasHeader> bootstrapContent, string target)
        {
            bootstrapContent.Component.DismissTarget = target;
            return bootstrapContent;
        }

        /// <summary>
        /// Turns a button or link button into an offcanvas trigger (<c>data-bs-toggle="offcanvas"</c>).
        /// </summary>
        /// <param name="target">Id of the offcanvas element (with or without '#'), or a CSS selector.</param>
        /// <param name="controls">Value of <c>aria-controls</c>. Derived from <paramref name="target"/> when it is an id.</param>
        public static BootstrapContent<TComponent> Offcanvas<TComponent>(
            this BootstrapContent<TComponent> bootstrapContent,
            string target,
            string? controls = null)
            where TComponent : BootstrapComponent, IButton
        {
            var component = bootstrapContent.Component;
            var selector = target.StartsWith('#') || target.StartsWith('.') ? target : $"#{target}";
            var isId = selector.StartsWith('#');

            component.MergeAttribute("data-bs-toggle", "offcanvas");

            if (isId && component is ILink link)
                link.Href = selector;
            else
                component.MergeAttribute("data-bs-target", selector);

            controls ??= isId ? selector[1..] : null;
            if (controls != null)
                component.MergeAttribute("aria-controls", controls);

            return bootstrapContent;
        }
    }
}
