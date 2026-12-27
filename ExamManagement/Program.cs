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

// ========== TASK 17: CERTIFICATE COUNTER ==========
int certificateCounter = 0;

// ========== TASK 18: END OF DAY DATA ==========
StringBuilder candidateList = new StringBuilder();
int candidateCount = 0;
int acceptedCount = 0;
int rejectedCount = 0;
int passedCount = 0;
int failedCount = 0;
int invalidSubmissionCount = 0;
decimal scoreSum = 0m;
decimal highestScore = 0m;
int scoredCount = 0;

bool another = true;
while (another)
{
    // ========== TASK 12: CANDIDATE ==========
    string candidateName = "";
    bool candidateNameOk = false;
    while (!candidateNameOk)
    {
        Console.Write("Candidate full name: ");
        string nameInput = (Console.ReadLine() ?? "").Trim();

        StringBuilder cleanName = new StringBuilder();
        bool nameCharsOk = nameInput.Length > 0;
        bool startOfWord = true;
        int wordCount = 0;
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
                    wordCount++;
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

        if (nameCharsOk && wordCount >= 2)
        {
            candidateName = cleanName.ToString();
            candidateNameOk = true;
        }
        else
        {
            Console.WriteLine("Invalid name. Enter first and last name, letters only.");
        }
    }

    string locationName = "";
    string locationTzId = "";
    bool locationOk = false;
    while (!locationOk)
    {
        Console.Write("Location (1 Germany, 2 Egypt, 3 UAE, 4 New York): ");
        string locationInput = (Console.ReadLine() ?? "").Trim();
        if (locationInput == "1")
        {
            locationName = "Germany";
            locationTzId = "Europe/Berlin";
            locationOk = true;
        }
        else if (locationInput == "2")
        {
            locationName = "Egypt";
            locationTzId = "Africa/Cairo";
            locationOk = true;
        }
        else if (locationInput == "3")
        {
            locationName = "UAE";
            locationTzId = "Asia/Dubai";
            locationOk = true;
        }
        else if (locationInput == "4")
        {
            locationName = "New York";
            locationTzId = "America/New_York";
            locationOk = true;
        }
        else
        {
            Console.WriteLine("Invalid location. Enter a number from 1 to 4.");
        }
    }

    TimeZoneInfo candidateTz = TimeZoneInfo.FindSystemTimeZoneById(locationTzId);
    DateTime localExamStart = TimeZoneInfo.ConvertTimeFromUtc(examStartUtc, candidateTz);
    DateTime localExamEnd = TimeZoneInfo.ConvertTimeFromUtc(examEndUtc, candidateTz);
    TimeSpan startOffset = candidateTz.GetUtcOffset(examStartUtc);
    TimeSpan endOffset = candidateTz.GetUtcOffset(examEndUtc);
    string startOffsetText = (startOffset < TimeSpan.Zero ? "-" : "+") + startOffset.ToString(@"hh\:mm");
    string endOffsetText = (endOffset < TimeSpan.Zero ? "-" : "+") + endOffset.ToString(@"hh\:mm");

    Console.WriteLine("Local exam start".PadRight(16) + ": " + localExamStart.ToString("yyyy-MM-dd HH:mm") + " " + startOffsetText);
    Console.WriteLine("Local exam end".PadRight(16) + ": " + localExamEnd.ToString("yyyy-MM-dd HH:mm") + " " + endOffsetText);

    // ========== TASK 13: LOGIN ==========
    DateTime loginUtc = DateTime.MinValue;
    bool loginTimeOk = false;
    while (!loginTimeOk)
    {
        Console.Write("Local login time (yyyy-MM-dd HH:mm): ");
        string loginInput = (Console.ReadLine() ?? "").Trim();

        if (!DateTime.TryParseExact(loginInput, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime loginCandidate))
        {
            Console.WriteLine("Invalid date or time.");
        }
        else if (candidateTz.IsInvalidTime(loginCandidate))
        {
            Console.WriteLine("This time does not exist. Enter another time.");
        }
        else if (candidateTz.IsAmbiguousTime(loginCandidate))
        {
            Console.WriteLine("This time happens twice. Enter another time.");
        }
        else
        {
            loginUtc = TimeZoneInfo.ConvertTimeToUtc(loginCandidate, candidateTz);
            loginTimeOk = true;
        }
    }

    bool loginAccepted = false;
    string loginRejectedText = "";
    // the candidate starts at the exam start, never before it
    DateTime candidateStartUtc = examStartUtc;
    if (loginUtc < loginOpensUtc)
    {
        loginRejectedText = "Rejected: too early";
        Console.WriteLine(loginRejectedText);
    }
    else if (loginUtc < examStartUtc)
    {
        int waitMinutes = (int)(examStartUtc - loginUtc).TotalMinutes;
        Console.WriteLine("Accepted, wait " + waitMinutes + (waitMinutes == 1 ? " minute" : " minutes"));
        loginAccepted = true;
    }
    else if (loginUtc == examStartUtc)
    {
        Console.WriteLine("Accepted on time");
        loginAccepted = true;
    }
    else if (loginUtc <= loginClosesUtc && loginUtc <= examEndUtc)
    {
        int lateMinutes = (int)(loginUtc - examStartUtc).TotalMinutes;
        Console.WriteLine("Accepted late by " + lateMinutes + (lateMinutes == 1 ? " minute" : " minutes"));
        candidateStartUtc = loginUtc;
        loginAccepted = true;
    }
    else
    {
        loginRejectedText = "Rejected: too late";
        Console.WriteLine(loginRejectedText);
    }

    if (loginAccepted)
    {
        int availableMinutes = (int)(examEndUtc - candidateStartUtc).TotalMinutes;
        Console.WriteLine("Available exam time: " + availableMinutes + " minutes");
    }

    // ========== TASK 14: SUBMISSION AND ANSWERS ==========
    bool submissionAccepted = false;
    DateTime submissionUtc = DateTime.MinValue;
    string candidateAnswers = "";
    if (loginAccepted)
    {
        bool submissionTimeOk = false;
        while (!submissionTimeOk)
        {
            Console.Write("Local submission time (yyyy-MM-dd HH:mm): ");
            string submissionInput = (Console.ReadLine() ?? "").Trim();

            if (!DateTime.TryParseExact(submissionInput, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime submissionCandidate))
            {
                Console.WriteLine("Invalid date or time.");
            }
            else if (candidateTz.IsInvalidTime(submissionCandidate))
            {
                Console.WriteLine("This time does not exist. Enter another time.");
            }
            else if (candidateTz.IsAmbiguousTime(submissionCandidate))
            {
                Console.WriteLine("This time happens twice. Enter another time.");
            }
            else
            {
                submissionUtc = TimeZoneInfo.ConvertTimeToUtc(submissionCandidate, candidateTz);
                submissionTimeOk = true;
            }
        }

        if (submissionUtc < candidateStartUtc || submissionUtc > examEndUtc)
        {
            Console.WriteLine("Submission rejected: outside the allowed time");
        }
        else
        {
            submissionAccepted = true;
            bool answersOk = false;
            while (!answersOk)
            {
                Console.Write("Answers (A-D, - for blank): ");
                string answersInput = (Console.ReadLine() ?? "").Replace(" ", "").ToUpperInvariant();

                bool answersCharsOk = answersInput.Length == questionCount;
                for (int i = 0; i < answersInput.Length; i++)
                {
                    char answerChar = answersInput[i];
                    if ((answerChar < 'A' || answerChar > 'D') && answerChar != '-')
                    {
                        answersCharsOk = false;
                    }
                }

                if (answersCharsOk)
                {
                    candidateAnswers = answersInput;
                    answersOk = true;
                }
                else
                {
                    Console.WriteLine("Invalid answers. Use A to D, or - for a blank.");
                }
            }
        }
    }

    // ========== TASK 15: MARKING ==========
    int correctCount = 0;
    decimal score = 0m;
    string grade = "";
    StringBuilder marking = new StringBuilder();
    if (submissionAccepted)
    {
        for (int i = 0; i < questionCount; i++)
        {
            if (candidateAnswers[i] == '-')
            {
                marking.Append('-');
            }
            else if (candidateAnswers[i] == answerKey[i])
            {
                marking.Append('+');
                correctCount++;
            }
            else
            {
                marking.Append('x');
            }
        }

        score = (decimal)correctCount / questionCount * 100;

        if (score >= 90)
        {
            grade = "Excellent";
        }
        else if (score >= 80)
        {
            grade = "Very Good";
        }
        else if (score >= 70)
        {
            grade = "Good";
        }
        else if (score >= 60)
        {
            grade = "Pass";
        }
        else
        {
            grade = "Fail";
        }
    }

    // ========== TASK 16: RESULT ==========
    if (submissionAccepted)
    {
        int usedMinutes = (int)(submissionUtc - candidateStartUtc).TotalMinutes;
        int resultLabelWidth = "Your answers".Length;
        string resultLine = new string('=', 40);

        StringBuilder result = new StringBuilder();
        result.AppendLine(resultLine);
        result.AppendLine(" EXAM RESULT");
        result.AppendLine(resultLine);
        result.AppendLine("Candidate".PadRight(resultLabelWidth) + " : " + candidateName);
        result.AppendLine("Exam".PadRight(resultLabelWidth) + " : " + examTitle);
        result.AppendLine("Location".PadRight(resultLabelWidth) + " : " + locationName);
        result.AppendLine("Used time".PadRight(resultLabelWidth) + " : " + usedMinutes + " minutes");
        result.AppendLine("Answer key".PadRight(resultLabelWidth) + " : " + answerKey);
        result.AppendLine("Your answers".PadRight(resultLabelWidth) + " : " + candidateAnswers);
        result.AppendLine("Marking".PadRight(resultLabelWidth) + " : " + marking);
        result.AppendLine("Correct".PadRight(resultLabelWidth) + " : " + correctCount + " of " + questionCount);
        result.AppendLine("Score".PadRight(resultLabelWidth) + " : " + score.ToString("F2") + "%");
        result.AppendLine("Grade".PadRight(resultLabelWidth) + " : " + grade);
        result.AppendLine(resultLine);

        Console.Write(result.ToString());
    }

    // ========== TASK 17: CERTIFICATE ==========
    if (submissionAccepted && grade != "Fail")
    {
        certificateCounter++;
        DateTime submissionDateGermany = TimeZoneInfo.ConvertTimeFromUtc(submissionUtc, germanyTz).Date;
        string initials = candidateName[0].ToString() + candidateName[candidateName.LastIndexOf(' ') + 1];
        string certificateNumber = "CERT-" + submissionDateGermany.ToString("yyyyMMdd") + "-" + initials + "-" + certificateCounter.ToString("D4");

        StringBuilder certificate = new StringBuilder();
        certificate.AppendLine("Certificate {NUMBER}");
        certificate.AppendLine("This certifies that {NAME} passed {EXAM}");
        certificate.AppendLine("with grade {GRADE} on {DATE}. Valid until {EXPIRY}.");
        certificate.Replace("{NUMBER}", certificateNumber);
        certificate.Replace("{NAME}", candidateName);
        certificate.Replace("{EXAM}", examTitle);
        certificate.Replace("{GRADE}", grade);
        certificate.Replace("{DATE}", submissionDateGermany.ToString("yyyy-MM-dd"));
        certificate.Replace("{EXPIRY}", submissionDateGermany.AddYears(2).ToString("yyyy-MM-dd"));

        Console.WriteLine();
        Console.Write(certificate.ToString());
    }

    // ========== TASK 18: ADD TO THE END OF DAY LIST ==========
    candidateCount++;
    if (!loginAccepted)
    {
        rejectedCount++;
        candidateList.AppendLine(candidateCount + ". " + candidateName + " | " + locationName + " | " + loginRejectedText);
    }
    else if (!submissionAccepted)
    {
        acceptedCount++;
        invalidSubmissionCount++;
        candidateList.AppendLine(candidateCount + ". " + candidateName + " | " + locationName + " | Invalid submission");
    }
    else
    {
        acceptedCount++;
        if (grade == "Fail")
        {
            failedCount++;
        }
        else
        {
            passedCount++;
        }
        scoreSum += score;
        if (scoredCount == 0 || score > highestScore)
        {
            highestScore = score;
        }
        scoredCount++;
        candidateList.AppendLine(candidateCount + ". " + candidateName + " | " + locationName + " | " + grade + " " + score.ToString("F2") + "%");
    }

    bool anotherAnswerOk = false;
    while (!anotherAnswerOk)
    {
        Console.Write("Process another candidate? (Y/N): ");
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

// ========== TASK 18: END OF DAY LIST AND NUMBERS ==========
candidateList.Insert(0, "CANDIDATES TODAY: " + candidateCount + Environment.NewLine);
Console.WriteLine();
Console.Write(candidateList.ToString());
Console.WriteLine();

int numbersWidth = "Invalid submission".Length;
Console.WriteLine("Accepted".PadRight(numbersWidth) + " : " + acceptedCount);
Console.WriteLine("Rejected".PadRight(numbersWidth) + " : " + rejectedCount);
Console.WriteLine("Passed".PadRight(numbersWidth) + " : " + passedCount);
Console.WriteLine("Failed".PadRight(numbersWidth) + " : " + failedCount);
Console.WriteLine("Invalid submission".PadRight(numbersWidth) + " : " + invalidSubmissionCount);
if (scoredCount > 0)
{
    Console.WriteLine("Average score".PadRight(numbersWidth) + " : " + (scoreSum / scoredCount).ToString("F2") + "%");
    Console.WriteLine("Highest score".PadRight(numbersWidth) + " : " + highestScore.ToString("F2") + "%");
}
else
{
    Console.WriteLine("Average score".PadRight(numbersWidth) + " : N/A");
    Console.WriteLine("Highest score".PadRight(numbersWidth) + " : N/A");
}