namespace FluentBootstrapCore.Interfaces
{
    /// <summary>
    /// A bare input component that can render the form-control class explicitly.
    /// Without it the class is only added inside a form or an input group.
    /// </summary>
    public interface ICanBeFormControl
    {
        bool IsFormControl { get; set; }
    }
}
