using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Extensions;
using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    internal static class NavCss
    {
        /// <summary>
        /// Adds the css classes for the <see cref="INav"/> properties.
        /// </summary>
        internal static void Apply<TComponent>(TComponent component)
            where TComponent : BootstrapComponent, INav
        {
            if (component.Style != NavStyle.Default)
                component.AddCss(component.Style.GetCssDescription());

            if (component.Layout != NavLayout.Default)
                component.AddCss(component.Layout.GetCssDescription());
        }

        /// <summary>
        /// Adds the card header variant of the style. Call only when the nav is inside a card header.
        /// </summary>
        internal static void ApplyCardHeader<TComponent>(TComponent component)
            where TComponent : BootstrapComponent, INav
        {
            if (component.Style == NavStyle.Tabs)
                component.AddCss(Css.CardHeaderTabs);
            else if (component.Style == NavStyle.Pills)
                component.AddCss(Css.CardHeaderPills);
        }
    }
}
