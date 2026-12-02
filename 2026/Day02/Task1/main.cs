// main.cs
string str = File.ReadAllText("./2026/Day02/input").Trim();
int ans = 0;
int i = 0;
string colors = "roygbv";

// main loop
foreach (char next in str)
{
    if (next == '\n' || next == 0) break;
    do { i = (i + 1) % colors.Length; ++ans; }
    while (colors[i] != next);
}

// answer
Console.WriteLine(ans);
