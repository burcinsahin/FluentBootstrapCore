using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Extensions;
using FluentBootstrapCore.Interfaces;
using FluentBootstrapCore.Options;

namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// Pagination as in the Bootstrap docs: a <c>&lt;nav&gt;</c> element (give it an <c>aria-label</c>)
    /// that wraps the <c>&lt;ul class="pagination"&gt;</c> list of <see cref="PageItem"/>s.
    /// Flex utilities (e.g. <c>justify-content-center</c>) are applied to the list, all other utilities and attributes to the nav.
    /// </summary>
    public class Pagination : BootstrapComponent,
        ICanCreate<PageItem>,
        ISizable<PaginationSize>
    {
        public PaginationSize? Size { get; set; }

        public Pagination()
            : base("nav")
        {
        }

        public Pagination AddPageItem(string? href, object? content, bool active = false, bool disabled = false)
        {
            AddChild(new PageItem
            {
                Href = href,
                Content = content,
                Active = active,
                Disabled = disabled
            });
            return this;
        }

        protected override void PreBuild()
        {
            var list = new HtmlElement("ul", Css.Pagination);

            if (Size.HasValue)
                list.AddCss(Size.GetCssDescription());

            // Alignment (justify-content-*) only works on the flex container, which is the list
            var flexOptions = UtilityOptions.Get<FlexOptions>();
            if (flexOptions != null)
            {
                list.AddCss(flexOptions.GetCssList());
                UtilityOptions.Remove(flexOptions);
            }

            AddChild(list, ChildLocation.FullWrap);

            base.PreBuild();
        }
    }
}
