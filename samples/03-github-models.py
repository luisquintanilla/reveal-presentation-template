#!/usr/bin/env python3
# Sample 03: github-models (real cloud model, token-based, non-.NET).
# Proves the grounding discipline is language-agnostic and shows the cloud
# path. It uses the GitHub Models inference endpoint with a GitHub token, so
# anyone with a GitHub account can reproduce it.
#
# Setup:   export GITHUB_TOKEN="$(gh auth token)"   (or a PAT with models scope)
# Run:     python3 samples/03-github-models.py
# Capture: python3 samples/03-github-models.py > samples/output/03-github-models.txt
#
# No extra packages: standard library only.

import json
import os
import sys
import urllib.error
import urllib.request

ENDPOINT = "https://models.github.ai/inference/chat/completions"
MODEL = os.environ.get("GITHUB_MODEL", "openai/gpt-4o-mini")
PROMPT = "In one short sentence, tell a developer audience why to ground slides on real runs."

token = os.environ.get("GITHUB_TOKEN") or os.environ.get("GH_TOKEN")

print(f"model:  {MODEL}")
print(f"prompt: {PROMPT}")

if not token:
    print("reply:  TODO run against GitHub Models; set GITHUB_TOKEN first")
    print('status: not grounded yet (run: export GITHUB_TOKEN="$(gh auth token)")')
    sys.exit(0)

body = json.dumps(
    {
        "model": MODEL,
        "temperature": 0.2,
        "messages": [{"role": "user", "content": PROMPT}],
    }
).encode()

req = urllib.request.Request(
    ENDPOINT,
    data=body,
    headers={"Authorization": f"Bearer {token}", "Content-Type": "application/json"},
)

try:
    with urllib.request.urlopen(req, timeout=60) as resp:
        data = json.load(resp)
    reply = data["choices"][0]["message"]["content"].strip()
    print(f"reply:  {reply}")
    print("status: grounded (one real cloud run)")
except urllib.error.HTTPError as err:
    print(f"reply:  TODO run against GitHub Models; HTTP {err.code}")
    print("status: not grounded yet (check the token scope and model name)")
