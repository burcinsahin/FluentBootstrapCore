using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// <c>.offcanvas-body</c>: the content of an <see cref="Offcanvas"/>.
    /// </summary>
    public class OffcanvasBody : BootstrapComponent,
        ICanCreate<NavbarNav>
    {
        public OffcanvasBody()
            : base("div", Css.OffcanvasBody)
        {
        }
    }
}
