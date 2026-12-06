using FluentBootstrapCore.Components;
using System;

namespace FluentBootstrapCore.Extensions
{
    public static class ImageExtensions
    {
        /// <summary>
        /// Sets the <c>width</c> and <c>height</c> attributes (in pixels) of the image.
        /// These are HTML size hints, not CSS: use <c>Width</c>/<c>Height</c> to set styles.
        /// </summary>
        public static BootstrapContent<Image> Dimensions(
            this BootstrapContent<Image> bootstrapContent,
            int width,
            int height)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(width);
            ArgumentOutOfRangeException.ThrowIfNegative(height);

            bootstrapContent.Component.MergeAttribute("width", width, true);
            bootstrapContent.Component.MergeAttribute("height", height, true);
            return bootstrapContent;
        }
    }
}
