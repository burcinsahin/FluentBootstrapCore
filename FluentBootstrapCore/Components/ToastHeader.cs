using FluentBootstrapCore.Enums;

namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// <c>.toast-header</c> of a <see cref="Toast"/>: optional image, title (<c>strong.me-auto</c>),
    /// optional time (<c>small</c>) and a close button that dismisses the toast.
    /// </summary>
    public class ToastHeader : BootstrapComponent
    {
        /// <summary>
        /// Source of the image rendered before the title (<c>img.rounded.me-2</c>).
        /// </summary>
        public string? ImageSource { get; set; }

        public string? ImageAlt { get; set; }

        /// <summary>
        /// Text rendered after the title (<c>small</c>), for example "11 mins ago".
        /// </summary>
        public object? Time { get; set; }

        /// <summary>
        /// Text color of <see cref="Time"/>, e.g. <see cref="TextColor.Muted"/> for <c>text-muted</c>.
        /// </summary>
        public TextColor? TimeColor { get; set; }

        /// <summary>
        /// Renders the close button that dismisses the toast. Turn it off to write the header content yourself.
        /// </summary>
        public bool Dismissible { get; set; } = true;

        public ToastHeader(object? title = null)
            : base("div", Css.ToastHeader)
        {
            Content = title;
        }

        protected override void PreBuild()
        {
            if (ImageSource != null)
            {
                var image = new Image
                {
                    Source = ImageSource,
                    Alt = ImageAlt
                };
                image.GetOptions<Options.BorderOptions>().BorderRadius = BorderRadius.Rounded;
                image.AddCss(Css.Me2);
                AddChild(image, ChildLocation.Header);
            }

            if (Content != null)
            {
                var title = new HtmlElement("strong", Css.MeAuto)
                {
                    Content = Content
                };
                Content = title;
            }

            if (Time != null)
            {
                var time = new HtmlElement("small")
                {
                    Content = Time
                };
                if (TimeColor.HasValue)
                    time.GetOptions<Options.ColorOptions>().TextColor = TimeColor.Value;
                AddChild(time);
            }

            if (Dismissible)
            {
                var closeButton = new CloseButton();
                closeButton.MergeAttribute("data-bs-dismiss", "toast");
                AddChild(closeButton);
            }

            base.PreBuild();
        }
    }
}
