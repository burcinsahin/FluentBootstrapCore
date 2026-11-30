using System.ComponentModel;

namespace FluentBootstrapCore.Enums
{
    /// <summary>
    /// The ARIA roles used by the Bootstrap docs. Use <c>Role(string)</c> for any other role.
    /// </summary>
    public enum Role
    {
        [Description("alert")]
        Alert,
        [Description("button")]
        Button,
        [Description("dialog")]
        Dialog,
        [Description("group")]
        Group,
        [Description("img")]
        Img,
        [Description("presentation")]
        Presentation,
        [Description("progressbar")]
        ProgressBar,
        [Description("search")]
        Search,
        [Description("status")]
        Status,
        [Description("switch")]
        Switch,
        [Description("tab")]
        Tab,
        [Description("tablist")]
        TabList,
        [Description("tabpanel")]
        TabPanel,
        [Description("toolbar")]
        Toolbar
    }
}
