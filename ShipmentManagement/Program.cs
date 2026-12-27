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

    // temporary output for this task
    Console.WriteLine("Reference: " + reference);

    another = false;
}