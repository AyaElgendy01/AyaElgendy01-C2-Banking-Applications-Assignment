// ========== PIN Authentication ==========

string correctPin = "1234";
int attemptsLeft = 3;
bool isAuthenticated = false;

while (attemptsLeft > 0)
{
    Console.Write("Enter PIN: ");
    string enteredPin = Console.ReadLine();

    if (enteredPin == correctPin)
    {
        isAuthenticated = true;
        break;
    }

    attemptsLeft--;
    Console.WriteLine($"Wrong PIN. Attempts left: {attemptsLeft}");
}

// ========== ATM Services ==========

if (isAuthenticated)
{
    decimal balance = 15000m;
    decimal totalWithdrawn = 0m;
    decimal totalDeposited = 0m;
    decimal dailyWithdrawn = 0m;
    decimal dailyLimit = 10000m;
    int notes200 = 20;
    int notes100 = 30;
    bool isRunning = true;

    while (isRunning)
    {
        Console.WriteLine("1. Check Balance");
        Console.WriteLine("2. Withdraw Cash");
        Console.WriteLine("3. Deposit Cash");
        Console.WriteLine("4. Exit");
        Console.Write("Choose: ");
        string choice = Console.ReadLine();

        if (choice == "1")
        {
            Console.WriteLine($"Balance: {balance:N2} EGP");
        }
        else if (choice == "2")
        {
            // ========== Cash Withdrawal ==========

            Console.Write("Amount to withdraw: ");
            string amountText = Console.ReadLine();
            decimal amount;
            bool isAmountValid = decimal.TryParse(amountText, out amount);

            if (!isAmountValid)
            {
                Console.WriteLine("Invalid amount.");
            }
            else if (amount < 100m)
            {
                Console.WriteLine("Withdrawal amount must be at least 100 EGP.");
            }
            else if (amount > 5000m)
            {
                Console.WriteLine("Withdrawal amount cannot exceed 5,000 EGP.");
            }
            else if (amount % 100m != 0m)
            {
                Console.WriteLine("Amount must be a multiple of 100 EGP.");
            }
            else if (amount > balance)
            {
                Console.WriteLine("Not enough balance.");
            }
            else if (amount > dailyLimit - dailyWithdrawn)
            {
                Console.WriteLine($"Daily limit exceeded. You can withdraw up to {dailyLimit - dailyWithdrawn:N2} EGP today.");
            }
            else
            {
                int amountInt = (int)amount;
                int used200 = amountInt / 200;
                if (used200 > notes200)
                {
                    used200 = notes200;
                }
                int remaining = amountInt - used200 * 200;
                int used100 = remaining / 100;

                if (used100 > notes100)
                {
                    decimal cashInAtm = notes200 * 200m + notes100 * 100m;
                    Console.WriteLine($"The ATM has only {cashInAtm:N2} EGP left.");
                }
                else
                {
                    notes200 -= used200;
                    notes100 -= used100;
                    balance -= amount;
                    dailyWithdrawn += amount;
                    totalWithdrawn += amount;

                    if (used200 > 0 && used100 > 0)
                    {
                        Console.WriteLine($"Take: {used200} x 200, {used100} x 100");
                    }
                    else if (used200 > 0)
                    {
                        Console.WriteLine($"Take: {used200} x 200");
                    }
                    else
                    {
                        Console.WriteLine($"Take: {used100} x 100");
                    }
                }
            }
        }
        else if (choice == "3")
        {
            Console.WriteLine("Deposit Cash is not available yet.");
        }
        else if (choice == "4")
        {
            isRunning = false;
        }
        else
        {
            Console.WriteLine("Invalid choice. Please try again.");
        }
    }

    Console.WriteLine("Goodbye!");
}
else
{
    Console.WriteLine("Access blocked.");
}