using System.Globalization;
using System.Text;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

TimeZoneInfo germanyTz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

// ========== TASK 10: EXAM INFORMATION (GERMANY TIME) ==========
string examTitle = "";
bool titleOk = false;
while (!titleOk)
{
    Console.Write("Exam title: ");
    string titleInput = (Console.ReadLine() ?? "").Trim();
    if (titleInput == "")
    {
        Console.WriteLine("Title cannot be empty.");
    }
    else
    {
        examTitle = titleInput;
        titleOk = true;
    }
}

DateTime examStartGermany = DateTime.MinValue;
bool examStartOk = false;
while (!examStartOk)
{
    Console.Write("Exam date in Germany (yyyy-MM-dd): ");
    string examDateInput = (Console.ReadLine() ?? "").Trim();
    Console.Write("Exam time in Germany (HH:mm): ");
    string examTimeInput = (Console.ReadLine() ?? "").Trim();

    bool examDateParsed = DateTime.TryParseExact(examDateInput, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime examDate);
    bool examTimeParsed = DateTime.TryParseExact(examTimeInput, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime examTime);

    if (!examDateParsed || !examTimeParsed)
    {
        Console.WriteLine("Invalid date or time.");
    }
    else
    {
        DateTime examStartCandidate = examDate.Date + examTime.TimeOfDay;
        if (germanyTz.IsInvalidTime(examStartCandidate))
        {
            Console.WriteLine("This time does not exist. Enter another time.");
        }
        else if (germanyTz.IsAmbiguousTime(examStartCandidate))
        {
            Console.WriteLine("This time happens twice. Enter another time.");
        }
        else
        {
            examStartGermany = examStartCandidate;
            examStartOk = true;
        }
    }
}

int durationMinutes = 0;
bool durationOk = false;
while (!durationOk)
{
    Console.Write("Duration in minutes (1-480): ");
    string durationInput = (Console.ReadLine() ?? "").Trim();
    if (int.TryParse(durationInput, NumberStyles.None, CultureInfo.InvariantCulture, out int durationValue) && durationValue >= 1 && durationValue <= 480)
    {
        durationMinutes = durationValue;
        durationOk = true;
    }
    else
    {
        Console.WriteLine("Invalid duration.");
    }
}

// all comparisons are made in UTC
DateTime examStartUtc = TimeZoneInfo.ConvertTimeToUtc(examStartGermany, germanyTz);
DateTime examEndUtc = examStartUtc.AddMinutes(durationMinutes);
DateTime loginOpensUtc = examStartUtc.AddMinutes(-30);
DateTime loginClosesUtc = examStartUtc.AddMinutes(15);
DateTime examEndGermany = TimeZoneInfo.ConvertTimeFromUtc(examEndUtc, germanyTz);

Console.WriteLine("Exam".PadRight(12) + ": " + examTitle);
Console.WriteLine("Germany".PadRight(12) + ": " + examStartGermany.ToString("yyyy-MM-dd HH:mm") + " to " + examEndGermany.ToString("yyyy-MM-dd HH:mm"));
Console.WriteLine("UTC".PadRight(12) + ": " + examStartUtc.ToString("yyyy-MM-dd HH:mm") + " to " + examEndUtc.ToString("yyyy-MM-dd HH:mm"));
Console.WriteLine("Login opens".PadRight(12) + ": " + loginOpensUtc.ToString("yyyy-MM-dd HH:mm") + " UTC");
Console.WriteLine("Login closes".PadRight(12) + ": " + loginClosesUtc.ToString("yyyy-MM-dd HH:mm") + " UTC");

// ========== TASK 11: ANSWER KEY ==========
string answerKey = "";
bool keyOk = false;
while (!keyOk)
{
    Console.Write("Answer key: ");
    string keyInput = (Console.ReadLine() ?? "").Replace(" ", "").ToUpperInvariant();

    bool keyCharsOk = keyInput.Length > 0;
    for (int i = 0; i < keyInput.Length; i++)
    {
        if (keyInput[i] < 'A' || keyInput[i] > 'D')
        {
            keyCharsOk = false;
        }
    }

    if (keyCharsOk)
    {
        answerKey = keyInput;
        keyOk = true;
    }
    else
    {
        Console.WriteLine("Invalid answer key. Use the letters A to D only.");
    }
}
int questionCount = answerKey.Length;