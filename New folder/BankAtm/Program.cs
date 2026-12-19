using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const int CorrectPin = 1234;
const int MaxPinAttempts = 3;

decimal openingBalance = 15000m;
decimal balance = openingBalance;

const decimal MinWithdrawal = 100m;
const decimal MaxWithdrawalPerTx = 5000m;
decimal dailyWithdrawalLimit = 10000m;
decimal totalWithdrawn = 0m;

decimal depositLimitPerTx = 20000m;
decimal totalDeposited = 0m;

int notes200 = 20;
int notes100 = 30;

bool authenticated = false;
for (int attempt = 1; attempt <= MaxPinAttempts; attempt++)
{
    Console.Write("Enter PIN: ");
    string? pinInput = Console.ReadLine();

    if (int.TryParse(pinInput, out int enteredPin) && enteredPin == CorrectPin)
    {
        authenticated = true;
        break;
    }

    int attemptsLeft = MaxPinAttempts - attempt;
    Console.WriteLine($"Wrong PIN. Attempts left: {attemptsLeft}");
}

if (!authenticated)
{
    Console.WriteLine("Access blocked. Too many wrong attempts.");
    return;
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Check Balance");
    Console.WriteLine("2. Withdraw Cash");
    Console.WriteLine("3. Deposit Cash");
    Console.WriteLine("4. Exit");
    Console.Write("Choose: ");

    string? choice = Console.ReadLine();

    if (choice == "1")
    {
        Console.WriteLine($"Current balance: {balance:N2} EGP");
    }
    else if (choice == "2")
    {
        Console.Write("Amount to withdraw: ");
        string? amountInput = Console.ReadLine();

        if (!decimal.TryParse(amountInput, out decimal amount))
        {
            Console.WriteLine("Rejected: invalid amount.");
            continue;
        }

        decimal remainingDailyLimit = dailyWithdrawalLimit - totalWithdrawn;

        if (amount < MinWithdrawal)
        {
            Console.WriteLine($"Rejected: minimum withdrawal is {MinWithdrawal:N2} EGP.");
            continue;
        }
        if (amount > MaxWithdrawalPerTx)
        {
            Console.WriteLine($"Rejected: maximum per withdrawal is {MaxWithdrawalPerTx:N2} EGP.");
            continue;
        }
        if (amount % 100m != 0m)
        {
            Console.WriteLine("Rejected: amount must be a multiple of 100 EGP.");
            continue;
        }
        if (amount > balance)
        {
            Console.WriteLine("Rejected: insufficient balance.");
            continue;
        }
        if (amount > remainingDailyLimit)
        {
            Console.WriteLine("Rejected: daily withdrawal limit exceeded.");
            continue;
        }

        int amountInt = (int)amount;
        int needed200 = Math.Min(amountInt / 200, notes200);
        int remainderAfter200 = amountInt - (needed200 * 200);
        int needed100 = remainderAfter200 / 100;

        if (needed100 > notes100 || (needed200 * 200 + needed100 * 100) != amountInt)
        {
            Console.WriteLine("Rejected: ATM cannot dispense the exact amount with available banknotes.");
            continue;
        }

        notes200 -= needed200;
        notes100 -= needed100;
        balance -= amount;
        totalWithdrawn += amount;

        Console.WriteLine($"Take: {needed200} x 200, {needed100} x 100");
    }
    else if (choice == "3")
    {
        Console.Write("How many banknotes do you want to deposit? ");
        string? countInput = Console.ReadLine();

        if (!int.TryParse(countInput, out int count) || count <= 0)
        {
            Console.WriteLine("No deposit was made.");
            continue;
        }

        decimal acceptedInTx = 0m;
        int added200 = 0;
        int added100 = 0;
        bool limitReached = false;

        for (int i = 1; i <= count; i++)
        {
            if (limitReached) continue;

            Console.Write($"Banknote {i}: ");
            string? noteInput = Console.ReadLine();

            if (!int.TryParse(noteInput, out int noteValue) || (noteValue != 100 && noteValue != 200))
            {
                Console.WriteLine("Rejected banknote.");
                continue;
            }

            if (acceptedInTx + noteValue > depositLimitPerTx)
            {
                Console.WriteLine("Deposit limit reached. Stopping banknote intake.");
                limitReached = true;
                continue;
            }

            acceptedInTx += noteValue;
            if (noteValue == 200) added200++;
            else added100++;
        }

        if (acceptedInTx == 0m)
        {
            Console.WriteLine("No deposit was made.");
        }
        else
        {
            notes200 += added200;
            notes100 += added100;
            balance += acceptedInTx;
            totalDeposited += acceptedInTx;
            Console.WriteLine($"Accepted deposit: {acceptedInTx:N2} EGP");
        }
    }
    else if (choice == "4")
    {
        break;
    }
    else
    {
        Console.WriteLine("Invalid choice. Please choose between 1 and 4.");
    }
}

string status = balance > openingBalance
    ? "Increased"
    : balance < openingBalance
        ? "Decreased"
        : "Unchanged";

Console.WriteLine();
Console.WriteLine("===== SESSION SUMMARY =====");
Console.WriteLine($"Opening balance : {openingBalance:N2} EGP");
Console.WriteLine($"Total withdrawn : {totalWithdrawn:N2} EGP");
Console.WriteLine($"Total deposited : {totalDeposited:N2} EGP");
Console.WriteLine($"Final balance   : {balance:N2} EGP");
Console.WriteLine($"Balance status  : {status}");
