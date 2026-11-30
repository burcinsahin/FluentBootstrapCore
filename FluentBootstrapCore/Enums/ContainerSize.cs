using System.ComponentModel;

namespace FluentBootstrapCore.Enums
{
    public enum ContainerSize
    {
        [Description(Css.ContainerSm)]
        Small,
        [Description(Css.ContainerMd)]
        Medium,
        [Description(Css.ContainerLg)]
        Large,
        [Description(Css.ContainerXl)]
        XLarge,
        [Description(Css.ContainerXxl)]
        XXLarge,
        /// <summary>
        /// The regular fixed-width <c>container</c>.
        /// </summary>
        [Description(Css.Container)]
        Default,
        /// <summary>
        /// <c>container-fluid</c>.
        /// </summary>
        [Description(Css.ContainerFluid)]
        Fluid
    }
}