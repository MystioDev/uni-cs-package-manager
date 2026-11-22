# Customer Management (`1. Ügyfelek kezelése`)

Documentation for the customer management feature implementing **Section 3** of the [assignment specification](../specification/md-format/01_beadando_specifikacio.md#3-ügyfelek-kezelése).

## Architecture & Responsibilities

| Component | File | Role |
| --- | --- | --- |
| Console Submenu | `UI/CustomerMenu.cs` | Submenu loop, prompting user inputs, displaying results and `BusinessRuleException` messages |
| Console Helpers | `UI/ConsoleHelper.cs` | Shared menu runner (`RunMenu`, `MenuOption`), input readers (`ReadString`, `ReadInt`), and package list formatting (`PrintPackages`) |
| Business & Persistence Service | `Services/CustomerService.cs` | Validation, normalization, and EF Core queries/mutations against `AppDbContext` |
| Domain Entity | `Models/Customer.cs` | `Customer` entity (`Id`, `Name`, `Email`, `PhoneNumber`, `SentPackages`, `ReceivedPackages`) |

## Supported Operations

1. **Új ügyfél rögzítése** (`CustomerService.CreateCustomer`)
   - Trims inputs and validates all required fields (`Name`, `Email`, `PhoneNumber`).
   - Persists the new `Customer` to SQLite and prints the generated `Id`.
2. **Összes ügyfél listázása** (`CustomerService.GetAllCustomers`)
   - Returns all customers ordered by `Id` using `AsNoTracking()`.
3. **Ügyfél részletes adatainak megjelenítése** (`CustomerService.GetCustomerDetails`)
   - Projects customer fields along with `SentPackageCount` and `ReceivedPackageCount` into a `CustomerDetails` record in a single EF Core LINQ query.
4. **Ügyfél adatainak módosítása** (`CustomerService.UpdateCustomer`)
   - Prompts for `Name`, `Email`, and `PhoneNumber` (pressing `Enter` keeps the existing field value).
   - Re-validates all values via the shared `ValidateCustomerInput` helper before saving.
5. **Ügyfél által feladott csomagok megjelenítése** (`CustomerService.GetSentPackages`)
   - Verifies customer existence and returns `Packages` where `SenderId == customerId`, ordered by `CreatedAt` descending.
6. **Ügyfélnek címzett csomagok megjelenítése** (`CustomerService.GetReceivedPackages`)
   - Verifies customer existence and returns `Packages` where `RecipientId == customerId`, ordered by `CreatedAt` descending.

## Validation & Error Handling

- **Input validation (UI layer)**:
  - Invalid submenu choices display `"Érvénytelen választás."` and re-prompt.
  - Non-integer ID inputs are rejected by `ConsoleHelper.ReadInt` and re-prompted without crashing.
  - EOF (`Console.ReadLine() == null`) exits cleanly.
- **Business rules (`CustomerService` → `BusinessRuleException`)**:
  - `Name`, `Email`, and `PhoneNumber` cannot be empty or whitespace.
  - `Email` must contain `@`, and `@` cannot be the first or last character.
  - Requesting or updating a non-existent customer `Id` throws `BusinessRuleException`.
- Customer deletion is intentionally omitted per specification (customers may be referenced by historical packages).
