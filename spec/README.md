# Specification of the final project for relevant C# courses
(When modifying this document, please maintain the layout and structure and follow the inline instructions.)

## C# Courses selection
(Change `[ ]` to `[x]` for the courses you plan to use this final project for.)

- [x] NPRG035 (Programming in C# language | Programování v jazyce C#)
- [x] NPRG038 (Advanced C# Programming | Pokročilé programování v jazyce C#)
- [ ] NPRG057 (Advanced .NET Programming II | Pokročilé programování pro .NET II)
- [ ] NPRG064 (Programming user interfaces in .NET | Programování uživatelských rozhraní v .NET)

## Specification

### Systém pro správu pracovníků a projektů
---
Cílem mé práce je vytvoření webové aplikace, která umožní správu pracovníků a projektů v organizaci. Aplikace bude umožňovat evidenci pracovníků, projektů, alokaci pracovníků na projekty s možností zaznamenání doby práce v měsících a sledování hodinových rozpočtů projektů. Aplikace bude poskytovat přehledy a statistiky, které umožní sledovat využití pracovních hodin a zajistit nepřekročení plánovaných rozpočtů.

**Funkční požadavky**

1. **Správa pracovníků**
    * Umožnit přidání nového pracovníka (jméno, příjmení, pozice, email).
    * Umožnit úpravu informací o pracovníkovi.
    * Umožnit smazání pracovníka.
    * Zobrazit seznam všech pracovníků s možností vyhledávání a filtrování.
2. **Správa projektů**
    * Umožnit přidání nového projektu (název, popis, hodinový rozpočet).
    * Umožnit úpravu informací o projektu.
    * Umožnit smazání projektu.
    * Zobrazit seznam všech projektů s možností vyhledávání a filtrování.
3. **Alokace pracovníků na projekty**
    * Umožnit alokaci pracovníka na projekt.
    * Umožnit nastavení délky práce na projektu pro každého pracovníka.
    * Zobrazit seznam pracovníků alokovaných na konkrétní projekt s informací o délce jejich práce a celkovém počtu hodin.
    * Umožnit sledování celkového počtu alokovaných hodin na projekt a porovnání s hodinovým rozpočtem projektu.
4. **Sledování hodinových rozpočtů**
    * Zobrazit celkový počet alokovaných hodin pro každý projekt.
    * Upozornit na překročení hodinového rozpočtu projektu.
    * Zobrazit přehledný grafický výstup alokace hodin pro jednotlivé projekty a pracovníky.

**Nefunkční požadavky**
1. **Použitelnost**
    * Uživatelské rozhraní musí být intuitivní a snadno použitelné.
2. **Údržba**
    * Kód musí být dobře zdokumentovaný a strukturovaný, aby byla umožněna snadná údržba a rozšiřování aplikace.

**Technologie**
1. Backend: ASP.NET Core
2. Frontend: HTML a JavaScript
3. Databáze: Entity Framework Core s využitím LINQ pro dotazy
4. Jazyk: C#
