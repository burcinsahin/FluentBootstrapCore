using FluentBootstrapCore.Components;
using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Extensions
{
    public static class NavbarExtensions
    {
        public static BootstrapContent<TComponent> Dark<TComponent>(this BootstrapContent<TComponent> bootstrapContent)
            where TComponent : Navbar
        {
            bootstrapContent.Component.AddCss(Css.NavbarDark);
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Expand<TComponent>(this BootstrapContent<TComponent> bootstrapContent, Breakpoint br = Breakpoint.Default)
            where TComponent : Navbar
        {
            bootstrapContent.Component.Expand = br;
            return bootstrapContent;
        }

        /// <summary>
        /// Sets the container that wraps the navbar content: <c>container-fluid</c> (default, <see cref="ContainerSize.Fluid"/>),
        /// <c>container</c> (<see cref="ContainerSize.Default"/>) or a responsive one such as <c>container-md</c>.
        /// </summary>
        public static BootstrapContent<TComponent> Container<TComponent>(this BootstrapContent<TComponent> bootstrapContent, ContainerSize size)
            where TComponent : Navbar
        {
            bootstrapContent.Component.ContainerSize = size;
            return bootstrapContent;
        }

        /// <summary>
        /// Renders the navbar content without a wrapping container, e.g. when a child form is the container.
        /// </summary>
        public static BootstrapContent<TComponent> NoContainer<TComponent>(this BootstrapContent<TComponent> bootstrapContent)
            where TComponent : Navbar
        {
            bootstrapContent.Component.NoContainer = true;
            return bootstrapContent;
        }

        public static BootstrapContent<NavbarBrand> Brand<TComponent>(this ComponentBuilder<TComponent> builder, object? text = null, NavbarBrandType type = NavbarBrandType.Link)
            where TComponent : BootstrapComponent, ICanCreate<NavbarBrand>
        {
            var brand = new NavbarBrand(text, type);
            return new BootstrapContent<NavbarBrand>(builder.HtmlHelper, brand);
        }

        public static BootstrapContent<NavbarToggler> NavbarToggler<TComponent>(this ComponentBuilder<TComponent> builder, string? targetId, NavbarTogglerTarget target = NavbarTogglerTarget.Collapse)
            where TComponent : BootstrapComponent, ICanCreate<NavbarToggler>
        {
            var toggler = new NavbarToggler(targetId, target);
            return new BootstrapContent<NavbarToggler>(builder.HtmlHelper, toggler);
        }

        public static BootstrapContent<NavbarCollapse> NavbarCollapse<TComponent>(this ComponentBuilder<TComponent> builder, string? id)
            where TComponent : BootstrapComponent, ICanCreate<NavbarCollapse>
        {
            var navbarCollapse = new NavbarCollapse
            {
                Id = id
            };
            return new BootstrapContent<NavbarCollapse>(builder.HtmlHelper, navbarCollapse);
        }

        /// <summary>
        /// Enables vertical scrolling inside the toggleable content of a collapsed navbar (<c>navbar-nav-scroll</c>).
        /// <paramref name="height"/> sets the maximum height in pixels (<c>--bs-scroll-height</c>); by default scrolling starts at 75vh.
        /// </summary>
        public static BootstrapContent<NavbarNav> Scroll(this BootstrapContent<NavbarNav> bootstrapContent, int? height = null)
        {
            bootstrapContent.Component.AddCss(Css.NavbarNavScroll);
            if (height.HasValue)
                bootstrapContent.Style("--bs-scroll-height", $"{height.Value}px");
            return bootstrapContent;
        }

        public static BootstrapContent<NavbarText> NavbarText<TComponent>(this ComponentBuilder<TComponent> builder, object? text = null)
            where TComponent : BootstrapComponent, ICanCreate<NavbarText>
        {
            var navbarText = new NavbarText(text);
            return new BootstrapContent<NavbarText>(builder.HtmlHelper, navbarText);
        }

        public static BootstrapContent<NavbarNav> NavbarNav<TComponent>(this ComponentBuilder<TComponent> builder, NavbarNavType type = NavbarNavType.List)
            where TComponent : BootstrapComponent, ICanCreate<NavbarNav>
        {
            var navbarNav = new NavbarNav(type);
            return new BootstrapContent<NavbarNav>(builder.HtmlHelper, navbarNav);
        }

        public static BootstrapContent<NavbarLink> NavbarLink<TComponent>(this ComponentBuilder<TComponent> builder, object? content = null)
            where TComponent : BootstrapComponent, ICanCreate<NavbarLink>
        {
            var navbarLink = new NavbarLink(builder.Component is not NavbarNav { Type: NavbarNavType.Div })
            {
                Content = content,
            };
            return new BootstrapContent<NavbarLink>(builder.HtmlHelper, navbarLink);
        }
    }
}
