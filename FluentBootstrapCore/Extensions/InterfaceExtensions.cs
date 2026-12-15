using FluentBootstrapCore.Components;
using FluentBootstrapCore.Enums;
using FluentBootstrapCore.Interfaces;
using FluentBootstrapCore.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace FluentBootstrapCore.Extensions
{
    public static class InterfaceExtensions
    {
        public static BootstrapContent<TComponent> AsFormControl<TComponent>(
            this BootstrapContent<TComponent> bootstrapContent,
            bool value = true)
            where TComponent : SingleComponent, ICanBeFormControl
        {
            bootstrapContent.Component.IsFormControl = value;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Disabled<TComponent>(
            this BootstrapContent<TComponent> bootstrapContent,
            bool value = true)
            where TComponent : SingleComponent, ICanBeDisabled
        {
            bootstrapContent.Component.Disabled = value;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Value<TComponent>(
            this BootstrapContent<TComponent> bootstrapContent,
            object value)
            where TComponent : SingleComponent, ICanHaveValue
        {
            bootstrapContent.Component.Value = value;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Name<TComponent>(
            this BootstrapContent<TComponent> bootstrapContent,
            string? name)
            where TComponent : SingleComponent, ICanHaveName
        {
            bootstrapContent.Component.Name = name;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Selected<TComponent>(
            this BootstrapContent<TComponent> bootstrapContent,
            bool value = true)
            where TComponent : SingleComponent, ICanBeSelected
        {
            bootstrapContent.Component.Selected = value;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> WithBadge<TComponent>(
            this BootstrapContent<TComponent> bootstrapContent,
            object? content, string? hiddenMessage = null, params IUtilityOptions[] options)
            where TComponent : BootstrapComponent, ICanHaveBadge
        {
            var badge = new Badge() { Content = content };
            foreach (var opts in options)
            {
                badge.UtilityOptions.Add(opts);
            }
            if (hiddenMessage != null)
            {
                var span = new HtmlElement("span") { Content = hiddenMessage };
                span.AddCss(Css.VisuallyHidden);
                badge.AddChild(span);
            }
            bootstrapContent.Component.Badge = badge;

            return bootstrapContent;
        }

        //public static BootstrapContent<TComponent> BadgeOpts<TComponent>(
        //    this BootstrapContent<TComponent> bootstrapContent,
        //    IUtilityOptions opts)
        //    where TComponent : Button, ICanHaveBadge
        //{
        //    bootstrapContent.Component.Badge?.UtilityOptions.AddOrUpdate(opts);
        //    return bootstrapContent;
        //}

        public static BootstrapContent<TComponent> PositionBadge<TComponent>(
            this BootstrapContent<TComponent> bootstrapContent)
            where TComponent : BootstrapComponent, ICanHaveBadge
        {
            if (bootstrapContent.Component.Badge == null)
                return bootstrapContent;

            var badge = bootstrapContent.Component.Badge;

            badge.UtilityOptions.Add(new PositionOptions
            {
                Position = Position.Absolute,
                Absolute = Absolute.Top0 | Absolute.Start100,
                Translate = Translate.Middle
            });

            badge.UtilityOptions.Add(new BackgroundOptions
            {
                BgColor = BgColor.Danger
            });

            if (badge.Content is string badgeContent && badgeContent.Equals(string.Empty))
            {
                // The docs' dot indicator is a plain span without the "badge" class.
                badge.RemoveCss(Css.Badge);
                badge.UtilityOptions.Add(new BorderOptions
                {
                    Border = Border.All,
                    BorderRadius = BorderRadius.RoundedCircle,
                    BorderColor = BorderColor.Light
                });
                var badgeSpacingOpts = new SpacingOptions();
                badgeSpacingOpts.Padding.Add((Breakpoint.Default, Padding.All), 2);
                badge.UtilityOptions.Add(badgeSpacingOpts);
                //badge.Content = " ";
            }
            else
            {
                badge.UtilityOptions.Add(new BorderOptions { BorderRadius = BorderRadius.RoundedPill });
            }

            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Active<TComponent>(
            this BootstrapContent<TComponent> bootstrapContent, bool value = true)
            where TComponent : SingleComponent, ICanBeActive
        {
            bootstrapContent.Component.Active = value;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Href<TComponent>(
            this BootstrapContent<TComponent> bootstrapContent,
            string? href = "#")
            where TComponent : SingleComponent, ILink
        {
            bootstrapContent.Component.Href = href;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Href<TComponent>(
            this BootstrapContent<TComponent> bootstrapContent,
            string action,
            string controller,
            object? routeValues = null)
            where TComponent : SingleComponent, ILink
        {
            bootstrapContent.Component.Href = bootstrapContent.HtmlHelper.GetUrlHelper().Action(action, controller, routeValues);
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Target<TComponent>(
            this BootstrapContent<TComponent> bootstrapContent,
            LinkTarget target) where TComponent : SingleComponent, ILink
        {
            bootstrapContent.Component.Target = target;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Options<TComponent>(this BootstrapContent<TComponent> bootstrapContent,
            IEnumerable<SelectListItem> list)
            where TComponent : SingleComponent, ICanHaveOptions
        {
            bootstrapContent.Component.SelectList = list;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Size<TComponent, TEnum>(
            this BootstrapContent<TComponent> bootstrapContent,
            TEnum size)
            where TComponent : BootstrapComponent, ISizable<TEnum>
            where TEnum : struct, Enum
        {
            bootstrapContent.Component.Size = size;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Checked<TComponent>(this BootstrapContent<TComponent> bootstrapContent, bool value = true)
            where TComponent : SingleComponent, ICanBeChecked
        {
            bootstrapContent.Component.Checked = value;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> MaxLength<TComponent>(this BootstrapContent<TComponent> bootstrapContent, short maxLength = 100)
            where TComponent : SingleComponent, ICanHaveMaxLength
        {
            bootstrapContent.Component.MaxLength = maxLength;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Required<TComponent>(this BootstrapContent<TComponent> bootstrapContent)
            where TComponent : SingleComponent, ICanBeRequired
        {
            bootstrapContent.Component.Required = true;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Readonly<TComponent>(this BootstrapContent<TComponent> bootstrapContent)
            where TComponent : SingleComponent, ICanBeReadonly
        {
            bootstrapContent.Component.Readonly = true;
            return bootstrapContent;
        }

        /// <summary>
        /// Sets the <c>placeholder</c> attribute: the hint text shown inside an empty input.
        /// </summary>
        /// <remarks>
        /// Not to be confused with <c>AsPlaceholder</c>, which adds the Bootstrap <c>placeholder</c> CSS class
        /// to build loading placeholders.
        /// </remarks>
        /// <param name="bootstrapContent">The form control.</param>
        /// <param name="placeholder">The hint text.</param>
        /// <returns>The same component, for chaining.</returns>
        public static BootstrapContent<TComponent> Placeholder<TComponent>(this BootstrapContent<TComponent> bootstrapContent, string placeholder)
            where TComponent : SingleComponent, ICanHavePlaceholder
        {
            bootstrapContent.Component.Placeholder = placeholder;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Inline<TComponent>(this BootstrapContent<TComponent> bootstrapContent)
            where TComponent : SingleComponent, ICanBeInline
        {
            bootstrapContent.Component.Inline = true;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Reverse<TComponent>(this BootstrapContent<TComponent> bootstrapContent)
            where TComponent : SingleComponent, ICanBeReverse
        {
            bootstrapContent.Component.Reverse = true;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Title<TComponent>(this BootstrapContent<TComponent> bootstrapContent, string? title)
            where TComponent : SingleComponent, ICanHaveTitle
        {
            bootstrapContent.Component.Title = title;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> FormText<TComponent>(this BootstrapContent<TComponent> bootstrapContent, string? text)
            where TComponent : SingleComponent, ICanHaveFormText
        {
            bootstrapContent.Component.FormText = text;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Height<TComponent>(this BootstrapContent<TComponent> bootstrapContent, short height)
            where TComponent : SingleComponent, ICanHaveHeight
        {
            bootstrapContent.Component.Height = height;
            return bootstrapContent;
        }

        public static BootstrapContent<TComponent> Multiple<TComponent>(this BootstrapContent<TComponent> bootstrapContent)
            where TComponent : SingleComponent, ICanBeMultiple
        {
            bootstrapContent.Component.Multiple = true;
            return bootstrapContent;
        }
    }
}
