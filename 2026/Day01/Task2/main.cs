// deps
using System.Linq;

// main.cs
//string[] lines = File.ReadAllLines("./2026/Day01/input");

// main loop
//foreach (string line in lines) {
var ans = File.ReadLines("./2026/Day01/input")
    .Select(int.Parse)
    .CountBy(n => n)
    .OrderByDescending(kv => kv.Value)
    .Take(3)
    .Aggregate(1L, (acc, kv) => acc * kv.Key);

// answer
Console.WriteLine(ans);
