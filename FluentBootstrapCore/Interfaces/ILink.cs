using FluentBootstrapCore.Enums;

namespace FluentBootstrapCore.Interfaces
{
    public interface ILink : ICanBeStretched
    {
        string? Href { get; set; }
        LinkTarget? Target { get; set; }
    }
}