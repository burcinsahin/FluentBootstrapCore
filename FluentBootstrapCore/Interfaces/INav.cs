using FluentBootstrapCore.Enums;

namespace FluentBootstrapCore.Interfaces
{
    public interface INav
    {
        NavStyle Style { get; set; }

        NavLayout Layout { get; set; }
    }
}
