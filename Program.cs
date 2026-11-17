using uni_cs_package_manager.Data;
using uni_cs_package_manager.Services;
using uni_cs_package_manager.UI;

namespace uni_cs_package_manager;

internal class Program
{
    static void Main(string[] args)
    {
        DatabaseInitializer.Initialize();

        using var dbContext = new AppDbContext();
        var customerService = new CustomerService(dbContext);
        var packageService = new PackageService(dbContext);
        var searchService = new SearchService(dbContext);
        var reportService = new ReportService(dbContext);

        var customerMenu = new CustomerMenu(customerService);
        var packageMenu = new PackageMenu(customerService, packageService);
        var searchMenu = new SearchMenu(customerService, searchService);

        ConsoleHelper.RunMenu(
            "Csomagküldő szolgáltatás kezelő rendszere",
            [
                new MenuOption("1", "Ügyfelek kezelése", customerMenu.Show),
                new MenuOption("2", "Új csomag feladása", packageMenu.DispatchNewPackage),
                new MenuOption("3", "Csomag feldolgozása", packageMenu.ProcessPackage),
                new MenuOption("4", "Csomag nyomkövetése", packageMenu.TrackPackage),
                new MenuOption("5", "Csomagok keresése", searchMenu.Show),
                new MenuOption("6", "Riportok", () => ShowNotImplemented())
            ],
            exitLabel: "Kilépés");
    }

    private static void ShowNotImplemented()
    {
        // TODO: Itt hívd meg a későbbi funkciókért felelős saját komponenseket.
        Console.WriteLine("Ez a funkció még nincs megvalósítva.");
    }
}
