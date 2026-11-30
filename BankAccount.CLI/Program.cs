using BankAccount.Core;

var account = new Account();

while (true)
{
    Console.Clear();
    Console.WriteLine("=== MIN BANKKONTO (CLI) ===");
    Console.WriteLine($"Aktuel saldo: {account.Balance:C}\n");
    Console.WriteLine("1. Indsæt penge (Deposit)");
    Console.WriteLine("2. Hæv penge (Withdraw)");
    Console.WriteLine("3. Se kontoudtog (Transaktionshistorik)");
    Console.WriteLine("0. Afslut");
    Console.Write("\nVælg en handling: ");

    string choice = Console.ReadLine()?.Trim() ?? "";

    if (choice == "0")
    {
        Console.WriteLine("\nFarvel og tak for besøget!");
        break;
    }

    try
    {
        switch (choice)
        {
            case "1":
                Console.Write("Indtast beløb der skal indsættes: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                {
                    account.Deposit(depositAmount);
                    Console.WriteLine($"\nDu har indsat {depositAmount:C}. Ny saldo: {account.Balance:C}");
                }
                else
                {
                    Console.WriteLine("\nUgyldigt tal! Indtast venligst et gyldigt beløb.");
                }
                break;

            case "2":
                Console.Write("Indtast beløb der skal hæves: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                {
                    account.Withdraw(withdrawAmount);
                    Console.WriteLine($"\nDu har hævet {withdrawAmount:C}. Ny saldo: {account.Balance:C}");
                }
                else
                {
                    Console.WriteLine("\nUgyldigt tal! Indtast venligst et gyldigt beløb.");
                }
                break;

            case "3":
                Console.WriteLine("\n--- KONTOUDTOG ---");
                if (account.Transactions.Count == 0)
                {
                    Console.WriteLine("Ingen transaktioner endnu.");
                }
                else
                {
                    foreach (var t in account.Transactions)
                    {
                        Console.WriteLine($"{t.Timestamp:dd-MM-yyyy HH:mm:ss} | {t.Type,-8} | {t.Amount,10:C}");
                    }
                }
                break;

            default:
                Console.WriteLine("\nUgyldigt valg! Vælg 1, 2, 3 eller 0.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nFejl: {ex.Message}");
    }

    Console.WriteLine("\nTryk på en tast for at fortsætte...");
    Console.ReadKey();
}