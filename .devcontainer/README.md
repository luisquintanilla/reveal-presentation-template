# Dev container

Use this when you want the same slide and sample environment everywhere.

It gives you:

- Node for RevealJS build and preview
- .NET 10 SDK for file-based C# samples
- Azure CLI for keyless Azure OpenAI runs when a talk needs real model output

## Open it

- Codespaces: open the repo in a codespace after publishing.
- Local: install Docker and the VS Code Dev Containers extension, then reopen in container.

## Run

```bash
npm install
npm run preview
```

Open http://localhost:8000. Press `S` for speaker view.

Run the placeholder sample:

```bash
dotnet run samples/hello-ai.cs
```

For a real AI claim, replace the placeholder with the smallest provider call, sign in or set the needed token, run it, and paste the real output into `slides.md`.
