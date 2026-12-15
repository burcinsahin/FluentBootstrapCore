using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// A lightweight notification (<c>.toast</c>) with an optional <see cref="ToastHeader"/> and a <see cref="ToastBody"/>.
    /// </summary>
    public class Toast : BootstrapComponent,
        ICanCreate<ToastHeader>,
        ICanCreate<ToastBody>
    {
        /// <summary>
        /// Shows the toast (<c>.show</c>). Without it a toast stays hidden until it is shown by script.
        /// </summary>
        public bool Show { get; set; }

        public Toast()
            : base("div", Css.Toast)
        {
            MergeAttribute("role", "alert");
            MergeAttribute("aria-live", "assertive");
            MergeAttribute("aria-atomic", true);
        }

        protected override void PreBuild()
        {
            if (Show)
                AddCss(Css.Show);

            base.PreBuild();
        }
    }
}
