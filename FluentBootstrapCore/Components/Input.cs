using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Extensions;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    public class Input : InputComponent, ICanHaveTitle, ICanBeFormControl, ISizable<FormControlSize>
    {
        public bool AutoFocus { get; set; }
        public int MaxLength { get; set; }
        public bool Multiple { get; set; }
        public bool IsFormControl { get; set; }
        public string? Title { get; set; }
        public FormControlSize? Size { get; set; }

        public Input()
            : base(FormInputType.Text)
        {
        }

        protected override void PreBuild()
        {
            if (Required)
                MergeAttribute("required");
            if (AutoFocus)
                MergeAttribute("autofocus");
            if (MaxLength > 0)
                MergeAttribute("maxlength", MaxLength);
            if (Placeholder != null)
                MergeAttribute("placeholder", Placeholder);
            if (Name != null)
                MergeAttribute("name", Name);
            if (Multiple)
                MergeAttribute("multiple");
            if (Title != null)
                MergeAttribute("title", Title);

            if (IsFormControl || HasParent<Form>(false) || HasParent<InputGroup>())
                AddCss(Css.FormControl);

            if (Size.HasValue)
                AddCss(Size.GetCssDescription());

            base.PreBuild();
        }
    }
}