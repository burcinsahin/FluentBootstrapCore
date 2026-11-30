namespace FluentBootstrapCore.Interfaces
{
    /// <summary>
    /// Form controls that have a <c>placeholder</c> attribute (the hint text shown inside an empty input).
    /// Not to be confused with <see cref="ICanBePlaceholder"/>, which is about the Bootstrap <c>placeholder</c> CSS class (loading placeholders).
    /// </summary>
    public interface ICanHavePlaceholder
    {
        public string? Placeholder { get; set; }
    }
}
