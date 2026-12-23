using System.Globalization;

// ========== Customer Information ==========

Console.Write("Full name: ");
string rawName = Console.ReadLine();

Console.Write("National ID: ");
string nationalId = Console.ReadLine().Trim();

Console.Write("Email: ");
string email = Console.ReadLine().Trim().ToLower();

Console.Write("Date of birth (DD/MM/YYYY): ");
string birthText = Console.ReadLine().Trim();
DateTime dateOfBirth = DateTime.ParseExact(birthText, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Employment start date (DD/MM/YYYY): ");
string employmentText = Console.ReadLine().Trim();
DateTime employmentStartDate = DateTime.ParseExact(employmentText, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Monthly net income: ");
decimal monthlyNetIncome = decimal.Parse(Console.ReadLine().Trim());

Console.Write("Monthly living expenses: ");
decimal monthlyLivingExpenses = decimal.Parse(Console.ReadLine().Trim());

Console.Write("Existing monthly debt payments: ");
decimal existingMonthlyDebt = decimal.Parse(Console.ReadLine().Trim());

Console.Write("Requested amount: ");
decimal requestedAmount = decimal.Parse(Console.ReadLine().Trim());

Console.Write("Duration in months: ");
int durationInMonths = int.Parse(Console.ReadLine().Trim());

Console.Write("Annual interest rate: ");
decimal annualInterestRate = decimal.Parse(Console.ReadLine().Trim());

Console.Write("Application date (DD/MM/YYYY): ");
string applicationText = Console.ReadLine().Trim();
DateTime applicationDate = DateTime.ParseExact(applicationText, "dd/MM/yyyy", CultureInfo.InvariantCulture);

// ========== Clean name and email ==========

string fullName = "";
bool isNewWord = true;
for (int i = 0; i < rawName.Length; i++)
{
    char current = rawName[i];
    if (current == ' ')
    {
        if (fullName.Length > 0 && !fullName.EndsWith(" "))
        {
            fullName += " ";
        }
        isNewWord = true;
    }
    else if (isNewWord)
    {
        fullName += char.ToUpper(current);
        isNewWord = false;
    }
    else
    {
        fullName += char.ToLower(current);
    }
}
fullName = fullName.Trim();

string emailProvider = email.Substring(email.IndexOf('@') + 1);
string maskedNationalId = "**********" + nationalId.Substring(10);
string customerReference = "LN-" + applicationDate.ToString("yyyyMMdd") + "-" + nationalId.Substring(10);

int ageInYears = applicationDate.Year - dateOfBirth.Year;
if (applicationDate.Month < dateOfBirth.Month || (applicationDate.Month == dateOfBirth.Month && applicationDate.Day < dateOfBirth.Day))
{
    ageInYears--;
}

int employmentInMonths = (applicationDate.Year - employmentStartDate.Year) * 12 + (applicationDate.Month - employmentStartDate.Month);
if (applicationDate.Day < employmentStartDate.Day)
{
    employmentInMonths--;
}

// ========== Validation ==========

bool isIdValid = nationalId.Length == 14;
for (int i = 0; i < nationalId.Length; i++)
{
    if (!char.IsDigit(nationalId[i]))
    {
        isIdValid = false;
    }
}

if (!isIdValid)
{
    Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
    return;
}
if (dateOfBirth > applicationDate)
{
    Console.WriteLine("Error: Date of birth cannot be in the future.");
    return;
}
if (employmentStartDate > applicationDate)
{
    Console.WriteLine("Error: Employment start date cannot be in the future.");
    return;
}
if (employmentStartDate < dateOfBirth)
{
    Console.WriteLine("Error: Employment start date cannot be earlier than the date of birth.");
    return;
}
if (monthlyNetIncome <= 0m)
{
    Console.WriteLine("Error: Monthly net income must be greater than zero.");
    return;
}
if (monthlyLivingExpenses < 0m)
{
    Console.WriteLine("Error: Monthly living expenses cannot be negative.");
    return;
}
if (existingMonthlyDebt < 0m)
{
    Console.WriteLine("Error: Existing monthly debt payments cannot be negative.");
    return;
}
if (requestedAmount <= 0m)
{
    Console.WriteLine("Error: Requested financing amount must be greater than zero.");
    return;
}
if (durationInMonths <= 0)
{
    Console.WriteLine("Error: Financing duration must be greater than zero.");
    return;
}
if (annualInterestRate < 0m)
{
    Console.WriteLine("Error: Annual interest rate cannot be negative.");
    return;
}

// ========== Customer Profile ==========

Console.WriteLine("===== CUSTOMER PROFILE =====");
Console.WriteLine($"Reference: {customerReference}");
Console.WriteLine($"Application date: {applicationDate:dd/MM/yyyy}");
Console.WriteLine($"Full name: {fullName}");
Console.WriteLine($"National ID: {maskedNationalId}");
Console.WriteLine($"Email: {email}");
Console.WriteLine($"Email provider: {emailProvider}");
Console.WriteLine($"Date of birth: {dateOfBirth:dd/MM/yyyy}");
Console.WriteLine($"Age: {ageInYears} years");
Console.WriteLine($"Employment start date: {employmentStartDate:dd/MM/yyyy}");
Console.WriteLine($"Employment duration: {employmentInMonths} months");