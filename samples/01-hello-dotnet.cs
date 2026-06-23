// Sample 01: hello-dotnet (zero dependencies, deterministic).
// The smallest kind of grounded sample: it runs anywhere with the .NET SDK,
// needs no network and no secrets, and prints a fact you can put on a slide.
//
// Run:     dotnet run samples/01-hello-dotnet.cs
// Capture: dotnet run samples/01-hello-dotnet.cs > samples/output/01-hello-dotnet.txt

using System.Runtime.InteropServices;

string claim = "A slide claim earns trust when its smallest sample runs.";

Console.WriteLine($"claim:   {claim}");
Console.WriteLine($"runtime: .NET {Environment.Version}");
Console.WriteLine($"os:      {RuntimeInformation.OSDescription.Trim()}");
Console.WriteLine($"arch:    {RuntimeInformation.ProcessArchitecture}");

int answer = Enumerable.Range(1, 100).Sum();
Console.WriteLine($"check:   sum(1..100) = {answer}");
Console.WriteLine(answer == 5050 ? "status:  PASS" : "status:  FAIL");
