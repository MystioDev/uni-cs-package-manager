using uni_cs_package_manager.Models;
using uni_cs_package_manager.Models.Enums;

namespace uni_cs_package_manager.Data;

public static class DatabaseSeeder
{
    public static void SeedIfEmpty(AppDbContext context)
    {
        if (context.Customers.Any() || context.Packages.Any())
        {
            return;
        }

        var anna = new Customer
        {
            Name = "Kovács Anna",
            Email = "kovacs.anna@example.com",
            PhoneNumber = "+36 30 111 2233"
        };
        var peter = new Customer
        {
            Name = "Nagy Péter",
            Email = "nagy.peter@example.com",
            PhoneNumber = "+36 20 222 3344"
        };
        var eszter = new Customer
        {
            Name = "Szabó Eszter",
            Email = "szabo.eszter@example.com",
            PhoneNumber = "+36 70 333 4455"
        };
        var gabor = new Customer
        {
            Name = "Tóth Gábor",
            Email = "toth.gabor@example.com",
            PhoneNumber = "+36 30 444 5566"
        };
        var julia = new Customer
        {
            Name = "Varga Júlia",
            Email = "varga.julia@example.com",
            PhoneNumber = "+36 20 555 6677"
        };
        var bence = new Customer
        {
            Name = "Horváth Bence",
            Email = "horvath.bence@example.com",
            PhoneNumber = "+36 70 666 7788"
        };

        context.Customers.AddRange(anna, peter, eszter, gabor, julia, bence);
        context.SaveChanges();

        var packages = new Package[]
        {
            // Specification §7 example: Fragile High, "Állítva szállítandó", Kovács Anna -> Nagy Péter, Delivered after 1 failure
            CreateFragile(
                "PKG-2026-00001", anna.Id, peter.Id,
                new DeliveryAddress { PostalCode = "1111", City = "Budapest", StreetName = "Műegyetem", StreetType = "rakpart", HouseNumber = "3", AdditionalInfo = "K épület" },
                4.5, FragilityLevel.High, "Állítva szállítandó",
                new DateTime(2026, 10, 3, 8, 14, 0),
                PackageStatus.Delivered,
                [
                    Entry(PackageStatus.Registered, new DateTime(2026, 10, 3, 8, 14, 0)),
                    Entry(PackageStatus.Accepted, new DateTime(2026, 10, 3, 12, 37, 0)),
                    Entry(PackageStatus.AtDepot, new DateTime(2026, 10, 3, 18, 22, 0)),
                    Entry(PackageStatus.OutForDelivery, new DateTime(2026, 10, 4, 7, 51, 0)),
                    Entry(PackageStatus.DeliveryFailed, new DateTime(2026, 10, 4, 10, 16, 0), DeliveryFailureReason.RecipientNotAvailable),
                    Entry(PackageStatus.OutForDelivery, new DateTime(2026, 10, 5, 8, 3, 0)),
                    Entry(PackageStatus.Delivered, new DateTime(2026, 10, 5, 9, 44, 0))
                ]),

            // Specification §5.3 example: Refrigerated +2 °C .. +8 °C, active OutForDelivery
            CreateRefrigerated(
                "PKG-2026-00002", anna.Id, eszter.Id,
                new DeliveryAddress { PostalCode = "6720", City = "Szeged", StreetName = "Dugonics", StreetType = "tér", HouseNumber = "13" },
                12.0, 2.0, 8.0,
                new DateTime(2026, 11, 15, 9, 0, 0),
                PackageStatus.OutForDelivery,
                [
                    Entry(PackageStatus.Registered, new DateTime(2026, 11, 15, 9, 0, 0)),
                    Entry(PackageStatus.Accepted, new DateTime(2026, 11, 15, 14, 20, 0)),
                    Entry(PackageStatus.AtDepot, new DateTime(2026, 11, 16, 6, 30, 0)),
                    Entry(PackageStatus.OutForDelivery, new DateTime(2026, 11, 17, 8, 15, 0))
                ]),

            // Normal, Registered (Kovács Anna 3rd package -> Top 5 #1)
            CreateNormal(
                "PKG-2026-00003", anna.Id, gabor.Id,
                new DeliveryAddress { PostalCode = "4024", City = "Debrecen", StreetName = "Piac", StreetType = "utca", HouseNumber = "20", AdditionalInfo = "2. emelet" },
                8.2,
                new DateTime(2026, 11, 18, 8, 30, 0),
                PackageStatus.Registered,
                [
                    Entry(PackageStatus.Registered, new DateTime(2026, 11, 18, 8, 30, 0))
                ]),

            // Fragile, active DeliveryFailed (2 attempts -> still retryable or returnable)
            CreateFragile(
                "PKG-2026-00004", peter.Id, julia.Id,
                new DeliveryAddress { PostalCode = "9021", City = "Győr", StreetName = "Baross Gábor", StreetType = "út", HouseNumber = "15" },
                2.8, FragilityLevel.Medium, "Üvegáru, ütéstől óvandó",
                new DateTime(2026, 11, 12, 10, 0, 0),
                PackageStatus.DeliveryFailed,
                [
                    Entry(PackageStatus.Registered, new DateTime(2026, 11, 12, 10, 0, 0)),
                    Entry(PackageStatus.Accepted, new DateTime(2026, 11, 12, 15, 10, 0)),
                    Entry(PackageStatus.AtDepot, new DateTime(2026, 11, 13, 7, 45, 0)),
                    Entry(PackageStatus.OutForDelivery, new DateTime(2026, 11, 14, 8, 20, 0)),
                    Entry(PackageStatus.DeliveryFailed, new DateTime(2026, 11, 14, 13, 5, 0), DeliveryFailureReason.RecipientNotAvailable, "Nem vette fel a telefont"),
                    Entry(PackageStatus.OutForDelivery, new DateTime(2026, 11, 16, 8, 0, 0)),
                    Entry(PackageStatus.DeliveryFailed, new DateTime(2026, 11, 16, 11, 40, 0), DeliveryFailureReason.AddressNotFound, "Kapucsengő nem működött")
                ]),

            // Normal, AtDepot
            CreateNormal(
                "PKG-2026-00005", peter.Id, bence.Id,
                new DeliveryAddress { PostalCode = "7621", City = "Pécs", StreetName = "Király", StreetType = "utca", HouseNumber = "12" },
                18.5,
                new DateTime(2026, 11, 14, 11, 25, 0),
                PackageStatus.AtDepot,
                [
                    Entry(PackageStatus.Registered, new DateTime(2026, 11, 14, 11, 25, 0)),
                    Entry(PackageStatus.Accepted, new DateTime(2026, 11, 14, 16, 0, 0)),
                    Entry(PackageStatus.AtDepot, new DateTime(2026, 11, 15, 5, 50, 0))
                ]),

            // Refrigerated, Returned after 3 failed deliveries (covers all 3 failure reasons + max 3 cap)
            CreateRefrigerated(
                "PKG-2026-00006", eszter.Id, anna.Id,
                new DeliveryAddress { PostalCode = "1051", City = "Budapest", StreetName = "Zoltán", StreetType = "utca", HouseNumber = "10" },
                15.0, -18.0, -12.0,
                new DateTime(2026, 10, 20, 9, 10, 0),
                PackageStatus.Returned,
                [
                    Entry(PackageStatus.Registered, new DateTime(2026, 10, 20, 9, 10, 0)),
                    Entry(PackageStatus.Accepted, new DateTime(2026, 10, 20, 13, 30, 0)),
                    Entry(PackageStatus.AtDepot, new DateTime(2026, 10, 21, 6, 15, 0)),
                    Entry(PackageStatus.OutForDelivery, new DateTime(2026, 10, 21, 8, 45, 0)),
                    Entry(PackageStatus.DeliveryFailed, new DateTime(2026, 10, 21, 12, 10, 0), DeliveryFailureReason.RecipientNotAvailable),
                    Entry(PackageStatus.OutForDelivery, new DateTime(2026, 10, 22, 8, 30, 0)),
                    Entry(PackageStatus.DeliveryFailed, new DateTime(2026, 10, 22, 11, 50, 0), DeliveryFailureReason.AddressNotFound),
                    Entry(PackageStatus.OutForDelivery, new DateTime(2026, 10, 23, 8, 15, 0)),
                    Entry(PackageStatus.DeliveryFailed, new DateTime(2026, 10, 23, 10, 40, 0), DeliveryFailureReason.RecipientRefused, "A címzett nem vette át"),
                    Entry(PackageStatus.Returning, new DateTime(2026, 10, 24, 9, 0, 0)),
                    Entry(PackageStatus.Returned, new DateTime(2026, 10, 25, 15, 20, 0))
                ]),

            // Fragile, active Accepted
            CreateFragile(
                "PKG-2026-00007", eszter.Id, peter.Id,
                new DeliveryAddress { PostalCode = "3525", City = "Miskolc", StreetName = "Széchenyi István", StreetType = "út", HouseNumber = "42" },
                9.5, FragilityLevel.Low, "Felső oldal felfelé",
                new DateTime(2026, 11, 16, 13, 45, 0),
                PackageStatus.Accepted,
                [
                    Entry(PackageStatus.Registered, new DateTime(2026, 11, 16, 13, 45, 0)),
                    Entry(PackageStatus.Accepted, new DateTime(2026, 11, 17, 9, 20, 0))
                ]),

            // Normal, Returning (after RecipientRefused)
            CreateNormal(
                "PKG-2026-00008", gabor.Id, eszter.Id,
                new DeliveryAddress { PostalCode = "6000", City = "Kecskemét", StreetName = "Kossuth", StreetType = "tér", HouseNumber = "1" },
                25.0,
                new DateTime(2026, 11, 10, 11, 0, 0),
                PackageStatus.Returning,
                [
                    Entry(PackageStatus.Registered, new DateTime(2026, 11, 10, 11, 0, 0)),
                    Entry(PackageStatus.Accepted, new DateTime(2026, 11, 10, 16, 40, 0)),
                    Entry(PackageStatus.AtDepot, new DateTime(2026, 11, 11, 7, 10, 0)),
                    Entry(PackageStatus.OutForDelivery, new DateTime(2026, 11, 12, 8, 50, 0)),
                    Entry(PackageStatus.DeliveryFailed, new DateTime(2026, 11, 12, 14, 15, 0), DeliveryFailureReason.RecipientRefused),
                    Entry(PackageStatus.Returning, new DateTime(2026, 11, 13, 10, 30, 0))
                ]),

            // Refrigerated, active Registered
            CreateRefrigerated(
                "PKG-2026-00009", julia.Id, anna.Id,
                new DeliveryAddress { PostalCode = "8000", City = "Székesfehérvár", StreetName = "Fő", StreetType = "utca", HouseNumber = "8" },
                6.4, 4.0, 10.0,
                new DateTime(2026, 11, 17, 16, 10, 0),
                PackageStatus.Registered,
                [
                    Entry(PackageStatus.Registered, new DateTime(2026, 11, 17, 16, 10, 0))
                ]),

            // Normal, Delivered (Horváth Bence lightest 1-package sender -> 6th place, excluded from Top 5)
            CreateNormal(
                "PKG-2026-00010", bence.Id, gabor.Id,
                new DeliveryAddress { PostalCode = "9400", City = "Sopron", StreetName = "Várkerület", StreetType = "utca", HouseNumber = "22" },
                1.5,
                new DateTime(2026, 11, 1, 9, 30, 0),
                PackageStatus.Delivered,
                [
                    Entry(PackageStatus.Registered, new DateTime(2026, 11, 1, 9, 30, 0)),
                    Entry(PackageStatus.Accepted, new DateTime(2026, 11, 1, 14, 0, 0)),
                    Entry(PackageStatus.AtDepot, new DateTime(2026, 11, 2, 6, 45, 0)),
                    Entry(PackageStatus.OutForDelivery, new DateTime(2026, 11, 3, 8, 10, 0)),
                    Entry(PackageStatus.Delivered, new DateTime(2026, 11, 3, 11, 25, 0))
                ])
        };

        context.Packages.AddRange(packages);
        context.SaveChanges();
    }

    private static NormalPackage CreateNormal(
        string trackingNumber,
        int senderId,
        int recipientId,
        DeliveryAddress address,
        double weightKg,
        DateTime createdAt,
        PackageStatus status,
        TrackingEntry[] history) =>
        new()
        {
            TrackingNumber = trackingNumber,
            SenderId = senderId,
            RecipientId = recipientId,
            DeliveryAddress = address,
            WeightKg = weightKg,
            CreatedAt = createdAt,
            Status = status,
            TrackingHistory = history.ToList()
        };

    private static FragilePackage CreateFragile(
        string trackingNumber,
        int senderId,
        int recipientId,
        DeliveryAddress address,
        double weightKg,
        FragilityLevel fragilityLevel,
        string instructions,
        DateTime createdAt,
        PackageStatus status,
        TrackingEntry[] history) =>
        new()
        {
            TrackingNumber = trackingNumber,
            SenderId = senderId,
            RecipientId = recipientId,
            DeliveryAddress = address,
            WeightKg = weightKg,
            FragilityLevel = fragilityLevel,
            HandlingInstructions = instructions,
            CreatedAt = createdAt,
            Status = status,
            TrackingHistory = history.ToList()
        };

    private static RefrigeratedPackage CreateRefrigerated(
        string trackingNumber,
        int senderId,
        int recipientId,
        DeliveryAddress address,
        double weightKg,
        double minTemp,
        double maxTemp,
        DateTime createdAt,
        PackageStatus status,
        TrackingEntry[] history) =>
        new()
        {
            TrackingNumber = trackingNumber,
            SenderId = senderId,
            RecipientId = recipientId,
            DeliveryAddress = address,
            WeightKg = weightKg,
            MinTemperatureCelsius = minTemp,
            MaxTemperatureCelsius = maxTemp,
            CreatedAt = createdAt,
            Status = status,
            TrackingHistory = history.ToList()
        };

    private static TrackingEntry Entry(
        PackageStatus status,
        DateTime timestamp,
        DeliveryFailureReason? failureReason = null,
        string? note = null) =>
        new()
        {
            Status = status,
            Timestamp = timestamp,
            FailureReason = failureReason,
            Note = note
        };
}
