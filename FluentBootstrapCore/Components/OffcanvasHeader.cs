namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// <c>.offcanvas-header</c> with an <c>h5.offcanvas-title</c> and a close button that dismisses the offcanvas.
    /// </summary>
    public class OffcanvasHeader : BootstrapComponent
    {
        /// <summary>
        /// The id of the title. Defaults to the <see cref="Offcanvas.TitleId"/> of the enclosing offcanvas, so that its
        /// <c>aria-labelledby</c> points to this title. When set explicitly, the offcanvas must be told too
        /// (<c>Offcanvas.TitleId(...)</c>), as its start tag is rendered before the header.
        /// </summary>
        public string? TitleId { get; set; }

        /// <summary>
        /// Uses the white close button (for dark offcanvas).
        /// </summary>
        public bool White { get; set; }

        /// <summary>
        /// Explicit target for the close button (<c>data-bs-target</c>), used by responsive offcanvas.
        /// </summary>
        public string? DismissTarget { get; set; }

        public OffcanvasHeader(object? content = null)
            : base("div", Css.OffcanvasHeader)
        {
            Content = content;
        }

        protected override void PreBuild()
        {
            var title = new Heading(5)
            {
                Content = Content
            };

            title.AddCss(Css.OffcanvasTitle);
            var titleId = TitleId ?? (ComponentStackManager.ComponentStack?.Peek() as Offcanvas)?.TitleId;
            if (titleId != null)
                title.MergeAttribute("id", titleId);
            Content = title;

            var closeButton = new CloseButton
            {
                White = White
            };
            closeButton.MergeAttribute("data-bs-dismiss", "offcanvas");
            if (DismissTarget != null)
            {
                var target = DismissTarget.StartsWith('#') ? DismissTarget : $"#{DismissTarget}";
                closeButton.MergeAttribute("data-bs-target", target);
            }
            AddChild(closeButton);

            base.PreBuild();
        }
    }
}
