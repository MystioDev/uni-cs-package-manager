# Teljes kódbázis-útmutató (Codebase Walkthrough)

> **Language / Nyelv:** Magyar | [English](./codebase-walkthrough.md)

Fájlról fájlra és metódusról metódusra haladó, részletes áttekintés arról, hogyan működik a **uni-cs-package-manager** (*Csomagküldő szolgáltatás kezelő rendszere*) az indítástól minden egyes menüponton, üzleti szabályon, LINQ-lekérdezésen és SQLite-adatbázisműveleten keresztül.

---

## 1. Magas szintű felépítés és adatfolyam

Az alkalmazás egyértelműen elkülöníti a **konzolos felhasználói felületet (`UI/`)**, az **üzleti logikát és lekérdezéseket (`Services/`)**, a **domainentitásokat (`Models/`)**, a **keresztmetszeti segédeszközöket (`Exceptions/`, `Extensions/`)**, valamint az **EF Core adatbázis-kezelést (`Data/`)**:

```mermaid
flowchart LR
    Program["Program.cs (Indítás és összerendelés)"] --> DBInit["DatabaseInitializer + DatabaseSeeder"]
    Program --> Helper["ConsoleHelper (Menük és I/O)"]
    Helper --> Menus["UI menük (Customer, Package, Search, Report)"]
    Menus -->|"Meghívja és elkapja a BusinessRuleException-t"| Services["Szolgáltatások (Customer, Package, Search, Report)"]
    Services -->|"LINQ és Change Tracking"| DbContext["AppDbContext (EF Core)"]
    DbContext -->|"Migrációk és SQL"| SQLite[("packages.db (SQLite)")]
```

**Tervezési alapelv**:
- **Bemeneti validáció** (egész szám-e, tizedes tört-e, érvényes dátum-e, létező menüpont-e) az `UI/` rétegben (`ConsoleHelper` és a menük) történik, így a hibás billentyűzetes bevitel kivétel dobása és adatbázis-hívás nélkül újrakérdezésre kerül.
- **Üzleti szabályok ellenőrzése** (tömeghatárok, e-mail `@` szabály, `feladó != címzett`, engedélyezett állapotátmenetek, maximum 3 kézbesítési kísérlet, `kezdő dátum <= záró dátum`) a `Services/` rétegben történik, és `BusinessRuleException` kivételt dob, amelyet a UI tisztán elkap és megjelenít a program leállása nélkül.

---

## 2. Belépési pont (`Program.cs`)

A [`Program.Main`](../Program.cs) négy lépésben indítja el és köti össze a teljes rendszert:

1. **Adatbázis inicializálása**: Meghívja a `DatabaseInitializer.Initialize()` metódust, amely lefuttatja az EF Core migrációkat és üres adatbázis esetén feltölti a specifikáció szerinti tesztadatokat.
2. **DbContext és szolgáltatások példányosítása**: Létrehoz egy `using var dbContext = new AppDbContext()` példányt, majd átadja a `CustomerService`, `PackageService`, `SearchService` és `ReportService` osztályoknak.
3. **Menüosztályok példányosítása**: Létrehozza a `CustomerMenu`, `PackageMenu`, `SearchMenu` és `ReportMenu` objektumokat a szükséges szolgáltatásokkal.
4. **Főmenü ciklus**: Meghívja a `ConsoleHelper.RunMenu("Csomagküldő szolgáltatás kezelő rendszere", [...], exitLabel: "Kilépés")` függvényt, amely az `"1"`–`"6"` gombokat a funkciókhoz, a `"0"`-t pedig a kilépéshez rendeli.

---

## 3. Domainmodell (`Models/` és `Models/Enums/`)

### 3.1. Felsorolási típusok (`Models/Enums/`)

| Fájl | Értékek | Szerep |
| --- | --- | --- |
| `PackageStatus.cs` | `Registered (0)`, `Accepted (1)`, `AtDepot (2)`, `OutForDelivery (3)`, `DeliveryFailed (4)`, `Delivered (5)`, `Returning (6)`, `Returned (7)` | A csomag aktuális állapotát és az egyes `TrackingEntry` bejegyzések állapotát tárolja. |
| `FragilityLevel.cs` | `Low (0)`, `Medium (1)`, `High (2)` | A `FragilePackage` kötelező törékenységi szintje. |
| `DeliveryFailureReason.cs` | `RecipientNotAvailable (0)`, `AddressNotFound (1)`, `RecipientRefused (2)` | A `DeliveryFailed` rögzítéséhez kötelező, rögzített sikertelenségi okok. |

### 3.2. Entitások és értékobjektumok (`Models/`)

- **`Customer.cs`**
  - Mezők: `Id`, `Name`, `Email`, `PhoneNumber`.
  - Navigációs kollekciók: `SentPackages` (az ügyfél által feladott csomagok) és `ReceivedPackages` (az ügyfélnek címzett csomagok).
- **`DeliveryAddress.cs`**
  - Mezők: `PostalCode`, `City`, `StreetName`, `StreetType`, `HouseNumber`, opcionális `AdditionalInfo`.
  - A `ToString()` metódus `"{PostalCode} {City}, {StreetName} {StreetType} {HouseNumber}"` formátumban, opcionális `" ({AdditionalInfo})"` kiegészítéssel jeleníti meg a címet.
  - **Owned entity**-ként közvetlenül a `Package`-hez tartozik (nem a `Customer`-hez), így az ügyfél későbbi adatváltozása nem módosítja a már feladott csomagok kézbesítési címét.
- **`Package.cs`** (`abstract`)
  - Minden csomagtípus közös tulajdonságai: `Id`, `TrackingNumber`, `SenderId` + `Sender`, `RecipientId` + `Recipient`, `DeliveryAddress`, `WeightKg` (`double`), `CreatedAt`, `Status` (alapértelmezetten `PackageStatus.Registered`), valamint a `TrackingHistory` kollekció.
  - Az `abstract string PackageTypeLabel { get; }` tulajdonság adja meg a magyar típusnevet (`"Normál"`, `"Törékeny"`, `"Hűtést igénylő"`).
  - A `virtual string? SpecialDetails => null;` polimorf tulajdonság a típusspecifikus adatok egységes szöveges megjelenítésére szolgál (csak getter, ezért az EF Core nem képezi le oszlopként).
- **`NormalPackage.cs`** (`: Package`)
  - `MaxWeightKg = 30.0` és `PackageTypeLabel => "Normál"`. Nem tartalmaz extra mezőket (`SpecialDetails` marad `null`).
- **`FragilePackage.cs`** (`: Package`)
  - `MaxWeightKg = 10.0`, `FragilityLevel`, `HandlingInstructions`, `PackageTypeLabel => "Törékeny"`, valamint felüldefiniálja a `SpecialDetails` tulajdonságot (`"Törékenység: ... | Kezelési utasítás: ..."`).
- **`RefrigeratedPackage.cs`** (`: Package`)
  - `MaxWeightKg = 20.0`, `MinAllowedTemperatureCelsius = -30.0`, `MaxAllowedTemperatureCelsius = 20.0`, `MinTemperatureCelsius`, `MaxTemperatureCelsius`, `PackageTypeLabel => "Hűtést igénylő"`, valamint felüldefiniálja a `SpecialDetails` tulajdonságot (`"Tárolási hőmérséklet: ... °C .. ... °C"`).
  - A `WeightKg` és a hőmérsékleti mezők `double` (SQLite `REAL`) típusúak, hogy az EF Core közvetlenül SQL-re tudja fordítani a `Sum`, `Average` és `OrderBy` műveleteket (amit az SQLite `decimal` → `TEXT` esetén nem tudna megtenni).
- **`TrackingEntry.cs`**
  - Egyetlen időrendi állapotváltozást ír le: `Id`, `PackageId` + `Package`, `Status`, `Timestamp`, opcionális `Note`, opcionális `FailureReason`.

---

## 4. Kivételkezelés és bővítőmetódusok (`Exceptions/`, `Extensions/`)

- **`Exceptions/BusinessRuleException.cs`**
  - Saját `Exception` leszármazott, amelyet a `Services/` réteg dob üzleti szabály megsértésekor (pl. hibás e-mail, `feladó == címzett`, túl nagy tömeg, tiltott állapotváltás vagy `kezdő dátum > záró dátum`).
- **`Extensions/PackageStatusExtensions.cs`**
  - `IsTerminal(this PackageStatus status)`: `true`-t ad vissza a `Delivered` és `Returned` végállapotokra, így a végállapot-ellenőrzés egyetlen helyen történik.
  - `ToHungarianLabel(this PackageStatus status)`: Az enum értékekhez magyar megnevezést ad (`"Feladva"`, `"Átvéve"`, stb.).
- **`Extensions/DeliveryFailureReasonExtensions.cs`**
  - `ToHungarianLabel(this DeliveryFailureReason reason)`: Magyar szöveget ad a három sikertelenségi okhoz (`"A címzett nem volt elérhető"`, `"A cím nem volt megtalálható"`, `"A címzett megtagadta az átvételt"`).

---

## 5. Adatbázis-réteg, migrációk és tesztadatok (`Data/`)

### 5.1. `AppDbContext.cs`
- Tartalmazza a `DbSet<Customer>`, `DbSet<Package>`, `DbSet<NormalPackage>`, `DbSet<FragilePackage>`, `DbSet<RefrigeratedPackage>` és `DbSet<TrackingEntry>` tulajdonságokat.
- `OnConfiguring`: Alapértelmezettként a `"Data Source=packages.db"` SQLite kapcsolatot állítja be.
- `OnModelCreating` (Fluent API):
  - **`Customer`**: `Id` elsődleges kulcs, kötelező `Name` (`200`), `Email` (`255`), `PhoneNumber` (`50`).
  - **`Package`**:
    - `Id` elsődleges kulcs, kötelező `TrackingNumber` (`32`), **egyedi index** `HasIndex(p => p.TrackingNumber).IsUnique()` (`IX_Packages_TrackingNumber`) az adatbázis-szintű egyediséghez.
    - **TPH (Table-Per-Hierarchy) öröklés**: A `HasDiscriminator<string>("PackageType")` egyetlen `Packages` táblába képezi le a három típust `"Normal"`, `"Fragile"` és `"Refrigerated"` megkülönböztető értékkel.
    - **Owned cím**: Az `OwnsOne(p => p.DeliveryAddress, ...)` közvetlenül a `Packages` tábla `DeliveryAddress_*` oszlopaiba menti a címet.
    - **Két külön `Customer` kapcsolat**: A `Sender` (`SenderId` → `SentPackages`) és a `Recipient` (`RecipientId` → `ReceivedPackages`) egyaránt `DeleteBehavior.Restrict` törlési szabállyal szerepel.
  - **`FragilePackage`**: A `HandlingInstructions` mező kötelező (`500`).
  - **`TrackingEntry`**: `Id` elsődleges kulcs, opcionális `Note` (`500`), külső kulcs `PackageId` → `Package.TrackingHistory` `DeleteBehavior.Cascade` viselkedéssel.

### 5.2. `Data/Migrations/`
- **`20261116155330_InitialCreate.cs`** (valamint a `.Designer.cs` és az `AppDbContextModelSnapshot.cs`): Az induló EF Core migráció, amely létrehozza a `Customers`, `Packages` és `TrackingEntries` táblákat, valamint az indexeket és idegen kulcsokat.

### 5.3. `DatabaseInitializer.cs` és `DatabaseSeeder.cs`
- **`DatabaseInitializer.Initialize()`**:
  1. Létrehoz egy ideiglenes `AppDbContext` példányt.
  2. Lefuttatja a `context.Database.Migrate()` hívást, amely létrehozza a `packages.db` fájlt és alkalmazza a migrációkat.
  3. Meghívja a `DatabaseSeeder.SeedIfEmpty(context)` metódust.
- **`DatabaseSeeder.SeedIfEmpty(AppDbContext context)`**:
  - Az `if (context.Customers.Any() || context.Packages.Any()) return;` ellenőrzés biztosítja, hogy meglévő vagy módosított adatbázist **soha** ne írjon felül és ne duplikáljon.
  - Üres adatbázis esetén feltölt **6 ügyfelet** (`Kovács Anna`, `Nagy Péter`, `Szabó Eszter`, `Tóth Gábor`, `Varga Júlia`, `Horváth Bence`) és **10 csomagot** (`PKG-2026-00001` – `PKG-2026-00010`):
    - Tartalmazza a specifikáció 7. fejezetében szereplő példát (`PKG-2026-00001`, `Kovács Anna` → `Nagy Péter`, `4,5 kg`, `High`, `"Állítva szállítandó"`, sikertelen kézbesítés után újra kézbesítve / `Delivered`).
    - Tartalmazza a 5.3. fejezet `+2 °C .. +8 °C` hűtött csomag példáját (`PKG-2026-00002`).
    - Lefedi mind a 8 `PackageStatus` állapotot, mind a 3 `DeliveryFailureReason` okot (köztük a 3 sikertelen kísérlet után `Returning` → `Returned` állapotba jutó `PKG-2026-00006` csomagot), 6 feladót az Öt legaktívabb feladó riport teszteléséhez, aktív vs. lezárt speciális csomagokat, valamint októberi és novemberi feladási dátumokat.

---

## 6. Szolgáltatási réteg (`Services/`)

### 6.1. `CustomerService.cs`
Az ügyfélkezelési műveleteket valósítja meg (törlés nélkül, a 3. fejezet szerint):

- **`CreateCustomer(name, email, phoneNumber)`**: A `ValidateAndNormalize` segítségével ellenőrzi és levágja a szóközöket, elmenti az új `Customer` rekordot, majd visszaadja a generált `Id`-val.
- **`GetAllCustomers()`**: Az összes ügyfelet `Id` szerint növekvő sorrendben adja vissza (`AsNoTracking`).
- **`GetCustomerById(id)`**: Betölti az ügyfelet, vagy nem létező azonosító esetén `BusinessRuleException`-t dob.
- **`GetCustomerDetails(id)`**: Egyetlen EF Core LINQ `.Select(c => new CustomerDetails(...))` projekcióval kéri le az adatokat és a `SentPackageCount` / `ReceivedPackageCount` darabszámokat.
- **`UpdateCustomer(id, name, email, phoneNumber)`**: Betölti a követett entitást, újravalidálja a mezőket a `ValidateAndNormalize` metódussal, majd ment.
- **`GetSentPackages(customerId)` / `GetReceivedPackages(customerId)`**: Ellenőrzi az ügyfél létezését (`EnsureCustomerExists`), betölti a `Sender` és `Recipient` adatokat, és `CreatedAt` szerint csökkenő sorrendben adja vissza a csomagokat.
- **`ValidateAndNormalize`**: Ellenőrzi, hogy a `Name`, `Email` és `PhoneNumber` nem üres, illetve az `Email` tartalmaz `@` jelet, és az nem az első vagy az utolsó karakter.

### 6.2. `PackageService.cs`
Kezeli a csomagfeladást, a nyomkövetési azonosító generálását, az állapotgépet és a kézbesítési kísérleteket:

- **Állapotgép (`AllowedTransitions`)**: `Dictionary<PackageStatus, PackageStatus[]>` tábla, amely állapotról állapotra rögzíti a szabályos továbblépéseket (`Registered` → `Accepted` → `AtDepot` → `OutForDelivery` → `Delivered`/`DeliveryFailed` → `OutForDelivery`/`Returning` → `Returned`).
- **`GetAllPackages()`**: Az összes csomagot lekérdezi feladóval és címzettel, a legfrissebb feladással elöl.
- **`GetPackageWithTrackingHistory` és `GetPackageForProcessing`**: Mindkettő a `LoadPackageWithHistory(trackingNumber, trackChanges)` belső metódust hívja, amely nagybetűsíti és trimmeli a nyomkövetési azonosítót, betölti a `Sender`, `Recipient` és időrendbe rendezett `TrackingHistory` adatokat, vagy `BusinessRuleException`-t dob.
- **`GetFailedDeliveryCount(Package)`**: LINQ segítségével számolja meg a `DeliveryFailed` bejegyzéseket (`package.TrackingHistory.Count(e => e.Status == PackageStatus.DeliveryFailed)`), külön számláló oszlop nélkül.
- **`GetAvailableNextStatuses(Package)`**: Végállapot esetén üres listát ad; ha az aktuális állapot `DeliveryFailed` és a sikertelen kísérletek száma eléri a `MaxDeliveryAttempts = 3` értéket, kiszűri az `OutForDelivery` lehetőséget, így csak a `Returning` marad.
- **`TransitionStatus` és `RecordFailedDelivery` → `ExecuteTransition`**:
  - Üzleti szinten ellenőrzi a végállapot-tiltást, az `AllowedTransitions` szabályt, `DeliveryFailed` esetén a kötelező `DeliveryFailureReason` értéket, valamint a 3 sikertelen kísérlet feletti újrakezdeményezés tiltását.
  - Egyetlen tranzakcióként (`SaveChanges()`) állítja be a `package.Status` értéket és fűzi hozzá az új `TrackingEntry` bejegyzést.
- **`ValidateParticipants(senderId, recipientId)`**: Tiltja, hogy a feladó és a címzett azonos legyen, és ellenőrzi mindkét ügyfél létezését.
- **`CreateNormalPackage`, `CreateFragilePackage`, `CreateRefrigeratedPackage` → `RegisterPackage<TPackage>`**:
  - Ellenőrzi a típusspecifikus adatokat (`FragilityLevel` + nem üres `HandlingInstructions`, vagy `[-30, +20] °C` közötti, `min < max` hőmérsékleti tartomány).
  - A `RegisterPackage` ellenőrzi a résztvevőket, normalizálja és lemásolja a `DeliveryAddress`-t, ellenőrzi a tömeget (`0 < WeightKg <= maxWeightKg`: `30` / `10` / `20`), legenerálja a következő egyedi `PKG-ÉÉÉÉ-XXXXX` azonosítót (`GenerateUniqueTrackingNumber`), beállítja a `Registered` állapotot, létrehozza az első `TrackingEntry`-t, és elmenti.

### 6.3. `SearchService.cs`
A specifikáció 9. fejezetében előírt hat keresést valósítja meg EF Core és LINQ segítségével (`AsNoTracking()`, `Sender` és `Recipient` betöltéssel):

- **`FindByTrackingNumber`**: Normalizált nyomkövetési azonosító alapján ad vissza `Package?` találatot (vagy `null`-t, ha nem található).
- **`SearchBySender` / `SearchByRecipient`**: Ellenőrzi az ügyfél létezését, majd `CreatedAt` szerint csökkenő sorrendben listázza a csomagokat.
- **`SearchByStatus`**: Érvényesíti a `PackageStatus` enumot, majd az adott állapotú csomagokat adja vissza.
- **`SearchByPackageType<TPackage>()`**: Az EF Core TPH öröklésre építő `.OfType<TPackage>()` (`NormalPackage`, `FragilePackage`, `RefrigeratedPackage`) lekérdezést használja, `CreatedAt` szerint csökkenő sorrendben.
- **`SearchByDateRange(startDate, endDate)`**: Ellenőrzi, hogy `startDate.Date <= endDate.Date` (különben `BusinessRuleException`-t dob), szűri a `[from, endDate.Date.AddDays(1))` intervallumot (így a záró nap teljes egésze benne van), és `CreatedAt` szerint **növekvő** sorrendben adja vissza a találatokat.

### 6.4. `ReportService.cs`
A specifikáció 10. fejezetében szereplő hat SQLite-alapú EF Core / LINQ riportot valósítja meg:

- **`GetPackageCountsByStatus()`** (10.1): `GroupBy(p => p.Status)` és `Count()` az SQLite-ban, csomagszám szerint csökkenő sorrendben. *(Az anonim projekció + `OrderByDescending` utáni `.AsEnumerable().Select(...)` biztosítja, hogy az EF Core SQLite közvetlenül SQL `ORDER BY COUNT(*)` utasításra fordítsa a lekérdezést.)*
- **`GetPackageTypeStatistics()`** (10.2): Az `EF.Property<string>(p, "PackageType")` diszkriminátor alapján aggregál darabszámot, össztömeget (`Sum`) és átlagtömeget (`Average`) SQLite-ban, majd biztosítja, hogy mindhárom típus megjelenjen (üres típusnál `0` értékekkel), darabszám szerint csökkenő sorrendben.
- **`GetTopActiveSenders(count = 5)`** (10.3): `{ p.SenderId, p.Sender.Name }` szerinti csoportosítással és `Take(5)` korláttal adja vissza az 5 legtöbb csomagot feladó ügyfelet.
- **`GetDeliveryFailureReasonStats()`** (10.4): A `TrackingEntries` táblából aggregálja a `DeliveryFailed` bejegyzések `FailureReason` értékeit SQLite-ban, és mindhárom enum értéket megjeleníti gyakoriság szerint csökkenő sorrendben.
- **`GetPeriodDispatchReport(startDate, endDate)`** (10.5): Ellenőrzi a dátumtartományt, SQLite-ban kiszámolja a darabszámot, össztömeget és átlagtömeget (`GroupBy(_ => 1)`), majd visszaadja az időszak csomagjait `CreatedAt` szerint növekvő sorrendben.
- **`GetActiveSpecialHandlingPackages()`** (10.6): SQLite-ban szűri a még nem `Delivered` és nem `Returned` állapotú `FragilePackage` és `RefrigeratedPackage` csomagokat, `CreatedAt` szerint növekvő sorrendben.

---

## 7. Konzolos felhasználói felület (`UI/`)

### 7.1. `ConsoleHelper.cs`
Összefogja a menükezelést, a biztonságos adatbekérést és a megjelenítést:

- **`RunMenu`**: Megjeleníti a számozott menüpontokat és a `"0. {exitLabel}"` kilépést, `EOF` (`null`) esetén tisztán kilép, hibás választásnál figyelmeztet és újrakérdez.
- **`TrySelectOption<T>` és `SelectOption`**: Közös számozott választóciklus a csomagtípus, törékenységi szint, következő állapot, sikertelenségi ok és keresési szűrők bekéréséhez (a `SelectOption` 1-alapú sorszámot vagy `null`-t ad vissza).
- **`SelectCustomerId` és `PrintCustomerList`**: Ügyféllistázás üreslista-kezeléssel és biztonságos `ReadInt` bekéréssel.
- **`ReadString`, `ReadInt`, `ReadDouble`, `ReadDate`**: Biztonságos beolvasók (`EOF` esetén `null`-t adnak vissza, hibás szám vagy dátum esetén figyelmeztetéssel újrakérdeznek; a `ReadDouble` a `.` és `,` tizedeselválasztót is elfogadja és tiltja a `NaN`/`Infinity` értékeket).
- **`PrintPackages` és `PrintPackageDetails`**: Egysoros csomaglistázás, valamint egységes részletes csomagnézet (opcionális címsorral, a `Package.SpecialDetails` polimorf megjelenítésével és opcionális, legrégebbi bejegyzéssel induló nyomkövetéssel).

### 7.2. Funkciómenük
- **`CustomerMenu.cs`** (`"1"`): Az ügyfélkezelés 6 művelete (rögzítés, listázás, részletek, módosítás üres Enter esetén a régi érték megtartásával, feladott csomagok, címzett csomagok).
- **`PackageMenu.cs`**:
  - `DispatchNewPackage()` (`"2"`): Legalább 2 ügyfél ellenőrzése, feladó/címzett kiválasztása és korai validációja, kézbesítési cím bekérése, csomagtípus választása a `SelectPackageType` segédfüggvénnyel, tömeg bekérése, majd létrehozás a `CreatePackageByChoice` segítségével (szükség esetén a törékeny/hűtött adatok bekérésével) és visszaigazolás.
  - `ProcessPackage()` (`"3"`): Csomaglistázás, csomag betöltése nyomkövetési azonosító alapján, csak az aktuális állapotból elérhető következő műveletek felajánlása, sikertelenség esetén fix ok kiválasztása, opcionális megjegyzés és állapotváltás.
  - `TrackPackage()` (`"4"`): Nyomkövetési azonosító bekérése, majd a teljes alapadat-, speciális adat- és időrendi nyomkövetési lista kiírása.
- **`SearchMenu.cs`** (`"5"`): A 6 keresési almenüpont futtatása a `SearchService` hívásával.
- **`ReportMenu.cs`** (`"6"`): A 6 riport almenüpont futtatása a `ReportService` hívásával.

---

## 8. Végponttól végpontig futási példák és beszámolói szempontok

1. **Törékeny csomag feladása (`2` → `PackageMenu.DispatchNewPackage`)**:
   - A `PackageMenu` ellenőrzi, hogy van legalább 2 ügyfél, és meghívja a `PackageService.ValidateParticipants`-ot.
   - A cím, típus (`Fragile`), tömeg, törékenységi szint és kezelési utasítás megadása után a `CreateFragilePackage` → `RegisterPackage` normalizálja és lemásolja a címet, ellenőrzi a `10 kg`-os határt, lekéri az év legnagyobb `PKG-ÉÉÉÉ-` sorszámát, létrehozza a következő egyedi azonosítót (pl. `PKG-2026-00011`), `Registered` állapotba állítja a csomagot, hozzáadja az első `TrackingEntry`-t, és elmenti az SQLite adatbázisba.
2. **Harmadik sikertelen kézbesítés (`3` → `PackageMenu.ProcessPackage`)**:
   - A `PackageService.RecordFailedDelivery` ellenőrzi, hogy `Status == OutForDelivery`, az ok érvényes `DeliveryFailureReason`, és a korábbi hibák száma `< 3`.
   - Rögzíti a 3. `DeliveryFailed` bejegyzést. A következő feldolgozásnál a `GetAvailableNextStatuses` látja, hogy `GetFailedDeliveryCount(package) >= 3`, ezért eltávolítja az `OutForDelivery` opciót, így a csomag már csak `Returning` állapotba tehető.
3. **Követelményváltozás hatása (szóbeli beszámolóhoz)**:
   - *Tömeghatár vagy hőmérsékleti határ módosítása*: Elég az adott modellkonstanst (`FragilePackage.MaxWeightKg`, stb.) módosítani; a UI feliratok és a `PackageService` validációja automatikusan követik.
   - *Új állapot vagy átmenet felvétele*: A `PackageService.AllowedTransitions` szótár, a `PackageStatusExtensions.ToHungarianLabel` és a `PackageMenu.GetActionLabel` módosítása szükséges.
   - *Új riport hozzáadása*: Új LINQ-lekérdezés a `ReportService`-ben és egy új `MenuOption` a `ReportMenu`-ben.
