<!--
title: TODO Talk Title
subtitle: TODO Talk Subtitle
speaker: TODO Speaker Name
event: TODO Event Name
date: TODO Date
repo: TODO Repo URL after publishing
-->

<!-- This file is the single source of truth for the deck. Keep slides short, keep notes useful, and ground claims with runnable samples. -->

<div class="title-slide">

<span class="kicker">TODO Event Name</span>

# TODO Talk Title

<p class="subtitle">TODO Talk Subtitle</p>

<div class="title-rule"></div>

<p class="byline">TODO Speaker Name &nbsp;·&nbsp; TODO Date</p>

</div>

Note:
Open with the problem your audience already feels. Set a clear promise. Tell them what they will be able to do by the end.

---

<span class="kicker">The problem</span>

## TODO Name the pain

<div class="cols">
<div class="col-left">

What is hard, slow, risky, or confusing for the audience today?

- TODO pain point
- TODO pain point
- TODO pain point

</div>
<div class="col-left callout">

**Talk promise**

By the end, you can TODO outcome in TODO context.

</div>
</div>

Note:
Keep this grounded in a real user situation. Avoid naming the solution before the audience feels the problem.

---

<span class="kicker">The map</span>

## TODO Three to five beats

1. TODO beat one
2. TODO beat two
3. TODO beat three
4. TODO optional beat four

<p class="muted small">Each beat should earn its place by answering the problem.</p>

Note:
Preview the route. This is where you tell the audience how the talk will move.

---

<span class="kicker">Ground the claim</span>

## Prove one point with a tiny run

<div class="cols code-output">
<div class="col-left">

```csharp
string claim = "A slide claim earns trust when its smallest sample runs.";
string prompt = "Say hello to the audience in one short sentence.";

Console.WriteLine("sample: hello-ai");
Console.WriteLine($"claim: {claim}");
Console.WriteLine($"prompt: {prompt}");
Console.WriteLine("result: TODO replace this placeholder with output from a real model run.");
Console.WriteLine("status: local scaffold verified; model grounding still needed");
```

</div>
<div class="col-left">

<div class="output">
<span class="output-label">captured output</span>

```text
sample: hello-ai
claim: A slide claim earns trust when its smallest sample runs.
prompt: Say hello to the audience in one short sentence.
result: TODO replace this placeholder with output from a real model run.
status: local scaffold verified; model grounding still needed
```
</div>

</div>
</div>

<div class="slide-actions">
<span class="run">dotnet run samples/hello-ai.cs</span>
</div>

Note:
This slide shows the pattern, not a finished claim. Before a real talk, replace the placeholder with a minimal sample that calls the real system, run it, and paste the real output.

---

<span class="kicker">How to repeat it</span>

## Claim to sample to output

1. Write the slide claim in one sentence.
2. Build the smallest sample that can check it.
3. Run the sample from a clean shell.
4. Paste the real output into the slide.
5. Keep the command visible so the audience can rerun it.

<p class="lead">If we cannot run it, we do not present it as proof.</p>

Note:
This is the discipline. The deck gets stronger when the code and slides move together.

---

<span class="kicker">Close</span>

## TODO One clear next step

- TODO what the audience should try first
- TODO where they can find code or docs
- TODO what they should remember

<p class="foot">TODO Repo URL after publishing</p>

Note:
End with one action. Do not recap every slide.
