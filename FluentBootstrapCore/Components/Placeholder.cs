namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// Loading placeholder (<c>span.placeholder</c>). Use width utilities such as <c>col-*</c> to size it.
    /// </summary>
    public class Placeholder : BootstrapComponent
    {
        public Placeholder()
            : base("span", Css.Placeholder)
        {
        }
    }
}
