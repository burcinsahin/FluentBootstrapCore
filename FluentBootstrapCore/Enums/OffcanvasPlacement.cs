using System.ComponentModel;

namespace FluentBootstrapCore.Enums
{
    public enum OffcanvasPlacement
    {
        [Description(Css.OffcanvasStart)]
        Start,
        [Description(Css.OffcanvasEnd)]
        End,
        [Description(Css.OffcanvasTop)]
        Top,
        [Description(Css.OffcanvasBottom)]
        Bottom
    }
}
