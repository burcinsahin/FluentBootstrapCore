using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Extensions;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    public class ListGroupItem : BootstrapComponent, ICanBeActive, ICanBeDisabled, ILink
    {
        public bool Active { get; set; }
        public bool Disabled { get; set; }
        public string? Href { get; set; }
        public LinkTarget? Target { get; set; }
        public ListGroupItemState? State { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListGroupItem"/> class.
        /// </summary>
        /// <param name="tagName">li, a or button. a and button items are rendered as list-group-item-action</param>
        public ListGroupItem(string tagName = "li") : base(tagName, Css.ListGroupItem)
        {
            if (tagName == "a")
                Href = "#";
        }

        protected override void PreBuild()
        {
            if (Tag is "a" or "button")
                AddCss(Css.ListGroupItemAction);

            if (State.HasValue)
                AddCss(State.Value.GetCssDescription());

            if (Tag == "button")
                MergeAttribute("type", "button");

            if (Tag == "a")
            {
                // A disabled link must not navigate, so it is rendered without href (as in the Bootstrap docs)
                if (Href != null && !Disabled)
                    MergeAttribute("href", Href);

                if (Target.HasValue)
                    MergeAttribute("target", Target.GetDescription());
            }

            if (Active)
            {
                AddCss(Css.Active);
                MergeAttribute("aria-current", true);
            }
            if (Disabled)
            {
                if (Tag == "button")
                {
                    MergeAttribute("disabled");
                }
                else
                {
                    AddCss(Css.Disabled);
                    // Bootstrap 5.2 docs: disabled <a> items only need the "disabled" CSS class and no href.
                    // aria-disabled="true" is only added for <li> items (non-interactive elements).
                    if (Tag != "a")
                        MergeAttribute("aria-disabled", true);
                }
            }
            base.PreBuild();
        }
    }
}
