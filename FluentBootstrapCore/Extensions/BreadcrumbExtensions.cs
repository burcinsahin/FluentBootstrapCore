using FluentBootstrapCore.Components;

namespace FluentBootstrapCore.Extensions
{
    public static class BreadcrumbExtensions
    {
        public static BootstrapContent<BreadcrumbItem> BreadcrumbItem(this ComponentBuilder<Breadcrumb> builder, object? content = null)
        {
            var breadcrumbItem = new BreadcrumbItem
            {
                Content = content
            };
            return new BootstrapContent<BreadcrumbItem>(builder.HtmlHelper, breadcrumbItem);
        }

        /// <summary>
        /// Uses an embedded SVG icon as the divider (<c>--bs-breadcrumb-divider: url("data:image/svg+xml,...")</c>).
        /// Pass the plain SVG markup (use single quotes for its attributes); <c>&lt;</c>, <c>&gt;</c> and <c>#</c> are URL escaped here.
        /// </summary>
        public static BootstrapContent<Breadcrumb> DividerSvg(this BootstrapContent<Breadcrumb> bootstrapContent, string svg)
        {
            var escaped = svg.Replace("<", "%3C").Replace(">", "%3E").Replace("#", "%23");
            bootstrapContent.Component.MergeStyle("--bs-breadcrumb-divider", $"url(\"data:image/svg+xml,{escaped}\")");
            return bootstrapContent;
        }
    }
}
