# Szóbeli beszámoló – Prezentálási terv és szövegkönyv

Ez a dokumentum a **Csomagküldő szolgáltatás kezelő rendszere** beadandó szóbeli beszámolójához készült. Összefogja a specifikációk beszámolóra vonatkozó elvárásait, az oktatói értékelés (*technikai szint: 5 / Jeles*) kiemelt kéréseit, egy időzített bemutatási tervet, valamint egy élőszóban is elmondható szövegkönyvet és kérdés–válasz gyűjteményt.

---

## 1. Specifikációs háttér és az oktatói értékelés fókusza

### Specifikációs követelmények a beszámolón
A repóban található specifikációs dokumentumok ([`01_beadando_specifikacio.md`](../specification/md-format/01_beadando_specifikacio.md), [`02_ertekelhetoseg_minimumfeltetelei.md`](../specification/md-format/02_ertekelhetoseg_minimumfeltetelei.md), [`03_ertekelesi_rendszer.md`](../specification/md-format/03_ertekelesi_rendszer.md)) szerint a szóbeli beszámolón (helyszíni kötelező kódmódosítás nélkül) az alábbiakra kell képesnek lenni:

- bemutatni a program felépítését és felelősségi határait;
- elmagyarázni egy kiválasztott saját kódrészlet működését;
- indokolni az alkalmazott kollekciókat és nyelvi eszközöket (`Dictionary`, `record`, extension method, LINQ);
- értelmezni a saját LINQ lekérdezéseket;
- elmagyarázni az EF Core adatmodellt és annak kapcsolatait;
- indokolni a hibakezelési döntéseket;
- elmagyarázni, hogy egy megadott követelményváltozás a program mely részeit érintené.

*(Megjegyzés: külön „A beszámoló rendszere” című dokumentum nem része a repónak, a három specifikációs fájl külön hallgatói tájékoztatóra hivatkozik a beszámoló adminisztratív részletei kapcsán.)*

### Az oktatói értékelés kiemelt pontjai
- **Értékelt technikai szint:** `5` (Jeles – maximális technikai szint).
- **Miért jeles:**
  - Az [`ExecuteTransition`](../Services/PackageService.cs#L119-L179) közös műveletbe rendezi az átmenetek ellenőrzését, a sikertelen kísérletek korlátozását és a történet frissítését.
  - A típusfüggő mezők ([`NormalPackage`](../Models/NormalPackage.cs), [`FragilePackage`](../Models/FragilePackage.cs), [`RefrigeratedPackage`](../Models/RefrigeratedPackage.cs)), a külön ügyfélkapcsolatok (`Sender` / `Recipient`) és az egyedi nyomkövetési azonosító (`PKG-ÉÉÉÉ-XXXXX`) a modellben és az adatbázisban is megjelennek.
  - A 6 keresés ([`SearchService`](../Services/SearchService.cs)) és a 6 riport ([`ReportService`](../Services/ReportService.cs)) lefedi a teljes funkciókört.
- **Kötelezően bemutatandó pontok:**
  1. **Az `ExecuteTransition` tiltott és sikeres ága** (kódban és élő demóban).
  2. **A történet újraindítás utáni visszakeresése** (élő demóval, kilépés és újraindítás után).

---

## 2. Időzített prezentálási terv (kb. 8–10 perc)

| Idő | Szakasz | Mit mutass meg? | Fő fájllinkek |
| --- | --- | --- | --- |
| 0:00 – 1:30 | 1. Programfelépítés | 4 réteg elválasztása, tiszta `Main` | [`Program.cs`](../Program.cs#L9-L35), [`ConsoleHelper.cs`](../UI/ConsoleHelper.cs) |
| 1:30 – 3:00 | 2. EF Core adatmodell | TPH öröklés, 2× `Customer` kapcsolat (`Restrict`), owned `DeliveryAddress`, egyedi `TrackingNumber` | [`Package.cs`](../Models/Package.cs#L5-L26), [`AppDbContext.cs`](../Data/AppDbContext.cs#L33-L99) |
| 3:00 – 6:00 | 3. `ExecuteTransition` (kód + élő demó) | `AllowedTransitions`, 4 tiltott ág, sikeres atomikus mentés; élőben `PKG-2026-00001` és `PKG-2026-00004` | [`PackageService.cs`](../Services/PackageService.cs#L12-L179), [`PackageMenu.cs`](../UI/PackageMenu.cs#L75-L173) |
| 6:00 – 7:30 | 4. Újraindítás utáni visszakeresés | Kilépés (`0`), újraindítás, `SeedIfEmpty` védelem, `PKG-2026-00004` lekérdezése a `4.` menüben | [`DatabaseInitializer.cs`](../Data/DatabaseInitializer.cs#L7-L12), [`DatabaseSeeder.cs`](../Data/DatabaseSeeder.cs#L8-L13) |
| 7:30 – 9:00 | 5. Keresések és LINQ riportok | `AsNoTracking`, `.OfType<T>()`, SQLite-oldali `GroupBy`/`Sum`/`Average`; 1–2 riport futtatása | [`SearchService.cs`](../Services/SearchService.cs#L18-L96), [`ReportService.cs`](../Services/ReportService.cs#L42-L190) |
| 9:00 – 10:00 | 6. Hibakezelés és kérdések | Input validáció vs. `BusinessRuleException`, változások hatása | [`BusinessRuleException.cs`](../Exceptions/BusinessRuleException.cs), [`PackageStatusExtensions.cs`](../Extensions/PackageStatusExtensions.cs) |

### Előkészületi ellenőrzőlista a demó előtt
- [ ] Ha korábbi tesztelésből módosult a `packages.db`, és tiszta seeddel akarod kezdeni a bemutatót (hogy a `PKG-2026-00004` pontosan **2** sikertelen kísérleten álljon), töröld a futtatási könyvtárból a `packages.db` fájlt az **első** indítás előtt. (Az újraindításos lépésnél már **ne** töröld!)
- [ ] Nyisd meg előre az IDE-ben az alábbi fájlokat:
  - [`Program.cs`](../Program.cs)
  - [`Data/AppDbContext.cs`](../Data/AppDbContext.cs)
  - [`Services/PackageService.cs`](../Services/PackageService.cs)
  - [`Data/DatabaseInitializer.cs`](../Data/DatabaseInitializer.cs) és [`Data/DatabaseSeeder.cs`](../Data/DatabaseSeeder.cs)
  - [`Services/ReportService.cs`](../Services/ReportService.cs)

---

## 3. Beszámoló szövegkönyv (mit mondj és mit mutass)

### 3.1. Nyitás és programfelépítés (~1,5 perc)

> *[Mutasd meg a megoldás mappaszerkezetét, majd nyisd meg a `Program.cs` fájlt (9–35. sor).]*

„A csomagküldő szolgáltatás kezelő rendszerét C# .NET 10-ben, Entity Framework Core és SQLite használatával készítettem el. A program szerkezetét négy egyértelműen elkülönített rétegre bontottam:
- a **`Models/`** mappában vannak a domain entitások és enumok,
- a **`Data/`** mappában az adatbázis-réteg, a migráció és a seeder,
- a **`Services/`** mappában az összes üzleti logika és LINQ-lekérdezés,
- az **`UI/`** mappában pedig a konzolos menürendszer és az inputkezelés.

Ha megnézzük a `Program.Main` metódust, látszik, hogy itt semmilyen üzleti logika nincs: az elején meghívom a `DatabaseInitializer.Initialize()` metódust, létrehozok egy `AppDbContext` példányt, átadom a négy service-nek, majd a menüosztályok összerendelése után elindítom a főmenü ciklust a `ConsoleHelper.RunMenu` segítségével.”

---

### 3.2. EF Core adatmodell, öröklés és kapcsolatok (~1,5 perc)

> *[Mutasd meg a `Models/Package.cs` (5–26. sor), majd a `Data/AppDbContext.cs` (33–99. sor) fájlt.]*

„Az adatmodell központi eleme az absztrakt `Package` osztály. Ebből származik a három csomagtípus: a `NormalPackage` legfeljebb 30 kg-mal, a `FragilePackage` 10 kg-os korláttal, törékenységi szinttel és kezelési utasítással, valamint a `RefrigeratedPackage` 20 kg-os korláttal és `-30` és `+20 °C` közötti tárolási hőmérséklet-tartománnyal. A közös megjelenítést a `Package` osztályban lévő absztrakt `PackageTypeLabel` és virtuális `SpecialDetails` tulajdonságokkal oldottam meg polimorf módon.

Az `AppDbContext.OnModelCreating` Fluent API konfigurációjában négy kulcsdöntés látszik:
1. **TPH öröklés** (`HasDiscriminator<string>("PackageType")`): a három csomagtípus egyetlen `Packages` táblába kerül, `'Normal'`, `'Fragile'` és `'Refrigerated'` diszkriminátorral.
2. **Egyedi nyomkövetési azonosító**: a `TrackingNumber` mezőn `HasIndex(p => p.TrackingNumber).IsUnique()` egyedi index van, így az adatbázis is garantálja az egyediséget. A formátumot (`PKG-ÉÉÉÉ-XXXXX`) a `PackageService.GenerateUniqueTrackingNumber` állítja elő az adott év legnagyobb sorszámából kiindulva.
3. **Két külön ügyfélkapcsolat**: a `Sender` (`SenderId` → `SentPackages`) és a `Recipient` (`RecipientId` → `ReceivedPackages`) két külön idegen kulcson kapcsolódik a `Customer` táblához `DeleteBehavior.Restrict` szabállyal.
4. **Owned `DeliveryAddress` és 1:N történet**: a `DeliveryAddress` `OwnsOne`-ként közvetlenül a csomaghoz tartozik — tehát ha később módosul az ügyfél adata, a már feladott csomag címe változatlan marad. A `TrackingEntry` bejegyzések pedig `Cascade` kapcsolattal kötődnek a csomaghoz.”

---

### 3.3. Fő bemutató: Az `ExecuteTransition` működése – tiltott és sikeres ág (~3 perc)

#### A) Kódmagyarázat

> *[Nyisd meg a `Services/PackageService.cs` fájlt (12–179. sor).]*

„A csomagéletciklus szíve a `PackageService` osztály. Az engedélyezett állapotváltásokat nem szétszórt `if`-ekkel kezelem, hanem az osztály elején egy `IReadOnlyDictionary<PackageStatus, PackageStatus[]>` szótárban, az `AllowedTransitions` táblában írtam le (14–25. sor). Ez pontosan megmondja, hogy például a `Registered`-ből csak `Accepted`-be, az `OutForDelivery`-ből `Delivered`-be vagy `DeliveryFailed`-be, a `Delivered` és `Returned` végállapotokból pedig már sehova nem lehet lépni.

Kívülről két metódus hívható állapotváltásra: a `TransitionStatus` (93–103. sor) általános átmenetekhez — ez eleve elutasítja a `DeliveryFailed` célt, hogy ne lehessen ok nélkül sikertelen kézbesítést rögzíteni —, és a `RecordFailedDelivery` (105–117. sor), amelyik bekéri a kötelező `DeliveryFailureReason` értéket. Mindkettő betölti a csomagot a történetével együtt (`trackChanges: true`), majd meghívja a közös privát `ExecuteTransition` metódust (119–179. sor).

**Nézzük először az `ExecuteTransition` tiltott ágait** (125–160. sor):
1. **Végállapot-tiltás (125–129. sor):** A `package.Status.IsTerminal()` extension method ellenőrzi, hogy a csomag `Delivered` vagy `Returned` állapotban van-e. Ha igen, azonnal `BusinessRuleException`-t dob.
2. **Érvénytelen átmenet tiltása (131–136. sor):** Megnézi az `AllowedTransitions` szótárban, hogy az aktuális állapotból elérhető-e a `targetStatus`. Ha például `Registered`-ből rögtön `Delivered`-re próbálnánk ugrani, kivételt dob.
3. **Sikertelen kézbesítés validálása és 3-as korlát (140–152. sor):** Ha a cél `DeliveryFailed`, akkor ellenőrzi, hogy létező `DeliveryFailureReason` érkezett-e, illetve a `GetFailedDeliveryCount` (ami LINQ-kal számolja a történetben a `DeliveryFailed` bejegyzéseket) még `3` alatt van-e.
4. **Újabb kísérlet tiltása 3 hiba után (154–160. sor):** Ha a csomag `DeliveryFailed` állapotban van, `OutForDelivery`-ba akarunk lépni, és már megvan a 3 sikertelen kísérlet, ezt is megakadályozza — ilyenkor már csak a `Returning` engedélyezett.

Fontos, hogy ezen tiltott ágak egyikében sem módosul sem a `package.Status`, sem a `TrackingHistory`, és a `SaveChanges()` sem fut le, tehát az adatbázis garantáltan konzisztens marad.

**Most nézzük a sikeres ágat** (162–178. sor):
Ha minden ellenőrzés átment, normalizálja az opcionális megjegyzést, létrehoz egy új `TrackingEntry` objektumot az aktuális időponttal (`DateTime.Now`) és szükség esetén a `FailureReason`-nel, beállítja a `package.Status = targetStatus` értéket, hozzáadja a bejegyzést a `package.TrackingHistory`-hoz, végül egyetlen `_dbContext.SaveChanges()` hívással atomikusan menti az állapotváltozást és a történetet.”

#### B) Élő demó a konzolban

> *[Indítsd el az alkalmazást, és lépj be a `3. Csomag feldolgozása` menübe.]*

„Most megmutatom ugyanezt működés közben.

Először egy **tiltott ágat**: ha a `3. Csomag feldolgozása` menüben kiválasztom a már kézbesített `PKG-2026-00001` csomagot, a `PackageMenu.ProcessPackage` már a felületen jelzi, hogy végállapotban van, így új átmenet nem indítható — a UI tehát megelőzi a hibát, miközben az `ExecuteTransition` üzleti szinten is lezárja.

Most nézzük a **sikeres ágat és a 3-as kísérletkorlátot** a `PKG-2026-00004` csomagon, amelyik a seed adatok szerint `DeliveryFailed` állapotban van, már 2 sikertelen kézbesítéssel:
1. Először elindítom a `3. Csomag feldolgozása` menüben az *Új kézbesítési kísérlet indítása (`OutForDelivery`)* műveletet — ekkor lefut az `ExecuteTransition` sikeres ága, és beírja a kiszállítást a történetbe.
2. Utána újra feldolgozom a `PKG-2026-00004`-et, és rögzítek rajta egy *Sikertelen kézbesítést* egy okkal és megjegyzéssel. Ez meghívja a `RecordFailedDelivery` → `ExecuteTransition` sikeres ágát, és a program kiírja, hogy elérte a **3 / 3** sikertelen kézbesítést.
3. Ha most még egyszer belépek a `3. Csomag feldolgozása` menübe erre a csomagra, látható, hogy az *Új kézbesítési kísérlet* opció már nem is választható — a `GetAvailableNextStatuses` kiszűrte, kizárólag a `Returning` (visszaküldés) maradt.”

---

### 3.4. Történet újraindítás utáni visszakeresése (~1,5 perc)

> *[Lépj ki `0`-val, majd indítsd újra a programot. Közben mutasd meg a `Data/DatabaseInitializer.cs` (7–12. sor) és `Data/DatabaseSeeder.cs` (8–13. sor) kódját.]*

„Most kilépek a `0. Kilépés` menüponttal, így a program teljesen leáll, minden memóriabeli objektum megszűnik, és újraindítom az alkalmazást.

Induláskor a `DatabaseInitializer.Initialize()` meghívja a `context.Database.Migrate()`-et a `packages.db` SQLite fájlra, majd a `DatabaseSeeder.SeedIfEmpty()` ellenőrzi, hogy `context.Customers.Any() || context.Packages.Any()` igaz-e. Mivel az adatbázis nem üres, azonnal visszatér, és megőrzi a korábbi futás módosításait.

> *[Válaszd a `4. Csomag nyomkövetése` menüt, és írd be: `PKG-2026-00004`.]*

Ha a `4. Csomag nyomkövetése` menüpontban lekérdezem a `PKG-2026-00004` csomagot, a `GetPackageWithTrackingHistory` `Include`-dal betölti a feladót, a címzettet és a `Timestamp`, majd `Id` szerint növekvő sorrendbe rendezett `TrackingHistory` listát. Látható, hogy újraindítás után is pontosan megmaradt az előbb felvett `OutForDelivery` és a 3. `DeliveryFailed` bejegyzés is a kiválasztott okkal és megjegyzéssel együtt.”

---

### 3.5. Keresések, riportok és LINQ (~1,5 perc)

> *[Mutasd meg röviden a `Services/SearchService.cs` és `Services/ReportService.cs` fájlokat, majd futtass 1–2 riportot a `6. Riportok` menüben.]*

„A hat előírt keresést a `SearchService`, a hat riportot pedig a `ReportService` valósítja meg.
- Külön figyeltem arra, hogy a lekérdezések olvasáskor `AsNoTracking()`-gel fussanak, és a csoportosítások, illetve aggregációk (`GroupBy`, `Count`, `Sum`, `Average`, `Take`) közvetlenül az SQLite adatbázisban hajtódjanak végre, ne memóriába töltés után.
- Például a `GetPackageTypeStatistics` az EF Core `.OfType<TPackage>()` szűrésére épít, a `WeightKg` pedig azért `double` típusú `decimal` helyett, hogy az SQLite natív `REAL` oszlopon közvetlenül SQL-re forduljon a `Sum` és az `Average`.
- A `6. Riportok` menüben a *Sikertelenségi okok statisztikája* (`GetDeliveryFailureReasonStats`) már tartalmazza az imént rögzített 3. sikertelen kézbesítésünket is.”

---

## 4. Rövid, kész válaszok a várható oktatói kérdésekre

### Miért így választottad szét a hibakezelést?
> „A formai beviteli hibákat (például ha betűt írnak a szám helyére vagy rossz dátumot adnak meg) az `UI/` rétegben a [`ConsoleHelper`](../UI/ConsoleHelper.cs) helyben kezeli és újrakérdezi, adatbázis-hívás nélkül. A tartalmi, üzleti szabályok megsértésekor (például `feladó == címzett`, túlsúly, tiltott állapotváltás) a `Services/` réteg célzottan [`BusinessRuleException`](../Exceptions/BusinessRuleException.cs#L3-L12)-t dob, amit a menük elkapnak és kiírnak, így a program nem omlik össze és nincs általános `catch (Exception)` elfedés.”

### Mit kellene módosítani, ha változna egy követelmény?
- **Új tömeg- vagy hőmérsékleti határ:**
  > „Ha mondjuk a törékeny csomag súlyhatára 10 kg-ról 12 kg-ra nőne, elég a [`FragilePackage.MaxWeightKg`](../Models/FragilePackage.cs#L7) konstanst átírni — a menü felirata és a `PackageService` validációja is innen veszi.”
- **Új csomagállapot vagy állapotátmenet felvétele:**
  > „A [`PackageStatus`](../Models/Enums/PackageStatus.cs) enum, a [`PackageStatusExtensions.ToHungarianLabel`](../Extensions/PackageStatusExtensions.cs#L10-L21), a [`PackageService.AllowedTransitions`](../Services/PackageService.cs#L14-L25) szótár és a [`PackageMenu.GetActionLabel`](../UI/PackageMenu.cs#L312-L330) bővítése szükséges, az `ExecuteTransition` maga változatlan marad.”
- **Új riport hozzáadása:**
  > „Egy új LINQ-lekérdezés a [`ReportService`](../Services/ReportService.cs)-ben, és egy új `MenuOption` bejegyzés a [`ReportMenu`](../UI/ReportMenu.cs)-ben.”

### Miért használtál extension methodokat, szótárt és `record` típusokat?
> „A [`PackageStatusExtensions.IsTerminal`](../Extensions/PackageStatusExtensions.cs#L7-L8) és `ToHungarianLabel` segítségével egy helyen tartottam a végállapot-vizsgálatot és az enumok magyar feliratait, így nem ismétlődik a kódbázisban. Az `AllowedTransitions` `Dictionary` `O(1)`-es, tiszta táblázatos állapotgráfot ad, a [`ReportService`](../Services/ReportService.cs#L9-L31) `sealed record` típusai pedig tömör, megváltoztathatatlan adatátviteli objektumok a riport-eredményekhez.”
