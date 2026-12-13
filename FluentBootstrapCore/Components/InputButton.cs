using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Extensions;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    public class InputButton : ButtonComponent,
        ICanHaveValue,
        ICanHaveButtonType
    {
        public InputButton() : base("input")
        {
        }

        public ButtonType ButtonType { get; set; }

        public object? Value { get; set; }

        protected override void PreBuild()
        {
            MergeAttribute("type", ButtonType.GetDescription());

            if (Value != null)
                MergeAttribute("value", Value);

            base.PreBuild();
        }
    }
}