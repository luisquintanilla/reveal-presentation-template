# Samples

Slides should not rest on vibes. Put the smallest proof here, run it, then paste the real output
into the deck. Each sample writes its captured run to `output/<name>.txt`, and a slide cites it.

These three samples cover the range a technical talk needs: a zero-dependency local fact, a real
model running locally, and a real model in the cloud. Two languages, to show the grounding
discipline is not tied to any one stack.

## Files

| Sample | Stack | Needs | What it shows |
| --- | --- | --- | --- |
| `01-hello-dotnet.cs` | .NET | SDK only | The smallest grounded sample. Deterministic, no network, no secrets. |
| `02-ollama-chat.cs` | .NET | Ollama (local) | A real model run with no token. Fully reproducible offline. |
| `03-github-models.py` | Python | A GitHub token | A real cloud model run. Standard library only. |

## Run

```bash
# 01 - zero dependencies
dotnet run samples/01-hello-dotnet.cs

# 02 - local model (start Ollama and pull the model first)
ollama pull llama3.2:1b
dotnet run samples/02-ollama-chat.cs

# 03 - cloud model (any GitHub account works)
export GITHUB_TOKEN="$(gh auth token)"
python3 samples/03-github-models.py
```

## Capture for a slide

```bash
dotnet run samples/01-hello-dotnet.cs > samples/output/01-hello-dotnet.txt
```

Keep the output file next to the sample so the slide can cite it. For model samples the output is
not deterministic, so capture one real run and note on the slide that it is one run, not a fixed
value. Never paste output you did not run. If you cannot run a sample, leave a `TODO run against
<provider>` line, which is exactly what `02` and `03` print when their provider is missing.

## Add a sample

1. Create `samples/<name>.<ext>` with the smallest code that checks one claim.
2. Run it and save `samples/output/<name>.txt`.
3. Cite the command and the captured output on a slide (see the `code-output` layout).
4. Re-run after any code, prompt, model, SDK, or package change.

The `slide-ground` skill (`.github/skills/slide-ground/`) runs these same steps, by agent or by hand.
