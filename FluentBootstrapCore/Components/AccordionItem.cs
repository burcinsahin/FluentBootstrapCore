using FluentBootstrapCore.Enums;

namespace FluentBootstrapCore.Components
{
    public class AccordionItem : BootstrapComponent
    {
        public bool Show { get; set; }
        public string? Header { get; internal set; }
        public string? ParentId { get; internal set; }

        public AccordionItem()
            : base("div", Css.AccordionItem)
        {
        }

        protected override void PreBuild()
        {
            var h2 = new Heading(2);
            h2.AddCss(Css.AccordionHeader);
            h2.GenerateId();

            var button = new HtmlElement("button", Css.AccordionButton)
            {
                Content = Header
            };
            button.MergeAttribute("type", "button");
            button.MergeAttribute("data-bs-toggle", "collapse");
            button.MergeAttribute("aria-expanded", Show);
            if (!Show)
                button.AddCss(Css.Collapsed);
            h2.Content = button;

            var accordionCollapse = new HtmlElement("div", Css.AccordionCollapse, Css.Collapse);
            accordionCollapse.GenerateId();
            accordionCollapse.MergeAttribute("aria-labelledby", h2.Id);
            button.MergeAttribute("aria-controls", accordionCollapse.Id);

            if (ParentId != null)
                accordionCollapse.MergeAttribute("data-bs-parent", $"#{ParentId}");

            if (Show)
                accordionCollapse.AddCss(Css.Show);
            button.MergeAttribute("data-bs-target", $"#{accordionCollapse.Id}");

            var accordionBody = new HtmlElement("div", Css.AccordionBody);

            AddChild(h2, ChildLocation.Header);
            AddChild(accordionCollapse, ChildLocation.BodyWrap);
            AddChild(accordionBody, ChildLocation.BodyWrap);

            base.PreBuild();
        }
    }
}