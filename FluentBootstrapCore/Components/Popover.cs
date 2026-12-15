using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Extensions;
using FluentBootstrapCore.Interfaces;
using FluentBootstrapCore.Options;

namespace FluentBootstrapCore.Components
{
    public class Popover(bool isLink = false) : HtmlComponent, IPopover
    {
        public object? Content { get; set; }
        public string? CustomClass { get; set; }
        public bool Disabled { get; set; }
        public string? PopoverContent { get; set; }
        public string? PopoverTitle { get; set; }
        public PopperDirection? Direction { get; set; }
        public string? Container { get; set; }
        public ButtonState? State { get; set; }
        public bool Dismissable { get; set; }
        public ButtonSize? Size { get; set; }

        public override string ToHtml()
        {
            ButtonComponent popover;

            if (isLink)
                popover = new LinkButton();
            else
                popover = new Button();

            popover.Content = Content;

            if (State.HasValue)
                popover.ButtonState = State.Value;

            if (Size.HasValue)
                popover.AddCss(Size.GetCssDescription());

            // The element that carries the popover attributes
            SingleComponent target = popover;

            if (Disabled)
            {
                // Disabled elements don't fire events, so the popover is triggered by a wrapper
                var span = new HtmlElement("span");
                span.UtilityOptions.Add(new DisplayOptions()
                {
                    Display = new EnumList<Display> { { Breakpoint.Default, Display.InlineBlock } }
                });

                popover.Disabled = true;
                span.Content = popover;
                target = span;
            }

            // A wrapper span, or a link without href, needs tabindex to be focusable (required for dismiss-on-next-click)
            if (Disabled || isLink)
                target.MergeAttribute("tabindex", 0);

            target.MergeAttribute("data-bs-toggle", "popover");
            target.MergeAttribute("data-bs-content", PopoverContent);

            if (Container != null)
                target.MergeAttribute("data-bs-container", Container);

            if (Direction != null)
                target.MergeAttribute("data-bs-placement", Direction.GetDescription());

            if (CustomClass != null)
                target.MergeAttribute("data-bs-custom-class", CustomClass);

            if (PopoverTitle != null)
                target.MergeAttribute("data-bs-title", PopoverTitle);

            if (Disabled)
                target.MergeAttribute("data-bs-trigger", "hover focus");
            else if (Dismissable)
                target.MergeAttribute("data-bs-trigger", "focus");

            return target.ToHtml();
        }
    }
}
