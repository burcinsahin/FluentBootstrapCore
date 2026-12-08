namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// <c>.toast-body</c>: the content of a <see cref="Toast"/>.
    /// </summary>
    public class ToastBody : BootstrapComponent
    {
        public ToastBody(object? content = null)
            : base("div", Css.ToastBody)
        {
            Content = content;
        }
    }
}
