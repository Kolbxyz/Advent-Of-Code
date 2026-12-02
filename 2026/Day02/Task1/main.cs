// deps
using System.Linq;

// main.cs
string str = File.ReadAllText("./2026/Day02/input");
var colors = "roygbv";
var vals = colors
    .Select((character, index) => new { character, index })
    .ToList();

// main loop
int ans = 0;
int ptr = 0;
foreach (char next in str) {
    if (next == '\n' || next == 0) break;
    int curr = colors[ptr % colors.Length];
    Console.WriteLine($"Next color is: {next} : {curr - 97}");
    ++ptr;
}

// answer
Console.WriteLine(ans);
