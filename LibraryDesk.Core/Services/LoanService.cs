namespace LibraryDesk.Core.Services;
 
using LibraryDesk.Core;
using LibraryDesk.Core.Abstractions;
using LibraryDesk.Core.Domain;
using LibraryDesk.Core.Errors;
 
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
 
    public void Place(Loan loan)
    {
        ArgumentNullException.ThrowIfNull(loan);
 
        _repository.Add(loan);
    }
 
    // СТАЛО: ядро працює з типізованими даними
    public void AddItem(int loanId, LoanItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
 
        Loan loan = _repository.GetById(loanId)
            ?? throw new DomainRuleException(
                "loan.exists",
                $"Формуляр {loanId} не знайдено");
 
        if (loan.Status != LoanStatus.New)
        {
            throw new DomainRuleException(
                "loan.editable",
                $"Стан {loan.Status} не дозволяє додавати позиції");
        }
 
        if (loan.Items.Any(
            x => x.Book.InventoryNumber == item.Book.InventoryNumber))
        {
            throw new DomainRuleException(
                "loan.item.unique",
                $"Примірник {item.Book.InventoryNumber} уже є у формулярі");
        }
 
        loan.AddItem(item);
    }
 
// БУЛО: коди повернення без назв і сенсу
public int ReturnBook(int loanId, string inventoryNumber)
{
    Loan? loan = _repository.GetById(loanId);
 
    if (loan == null)
    {
        return -1;
    }
 
    if (loan.Status != LoanStatus.Active
        && loan.Status != LoanStatus.PartiallyReturned)
    {
        return -2;
    }
 
    LoanItem? item = loan.Items.FirstOrDefault(
        x => x.Book.InventoryNumber == inventoryNumber);
 
    if (item == null)
    {
        return -3;
    }
 
    // ... return -4, якщо позицію вже повернуто
    loan.ReturnItem(inventoryNumber);
    return 0;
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
