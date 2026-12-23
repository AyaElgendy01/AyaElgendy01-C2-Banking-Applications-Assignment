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
            Console.WriteLine("Withdraw Cash is not available yet.");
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