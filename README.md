# BankAccountCLI 🏦

En C# konsolapplikation bygget med lagdelt arkitektur (**Core**, **Tests**, **CLI**), automatiske unit tests i **xUnit** og en **GitHub Actions CI-pipeline**.

Projektet er gennemført som et **Scrum for One**-forløb over 2 iterationer med fokus på kvalitetssikring gennem *Definition of Done (DoD)*, *Self-Review* i Pull Requests og løbende refleksioner.

---

## Arkitektur & Projekter

* **`BankAccount.Core` (Class Library):** Indeholder selve domæne- og forretningslogikken (`Account` og `Transaction`) uafhængigt af brugergrænsefladen, hvilket gør koden 100% testbar.
* **`BankAccount.Tests` (xUnit):** Indeholder **10 automatiske unit tests** (`[Fact]` og `[Theory]`), der verificerer indbetaling, hævning, overtræksspærre, overførsel og transaktionshistorik.
* **`BankAccount.CLI` (Console App):** Interaktiv konsolmenu med sikker input-håndtering (`decimal.TryParse`) og `try-catch` omkring domæne-exceptions.

---

## Scrum for One & Kvalitetssikring

* **Iteration 1 (Kerne & CI):** `US-01` (Opret konto & indbetaling) og `US-02` (Hæv penge & bloker overtræk) + opsætning af `.github/workflows/dotnet.yml`.
* **Iteration 2 (Historik & UI):** `US-03` (Transaktionshistorik) og `US-04` (Konsol brugergrænseflade).
* **Definition of Done (DoD):** Hver Pull Request har gennemgået automatisk `dotnet build` + `dotnet test` via GitHub Actions samt et struktureret Self-Review og refleksion før merge.

---

## Sådan kører og tester du projektet

```bash
git clone https://github.com
cd BankAccountCLI
dotnet test
dotnet run --project BankAccount.CLI
```
