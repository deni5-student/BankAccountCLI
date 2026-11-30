# Sprint Retrospective – BankAccountCLI

## Hvad gik godt?
* **Fra famlende start til fast arbejdsflow:** Hvor jeg i mit første projekt (`ConsoleGAME`) måtte starte forfra flere gange for at få GitHub Projects, issues og branches til at hænge sammen, kørte opsætningen og hele Kanban-flowet (`To Do` -> `Work In Progress` -> `In Review` -> `Done`) helt gnidningsfrit fra start i `BankAccountCLI`.
* **Værdien af xUnit og CI-pipeline:** At adskille forretningslogikken (`BankAccount.Core`) fra konsollen gjorde det nemt at skrive unit tests. Mine tests fangede konkret en fejl i `US-03`, hvor transaktioner ikke blev tilføjet til historik-listen, før koden overhovedet nåede ud i konsollen.
* **Struktureret Self-Review:** Ved at bruge en fast Pull Request-skabelon med DoD-tjekliste og refleksionsspørgsmål fik jeg evalueret både kodekvalitet og læring ved hver eneste opgave.

## Hvad drillede undervejs, og hvad lærte jeg?
* **Synlighed (`public` vs `private`):** Jeg oplevede kortvarigt en kompileringsfejl (`CS0122`), fordi `Transactions`-egenskaben manglede `public`, så testprojektet ikke kunne tilgå den.
* **Debugger vs. Test Runner:** Da jeg kørte `Debug All Tests`, pausede Visual Studio på de forventede exceptions (`ArgumentException`), hvilket viste mig forskellen på at debugge og køre en ren testkørsel (`Run All Tests` / `dotnet test`).

## Næste skridt
* Fremadrettet vil jeg altid bruge denne skabelon med lagdelt arkitektur, unit tests, CI-pipeline og PR-reviews som standard i mine C#-projekter – og næste naturlige udvidelse ville være at gemme transaktionshistorikken permanent i en JSON-fil.
