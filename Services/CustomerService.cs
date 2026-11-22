using Microsoft.EntityFrameworkCore;
using uni_cs_package_manager.Data;
using uni_cs_package_manager.Exceptions;
using uni_cs_package_manager.Models;

namespace uni_cs_package_manager.Services;

public record CustomerDetails(
    int Id,
    string Name,
    string Email,
    string PhoneNumber,
    int SentPackageCount,
    int ReceivedPackageCount);

public class CustomerService
{
    private readonly AppDbContext _dbContext;

    public CustomerService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Customer CreateCustomer(string name, string email, string phoneNumber)
    {
        ValidateCustomerInput(name, email, phoneNumber);

        var customer = new Customer
        {
            Name = name.Trim(),
            Email = email.Trim(),
            PhoneNumber = phoneNumber.Trim()
        };

        _dbContext.Customers.Add(customer);
        _dbContext.SaveChanges();

        return customer;
    }

    public IReadOnlyList<Customer> GetAllCustomers() =>
        _dbContext.Customers
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToList();

    public Customer GetCustomerById(int id)
    {
        return _dbContext.Customers
                   .AsNoTracking()
                   .FirstOrDefault(c => c.Id == id)
               ?? throw new BusinessRuleException($"Nem található ügyfél a megadott azonosítóval ({id}).");
    }

    public CustomerDetails GetCustomerDetails(int id)
    {
        var details = _dbContext.Customers
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CustomerDetails(
                c.Id,
                c.Name,
                c.Email,
                c.PhoneNumber,
                c.SentPackages.Count,
                c.ReceivedPackages.Count))
            .FirstOrDefault();

        return details
               ?? throw new BusinessRuleException($"Nem található ügyfél a megadott azonosítóval ({id}).");
    }

    public Customer UpdateCustomer(int id, string name, string email, string phoneNumber)
    {
        var customer = _dbContext.Customers.FirstOrDefault(c => c.Id == id)
                       ?? throw new BusinessRuleException($"Nem található ügyfél a megadott azonosítóval ({id}).");

        ValidateCustomerInput(name, email, phoneNumber);

        customer.Name = name.Trim();
        customer.Email = email.Trim();
        customer.PhoneNumber = phoneNumber.Trim();

        _dbContext.SaveChanges();

        return customer;
    }

    public IReadOnlyList<Package> GetSentPackages(int customerId)
    {
        EnsureCustomerExists(customerId);

        return _dbContext.Packages
            .AsNoTracking()
            .Include(p => p.Sender)
            .Include(p => p.Recipient)
            .Where(p => p.SenderId == customerId)
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .ToList();
    }

    public IReadOnlyList<Package> GetReceivedPackages(int customerId)
    {
        EnsureCustomerExists(customerId);

        return _dbContext.Packages
            .AsNoTracking()
            .Include(p => p.Sender)
            .Include(p => p.Recipient)
            .Where(p => p.RecipientId == customerId)
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .ToList();
    }

    private void EnsureCustomerExists(int customerId)
    {
        bool exists = _dbContext.Customers.Any(c => c.Id == customerId);
        if (!exists)
        {
            throw new BusinessRuleException($"Nem található ügyfél a megadott azonosítóval ({customerId}).");
        }
    }

    private static void ValidateCustomerInput(string name, string email, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessRuleException("Az ügyfél neve nem lehet üres.");
        }

        string trimmedEmail = email?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmedEmail))
        {
            throw new BusinessRuleException("Az e-mail-cím nem lehet üres.");
        }

        if (!trimmedEmail.Contains('@') || trimmedEmail.StartsWith('@') || trimmedEmail.EndsWith('@'))
        {
            throw new BusinessRuleException(
                "Az e-mail-címnek tartalmaznia kell legalább egy '@' karaktert, és az nem lehet az első vagy az utolsó karakter.");
        }

        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            throw new BusinessRuleException("A telefonszám nem lehet üres.");
        }
    }
}
