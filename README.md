# Reveal presentation template

Great talks need a clean deck and proof the audience can trust. This template gives you a RevealJS deck, a reusable visual system, a tiny sample-output pattern, and a Pages workflow you can adapt for any talk.

Use it as a starting point. Replace the placeholders, keep the structure, and ground technical claims with real runs.

## What's in here

| Path | What it is |
| --- | --- |
| `slides.md` | The deck. Markdown is the source of truth. |
| `index.html` | RevealJS bootstrap that renders `slides.md`. |
| `css/` | Theme tokens and reusable slide components. |
| `assets/fonts/` | Self-hosted Space Grotesk and Open Sans. |
| `assets/img/` | Drop talk images here. |
| `assets/diagrams/` | Drop talk diagrams here. |
| `samples/` | Small runnable samples and captured output. |
| `.devcontainer/` | Node + .NET + Azure CLI environment. |
| `.github/workflows/deploy-pages.yml` | GitHub Pages deploy workflow. |
| `.github/skills/slide-ground/` | Skill for claim to sample to real output. |

## Start a new talk

1. Copy this repo or create a new repo from it after Luis publishes it.
2. Edit the metadata block at the top of `slides.md`.
3. Replace the placeholder slides with the talk story.
4. Put images in `assets/img/` and diagrams in `assets/diagrams/`.
5. Put runnable proof in `samples/`.
6. Run each sample and paste the real output into the matching slide.
7. Build and preview before you commit.

After publishing on GitHub, Luis should open the repository settings and turn on **Template repository** so new talks can start from **Use this template**.

## Run locally

You need Node.js 18 or newer.

```bash
npm install
npm run preview
```

Open http://localhost:8000. Press `S` for speaker view.

- `npm run build` writes the static site to `public/`.
- `npm run serve` serves an already-built `public/`.
- `npm run clean` removes `public/`.

## Run the sample

You need the .NET 10 SDK for the C# sample.

```bash
dotnet run samples/hello-ai.cs
```

Capture output when it is ready for a slide:

```bash
dotnet run samples/hello-ai.cs > samples/output/hello-ai.txt
```

The included sample is a local placeholder. It proves the folder pattern without needing a token. For a real AI slide, replace it with the smallest provider call, run against the real model or service, and paste that real output into `slides.md`.

## Ground every technical claim

Use this loop:

1. Write the claim in one sentence.
2. Write the smallest sample that can check it.
3. Run it from a clean shell.
4. Save the exact output in `samples/output/`.
5. Paste the exact output into the slide.
6. Keep the run command visible on the slide or in speaker notes.

Do not paste expected output. Do not tidy model output until it changes the truth. If the output is messy, the sample or claim needs work.

## Deploy with GitHub Pages

The workflow builds the deck and publishes `public/` on every push to `main`. After Luis publishes the repo:

1. Open **Settings → Pages**.
2. Set **Source** to **GitHub Actions**.
3. Push to `main`.
4. Read the Pages URL from the completed workflow run.

The workflow has no hardcoded repository name.

## Template repo note

This repo is ready to become a GitHub template repository after Luis publishes it. Do not publish from this scaffold task. Luis will create the GitHub repo, push it, and set the **Template repository** flag himself.

## Credits

Built with RevealJS. Fonts are Space Grotesk and Open Sans under the SIL Open Font License.
