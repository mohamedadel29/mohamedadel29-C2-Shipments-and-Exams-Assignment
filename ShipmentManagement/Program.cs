using System.Globalization;
using System.Text;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// The current time is fixed in Part A (never the real clock)
DateTime nowUtc = new DateTime(2026, 12, 24, 15, 0, 0, DateTimeKind.Utc);

bool another = true;
while (another)
{
    // ========== TASK 01: SHIPMENT REFERENCE ==========
    string reference = "";
    bool referenceOk = false;
    while (!referenceOk)
    {
        Console.Write("Shipment reference: ");
        string referenceInput = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

        bool referenceFormatOk = referenceInput.Length == 7 && referenceInput.StartsWith("SH-", StringComparison.Ordinal);
        for (int i = 3; i < referenceInput.Length && referenceFormatOk; i++)
        {
            if (!char.IsAsciiDigit(referenceInput[i]))
            {
                referenceFormatOk = false;
            }
        }

        if (referenceFormatOk)
        {
            reference = referenceInput;
            referenceOk = true;
        }
        else
        {
            Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
        }
    }

    // ========== TASK 02: CUSTOMER NAME ==========
    string customerName = "";
    bool nameOk = false;
    while (!nameOk)
    {
        Console.Write("Customer name: ");
        string nameInput = (Console.ReadLine() ?? "").Trim();

        StringBuilder cleanName = new StringBuilder();
        bool nameCharsOk = nameInput.Length > 0;
        bool startOfWord = true;
        for (int i = 0; i < nameInput.Length; i++)
        {
            char c = nameInput[i];
            if (c == ' ')
            {
                if (!startOfWord)
                {
                    cleanName.Append(' ');
                    startOfWord = true;
                }
            }
            else if (char.IsLetter(c))
            {
                if (startOfWord)
                {
                    cleanName.Append(char.ToUpperInvariant(c));
                }
                else
                {
                    cleanName.Append(char.ToLowerInvariant(c));
                }
                startOfWord = false;
            }
            else
            {
                nameCharsOk = false;
            }
        }

        if (nameCharsOk)
        {
            customerName = cleanName.ToString();
            nameOk = true;
        }
        else
        {
            Console.WriteLine("Invalid name. Use letters and spaces only.");
        }
    }

    // temporary output for this task
    Console.WriteLine("Customer: " + customerName);

    another = false;
}