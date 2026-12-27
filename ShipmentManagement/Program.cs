using System.Globalization;
using System.Text;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// The current time is fixed in Part A (never the real clock)
DateTime nowUtc = new DateTime(2026, 12, 24, 15, 0, 0, DateTimeKind.Utc);

// ========== TASK 09: END OF DAY DATA ==========
StringBuilder dayList = new StringBuilder();
int shipmentCount = 0;
int scheduledCount = 0;
int inTransitCount = 0;
int overdueCount = 0;
int onTimeCount = 0;
int lateCount = 0;
TimeSpan totalTripTime = TimeSpan.Zero;
int deliveredCount = 0;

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

    // ========== TASK 03: ROUTE AND CATEGORY ==========
    string origin = "";
    bool originOk = false;
    while (!originOk)
    {
        Console.Write("Origin: ");
        string originInput = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
        if (originInput == "berlin")
        {
            origin = "Berlin";
            originOk = true;
        }
        else if (originInput == "cairo")
        {
            origin = "Cairo";
            originOk = true;
        }
        else if (originInput == "dubai")
        {
            origin = "Dubai";
            originOk = true;
        }
        else
        {
            Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
        }
    }

    string destination = "";
    bool destinationOk = false;
    while (!destinationOk)
    {
        Console.Write("Destination: ");
        string destinationInput = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
        string destinationName = "";
        if (destinationInput == "berlin")
        {
            destinationName = "Berlin";
        }
        else if (destinationInput == "cairo")
        {
            destinationName = "Cairo";
        }
        else if (destinationInput == "dubai")
        {
            destinationName = "Dubai";
        }

        if (destinationName == "")
        {
            Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
        }
        else if (destinationName == origin)
        {
            Console.WriteLine("Destination must be different from origin.");
        }
        else
        {
            destination = destinationName;
            destinationOk = true;
        }
    }

    string category = "";
    int categoryDays = 0;
    bool categoryOk = false;
    while (!categoryOk)
    {
        Console.Write("Category (Express / Standard / Heavy Cargo): ");
        string categoryInput = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
        if (categoryInput == "express")
        {
            category = "Express";
            categoryDays = 1;
            categoryOk = true;
        }
        else if (categoryInput == "standard")
        {
            category = "Standard";
            categoryDays = 3;
            categoryOk = true;
        }
        else if (categoryInput == "heavy cargo")
        {
            category = "Heavy Cargo";
            categoryDays = 5;
            categoryOk = true;
        }
        else
        {
            Console.WriteLine("Unknown category.");
        }
    }

    // company data of the origin center and of the destination center
    // working days use DayOfWeek numbers: Sunday = 0 ... Saturday = 6
    string originTzId = "";
    int originFirstDay = 0;
    int originLastDay = 0;
    TimeSpan originOpen = TimeSpan.Zero;
    TimeSpan originCutoff = TimeSpan.Zero;
    if (origin == "Berlin")
    {
        originTzId = "Europe/Berlin";
        originFirstDay = 1;
        originLastDay = 5;
        originOpen = new TimeSpan(8, 0, 0);
        originCutoff = new TimeSpan(15, 0, 0);
    }
    else if (origin == "Cairo")
    {
        originTzId = "Africa/Cairo";
        originFirstDay = 0;
        originLastDay = 4;
        originOpen = new TimeSpan(9, 0, 0);
        originCutoff = new TimeSpan(14, 0, 0);
    }
    else
    {
        originTzId = "Asia/Dubai";
        originFirstDay = 1;
        originLastDay = 6;
        originOpen = new TimeSpan(8, 0, 0);
        originCutoff = new TimeSpan(16, 0, 0);
    }

    string destinationTzId = "";
    int destinationFirstDay = 0;
    int destinationLastDay = 0;
    TimeSpan destinationClose = TimeSpan.Zero;
    if (destination == "Berlin")
    {
        destinationTzId = "Europe/Berlin";
        destinationFirstDay = 1;
        destinationLastDay = 5;
        destinationClose = new TimeSpan(17, 0, 0);
    }
    else if (destination == "Cairo")
    {
        destinationTzId = "Africa/Cairo";
        destinationFirstDay = 0;
        destinationLastDay = 4;
        destinationClose = new TimeSpan(16, 0, 0);
    }
    else
    {
        destinationTzId = "Asia/Dubai";
        destinationFirstDay = 1;
        destinationLastDay = 6;
        destinationClose = new TimeSpan(18, 0, 0);
    }

    TimeZoneInfo originTz = TimeZoneInfo.FindSystemTimeZoneById(originTzId);
    TimeZoneInfo destinationTz = TimeZoneInfo.FindSystemTimeZoneById(destinationTzId);

    // ========== TASK 04: REGISTRATION DATE AND TIME (ORIGIN LOCAL TIME) ==========
    DateTime registeredLocal = DateTime.MinValue;
    bool registeredOk = false;
    while (!registeredOk)
    {
        Console.Write("Registration date (yyyy-MM-dd): ");
        string registrationDateInput = (Console.ReadLine() ?? "").Trim();
        Console.Write("Registration time (HH:mm): ");
        string registrationTimeInput = (Console.ReadLine() ?? "").Trim();

        bool dateParsed = DateTime.TryParseExact(registrationDateInput, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime registrationDate);
        bool timeParsed = DateTime.TryParseExact(registrationTimeInput, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime registrationTime);

        if (!dateParsed || !timeParsed)
        {
            Console.WriteLine("Invalid date or time.");
        }
        else
        {
            DateTime registrationCandidate = registrationDate.Date + registrationTime.TimeOfDay;
            if (originTz.IsInvalidTime(registrationCandidate))
            {
                Console.WriteLine("This time does not exist. Enter another time.");
            }
            else if (originTz.IsAmbiguousTime(registrationCandidate))
            {
                Console.WriteLine("This time happens twice. Enter another time.");
            }
            else
            {
                registeredLocal = registrationCandidate;
                registeredOk = true;
            }
        }
    }

    // ========== TASK 05: DISPATCH ==========
    int registeredDay = (int)registeredLocal.DayOfWeek;
    bool registeredOnWorkingDay = registeredDay >= originFirstDay && registeredDay <= originLastDay;
    TimeSpan registeredTime = registeredLocal.TimeOfDay;

    DateTime dispatchLocal;
    if (registeredOnWorkingDay && registeredTime < originOpen)
    {
        dispatchLocal = registeredLocal.Date + originOpen;
    }
    else if (registeredOnWorkingDay && registeredTime <= originCutoff)
    {
        dispatchLocal = registeredLocal;
    }
    else
    {
        // after the cutoff, or not a working day: next working day at opening time
        DateTime nextDay = registeredLocal.Date.AddDays(1);
        while ((int)nextDay.DayOfWeek < originFirstDay || (int)nextDay.DayOfWeek > originLastDay)
        {
            nextDay = nextDay.AddDays(1);
        }
        dispatchLocal = nextDay + originOpen;
    }

    DateTime dispatchUtc = TimeZoneInfo.ConvertTimeToUtc(dispatchLocal, originTz);
    DateTime dispatchDestinationLocal = TimeZoneInfo.ConvertTimeFromUtc(dispatchUtc, destinationTz);

    // ========== TASK 06: DEADLINE ==========
    // the dispatch day (in the destination time) is not counted
    DateTime countedDay = dispatchDestinationLocal.Date;
    int countedWorkingDays = 0;
    while (countedWorkingDays < categoryDays)
    {
        countedDay = countedDay.AddDays(1);
        int countedDayNumber = (int)countedDay.DayOfWeek;
        if (countedDayNumber >= destinationFirstDay && countedDayNumber <= destinationLastDay)
        {
            countedWorkingDays++;
        }
    }
    DateTime deadlineLocal = countedDay + destinationClose;
    DateTime deadlineUtc = TimeZoneInfo.ConvertTimeToUtc(deadlineLocal, destinationTz);

    // ========== TASK 07: DELIVERY AND STATUS ==========
    bool delivered = false;
    bool deliveredAnswerOk = false;
    while (!deliveredAnswerOk)
    {
        Console.Write("Delivered? (Y/N): ");
        string deliveredInput = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
        if (deliveredInput == "Y")
        {
            delivered = true;
            deliveredAnswerOk = true;
        }
        else if (deliveredInput == "N")
        {
            deliveredAnswerOk = true;
        }
        else
        {
            Console.WriteLine("Invalid answer. Enter Y or N.");
        }
    }

    DateTime deliveredLocal = DateTime.MinValue;
    DateTime deliveredUtc = DateTime.MinValue;
    if (delivered)
    {
        bool deliveryOk = false;
        while (!deliveryOk)
        {
            Console.Write("Actual delivery (yyyy-MM-dd HH:mm): ");
            string deliveryInput = (Console.ReadLine() ?? "").Trim();

            bool deliveryParsed = DateTime.TryParseExact(deliveryInput, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime deliveryCandidate);
            if (!deliveryParsed || destinationTz.IsInvalidTime(deliveryCandidate) || destinationTz.IsAmbiguousTime(deliveryCandidate))
            {
                Console.WriteLine("Invalid date or time.");
            }
            else
            {
                DateTime deliveryCandidateUtc = TimeZoneInfo.ConvertTimeToUtc(deliveryCandidate, destinationTz);
                if (deliveryCandidateUtc < dispatchUtc || deliveryCandidateUtc > nowUtc)
                {
                    Console.WriteLine("Delivery time is not possible.");
                }
                else
                {
                    deliveredLocal = deliveryCandidate;
                    deliveredUtc = deliveryCandidateUtc;
                    deliveryOk = true;
                }
            }
        }
    }

    string status;
    if (delivered)
    {
        if (deliveredUtc <= deadlineUtc)
        {
            status = "Delivered on Time";
        }
        else
        {
            status = "Delivered Late";
        }
    }
    else if (nowUtc < dispatchUtc)
    {
        status = "Scheduled";
    }
    else if (nowUtc <= deadlineUtc)
    {
        status = "In Transit";
    }
    else
    {
        status = "Overdue";
    }

    // trip time is measured in UTC, so a clock change does not break it
    TimeSpan tripTime = TimeSpan.Zero;
    string tripTimeText = "";
    if (delivered)
    {
        tripTime = deliveredUtc - dispatchUtc;
        int tripDays = tripTime.Days;
        int tripHours = tripTime.Hours;
        int tripMinutes = tripTime.Minutes;
        tripTimeText = tripDays + (tripDays == 1 ? " day" : " days") + ", "
            + tripHours + (tripHours == 1 ? " hour" : " hours") + ", "
            + tripMinutes + (tripMinutes == 1 ? " minute" : " minutes");
    }

    // ========== TASK 08: SHIPMENT REPORT ==========
    int labelWidth = "Destination Time".Length;
    string reportLine = new string('=', 40);

    StringBuilder report = new StringBuilder();
    report.AppendLine(reportLine);
    report.AppendLine(" SHIPMENT REPORT");
    report.AppendLine(reportLine);
    report.AppendLine("Reference".PadRight(labelWidth) + " : " + reference);
    report.AppendLine("Customer".PadRight(labelWidth) + " : " + customerName);
    report.AppendLine("Route".PadRight(labelWidth) + " : " + origin + " to " + destination);
    report.AppendLine("Category".PadRight(labelWidth) + " : " + category);
    report.AppendLine("Registered".PadRight(labelWidth) + " : " + registeredLocal.ToString("yyyy-MM-dd HH:mm") + " (" + origin + ")");
    report.AppendLine("Dispatch".PadRight(labelWidth) + " : " + dispatchLocal.ToString("yyyy-MM-dd HH:mm") + " (" + origin + ")");
    report.AppendLine("Dispatch UTC".PadRight(labelWidth) + " : " + dispatchUtc.ToString("yyyy-MM-dd HH:mm") + " UTC");
    report.AppendLine("Destination Time".PadRight(labelWidth) + " : " + dispatchDestinationLocal.ToString("yyyy-MM-dd HH:mm") + " (" + destination + ")");
    report.AppendLine("Deadline".PadRight(labelWidth) + " : " + deadlineLocal.ToString("yyyy-MM-dd HH:mm") + " (" + destination + ")");
    if (delivered)
    {
        report.AppendLine("Delivered".PadRight(labelWidth) + " : " + deliveredLocal.ToString("yyyy-MM-dd HH:mm") + " (" + destination + ")");
        report.AppendLine("Trip Time".PadRight(labelWidth) + " : " + tripTimeText);
    }
    else
    {
        report.AppendLine("Delivered".PadRight(labelWidth) + " : not delivered yet");
    }
    report.AppendLine("Status".PadRight(labelWidth) + " : " + status);
    report.AppendLine(reportLine);

    Console.Write(report.ToString());

    // ========== TASK 09: ADD TO THE END OF DAY LIST ==========
    shipmentCount++;
    dayList.AppendLine(shipmentCount + ". " + reference + " | " + customerName + " | " + origin + " to " + destination + " | " + status);

    if (status == "Scheduled")
    {
        scheduledCount++;
    }
    else if (status == "In Transit")
    {
        inTransitCount++;
    }
    else if (status == "Overdue")
    {
        overdueCount++;
    }
    else if (status == "Delivered on Time")
    {
        onTimeCount++;
    }
    else
    {
        lateCount++;
    }

    if (delivered)
    {
        deliveredCount++;
        totalTripTime += tripTime;
    }

    bool anotherAnswerOk = false;
    while (!anotherAnswerOk)
    {
        Console.Write("Process another shipment? (Y/N): ");
        string anotherInput = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
        if (anotherInput == "Y")
        {
            anotherAnswerOk = true;
        }
        else if (anotherInput == "N")
        {
            another = false;
            anotherAnswerOk = true;
        }
        else
        {
            Console.WriteLine("Invalid answer. Enter Y or N.");
        }
    }
}

// ========== TASK 09: END OF DAY LIST AND NUMBERS ==========
dayList.Insert(0, "SHIPMENTS TODAY: " + shipmentCount + Environment.NewLine);
Console.WriteLine();
Console.Write(dayList.ToString());
Console.WriteLine();

int numbersWidth = "Delivered on Time".Length;
Console.WriteLine("Scheduled".PadRight(numbersWidth) + " : " + scheduledCount);
Console.WriteLine("In Transit".PadRight(numbersWidth) + " : " + inTransitCount);
Console.WriteLine("Overdue".PadRight(numbersWidth) + " : " + overdueCount);
Console.WriteLine("Delivered on Time".PadRight(numbersWidth) + " : " + onTimeCount);
Console.WriteLine("Delivered Late".PadRight(numbersWidth) + " : " + lateCount);

string averageTripText = "N/A";
if (deliveredCount > 0)
{
    long averageMinutes = (long)Math.Round(totalTripTime.TotalMinutes / deliveredCount, MidpointRounding.AwayFromZero);
    TimeSpan averageTrip = TimeSpan.FromMinutes(averageMinutes);
    int averageDays = averageTrip.Days;
    int averageHours = averageTrip.Hours;
    int averageRestMinutes = averageTrip.Minutes;
    averageTripText = averageDays + (averageDays == 1 ? " day" : " days") + ", "
        + averageHours + (averageHours == 1 ? " hour" : " hours") + ", "
        + averageRestMinutes + (averageRestMinutes == 1 ? " minute" : " minutes");
}
Console.WriteLine("Average trip time".PadRight(numbersWidth) + " : " + averageTripText);