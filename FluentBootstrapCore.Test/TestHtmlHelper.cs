using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Reflection;

namespace FluentBootstrapCore.Test
{
    /// <summary>
    /// Minimal <see cref="IHtmlHelper"/> for unit tests that create <c>BootstrapContent</c> or use the component stack
    /// without rendering a view. Only <see cref="IHtmlHelper.ViewContext"/> is implemented (with an empty
    /// <see cref="DefaultHttpContext"/>), every other member returns its default value.
    /// </summary>
    public class TestHtmlHelper : DispatchProxy
    {
        private ViewContext _viewContext = null!;

        public static IHtmlHelper CreateHelper()
        {
            var helper = Create<IHtmlHelper, TestHtmlHelper>();
            ((TestHtmlHelper)(object)helper)._viewContext = new ViewContext
            {
                HttpContext = new DefaultHttpContext()
            };
            return helper;
        }

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            return targetMethod?.Name == "get_ViewContext" ? _viewContext : null;
        }
    }
}
