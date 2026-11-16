---
title: "Minimumfeltételek – A beadandó értékelhetőségének minimumfeltételei"
subject: "Haladó programozási technikák 1"
document_type: "Hallgatói tájékoztató"
version: "1.0"
source_pdf: "../02_ertekelhetoseg_minimumfeltetelei.pdf"
---

# Minimumfeltételek: A beadandó értékelhetőségének minimumfeltételei

- **Tantárgy:** Haladó programozási technikák 1
- **Dokumentum:** Hallgatói tájékoztató
- **Verzió:** 1.0

> **Megjegyzés:** A dokumentum azt a minimális készültségi szintet rögzíti, amelyet a beadandónak el kell érnie ahhoz, hogy szakmailag érdemben értékelhető legyen. Az alábbi minimumfeltételek mindegyike kötelező. Ha ezek közül bármelyik nem teljesül, a beadandó nem értékelhető.

## Tartalomjegyzék

- [1. A projekt futtathatósága](#1-a-projekt-futtathatósága)
- [2. Valódi adatbázis-kezelés](#2-valódi-adatbázis-kezelés)
- [3. Működő központi üzleti folyamat](#3-működő-központi-üzleti-folyamat)
- [4. Felismerhető programstruktúra](#4-felismerhető-programstruktúra)
- [5. Saját megoldás bemutatása a beszámolón](#5-saját-megoldás-bemutatása-a-beszámolón)

---

> **Alapelv:** A minimumfeltételek az értékelhetőség alsó határát jelentik. Teljesítésük nem jelent automatikusan sikeres beadandót vagy meghatározott érdemjegyet, de bármelyik minimumfeltétel hiánya kizárja az érdemi értékelést.

## 1. A projekt futtathatósága

A beadott projekt:
- tartalmazza a teljes forráskódot;
- a kiadott technológiai környezetben lefordítható;
- elindítható;
- nem igényel nem dokumentált külső szolgáltatást vagy környezetet;
- a főmenüig és az alkalmazás alapvető funkcióiig el lehet jutni.

Ha a projekt a kiadott technológiai környezetben nem fordítható le, nem indítható el, vagy a működése érdemben nem vizsgálható, a beadandó nem értékelhető.

---

## 2. Valódi adatbázis-kezelés

A programnak ténylegesen Entity Framework Core-t és SQLite adatbázist kell használnia.

Elvárt minimum:
- létezzen saját `DbContext`;
- legyenek ténylegesen perzisztált adatok;
- a program újraindítása után a korábban mentett adatok megmaradjanak;
- legyen működő EF Core migráció, amelyből az adatbázis létrehozható.

Ha a program csak `List<T>` kollekciókban tárolja az adatokat, az EF Core csak látszólag van jelen a projektben, vagy nincs működő migráció, a beadandó nem értékelhető.

---

## 3. Működő központi üzleti folyamat

Legalább egy teljes csomagéletciklusnak ténylegesen végrehajthatónak kell lennie.

Minimálisan demonstrálható legyen:
1. ügyfél létrehozása;
2. csomag létrehozása;
3. csomag adatbázisba mentése;
4. legalább több egymást követő szabályos állapotváltás;
5. az állapotváltozások megőrzése;
6. a csomag későbbi visszakeresése.

A minimumfeltételhez nem szükséges, hogy minden riport és minden szélső eset teljesen elkészüljön. A fenti központi üzleti folyamatnak azonban működnie kell. Ha ez a folyamat nem demonstrálható, a beadandó nem értékelhető.

---

## 4. Felismerhető programstruktúra

A beadandó nem lehet lényegében egyetlen, minden feladatot ellátó konzolos program.

A felhasználói interakciótól legalább alapvető szinten különüljön el:
- a domainmodell;
- az üzleti logika;
- az adatbázis-kezelés.

Nem szükséges kiforrott réteges architektúra. Ha azonban a domainmodell, az üzleti logika és az adatbázis-kezelés nem különül el felismerhetően a felhasználói interakciótól, a beadandó nem értékelhető.

---

## 5. Saját megoldás bemutatása a beszámolón

A beadandóhoz kötelező szóbeli beszámoló tartozik. A hallgatónak a beadott megoldásról szakmai beszélgetést kell tudnia folytatni, és képesnek kell lennie a saját megoldása lényegi részeinek bemutatására és magyarázatára.

A beszámoló részletes szabályait külön dokumentum tartalmazza.

> **Fontos:** A beadandó csak akkor értékelhető, ha az ebben a dokumentumban felsorolt valamennyi minimumfeltétel teljesül. A minimumfeltételek teljesítése önmagában nem jelent automatikusan sikeres vagy magas szintű teljesítést; az érdemjegyet a teljes követelményrendszer és a beszámoló alapján állapítjuk meg.
