using FluentBootstrapCore.Components;
using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Extensions
{
    public static class OffcanvasExtensions
    {
        public static BootstrapContent<Offcanvas> Offcanvas<TComponent>(this ComponentBuilder<TComponent> builder, OffcanvasPlacement placement = OffcanvasPlacement.Start)
            where TComponent : BootstrapComponent, ICanCreate<Offcanvas>
        {
            var offcanvas = new Offcanvas(placement);
            return new BootstrapContent<Offcanvas>(builder.HtmlHelper, offcanvas);
        }

        public static BootstrapContent<OffcanvasHeader> OffcanvasHeader<TComponent>(this ComponentBuilder<TComponent> builder, object? title = null)
            where TComponent : BootstrapComponent, ICanCreate<OffcanvasHeader>
        {
            var header = new OffcanvasHeader(title);
            return new BootstrapContent<OffcanvasHeader>(builder.HtmlHelper, header);
        }

        public static BootstrapContent<OffcanvasBody> OffcanvasBody<TComponent>(this ComponentBuilder<TComponent> builder)
            where TComponent : BootstrapComponent, ICanCreate<OffcanvasBody>
        {
            var body = new OffcanvasBody();
            return new BootstrapContent<OffcanvasBody>(builder.HtmlHelper, body);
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
        /// Sets the id of the title, for the <c>aria-labelledby</c> attribute of the offcanvas.
        /// </summary>
        public static BootstrapContent<OffcanvasHeader> TitleId(this BootstrapContent<OffcanvasHeader> bootstrapContent, string titleId)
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
    }
}
