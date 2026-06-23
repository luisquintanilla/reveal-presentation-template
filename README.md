# Reveal presentation template

Great talks need a clean deck and proof the audience can trust. This template gives you a RevealJS
deck, a reusable visual system with swappable themes, a layout catalog, and a sample-output
workflow that grounds technical claims on real runs.

It is built to be picked up and extended by **people and AI coding assistants alike** (Copilot CLI,
Claude Code, Cursor, and similar). The same procedures work either way: an assistant runs the
steps, a person runs the plain-checklist fallback. The deck you are looking at is also a live tour
of the template.

## Start here

1. Click **Use this template** on GitHub, or clone this repo.
2. Install and preview:

   ```bash
   npm install
   npm run preview
   ```

   Open http://localhost:8000. Press `S` for speaker view.
3. Read [`AGENTS.md`](AGENTS.md). It is the operating manual for the whole template, for people and
   assistants. It points at the skill for each thing you might want to do.
4. Replace the slides with your talk and ground every claim with a real run.

## What's in here

| Path | What it is |
| --- | --- |
| `slides.md` | The deck. Markdown is the source of truth. Also the live tour. |
| `index.html` | RevealJS bootstrap. Loads base + components + one theme. |
| `css/base.css` | Structural styling. Theme-neutral; reads tokens. |
| `css/components.css` | Reusable slide components. |
| `themes/` | Swappable themes. A theme is one token file. `default.css` + `light.css`. |
| `layouts/` | Canonical copy-paste slide snippets, one per file. |
| `samples/` | Small runnable proofs and captured output. |
| `assets/` | Self-hosted fonts, images, diagrams. |
| `.devcontainer/` | Node + .NET + Azure CLI environment. |
| `.github/skills/` | The extension procedures (start a talk, ground a claim, add a theme or layout, voice-check, rehearse). |
| `.github/workflows/deploy-pages.yml` | GitHub Pages deploy. |

## Extend it

Everything you might add has one home and one procedure, usable by hand or with an assistant:

- **Start a new talk** with the `scaffold-new-talk` skill.
- **Add a theme** by copying `themes/default.css` and changing the tokens (`new-theme` skill).
- **Add a layout or component** from `layouts/README.md` and `css/components.css` (`new-layout` skill).
- **Ground a claim** with a sample in `samples/` (`slide-ground` skill).
- **Check the voice** of your prose (`voice-check` skill).
- **Time the talk** before delivery (`rehearse-timing` skill).

See [`AGENTS.md`](AGENTS.md) for the full map and conventions.

## Run the samples

The samples cover a zero-dependency local fact, a real local model, and a real cloud model. See
[`samples/README.md`](samples/README.md).

```bash
dotnet run samples/01-hello-dotnet.cs          # zero dependencies
dotnet run samples/02-ollama-chat.cs           # local model via Ollama
export GITHUB_TOKEN="$(gh auth token)"
python3 samples/03-github-models.py            # cloud model via GitHub Models
```

## Ground every technical claim

Use this loop:

1. Write the claim in one sentence.
2. Write the smallest sample that can check it.
3. Run it from a clean shell.
4. Save the exact output in `samples/output/`.
5. Paste the exact output into the slide.
6. Keep the run command visible on the slide or in speaker notes.

Do not paste expected output. If the output is messy, the sample or claim needs work.

## Deploy with GitHub Pages

The workflow builds the deck and publishes `public/` on every push to `main`.

1. Open **Settings → Pages**.
2. Set **Source** to **GitHub Actions**.
3. Push to `main`.
4. Read the Pages URL from the completed workflow run.

The workflow has no hardcoded repository name.

## Credits

Built with RevealJS. Fonts are Space Grotesk and Open Sans under the SIL Open Font License.
