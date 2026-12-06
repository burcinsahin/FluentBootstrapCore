using System.ComponentModel;

namespace FluentBootstrapCore.Enums
{
    public enum PlaceholderAnimation
    {
        /// <summary>
        /// Placeholders fade in and out
        /// </summary>
        [Description(Css.PlaceholderGlow)]
        Glow,
        /// <summary>
        /// A highlight sweeps across the placeholders
        /// </summary>
        [Description(Css.PlaceholderWave)]
        Wave
    }
}
