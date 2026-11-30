using FluentBootstrapCore.Components;
using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Extensions
{
    public static class ListGroupExtensions
    {
        public static BootstrapContent<ListGroup> Flush(this BootstrapContent<ListGroup> bootstrapContent, bool value = true)
        {
            bootstrapContent.Component.Flush = value;
            return bootstrapContent;
        }

        public static BootstrapContent<ListGroup> Horizontal(this BootstrapContent<ListGroup> bootstrapContent, Breakpoint breakpoint = Breakpoint.Default)
        {
            // Default: list-group-horizontal, otherwise list-group-horizontal-{sm|md|lg|xl|xxl}
            bootstrapContent.Component.AddCss($"{Css.ListGroup}-horizontal{breakpoint.GetHyphenatedDescription()}");
            return bootstrapContent;
        }

        public static BootstrapContent<ListGroupItem> State(this BootstrapContent<ListGroupItem> bootstrapContent, ListGroupItemState state)
        {
            bootstrapContent.Component.State = state;
            return bootstrapContent;
        }

        public static BootstrapContent<ListGroupItem> ListGroupItem<TComponent>(this ComponentBuilder<TComponent> builder,
            ListGroupItemType type = ListGroupItemType.Item)
            where TComponent : BootstrapComponent, ICanCreate<ListGroupItem>
        {
            var tagName = type switch
            {
                ListGroupItemType.Link => "a",
                ListGroupItemType.Button => "button",
                _ => "li"
            };
            var listGroupItem = new ListGroupItem(tagName);
            return new BootstrapContent<ListGroupItem>(builder.HtmlHelper, listGroupItem);
        }
    }
}
