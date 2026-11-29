using System.Globalization;
using System.Text;
using LibraryDesk.App;
using LibraryDesk.Core;
using LibraryDesk.Core.Abstractions;
using LibraryDesk.Core.Domain;
using LibraryDesk.Core.Errors;
using LibraryDesk.Core.Policies;
using LibraryDesk.Core.Repositories;
using LibraryDesk.Core.Services;
 
Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("uk-UA");
 
// Створення сховища, політики та сервісу.
ILoanRepository repository = new InMemoryLoanRepository();
IPricingPolicy pricing = new StandardPricingPolicy();
LoanService service = new(repository, pricing);
 
// Каталог примірників, доступних для видачі.
Dictionary<string, Book> catalog = new()
{
    ["A-100"] = new Book("A-100", "Кобзар", "Тарас Шевченко"),
    ["A-101"] = new Book("A-101", "Лісова пісня", "Леся Українка"),
    ["A-102"] = new Book("A-102", "Intermezzo", "Михайло Коцюбинський"),
};
 
Reader reader = new(1, "Іваненко", "ivan@example.com");
Loan loan = new(1, reader);
service.Place(loan);
 
DateOnly today = DateOnly.FromDateTime(DateTime.Today);
 
Console.WriteLine("Оформлення видачі. Порожній номер завершує введення.");
 
while (true)
{
    Console.Write("Інвентарний номер: ");
    string? number = Console.ReadLine();
 
    if (string.IsNullOrWhiteSpace(number))
    {
        break;
    }
 
    Console.Write("Строк видачі, днів: ");
    string? days = Console.ReadLine();
 
    // Барикада: сирі рядки перетворюються на типізовану позицію.
    Result<LoanItem> parsed = LoanItemParser.Parse(number, days, catalog, today);
 
    if (!parsed.IsSuccess)
    {
        Console.WriteLine($"Помилка вводу: {parsed.Error}");
        continue; // повторюємо запит, застосунок живий
    }
 
    try
    {
        service.AddItem(loan.Id, parsed.Value!);
        Console.WriteLine($"Додано: {parsed.Value!.Book.Title}");
    }
    catch (DomainRuleException ex)
    {
        Console.WriteLine($"Правило {ex.Rule}: {ex.Message}");
    }
}
 
if (loan.Items.Count == 0)
{
    Console.WriteLine("Формуляр порожній, видачу не оформлено.");
    return;
}
 
loan.Activate();
 
decimal total = service.TotalOf(loan);
 
Console.WriteLine($"Сума: {total:0.00} грн");
 
// Порушення правила повідомляється винятком із контекстом.
try
{
    service.ReturnBook(99, "A-100");
}
catch (DomainRuleException ex)
{
    Console.WriteLine($"Правило {ex.Rule}: {ex.Message}");
}
