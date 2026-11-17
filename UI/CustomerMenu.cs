using uni_cs_package_manager.Exceptions;
using uni_cs_package_manager.Models;
using uni_cs_package_manager.Services;

namespace uni_cs_package_manager.UI;

public class CustomerMenu
{
    private readonly CustomerService _customerService;

    public CustomerMenu(CustomerService customerService)
    {
        _customerService = customerService;
    }

    public void Show()
    {
        ConsoleHelper.RunMenu(
            "--- Ügyfelek kezelése ---",
            [
                new MenuOption("1", "Új ügyfél rögzítése", CreateCustomer),
                new MenuOption("2", "Összes ügyfél listázása", ListCustomers),
                new MenuOption("3", "Ügyfél részletes adatainak megjelenítése", ShowCustomerDetails),
                new MenuOption("4", "Ügyfél adatainak módosítása", UpdateCustomer),
                new MenuOption("5", "Ügyfél által feladott csomagok megjelenítése", ShowSentPackages),
                new MenuOption("6", "Ügyfélnek címzett csomagok megjelenítése", ShowReceivedPackages)
            ],
            exitLabel: "Vissza a főmenübe");
    }

    private void CreateCustomer()
    {
        Console.WriteLine();
        Console.WriteLine("Új ügyfél rögzítése:");

        string? name = ConsoleHelper.ReadString("Név: ");
        if (name is null) return;

        string? email = ConsoleHelper.ReadString("E-mail-cím: ");
        if (email is null) return;

        string? phone = ConsoleHelper.ReadString("Telefonszám: ");
        if (phone is null) return;

        try
        {
            Customer created = _customerService.CreateCustomer(name, email, phone);
            Console.WriteLine($"Ügyfél sikeresen rögzítve. Azonosító: {created.Id}");
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }

    private void ListCustomers()
    {
        Console.WriteLine();
        IReadOnlyList<Customer> customers = _customerService.GetAllCustomers();

        if (customers.Count == 0)
        {
            Console.WriteLine("Nincs még rögzített ügyfél a rendszerben.");
            return;
        }

        Console.WriteLine("Rögzített ügyfelek:");
        foreach (Customer customer in customers)
        {
            Console.WriteLine($"[{customer.Id}] {customer.Name} | {customer.Email} | {customer.PhoneNumber}");
        }
    }

    private void ShowCustomerDetails()
    {
        int? id = PromptCustomerId();
        if (id is null) return;

        try
        {
            CustomerDetails details = _customerService.GetCustomerDetails(id.Value);
            Console.WriteLine();
            Console.WriteLine("Ügyfél részletes adatai:");
            Console.WriteLine($"Azonosító:         {details.Id}");
            Console.WriteLine($"Név:               {details.Name}");
            Console.WriteLine($"E-mail-cím:        {details.Email}");
            Console.WriteLine($"Telefonszám:       {details.PhoneNumber}");
            Console.WriteLine($"Feladott csomagok: {details.SentPackageCount} db");
            Console.WriteLine($"Címzett csomagok:  {details.ReceivedPackageCount} db");
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }

    private void UpdateCustomer()
    {
        int? id = PromptCustomerId();
        if (id is null) return;

        try
        {
            Customer existing = _customerService.GetCustomerById(id.Value);
            Console.WriteLine();
            Console.WriteLine("Ügyfél adatainak módosítása (üresen hagyva a jelenlegi érték marad meg):");

            string? nameInput = ConsoleHelper.ReadString($"Név [{existing.Name}]: ");
            if (nameInput is null) return;

            string? emailInput = ConsoleHelper.ReadString($"E-mail-cím [{existing.Email}]: ");
            if (emailInput is null) return;

            string? phoneInput = ConsoleHelper.ReadString($"Telefonszám [{existing.PhoneNumber}]: ");
            if (phoneInput is null) return;

            string updatedName = string.IsNullOrEmpty(nameInput) ? existing.Name : nameInput;
            string updatedEmail = string.IsNullOrEmpty(emailInput) ? existing.Email : emailInput;
            string updatedPhone = string.IsNullOrEmpty(phoneInput) ? existing.PhoneNumber : phoneInput;

            Customer updated = _customerService.UpdateCustomer(existing.Id, updatedName, updatedEmail, updatedPhone);
            Console.WriteLine($"Ügyfél ({updated.Id}) adatai sikeresen frissítve.");
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }

    private void ShowSentPackages()
    {
        int? id = PromptCustomerId();
        if (id is null) return;

        try
        {
            Customer customer = _customerService.GetCustomerById(id.Value);
            IReadOnlyList<Package> packages = _customerService.GetSentPackages(id.Value);

            Console.WriteLine();
            Console.WriteLine($"{customer.Name} által feladott csomagok:");
            ConsoleHelper.PrintPackages(packages, "Az ügyfél még nem adott fel csomagot.");
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }

    private void ShowReceivedPackages()
    {
        int? id = PromptCustomerId();
        if (id is null) return;

        try
        {
            Customer customer = _customerService.GetCustomerById(id.Value);
            IReadOnlyList<Package> packages = _customerService.GetReceivedPackages(id.Value);

            Console.WriteLine();
            Console.WriteLine($"{customer.Name} részére címzett csomagok:");
            ConsoleHelper.PrintPackages(packages, "Az ügyfélnek még nincs címzett csomagja.");
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine($"Üzleti hiba: {ex.Message}");
        }
    }

    private int? PromptCustomerId()
    {
        IReadOnlyList<Customer> customers = _customerService.GetAllCustomers();
        if (customers.Count == 0)
        {
            Console.WriteLine();
            Console.WriteLine("Nincs még rögzített ügyfél a rendszerben.");
            return null;
        }

        Console.WriteLine();
        Console.WriteLine("Elérhető ügyfelek:");
        foreach (Customer customer in customers)
        {
            Console.WriteLine($"[{customer.Id}] {customer.Name}");
        }

        return ConsoleHelper.ReadInt("Ügyfél azonosítója: ");
    }
}
