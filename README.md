# Shipments and Exams

Two console applications and one benchmark, in the solution `BusinessSystems`:

- `ShipmentManagement`: Part A, tasks 01 to 09 (shipments between Berlin, Cairo and Dubai).
- `ExamManagement`: Part B, tasks 10 to 18 (online exams, candidates in four time zones).
- `ShipmentBenchmarks`: task 19 (building the end of day list text, three ways).

## How to run

Requires the .NET SDK.

    dotnet run --project ShipmentManagement
    dotnet run --project ExamManagement
    dotnet run -c Release --project ShipmentBenchmarks

## Benchmark results (task 19)

```
BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6466/22H2/2022Update)
Intel Core i7-2640M CPU 2.80GHz (Sandy Bridge), 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v2
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v2
```

| Method              | LineCount | Mean            | Error        | StdDev       | Ratio | Gen0       | Gen1      | Gen2      | Allocated | Alloc Ratio |
|-------------------- |---------- |----------------:|-------------:|-------------:|------:|-----------:|----------:|----------:|----------:|------------:|
| StringConcat        | 10        |        841.9 ns |      6.30 ns |      5.58 ns |  1.00 |     3.1538 |         - |         - |   6.45 KB |        1.00 |
| Builder             | 10        |        544.9 ns |      3.29 ns |      2.91 ns |  0.65 |     1.6747 |         - |         - |   3.42 KB |        0.53 |
| BuilderWithCapacity | 10        |        339.2 ns |      6.83 ns |      8.64 ns |  0.40 |     1.1778 |         - |         - |   2.41 KB |        0.37 |
|                     |           |                 |              |              |       |            |           |           |           |             |
| StringConcat        | 100       |     70,457.0 ns |    314.24 ns |    262.40 ns |  1.00 |   285.6445 |         - |         - | 584.23 KB |        1.00 |
| Builder             | 100       |      3,601.1 ns |     21.06 ns |     17.59 ns |  0.05 |    12.9852 |         - |         - |  26.69 KB |        0.05 |
| BuilderWithCapacity | 100       |      3,125.9 ns |     54.26 ns |     76.06 ns |  0.04 |    11.2991 |         - |         - |  23.14 KB |        0.04 |
|                     |           |                 |              |              |       |            |           |           |           |             |
| StringConcat        | 1000      | 10,713,031.9 ns | 46,323.97 ns | 41,064.99 ns |  1.00 | 22796.8750 | 8890.6250 | 8890.6250 |  57702 KB |       1.000 |
| Builder             | 1000      |    115,930.1 ns |  2,106.68 ns |  3,461.34 ns |  0.01 |    73.9746 |   36.9873 |   36.9873 | 239.15 KB |       0.004 |
| BuilderWithCapacity | 1000      |    113,722.7 ns |  1,692.81 ns |  1,321.63 ns |  0.01 |    73.9746 |   73.9746 |   73.9746 | 230.59 KB |       0.004 |

### 10 lines

|Rank|Way|Time|Memory|Gen0|Gen1|Gen2|
|----|---|----|------|----|----|----|
|1 | BuilderWithCapacity | 339.2 ns | 2.41 KB | 1.1778 | 0 | 0 |
|2 | Builder | 544.9 ns | 3.42 KB | 1.6747 | 0 | 0 |
|3 | StringConcat | 841.9 ns | 6.45 KB | 3.1538 | 0 | 0 |

### 100 lines

|Rank|Way|Time|Memory|Gen0|Gen1|Gen2|
|----|---|----|------|----|----|----|
|1 | BuilderWithCapacity | 3,125.9 ns | 23.14 KB | 11.2991 | 0 | 0 |
|2 | Builder | 3,601.1 ns | 26.69 KB | 12.9852 | 0 | 0 |
|3 | StringConcat | 70,457.0 ns | 584.23 KB | 285.6445 | 0 | 0 |

### 1000 lines

|Rank|Way|Time|Memory|Gen0|Gen1|Gen2|
|----|---|----|------|----|----|----|
|1 | BuilderWithCapacity | 113,722.7 ns | 230.59 KB | 73.9746 | 73.9746 | 73.9746 |
|2 | Builder | 115,930.1 ns | 239.15 KB | 73.9746 | 36.9873 | 36.9873 |
|3 | StringConcat | 10,713,031.9 ns | 57702 KB | 22796.8750 | 8890.6250 | 8890.6250 |

### Winners

|Lines|Fastest|Least memory|Least GC|
|-----|-------|------------|--------|
|10 | BuilderWithCapacity | BuilderWithCapacity | BuilderWithCapacity |
|100 | BuilderWithCapacity | BuilderWithCapacity | BuilderWithCapacity |
|1000 | BuilderWithCapacity | BuilderWithCapacity | Builder |

At 1000 lines, Gen0 is the same for Builder and BuilderWithCapacity (73.9746), but Builder has fewer Gen1 and Gen2 collections (36.9873 against 73.9746), so it has the least GC work.

## Answers

**1. عند 1000 سطر مين الأسرع، وكام مرة أسرع من A؟**
الأسرع هي `BuilderWithCapacity` (way C) بـ 113,722.7 ns، و`StringConcat` (way A) خدت 10,713,031.9 ns. يعني C أسرع من A بحوالي **94 مرة** (10,713,031.9 ÷ 113,722.7). والـ `Builder` (way B) قريبة منها جدًا، أسرع من A بحوالي 92 مرة.

**2. مين أكتر ذاكرة وبيدي الـ GC أكتر شغل؟ وليه؟**
`StringConcat` (way A). عند 1000 سطر حجزت **57702 KB**، يعني حوالي 250 ضعف الـ `BuilderWithCapacity` (230.59 KB)، والـ GC عندها Gen0 = 22796.8750 وGen1 = 8890.6250 وGen2 = 8890.6250. السبب إن الـ `string` في C# مبيتغيرش (immutable)، فكل مرة بعمل `+=` بيتعمل string جديد وبيتنسخ فيه النص القديم كله، والنص القديم بيبقى زبالة والـ GC لازم ينضفها. وكل ما السطور تزيد النسخ بتكبر.

**3. إيه الفرق بين B و C؟ وليه؟**
الاتنين بيستخدموا `StringBuilder`. الفرق إن B بيبدأ بحجم صغير وكل ما يتملي بيكبّر الـ buffer بتاعه وينقل اللي فيه، أما C فبياخد الحجم الكامل من الأول (`new StringBuilder(capacity)`) فبيحجز مرة واحدة ومبيكبرش. عشان كده C أسرع شوية وأقل ذاكرة (230.59 KB مقابل 239.15 KB عند 1000 سطر)، بس الفرق صغير جدًا لو قارنته بالفرق مع A.

**4. هتستخدم أنهي طريقة في task 09؟**
هستخدم `StringBuilder` وبالتحديد way B (`Builder`). هي قريبة جدًا من C في السرعة (115,930.1 ns مقابل 113,722.7 ns عند 1000 سطر)، ونتيجتي بينت إن الـ GC بتاعها في Gen1 وGen2 أقل (36.9873 مقابل 73.9746). وكمان في task 09 مش بعرف عدد الشحنات من أول اليوم، فمش هقدر أحدد الـ capacity المظبوط لـ C من البداية.