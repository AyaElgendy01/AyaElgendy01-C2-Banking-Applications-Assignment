using System.Globalization;

// ========== Customer Information ==========

Console.Write("Application date (DD/MM/YYYY): ");
string applicationText = (Console.ReadLine() ?? "").Trim();
DateTime applicationDate = DateTime.ParseExact(applicationText, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Full name: ");
string rawName = Console.ReadLine() ?? "";

Console.Write("National ID: ");
string nationalId = (Console.ReadLine() ?? "").Trim();

Console.Write("Email: ");
string email = (Console.ReadLine() ?? "").Trim().ToLower();

Console.Write("Date of birth (DD/MM/YYYY): ");
string birthText = (Console.ReadLine() ?? "").Trim();
DateTime dateOfBirth = DateTime.ParseExact(birthText, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Employment start date (DD/MM/YYYY): ");
string employmentText = (Console.ReadLine() ?? "").Trim();
DateTime employmentStartDate = DateTime.ParseExact(employmentText, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Monthly net income: ");
decimal monthlyNetIncome = decimal.Parse((Console.ReadLine() ?? "").Trim());

Console.Write("Monthly living expenses: ");
decimal monthlyLivingExpenses = decimal.Parse((Console.ReadLine() ?? "").Trim());

Console.Write("Existing monthly debt payments: ");
decimal existingMonthlyDebt = decimal.Parse((Console.ReadLine() ?? "").Trim());

Console.Write("Requested amount: ");
decimal requestedAmount = decimal.Parse((Console.ReadLine() ?? "").Trim());

Console.Write("Duration in months: ");
int durationInMonths = int.Parse((Console.ReadLine() ?? "").Trim());

Console.Write("Annual interest rate: ");
decimal annualInterestRate = decimal.Parse((Console.ReadLine() ?? "").Trim());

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

// ========== Customer Reference ==========

string emailProvider = email.Substring(email.IndexOf('@') + 1);
string maskedNationalId = "**********" + nationalId.Substring(10);
string customerReference = "LN-" + applicationDate.ToString("yyyyMMdd") + "-" + nationalId.Substring(10);

// ========== Financing Plans ==========

decimal monthlyRate = annualInterestRate / 100m / 12m;

decimal flatTotalInterest = decimal.Round(requestedAmount * annualInterestRate / 100m * durationInMonths / 12m, 2, MidpointRounding.AwayFromZero);
decimal flatInstallment = decimal.Round((requestedAmount + flatTotalInterest) / durationInMonths, 2, MidpointRounding.AwayFromZero);
decimal flatTotalRepayment = requestedAmount + flatTotalInterest;

decimal reducingInstallment;
if (monthlyRate == 0m)
{
    reducingInstallment = decimal.Round(requestedAmount / durationInMonths, 2, MidpointRounding.AwayFromZero);
}
else
{
    decimal factor = 1m;
    for (int i = 0; i < durationInMonths; i++)
    {
        factor *= (1m + monthlyRate);
    }
    reducingInstallment = decimal.Round(requestedAmount * monthlyRate * factor / (factor - 1m), 2, MidpointRounding.AwayFromZero);
}

decimal reducingTotalInterest = 0m;
decimal reducingTotalRepayment = 0m;
decimal loanOpeningBalance = requestedAmount;
for (int month = 1; month <= durationInMonths; month++)
{
    decimal monthInterest = decimal.Round(loanOpeningBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);
    decimal monthPayment;
    if (month == durationInMonths)
    {
        monthPayment = loanOpeningBalance + monthInterest;
    }
    else
    {
        monthPayment = reducingInstallment;
    }
    decimal monthPrincipal = monthPayment - monthInterest;
    loanOpeningBalance -= monthPrincipal;
    reducingTotalInterest += monthInterest;
    reducingTotalRepayment += monthPayment;
}

decimal differenceInstallment = Math.Abs(flatInstallment - reducingInstallment);
decimal differenceInterest = Math.Abs(flatTotalInterest - reducingTotalInterest);
decimal differenceRepayment = Math.Abs(flatTotalRepayment - reducingTotalRepayment);

string lowerCostPlan;
if (reducingTotalRepayment < flatTotalRepayment)
{
    lowerCostPlan = "Reducing Balance";
}
else if (flatTotalRepayment < reducingTotalRepayment)
{
    lowerCostPlan = "Flat Interest";
}
else
{
    lowerCostPlan = "Both plans cost the same";
}

// ========== Financial Assessment ==========

decimal disposableIncomeBefore = monthlyNetIncome - monthlyLivingExpenses - existingMonthlyDebt;
decimal currentDebtToIncomeRatio = existingMonthlyDebt / monthlyNetIncome * 100m;
decimal totalMonthlyDebtAfter = existingMonthlyDebt + reducingInstallment;
decimal updatedDebtToIncomeRatio = totalMonthlyDebtAfter / monthlyNetIncome * 100m;
decimal remainingMonthlyIncome = monthlyNetIncome - monthlyLivingExpenses - totalMonthlyDebtAfter;

// ========== Eligibility and Risk ==========

string riskLevel;
if (updatedDebtToIncomeRatio <= 20m)
{
    riskLevel = "Low Risk";
}
else if (updatedDebtToIncomeRatio <= 30m)
{
    riskLevel = "Medium Risk";
}
else if (updatedDebtToIncomeRatio <= 40m)
{
    riskLevel = "High Risk";
}
else
{
    riskLevel = "Unacceptable Risk";
}

string rejectionReasons = "";
int brokenRules = 0;

if (ageInYears < 21 || ageInYears > 60)
{
    rejectionReasons += "- Customer age must be between 21 and 60 years.\n";
    brokenRules++;
}
if (monthlyNetIncome < 5000m)
{
    rejectionReasons += "- Monthly net income must be at least 5,000.00 EGP.\n";
    brokenRules++;
}
if (employmentInMonths < 6)
{
    rejectionReasons += "- Employment duration must be at least 6 completed months.\n";
    brokenRules++;
}
if (durationInMonths < 6 || durationInMonths > 60)
{
    rejectionReasons += "- Financing duration must be between 6 and 60 months.\n";
    brokenRules++;
}
if (requestedAmount > 500000m)
{
    rejectionReasons += "- Requested financing amount must not exceed 500,000.00 EGP.\n";
    brokenRules++;
}
if (updatedDebtToIncomeRatio > 40m)
{
    rejectionReasons += "- Updated debt-to-income ratio must not exceed 40.00%.\n";
    brokenRules++;
}
if (remainingMonthlyIncome < 2000m)
{
    rejectionReasons += "- Remaining monthly income must be at least 2,000.00 EGP.\n";
    brokenRules++;
}

bool isApproved = brokenRules == 0;
string decision = isApproved ? "APPROVED" : "REJECTED";

DateTime firstPaymentDate = applicationDate.AddMonths(1);
DateTime finalPaymentDate = applicationDate.AddMonths(durationInMonths);

// ========== Final Financing Report ==========

Console.WriteLine("===== SMART LOAN MANAGEMENT SYSTEM =====");
Console.WriteLine("===== FINAL FINANCING REPORT =====");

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

// ========== Requested Financing ==========

Console.WriteLine("===== REQUESTED FINANCING =====");
Console.WriteLine($"Requested amount: {requestedAmount:N2} EGP");
Console.WriteLine($"Duration: {durationInMonths} months");
Console.WriteLine($"Annual interest rate: {annualInterestRate:F2}%");

// ========== Financial Position ==========

Console.WriteLine("===== FINANCIAL POSITION =====");
Console.WriteLine($"Monthly net income: {monthlyNetIncome:N2} EGP");
Console.WriteLine($"Monthly living expenses: {monthlyLivingExpenses:N2} EGP");
Console.WriteLine($"Existing monthly debt payments: {existingMonthlyDebt:N2} EGP");
Console.WriteLine($"Disposable income before financing: {disposableIncomeBefore:N2} EGP");
Console.WriteLine($"Current debt-to-income ratio: {currentDebtToIncomeRatio:F2}%");
Console.WriteLine($"Total monthly debt after financing: {totalMonthlyDebtAfter:N2} EGP");
Console.WriteLine($"Updated debt-to-income ratio: {updatedDebtToIncomeRatio:F2}%");
Console.WriteLine($"Remaining monthly income: {remainingMonthlyIncome:N2} EGP");

// ========== Financing Plans Comparison ==========

Console.WriteLine("===== FINANCING PLANS COMPARISON =====");
Console.WriteLine("Flat Interest:");
Console.WriteLine($"  Monthly installment: {flatInstallment:N2} EGP");
Console.WriteLine($"  Total interest: {flatTotalInterest:N2} EGP");
Console.WriteLine($"  Total repayment: {flatTotalRepayment:N2} EGP");
Console.WriteLine("Reducing Balance:");
Console.WriteLine($"  Monthly installment: {reducingInstallment:N2} EGP");
Console.WriteLine($"  Total interest: {reducingTotalInterest:N2} EGP");
Console.WriteLine($"  Total repayment: {reducingTotalRepayment:N2} EGP");
Console.WriteLine("Difference:");
Console.WriteLine($"  Monthly installment: {differenceInstallment:N2} EGP");
Console.WriteLine($"  Total interest: {differenceInterest:N2} EGP");
Console.WriteLine($"  Total repayment: {differenceRepayment:N2} EGP");
Console.WriteLine($"Lower cost plan: {lowerCostPlan}");

// ========== Risk and Eligibility ==========

Console.WriteLine("===== RISK AND ELIGIBILITY =====");
Console.WriteLine($"Risk level: {riskLevel}");
Console.WriteLine($"Decision: {decision}");
if (!isApproved)
{
    Console.WriteLine("Rejection reasons:");
    Console.Write(rejectionReasons);
}

// ========== Repayment Schedule ==========

if (isApproved)
{
    Console.WriteLine($"First payment date: {firstPaymentDate:dd/MM/yyyy}");
    Console.WriteLine($"Final payment date: {finalPaymentDate:dd/MM/yyyy}");
    Console.WriteLine("===== MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP) =====");
    Console.WriteLine($"{"No.",-4} {"Due Date",-11} {"Opening Balance",15} {"Payment",11} {"Interest",11} {"Principal",11} {"Closing Balance",15}");

    decimal scheduleOpeningBalance = requestedAmount;
    for (int month = 1; month <= durationInMonths; month++)
    {
        DateTime dueDate = applicationDate.AddMonths(month);
        decimal scheduleInterest = decimal.Round(scheduleOpeningBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);
        decimal schedulePayment;
        if (month == durationInMonths)
        {
            schedulePayment = scheduleOpeningBalance + scheduleInterest;
        }
        else
        {
            schedulePayment = reducingInstallment;
        }
        decimal schedulePrincipal = schedulePayment - scheduleInterest;
        decimal scheduleClosingBalance = scheduleOpeningBalance - schedulePrincipal;

        Console.WriteLine($"{month,-4} {dueDate,-11:dd/MM/yyyy} {scheduleOpeningBalance,15:N2} {schedulePayment,11:N2} {scheduleInterest,11:N2} {schedulePrincipal,11:N2} {scheduleClosingBalance,15:N2}");

        scheduleOpeningBalance = scheduleClosingBalance;
    }
}