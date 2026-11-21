using FluentBootstrapCore.Enums;

namespace FluentBootstrapCore.Components
{
    public class NavbarBrand : Link
    {
        public NavbarBrand(object? content = null, NavbarBrandType type = NavbarBrandType.Link)
            : base(type == NavbarBrandType.Heading ? "span" : "a")
        {
            AddCss(Css.NavbarBrand);
            Content = content;

            if (type == NavbarBrandType.Heading)
            {
                Href = null;
                AddCss(Css.Mb0, Css.H1);
            }
        }
    }
}
