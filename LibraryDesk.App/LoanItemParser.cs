namespace LibraryDesk.App;
 
using System.Globalization;
using LibraryDesk.Core;
using LibraryDesk.Core.Domain;
using LibraryDesk.Core.Errors;
 
/// <summary>
/// Барикада: розбирає рядки, введені в консолі, у типізовану позицію формуляра.
/// Зовні — сирий текст, усередині ядра — лише перевірені типи.
/// </summary>
public static class LoanItemParser
{
    private const int MinDays = 1;
    private const int MaxDays = 30;
 
    public static Result<LoanItem> Parse(
        string? inventoryNumber,
        string? loanDays,
        IReadOnlyDictionary<string, Book> catalog,
        DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(catalog);
 
        string number = inventoryNumber?.Trim() ?? string.Empty;
 
        if (number.Length == 0)
        {
            return Result<LoanItem>.Fail("Інвентарний номер порожній");
        }
 
        if (!catalog.TryGetValue(number, out Book? book))
        {
            return Result<LoanItem>.Fail($"Примірника {number} немає в каталозі");
        }
 
        if (!book.IsAvailable)
        {
            return Result<LoanItem>.Fail($"Примірник {number} зараз на руках");
        }
 
        if (!int.TryParse(
                loanDays,
                NumberStyles.Integer,
                CultureInfo.CurrentCulture,
                out int days)
            || days < MinDays
            || days > MaxDays)
        {
            return Result<LoanItem>.Fail(
                "Строк видачі — ціле число днів від 1 до 30");
        }
 
        return Result<LoanItem>.Ok(new LoanItem(book, today, today.AddDays(days)));
    }
}
