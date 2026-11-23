using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Extensions;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// A hidden drawer (<c>.offcanvas</c>) toggled by a button, for example a <see cref="NavbarToggler"/>.
    /// </summary>
    public class Offcanvas : BootstrapComponent,
        ICanCreate<OffcanvasHeader>,
        ICanCreate<OffcanvasBody>
    {
        public OffcanvasPlacement Placement { get; set; }

        /// <summary>
        /// Responsive breakpoint for the offcanvas (e.g. <see cref="Breakpoint.Large"/> for <c>.offcanvas-lg</c>).
        /// When set, the responsive class replaces <c>.offcanvas</c>.
        /// </summary>
        public Breakpoint? Responsive { get; set; }

        /// <summary>
        /// Shows the offcanvas (<c>.show</c>).
        /// </summary>
        public bool Show { get; set; }

        /// <summary>
        /// Uses the <c>.text-bg-dark</c> helper (light text on a dark background).
        /// </summary>
        public bool Dark { get; set; }

        /// <summary>
        /// Allows scrolling the <c>&lt;body&gt;</c> while the offcanvas is open (<c>data-bs-scroll="true"</c>).
        /// </summary>
        public bool Scroll { get; set; }

        /// <summary>
        /// Backdrop behavior (<c>data-bs-backdrop</c>). The attribute is omitted when null (Bootstrap default: visible backdrop).
        /// </summary>
        public OffcanvasBackdrop? Backdrop { get; set; }

        private string? _titleId;

        /// <summary>
        /// Id of the title element, rendered as <c>aria-labelledby</c>. Defaults to <c>{Id}Label</c> (the convention of the Bootstrap docs)
        /// when the offcanvas has an id; the <see cref="OffcanvasHeader"/> uses the same id for its title.
        /// An <c>aria-labelledby</c> attribute set explicitly takes precedence.
        /// </summary>
        public string? TitleId
        {
            get => _titleId ?? (Id != null ? $"{Id}Label" : null);
            set => _titleId = value;
        }

        public Offcanvas(OffcanvasPlacement placement = OffcanvasPlacement.Start, Breakpoint? responsive = null)
            : base("div", Css.Offcanvas)
        {
            Placement = placement;
            Responsive = responsive;
            MergeAttribute("tabindex", "-1");
        }

        protected override void PreBuild()
        {
            if (Responsive.HasValue)
            {
                RemoveCss(Css.Offcanvas);
                AddCss($"{Css.Offcanvas}{Responsive.Value.GetHyphenatedDescription()}");
            }

            AddCss(Placement.GetCssDescription());

            if (Show)
                AddCss(Css.Show);

            if (Dark)
                AddCss(Css.TextBgDark);

            if (Scroll)
                MergeAttribute("data-bs-scroll", true);

            if (Backdrop.HasValue)
                MergeAttribute("data-bs-backdrop", Backdrop.Value.GetCssDescription());

            if (TitleId != null)
                MergeAttribute("aria-labelledby", TitleId);

            base.PreBuild();
        }
    }
}
