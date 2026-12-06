using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Options;

namespace FluentBootstrapCore.Components
{
    public class ModalHeader : BootstrapComponent
    {
        /// <summary>
        /// The id of the title. Set by the enclosing <see cref="Modal"/>, whose <c>aria-labelledby</c> points to it.
        /// </summary>
        public string? TitleId { get; set; }

        public ModalHeader(object? content = null)
            : base("div", Css.ModalHeader)
        {
            Content = content;
        }

        protected override void PreBuild()
        {
            var h5 = new Heading(1)
            {
                Content = Content
            };

            h5.AddCss(Css.ModalTitle);
            h5.UtilityOptions.Add(new TextOptions() { FontSize = FontSize._5 });
            if (TitleId != null)
                h5.MergeAttribute("id", TitleId);
            Content = h5;

            var closeBtn = new CloseButton();
            closeBtn.MergeAttribute("data-bs-dismiss", "modal");

            AddChild(closeBtn);

            base.PreBuild();
        }
    }
}
