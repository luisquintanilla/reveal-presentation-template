# Samples

Slides should not rest on vibes. Put the smallest proof here, run it, then paste the real output into the deck.

## Files

| Path | What it shows |
| --- | --- |
| `hello-ai.cs` | A local placeholder for the sample-output pattern. Replace it with the smallest real model or API call for your talk. |
| `output/hello-ai.txt` | Captured output from `hello-ai.cs`. Keep output files next to samples so slides can cite them. |

## Run

```bash
dotnet run samples/hello-ai.cs
```

To capture output:

```bash
dotnet run samples/hello-ai.cs > samples/output/hello-ai.txt
```

When the claim is about an AI system, do not leave the placeholder in place. Run the real provider, for example gpt-5-mini on Azure OpenAI or GitHub Models, then paste the real output into `slides.md`.
