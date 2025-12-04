
var content = File.ReadAllText("C:\\_work\\_devdesk\\aoc2025\\day-02\\input.txt");

var ranges = content.Split(',');

long total = 0;
foreach (var range in ranges)
{
    var bounds = range.Split('-').Select(long.Parse).ToArray();
    var min = bounds[0];
    var max = bounds[1];

    for (long i = min; i <= max; i++)
    {
        if (IsInvalidId(i))
        {
            total = total + i;
        }
    }
}


Console.WriteLine($"Total: {total}");
Console.ReadLine();

bool IsInvalidId(long id)
{
    var numberString = id.ToString();
    int half = numberString.Length / 2;
    for (int i = 1; i <=half; i++)
    {
        if (SplitAndCompare(numberString, i) == true) return true;

    }
    return false;
}

bool SplitAndCompare(string numberString, int length)
{
    int cursor = 0;
    var baseNumber = numberString.Substring(cursor, length);

    if (numberString.Length % length != 0) return false;

    while(true)
    {
        cursor = cursor + length;

        if (cursor + length > numberString.Length) break;

        if (numberString.Substring(cursor, length) != baseNumber) return false;
    }

    return true;
}