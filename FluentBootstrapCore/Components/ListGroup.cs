using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    public class ListGroup(ListGroupType type = ListGroupType.Unordered)
        : BootstrapComponent(GetTag(type), Css.ListGroup),
        ICanCreate<ListGroupItem>
    {
        public ListGroupType Type { get; } = type;
        public bool Flush { get; set; }

        private static string GetTag(ListGroupType type) => type switch
        {
            ListGroupType.Numbered => "ol",
            ListGroupType.Actionable => "div",
            _ => "ul"
        };

        protected override void PreBuild()
        {
            // A list group placed directly inside a card must be flush (Bootstrap docs: Cards > List groups)
            if (Flush || HasParent<Card>())
                AddCss(Css.ListGroupFlush);

            if (Type == ListGroupType.Numbered)
                AddCss(Css.ListGroupNumbered);

            base.PreBuild();
        }
    }
}
