# Summary

Output created at `/mnt/c/Dev/reveal-presentation-template`.

No GitHub repository was created. Nothing was pushed.

## What was created

- Generic RevealJS presentation scaffold.
- Placeholder `slides.md` with TODO metadata, title slide, problem slide, map slide, proof slide, repeatable loop, and close.
- Reusable theme and components in `css/`.
- Local sample-output pattern in `samples/` with a tiny `hello-ai.cs` placeholder and captured output.
- General `.devcontainer/` with Node, .NET 10, and Azure CLI.
- General GitHub Pages workflow with no hardcoded repo name.
- `slide-ground` skill at `.github/skills/slide-ground/SKILL.md`.
- README with clone-and-adapt steps, local preview, Pages deploy, and template-repo note.

## Directory tree

```text
.
.devcontainer/
  README.md
  devcontainer.json
.github/
  skills/
    slide-ground/
      SKILL.md
  workflows/
    deploy-pages.yml
.gitignore
README.md
SUMMARY.md
assets/
  diagrams/.gitkeep
  fonts/
    open-sans-v34-latin-600.woff2
    open-sans-v34-latin-700.woff2
    open-sans-v34-latin-regular.woff2
    space-grotesk-v12-latin-700.woff2
  img/.gitkeep
build.mjs
css/
  components.css
  theme.css
index.html
package-lock.json
package.json
samples/
  README.md
  hello-ai.cs
  output/hello-ai.txt
scripts/
  README.md
serve.mjs
slides.md
```

## Stripped vs kept

Stripped:

- From Models to Agents slide content.
- Talk-specific diagrams and assets.
- Full .NET AI sample set.
- Aspire demo app.
- Talk abstract, outline, and runbook.
- Hardcoded package and repo names.

Kept and generalized:

- RevealJS Markdown deck shape.
- Build and local serve scripts.
- GitHub Pages deploy workflow.
- Font and CSS structure.
- Code-plus-output slide component.
- Dev container pattern.
- Ground claims on real runnable output discipline.

## Decisions

- Used `/mnt/c/Dev/reveal-presentation-template` because this is a generic RevealJS presentation template, not a .NET AI talk repo.
- Kept one local placeholder sample so the scaffold can run without secrets or live service calls.
- Marked AI output as TODO instead of inventing model output.
- Kept Azure CLI in the devcontainer because future AI talks may need keyless Azure OpenAI runs.
- Removed generated `node_modules/` and `public/` after validation so the scaffold stays clean.

## Validation

- `node --check build.mjs` passed.
- `node --check serve.mjs` passed.
- `dotnet run samples/hello-ai.cs` passed.
- Captured sample output matches `samples/output/hello-ai.txt`.
- `npm ci --ignore-scripts && npm run build` passed.
- README and skill prose passed the no em dash and banned-word check.

## TODO for Luis

1. Review `/mnt/c/Dev/reveal-presentation-template` locally.
2. Replace TODO metadata in `slides.md`.
3. Tune `css/theme.css` brand tokens if the talk needs a different look.
4. Replace the placeholder sample with a real sample for the first talk.
5. Run the real model or service, for example gpt-5-mini on Azure OpenAI or GitHub Models.
6. Paste the real output into `slides.md` and save it under `samples/output/`.
7. Run `npm install && npm run preview`.
8. Create the GitHub repo yourself when ready.
9. Push the repo yourself.
10. In GitHub settings, enable Pages with GitHub Actions.
11. Set the repository's **Template repository** flag.
