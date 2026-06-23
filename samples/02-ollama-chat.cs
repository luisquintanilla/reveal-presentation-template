// Sample 02: ollama-chat (real local model, no secrets).
// Calls a model running in Ollama on localhost. Fully local: anyone can
// reproduce it with `ollama pull llama3.2:1b`, no token, no cloud account.
// Model output is not deterministic, so capture one real run for the slide
// and note that it is one run, not a fixed value.
//
// Setup:   ollama pull llama3.2:1b   (and have `ollama serve` running)
// Run:     dotnet run samples/02-ollama-chat.cs
// Capture: dotnet run samples/02-ollama-chat.cs > samples/output/02-ollama-chat.txt

using System.Text;
using System.Text.Json;

string model = Environment.GetEnvironmentVariable("OLLAMA_MODEL") ?? "llama3.2:1b";
string host = Environment.GetEnvironmentVariable("OLLAMA_HOST") ?? "http://localhost:11434";
string prompt = "In one short sentence, tell a developer audience why to ground slides on real runs.";

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(120) };

// Build the request body as JSON text so the sample runs without the
// reflection-based serializer (off by default for file-based apps).
static string Json(string s) => $"\"{JsonEncodedText.Encode(s)}\"";
string body = $$"""
{
  "model": {{Json(model)}},
  "prompt": {{Json(prompt)}},
  "stream": false,
  "options": { "temperature": 0.2 }
}
""";

Console.WriteLine($"model:  {model}");
Console.WriteLine($"prompt: {prompt}");

try
{
    using var content = new StringContent(body, Encoding.UTF8, "application/json");
    using var resp = await http.PostAsync($"{host}/api/generate", content);
    resp.EnsureSuccessStatusCode();
    using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
    string reply = doc.RootElement.GetProperty("response").GetString()?.Trim() ?? "";
    Console.WriteLine($"reply:  {reply}");
    Console.WriteLine("status: grounded (one real local run)");
}
catch (Exception ex)
{
    Console.WriteLine($"reply:  TODO run against Ollama; the call failed: {ex.Message}");
    Console.WriteLine("status: not grounded yet (is `ollama serve` running and the model pulled?)");
}
