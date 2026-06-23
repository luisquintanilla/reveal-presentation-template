// Build script: assembles the static site into public/ for GitHub Pages.
// It copies the deck, styles, assets, and the reveal.js files we load.

import { cpSync, rmSync, mkdirSync, existsSync, readFileSync, writeFileSync } from "node:fs";
import { createHash } from "node:crypto";
import { join } from "node:path";

const out = "public";

rmSync(out, { recursive: true, force: true });
mkdirSync(out, { recursive: true });

const items = ["index.html", "slides.md", "css", "assets"];
for (const item of items) {
  if (existsSync(item)) {
    cpSync(item, join(out, item), { recursive: true });
  }
}

function readDeckTitle(markdown) {
  const match = markdown.match(/^<!--\s*([\s\S]*?)\s*-->/);
  if (!match) return "TODO Talk Title";

  for (const line of match[1].split(/\r?\n/)) {
    const title = line.match(/^\s*title:\s*(.+?)\s*$/);
    if (title) return title[1];
  }

  return "TODO Talk Title";
}

const hashSource = ["css/theme.css", "css/components.css", "slides.md"]
  .filter(existsSync)
  .map((f) => readFileSync(f))
  .reduce((h, buf) => h.update(buf), createHash("sha256"));
const ver = hashSource.digest("hex").slice(0, 10);

const indexPath = join(out, "index.html");
const slides = readFileSync("slides.md", "utf8");
let html = readFileSync(indexPath, "utf8");
html = html
  .replace("TODO Talk Title", readDeckTitle(slides))
  .replace('href="css/theme.css"', `href="css/theme.css?v=${ver}"`)
  .replace('href="css/components.css"', `href="css/components.css?v=${ver}"`)
  .replace('data-markdown="slides.md"', `data-markdown="slides.md?v=${ver}"`);
writeFileSync(indexPath, html);

const reveal = "node_modules/reveal.js";
if (!existsSync(reveal)) {
  console.error("reveal.js not found. Run `npm install` first.");
  process.exit(1);
}
cpSync(join(reveal, "dist"), join(out, "reveal", "dist"), { recursive: true });
cpSync(join(reveal, "plugin"), join(out, "reveal", "plugin"), { recursive: true });

console.log("Built site into ./public");
