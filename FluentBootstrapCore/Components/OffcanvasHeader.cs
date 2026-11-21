namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// <c>.offcanvas-header</c> with an <c>h5.offcanvas-title</c> and a close button that dismisses the offcanvas.
    /// </summary>
    public class OffcanvasHeader : BootstrapComponent
    {
        /// <summary>
        /// The id of the title, for the <c>aria-labelledby</c> attribute of the offcanvas.
        /// </summary>
        public string? TitleId { get; set; }

        /// <summary>
        /// Uses the white close button (for dark offcanvas).
        /// </summary>
        public bool White { get; set; }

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
            if (TitleId != null)
                title.MergeAttribute("id", TitleId);
            Content = title;

            var closeButton = new CloseButton
            {
                White = White
            };
            closeButton.MergeAttribute("data-bs-dismiss", "offcanvas");
            AddChild(closeButton);

            base.PreBuild();
        }
    }
}
