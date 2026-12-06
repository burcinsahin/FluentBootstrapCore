using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    public class FormInput : FormControl<Input>,
        ICanHaveMaxLength,
        ICanHaveFloatingLabel,
        ICanHavePlaceholder,
        ICanHaveTitle,
        ICanHaveFormText,
        ICanBeMultiple
    {
        public FormInputType Type { get; set; }
        public int MaxLength { get; set; }
        public bool AutoFocus { get; set; }
        public string? Placeholder { get; set; }
        public string? FloatingLabel { get; set; }
        public bool PlainText { get; set; }
        public bool Multiple { get; set; }
        public string? Title { get; set; }
        public string? FormText { get; set; }

        private readonly Input _input;
        internal override Input Input => _input;

        public FormInput(FormInputType inputType = FormInputType.Text, string? label = null)
        {
            _input = new Input();
            _labelFirst = true;
            Label = label;
            Type = inputType;
        }

        protected override void PreBuild()
        {
            _input.Type = Type;
            _input.MaxLength = MaxLength;
            _input.AutoFocus = AutoFocus;
            _input.Name = Name;
            _input.Placeholder = Placeholder;
            _input.Value = Value;
            _input.Content = Content;
            _input.Required = Required;
            _input.Multiple = Multiple;
            _input.Title = Title;
            _input.Readonly = Readonly;
            _input.AddCss(Css.FormControl);
            _input.GenerateId();

            if (Type == FormInputType.Color)
                _input.AddCss(Css.FormControlColor);

            if (PlainText)
            {
                _input.RemoveCss(Css.FormControl);
                _input.AddCss(Css.FormControlPlaintext);
            }

            if (FloatingLabel != null)
            {
                AddCss(Css.FormFloating);
                _label.ClearCss();
                _input.Placeholder ??= FloatingLabel;
                Label = FloatingLabel;
                _labelFirst = false;
            }

            base.PreBuild();

            if (FloatingLabel != null)
                _label.ClearCss();

            if (FormText != null)
            {
                var div = new HtmlElement("div", Css.FormText)
                {
                    Content = FormText
                };
                div.GenerateId();
                _input.MergeAttribute("aria-describedby", div.Id);
                AddChild(div);
            }
        }
    }
}
