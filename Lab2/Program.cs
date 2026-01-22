using Lab2;

var duplicates = DuplicateDetector.FindDuplicates(TestData.Words);

Console.WriteLine("Duplicates:");
bool hasDuplicates = false;

foreach (var d in duplicates)
{
    Console.WriteLine(d);
    hasDuplicates = true;
}

if (!hasDuplicates)
{
    Console.WriteLine("No duplicates.");
}

Console.WriteLine();

DuplicateDetector.CompareTexts(TestData.Text1, TestData.Text2);
