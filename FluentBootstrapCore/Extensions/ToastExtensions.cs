using FluentBootstrapCore.Components;
using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Extensions
{
    public static class ToastExtensions
    {
        /// <summary>
        /// Turns automatic hiding off (<c>data-bs-autohide="false"</c>), for toasts that must stay until they are dismissed.
        /// </summary>
        public static BootstrapContent<Toast> AutoHide(this BootstrapContent<Toast> bootstrapContent, bool autoHide = true)
        {
            bootstrapContent.Component.MergeAttribute("data-bs-autohide", autoHide, true);
            return bootstrapContent;
        }

        public static BootstrapContent<Toast> Toast<TComponent>(this ComponentBuilder<TComponent> builder)
            where TComponent : BootstrapComponent, ICanCreate<Toast>
        {
            var toast = new Toast();
            return new BootstrapContent<Toast>(builder.HtmlHelper, toast);
        }

        public static BootstrapContent<ToastHeader> ToastHeader<TComponent>(this ComponentBuilder<TComponent> builder, object? title = null)
            where TComponent : BootstrapComponent, ICanCreate<ToastHeader>
        {
            var header = new ToastHeader(title);
            return new BootstrapContent<ToastHeader>(builder.HtmlHelper, header);
        }

        public static BootstrapContent<ToastBody> ToastBody<TComponent>(this ComponentBuilder<TComponent> builder, object? content = null)
            where TComponent : BootstrapComponent, ICanCreate<ToastBody>
        {
            var body = new ToastBody(content);
            return new BootstrapContent<ToastBody>(builder.HtmlHelper, body);
        }

        /// <summary>
        /// Shows the toast (<c>.show</c>).
        /// </summary>
        public static BootstrapContent<Toast> Show(this BootstrapContent<Toast> bootstrapContent, bool show = true)
        {
            bootstrapContent.Component.Show = show;
            return bootstrapContent;
        }

        /// <summary>
        /// Turns the close button of the header off, to write the header content yourself.
        /// </summary>
        public static BootstrapContent<ToastHeader> Dismissible(this BootstrapContent<ToastHeader> bootstrapContent, bool dismissible = true)
        {
            bootstrapContent.Component.Dismissible = dismissible;
            return bootstrapContent;
        }

        /// <summary>
        /// Sets the text after the title of the header (<c>small</c>), for example "11 mins ago".
        /// Pass <see cref="TextColor.Muted"/> as <paramref name="color"/> for <c>text-muted</c>.
        /// </summary>
        public static BootstrapContent<ToastHeader> Time(this BootstrapContent<ToastHeader> bootstrapContent, object time, TextColor? color = null)
        {
            bootstrapContent.Component.Time = time;
            bootstrapContent.Component.TimeColor = color;
            return bootstrapContent;
        }

        /// <summary>
        /// Adds an image before the title of the header (<c>img.rounded.me-2</c>).
        /// </summary>
        public static BootstrapContent<ToastHeader> Image(this BootstrapContent<ToastHeader> bootstrapContent, string src, string? alt = null)
        {
            bootstrapContent.Component.ImageSource = src;
            bootstrapContent.Component.ImageAlt = alt;
            return bootstrapContent;
        }
    }
}
