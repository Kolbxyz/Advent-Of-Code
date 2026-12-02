// main.cs
string input = File.ReadAllText("./2026/Day02/input").Trim();
string colors = "roygbv";

// main loop
int Distance(string program)
{
    int pos = 0, total = 0;
    foreach (char c in program)
    {
        int target = colors.IndexOf(c);
        total += (target - pos + 5) % 6 + 1;
        pos = target;
    }
    return total;
}

// answer
Console.WriteLine($"Task 1: {Distance(input)}"); // Part 1
Console.WriteLine($"Task 2: {Distance(string.Concat(input.OrderBy(c => "rvbgyo".IndexOf(c))))}"); // Part 2
