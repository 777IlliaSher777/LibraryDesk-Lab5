namespace LibraryDesk.Core.Services;

using LibraryDesk.Core;
using LibraryDesk.Core.Abstractions;
using LibraryDesk.Core.Domain;

public sealed class LoanService
{
    private readonly ILoanRepository _repository;
    private readonly IPricingPolicy _pricing;

    public LoanService(
        ILoanRepository repository,
        IPricingPolicy pricing)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(pricing);

        _repository = repository;
        _pricing = pricing;
    }

    // БУЛО: барикади немає, ядро розбирає рядки саме
    public void AddItem(
    int loanId,
    string inventoryNumber,
    string title,
    string author,
    string days)
    {
        Loan loan = _repository.GetById(loanId);
        int term = int.Parse(days);
        Book book = new(inventoryNumber, title, author);
        DateOnly created = DateOnly.FromDateTime(DateTime.Today);
        loan.AddItem(new LoanItem(book, created, created.AddDays(term)));
    }

    public void Place(Loan loan)
    {
        ArgumentNullException.ThrowIfNull(loan);

        _repository.Add(loan);
    }

    public Loan? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public IReadOnlyList<Loan> GetAll()
    {
        return _repository.GetAll();
    }

    public decimal TotalOf(Loan loan)
    {
        ArgumentNullException.ThrowIfNull(loan);

        decimal total = 0m;

        foreach (LoanItem item in loan.Items)
        {
            total += _pricing.PriceOf(item);
        }

        return total;
    }
}
