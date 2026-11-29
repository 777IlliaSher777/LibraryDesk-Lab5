namespace LibraryDesk.Core.Errors;

/// <summary>
/// Порушено правило предметної області.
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
    /// Gets ідентифікатор порушеного правила, наприклад "loan.exists".
    /// </summary>
    public string Rule { get; }
}
