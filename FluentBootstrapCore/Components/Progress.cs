using FluentBootstrapCore.Interfaces;

namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// Progress wrapper (<c>div.progress</c>) that indicates the max value. Holds one or more <see cref="ProgressBar"/>s.
    /// </summary>
    public class Progress : BootstrapComponent, ICanCreate<ProgressBar>
    {
        public Progress() : base("div", Css.Progress)
        {
        }
    }
}
