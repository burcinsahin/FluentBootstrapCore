using System.ComponentModel;

namespace FluentBootstrapCore.Enums
{
    /// <summary>
    /// Value of the <c>data-bs-backdrop</c> attribute of an offcanvas.
    /// </summary>
    public enum OffcanvasBackdrop
    {
        /// <summary>
        /// Shows a backdrop that closes the offcanvas when clicked (<c>true</c>, the Bootstrap default).
        /// </summary>
        [Description("true")]
        Visible,
        /// <summary>
        /// No backdrop (<c>false</c>).
        /// </summary>
        [Description("false")]
        Hidden,
        /// <summary>
        /// Shows a backdrop that does not close the offcanvas when clicked (<c>static</c>).
        /// </summary>
        [Description("static")]
        Static
    }
}
