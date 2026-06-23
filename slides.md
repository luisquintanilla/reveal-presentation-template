<!--
title: Reveal Presentation Template
subtitle: A deck you can clone, extend, and ground on real runs
speaker: Your Name
event: Use this template
date: TODO Date
repo: https://github.com/luisquintanilla/reveal-presentation-template
-->

<!-- This file is the single source of truth for the deck. It is also a live tour of the
     template: every slide below uses one of the layouts in layouts/. Keep slides short, keep
     notes useful, and ground technical claims with runnable samples. -->

<div class="title-slide">

<span class="kicker">Use this template</span>

# Reveal presentation template

<p class="subtitle">A deck you can clone, extend, and ground on real runs</p>

<div class="title-rule"></div>

<p class="byline">Your Name &nbsp;·&nbsp; TODO Date</p>

</div>

Note:
This deck is also the documentation. Each slide demonstrates a layout from layouts/.
Open layouts/README.md to copy any of these patterns.

---

<span class="kicker">The problem</span>

## Talks are one-off heroic builds

<div class="cols">
<div class="col-left">

Every talk starts from a blank file. The deck, the theme, the demos, and the proof are rebuilt by
hand each time.

- Slow to start
- Easy to drift from the truth
- Hard to hand off

</div>
<div class="col-left callout">

**The promise**

By the end, you can start a new talk in minutes, change the look with one line, and back every
claim with a real run.

</div>
</div>

Note:
Name the pain the audience feels before naming the fix. This is the two-column layout.

---

<span class="kicker">The map</span>

## Four moves

1. Clone the template and edit `slides.md`
2. Pick a theme, or write your own token file
3. Drop in a layout from `layouts/`
4. Ground each claim with a sample in `samples/`

<p class="muted small">Humans and AI assistants follow the same four moves.</p>

Note:
Preview the route. This is the heading-plus-bullets layout, the default content slide.

---

<span class="kicker">Ground the claim</span>

## A claim is true when its smallest sample runs

<div class="cols code-output">
<div class="col-left">

```csharp
string claim = "A slide claim earns trust when its smallest sample runs.";

Console.WriteLine($"claim:   {claim}");
Console.WriteLine($"runtime: .NET {Environment.Version}");

int answer = Enumerable.Range(1, 100).Sum();
Console.WriteLine($"check:   sum(1..100) = {answer}");
Console.WriteLine(answer == 5050 ? "status:  PASS" : "status:  FAIL");
```

</div>
<div class="col-left">

<div class="output">
<span class="output-label">captured output</span>

```text
claim:   A slide claim earns trust when its smallest sample runs.
runtime: .NET 10.0.0
os:      Ubuntu 24.04.4 LTS
arch:    X64
check:   sum(1..100) = 5050
status:  PASS
```
</div>

</div>
</div>

<div class="slide-actions">
<span class="run">dotnet run samples/01-hello-dotnet.cs</span>
</div>

Note:
This output is real. It came from running samples/01-hello-dotnet.cs and saving
samples/output/01-hello-dotnet.txt. Do not hand-write output. Run the sample, then paste it.

---

<span class="kicker">Real models, too</span>

## The same loop grounds AI claims

<div class="cols">
<div class="col-left">

Local model, no token:

```bash
ollama pull llama3.2:1b
dotnet run samples/02-ollama-chat.cs
```

</div>
<div class="col-left">

Cloud model, any GitHub account:

```bash
export GITHUB_TOKEN="$(gh auth token)"
python3 samples/03-github-models.py
```

</div>
</div>

<p class="muted small">Model output is not deterministic. Capture one real run and say so on the slide.</p>

Note:
Two languages and two providers, same discipline. If a provider is missing, the sample prints a
TODO instead of faking a result.

---

<span class="kicker">How to repeat it</span>

## Claim, sample, run, output, slide

<p class="lead">If we cannot run it, we do not present it as proof.</p>

1. Write the claim in one sentence
2. Build the smallest sample that checks it
3. Run it from a clean shell
4. Paste the real output into the slide
5. Keep the run command visible

Note:
This is the discipline behind the whole template. The slide-ground skill runs it for you.

---

<span class="kicker">Make it yours</span>

## A theme is one line

<div class="cols">
<div class="col-left">

A theme is a single token file in `themes/`. Swap the look by pointing one `<link>` in
`index.html` at a different file.

```html
<link rel="stylesheet" href="themes/default.css" />
```

</div>
<div class="col-left">

```css
:root {
  --brand-primary: #1f6feb;
  --brand-accent: #cf222e;
  --deck-bg: #fbfbfd;
  --deck-text: #1c1c22;
}
```

</div>
</div>

<p class="muted small">themes/default.css ships dark. themes/light.css is a worked example you can copy.</p>

Note:
No structural CSS changes to reskin. base.css and components.css read the tokens a theme defines.

---

<span class="kicker">Extend it</span>

## One path, human or agent

<div class="cols">
<div class="col-left">

Add a **layout**: copy a snippet from `layouts/`, then demonstrate it here.

Add a **theme**: copy `themes/default.css` and change the tokens.

Add a **sample**: write the smallest proof in `samples/` and run it.

</div>
<div class="col-left callout">

**Skills**

Each step above is also a skill in `.github/skills/`. An assistant runs the steps. A person runs
the plain-checklist fallback. Same procedure, written once.

</div>
</div>

Note:
This is the core idea. If a procedure is clear enough for a person, an agent can run it. AGENTS.md
is the operating manual for both.

---

<span class="kicker">Close</span>

## One clear next step

- Run `npm install && npm run preview`, then press `S` for speaker view
- Read `AGENTS.md` to see how to extend it, by hand or with an assistant
- Replace these slides with your talk and ground every claim

<p class="foot">github.com/luisquintanilla/reveal-presentation-template</p>

Note:
End with one action. Do not recap every slide.
