
var lines = File.ReadAllLines("C:\\_work\\_devdesk\\aoc2025\\day-01\\input.txt");

int handle = 50;
int handleStopsAtZero = 0;
int handleGoesThroughZero = 0;

foreach(string line in lines)
{
    var direction = line.Substring(0, 1);

    var number = int.Parse(line.Substring(1));

    for (int i=0; i< number; i++)
    {
        if (direction == "L")
        {
            handle = handle - 1;
        }
        else
        {
            handle = handle + 1;
        }    

        if (handle % 100 == 0) handleGoesThroughZero ++;
    }

    

    Console.Out.WriteLine($"{handle} : {handleStopsAtZero}");

    if (handle % 100 == 0) handleStopsAtZero ++;
}

Console.Out.WriteLine($"Stops at: {handleStopsAtZero}");
Console.Out.WriteLine($"Goes through: {handleGoesThroughZero}");