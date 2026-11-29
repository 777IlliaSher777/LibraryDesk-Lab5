namespace LibraryDesk.Tests;

using LibraryDesk.Core;
using LibraryDesk.Core.Abstractions;
using LibraryDesk.Core.Domain;
using LibraryDesk.Core.Errors;
using LibraryDesk.Core.Policies;
using LibraryDesk.Core.Repositories;
using LibraryDesk.Core.Services;

public class ErrorHandlingTests
{
    [Fact]
    public void CancelNewLoanChangesStatusToCancelled()
    {
        LoanService service = CreateService();
        Loan loan = new(1, new Reader(1, "Іваненко", "ivan@example.com"));
        service.Place(loan);

        service.Cancel(1, "Читач передумав");

        Assert.Equal(LoanStatus.Cancelled, loan.Status);
    }

    [Fact]
    public void CancelActiveLoanKeepsInvalidOperationException()
    {
        LoanService service = CreateService();
        Loan loan = new(1, new Reader(1, "Іваненко", "ivan@example.com"));
        Book book = new("A-100", "Кобзар", "Тарас Шевченко");
        loan.AddItem(new LoanItem(
            book,
            new DateOnly(2026, 3, 10),
            new DateOnly(2026, 3, 20)));
        loan.Activate();
        service.Place(loan);

        Assert.Throws<InvalidOperationException>(
            () => service.Cancel(1, "Тест"));
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("a@")]
    public void CreateReaderWithInvalidEmailThrowsArgumentException(string email)
    {
        Assert.Throws<ArgumentException>(
            () => new Reader(1, "Іваненко", email));
    }

    private static LoanService CreateService()
    {
        return new LoanService(
            new InMemoryLoanRepository(),
            new StandardPricingPolicy());
    }
}
