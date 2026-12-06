namespace FluentBootstrapCore.Components
{
    /// <summary>
    /// Description list laid out with the grid (<c>dl.row</c>), whose <c>dt</c> and <c>dd</c> children are given
    /// column classes, e.g. <c>Html.Bootstrap().Element("dt", "Term").Columnize(3, Breakpoint.Small)</c>
    /// (Bootstrap docs: Typography > Description list alignment).
    /// </summary>
    public class DescriptionList : BootstrapComponent
    {
        public DescriptionList()
            : base("dl", Css.Row)
        {
        }
    }
}
