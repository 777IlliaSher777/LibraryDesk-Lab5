namespace LibraryDesk.Core.Errors;
 
/// <summary>
/// Порушено правило предметної області обліку видачі книжок.
/// </summary>
public class DomainRuleException : Exception
{
    public DomainRuleException(string rule, string message)
        : base(message)
    {
        Rule = rule;
    }
 
    public DomainRuleException(string rule, string message, Exception inner)
        : base(message, inner)
    {
        Rule = rule;
    }
 
    /// <summary>
    /// Gets the identifier of the violated rule, for example "loan.editable".
    /// </summary>
    public string Rule { get; }
}
