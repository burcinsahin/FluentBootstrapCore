using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// <c>.toast-container</c>: wraps and spaces out a stack of <see cref="Toast"/>s. Position it with the position utilities.
    /// </summary>
    public class ToastContainer : BootstrapComponent,
        ICanCreate<Toast>
    {
        public ToastContainer()
            : base("div", Css.ToastContainer)
        {
        }
    }
}
