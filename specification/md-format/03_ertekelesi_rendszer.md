---
title: "Értékelési rendszer – Érdemjegyszintek és a technikai teljesítményt korlátozó feltételek"
subject: "Haladó programozási technikák 1"
document_type: "Hallgatói tájékoztató"
version: "1.0"
source_pdf: "../03_ertekelesi_rendszer.pdf"
---

# Értékelési rendszer: Érdemjegyszintek és a technikai teljesítményt korlátozó feltételek

- **Tantárgy:** Haladó programozási technikák 1
- **Dokumentum:** Hallgatói tájékoztató
- **Verzió:** 1.0

> **Megjegyzés:** A dokumentum azt mutatja be, milyen technikai és szakmai szinthez milyen érdemjegy tartozik. Az értékelés csak akkor kezdhető meg, ha a beadandó teljesíti a külön dokumentumban rögzített minimumfeltételeket.

## Tartalomjegyzék

- [1. Az értékelés alapelve](#1-az-értékelés-alapelve)
- [2. Elégséges (2)](#2-elégséges-2)
- [3. Közepes (3)](#3-közepes-3)
- [4. Jó (4)](#4-jó-4)
- [5. Jeles (5)](#5-jeles-5)
- [6. Rövid értelmezés](#6-rövid-értelmezés)
- [7. Ami önmagában nem negatívum](#7-ami-önmagában-nem-negatívum)

---

## 1. Az értékelés alapelve

> **Előfeltétel:** Az alábbi érdemjegyszintek csak olyan beadandónál alkalmazhatók, amely teljesíti az értékelhetőség minimumfeltételeit.

Az értékelés során azt a legmagasabb érdemjegyszintet keressük, amelynek követelményei érdemben teljesülnek, és amelyet jelentős hiányosság nem zár ki.

Egy kisebb, elszigetelt hiba önmagában nem korlátozza automatikusan az érdemjegyet. Egy szintet akkor korlátoz jelentősen egy probléma, ha az rendszerszintű, több helyen visszatér, vagy a feladat központi működését érinti.

A beadott szoftver szakmai minősége határozza meg a technikai teljesítményből elérhető szintet. A végső érdemjegy megállapításában a kötelező beszámoló is szerepet kap; ennek részletes szabályait külön hallgatói tájékoztató tartalmazza.

---

## 2. Elégséges (2)

**Szint:** 2 – Működő alapmegoldás

### Elvárt

- az értékelhetőségi minimum teljesül;
- tényleges EF Core + SQLite perzisztencia működik;
- ügyfél létrehozható;
- csomag létrehozható és adatbázisba menthető;
- több szabályos állapotváltás végrehajtható;
- alapvető nyomkövetési történet működik;
- egy csomag később visszakereshető;
- az alapvető hibás felhasználói bevitel nem állítja le a programot;
- legalább alapvetően elkülönül a felhasználói interakció, a domainmodell, az üzleti logika és az adatkezelés.

Ezen a szinten a beadandó még lehet jelentősen hiányos. Nem szükséges minden keresés, riport és szélső eset teljes megvalósítása.

### A 2-es szintet is kizárhatja

Az értékelhetőségi minimum hiánya, például:
- a projekt érdemben nem futtatható;
- nincs tényleges EF Core + SQLite használat;
- nincs működő migráció;
- a központi üzleti folyamat nem demonstrálható;
- a beadás lényegében nem a kiadott feladatot valósítja meg.

---

## 3. Közepes (3)

**Szint:** 3 – A feladat nagy része működik

### Elvárt a 2-es szinten túl

- a fő üzleti funkciók többsége működik;
- mindhárom csomagtípus érdemben megjelenik saját adatokkal és szabályokkal;
- a csomagéletciklus nagyrészt használható;
- a sikertelen kézbesítés és a visszaküldési folyamat működik;
- a nyomkövetési történet megbízhatóan követi az állapotváltozásokat;
- a keresések és riportok jelentős része elkészült;
- LINQ több érdemi helyen megjelenik;
- az EF Core kapcsolatok felismerhetően leképezik a domain fő kapcsolatait;
- legalább alapvetően elkülönül a felhasználói input hibája és az üzleti hiba kezelése;
- a program fő felelősségei külön komponensekben jelennek meg.

Lehetnek még hiányzó funkciók, ismétlődő kódrészek vagy kevésbé ideális szerkezeti döntések.

### Legfeljebb 2-es technikai szintet indokolhat

- valamely csomagtípus lényegében hiányzik;
- az állapotátmenetek nagyrészt korlátozás nélkül végrehajthatók;
- a sikertelen kézbesítés vagy visszaküldés folyamata lényegében hiányzik;
- a nyomkövetés rendszeresen hiányos vagy inkonzisztens;
- több fontos üzleti validáció hiányzik;
- a keresések és riportok többsége hiányzik.

---

## 4. Jó (4)

**Szint:** 4 – Megbízható, szervezett és tudatos megoldás

### Elvárt a 3-as szinten túl

- a specifikáció lényegi része szinte teljesen működik;
- az üzleti szabályok következetesen érvényesülnek;
- az érvénytelen állapotváltásokat az üzleti logika is tiltja, nem csak a menü;
- a csomagtípusok modellje világos és szakmailag indokolható;
- a konzolos felület és az üzleti logika jól elkülönül;
- az adatbázis-kezelésnek felismerhető, következetes helye van;
- a LINQ természetesen jelenik meg a keresésekben és riportokban, érdemi szűréssel, rendezéssel, csoportosítással vagy aggregációval;
- az EF Core kapcsolatok és a Fluent API konfiguráció következetes;
- a hibakezelés megfelelő helyeken történik;
- nincs jelentős, indokolatlan kódduplikáció;
- a program általában könnyen követhető.

### Legfeljebb 3-as technikai szintet indokolhat

- jelentős üzleti logika marad a `Program.cs`-ban, top-level kódban vagy közvetlenül a menükezelésben;
- ugyanazok az üzleti szabályok több helyen egymástól függetlenül vannak megvalósítva;
- a keresési és riportfeladatokban rendszerszinten hiányzik a LINQ;
- a riportok jelentős része előbb teljes adatbázist tölt memóriába, majd ott dolgozza fel;
- az EF modell és a domainmodell között jelentős inkonzisztencia van;
- a hibakezelés jellemzően általános `catch` blokkokra épül;
- sok a másolt vagy ismétlődő kód.

---

## 5. Jeles (5)

**Szint:** 5 – Következetes, tiszta és átgondolt megoldás

### Elvárt a 4-es szinten túl

- a specifikáció érdemi része teljes;
- a domainmodell világos, egyszerű és szakmailag jól indokolható;
- a felelősségi határok következetesek;
- az üzleti szabályoknak jól azonosítható helyük van;
- az állapotkezelés világos, nem szétszórt feltételrendszerként működik;
- az üzleti szabályok indokolatlan duplikációja minimális;
- a LINQ olvasható és a feladathoz illeszkedő;
- az EF modell és a domainmodell jól illeszkedik egymáshoz;
- az adatbázis-kapcsolatok és korlátozások megfelelően vannak kialakítva;
- a hibák célzottan és érthetően kezelhetők;
- kevés a szükségtelen adat- és kódduplikáció;
- egy követelményváltozás hatása jól követhető a programban;
- a megoldás nem válik szükségtelenül bonyolulttá.

Nem szükséges haladó architektúra, tervezési minta vagy a tananyagon túli technológia.

### Legfeljebb 4-es technikai szintet indokolhat

- több kisebb, de szakmailag lényeges specifikációs rész hiányzik;
- észrevehető üzleti vagy lekérdezési logika duplikálódik;
- fontos felelősségi határok több helyen bizonytalanok;
- egyes üzleti szabályok megkerülhetők;
- a LINQ rendszeresen körülményes vagy nehezen követhető;
- az EF modell több ponton inkonzisztens;
- egyes részek indokolatlanul túl vannak bonyolítva;
- egy kisebb követelményváltozás aránytalanul sok, egymástól távoli kódrész módosítását igényelné.

---

## 6. Rövid értelmezés

| Szint | Rövid jelentés |
| --- | --- |
| 2 | Működő alapmegoldás. |
| 3 | A feladat nagy része működik, a szakmai megvalósítás még egyenetlen. |
| 4 | Megbízható, szervezett és tudatos megoldás. |
| 5 | Következetes, tiszta és átgondolt megoldás. |

---

## 7. Ami önmagában nem negatívum

Az értékelés nem azt vizsgálja, hogy minden tanult technika vagy haladó megoldás megjelenik-e a projektben. Önmagában nem csökkenti az érdemjegyet például:
- saját exception típus hiánya;
- extension method hiánya;
- `Dictionary` mellőzése egy adott problémánál;
- egyszerű ciklus használata olyan helyen, ahol a LINQ nem ad érdemi előnyt;
- top-level statement vagy hagyományos `Main` választása;
- repository, Unit of Work, dependency injection, explicit tranzakció, aszinkron EF vagy haladó design pattern hiánya.

A magasabb érdemjegy alapja nem az extra technológiák száma, hanem az, hogy a specifikáció megvalósítása helyes, következetes, jól szervezett és szakmailag indokolható legyen.

> **Összefoglalva:** Az értékelés egymásra épülő szintek szerint történik. A magasabb szinthez az alacsonyabb szint követelményeinek is érdemben teljesülniük kell. A végső érdemjegyet a technikai beadás és a kötelező beszámoló együtt határozza meg.
