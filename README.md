# topsolid-automation-mcp

**Community Model Context Protocol server for TopSolid® 7** — bring any MCP-compatible AI agent (Claude, ChatGPT-MCP clients, Cursor, Windsurf, JetBrains, VS Code + Copilot, OpenClaw, etc.) into your TopSolid workflow.

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](./LICENSE)
[![Docs](https://img.shields.io/badge/docs-vitepress-brightgreen)](https://julien38300.github.io/topsolid-automation-mcp/)
[![Release](https://img.shields.io/github/v/release/Julien38300/topsolid-automation-mcp)](https://github.com/Julien38300/topsolid-automation-mcp/releases/latest)
[![CI](https://img.shields.io/github/actions/workflow/status/Julien38300/topsolid-automation-mcp/privacy-scan.yml?branch=main&label=privacy-scan)](https://github.com/Julien38300/topsolid-automation-mcp/actions)

> **Community project.** TopSolid® is a registered trademark of [TOPSOLID SAS](https://www.topsolid.com/). This repository is an **independent, community-maintained** MCP server. It is not endorsed by, sponsored by, or affiliated with TOPSOLID SAS. It wraps the publicly documented TopSolid Automation API and indexes the publicly shipped help documentation. A valid TopSolid license is required to run it against a live TopSolid instance.

## What is this?

An MCP server written in C# (.NET Framework 4.8) that exposes the TopSolid 7 Automation API as a set of 14 tools any MCP client can call. On top of the raw API, it ships with:


- **224 pre-built recipes** — curated C# snippets for the most common CAD/PDM operations (create and replace revolved profiles, create a document from a named template, read mass/volume, set designation, read and edit implicit family catalogs, import any CAD file, export to any format with a guard against empty documents, activate BOM rows, detect drafting scale, ...), browsable with `topsolid_list_recipes`.
- A **4119-edge type graph** of the API (1728 methods, 242 types), queryable by Dijkstra / BFS to discover method chains between any two types.
- A **5809-page help index** (EN + FR) in SQLite FTS5 — ask your agent *"how does the sheet-metal unfolding command work?"* and get the official help excerpt.
- A **2428-command catalog** — look up any ribbon/menu command by keyword, get its FullName ready to invoke.
- A **dry-run compile check** — the script is compiled against the TopSolid assemblies without being run, so hallucinated APIs and syntax errors surface before execution. It uses `CSharpCodeProvider` (the `csc` compiler bundled with the .NET Framework), **not** Roslyn: generated snippets are therefore compiled as **C# 5**, which is why string interpolation (`$"..."`) is rejected everywhere in generated code.
- Corpus search over local user-provided C# examples (paths configured locally, never shipped).

Plus a **native HTTP endpoint** for remote clients (claude.ai web, mobile apps, server-side agents) — Streamable HTTP (MCP spec `2025-03-26`) on port 8080, `X-API-Key` protected, Origin-validated, no Node.js required.

## Quick start

### Prerequisites

- Windows 10/11
- TopSolid 7.15+ (tested on 7.20 / 7.21)
- An MCP client: Claude Code, Claude Desktop, Cursor, Windsurf, VS Code + Copilot...

### Install

**The easy way (v1.8.0+) — one double-click, no terminal, no Node.js:**

1. Download the [latest release](https://github.com/Julien38300/topsolid-automation-mcp/releases/latest) and unzip it.
2. Double-click `install\Installer_TopSolidMCP.bat` — it generates the API key (DPAPI-encrypted in `settings.json`), creates the scheduled task that auto-starts the native server on port 8080, and cleans up any legacy v1.7 Node bridge.
3. A tray icon appears next to the clock: one process serves stdio and native HTTP. Right-click for Status / Restart / Stop / API key.

Since **v1.8.0** the tray also handles:

- **API key management** — generate / copy / regenerate / revoke the `X-API-Key` of the native HTTP endpoint (stored DPAPI-encrypted in `settings.json`, never in clear).
- **Auto-connect** — reconnects to TopSolid by itself (backoff 15/30/60 s capped) if TopSolid was started after the server or gets restarted.
- **What's new** — opens the GitHub release notes of the installed version; the update flow now opens them automatically.
- **Report a bug / Suggest a feature** — prefilled GitHub issue (template, version, OS and connection state auto-injected; API key scrubbed).
- **Language (v1.8.19)** — the whole UI (tray menus, settings, API-key and update dialogs, installer, updater) follows the Windows **display language**: French on `fr-*` systems, English everywhere else (Dutch, German, English…), with an English fallback for anything untranslated and an `Automatic / Français / English` override in the tray settings. A French *regional format* with a non-French display language still gets English.

**Easiest way to configure your AI client:** copy the ready-made prompt of the [Quick start](https://julien38300.github.io/topsolid-automation-mcp/guide/quickstart#_2-confier-l-installation-a-votre-assistant) and paste it into your assistant: it downloads the server, checks its SHA-256, runs the installer, writes the client configuration and runs a test call.

To do it by hand, point your MCP client at `http://127.0.0.1:8080/mcp` (v1.8.0+: the native endpoint, `X-API-Key` required as soon as a key is defined; since v1.8.24 `Authorization: Bearer <key>` works too, and `127.0.0.1` answers without admin rights, where older versions answered 400 and needed `localhost`). ChatGPT Desktop and Codex: see [Integration](https://julien38300.github.io/topsolid-automation-mcp/guide/integration#chatgpt-desktop-et-codex). Details: [`install/README.md`](./install/README.md).

The native endpoint validates the `Origin` header per the MCP HTTP transport spec (DNS-rebinding defense): no Origin (CLI/MCP clients) and `localhost`/`127.0.0.1`/`[::1]` origins are allowed, any other host is rejected with HTTP 403; extra origins can be whitelisted with the `TOPSOLID_MCP_ALLOWED_ORIGINS` environment variable.

**Manual path (developers / headless machines):**

1. Enable remote access in TopSolid: **Tools > Options > General > Automation** → check "Manage remote access", port 8090, restart TopSolid.
2. Download the [latest release](https://github.com/Julien38300/topsolid-automation-mcp/releases/latest) (`TopSolidMcpServer-vX.Y.Z.zip`) and unzip to e.g. `C:\TopSolidMCP\`.
3. Register with your client. For Claude Code CLI:

   ```powershell
   claude mcp add --scope user topsolid C:\TopSolidMCP\TopSolidMcpServer.exe
   ```

Full per-client setup (Claude Desktop, Cursor, Windsurf, JetBrains, VS Code, Antigravity, Continue, OpenClaw...) is in the [integration guide](https://julien38300.github.io/topsolid-automation-mcp/guide/integration).

### First call

In your AI assistant, ask:
> *Read the designation of the open TopSolid document.*

The agent picks `topsolid_run_recipe` with recipe `read_designation` and returns the result.

## The 16 MCP tools

| Tool | Purpose | Needs TopSolid running |
|---|---|---|
| `topsolid_run_recipe` | Run one of 224 pre-built recipes | yes |
| `topsolid_list_recipes` | Browse the recipe catalog, filtered by category or keyword | no |
| `topsolid_api_help` | Search 1728 API methods (109 FR/EN synonyms, accent-insensitive) | no |
| `topsolid_find_path` | Shortest method chain between two types (Dijkstra) | no |
| `topsolid_explore_paths` | Multi-path BFS between two types | no |
| `topsolid_get_state` | Active document, project, connection status | yes |
| `topsolid_detect_dialog` | Title, text and buttons of a dialog box blocking TopSolid; works while TopSolid is frozen | yes (reads its windows, not the API) |
| `topsolid_dismiss_dialog` | Press a button of that dialog box, then return the result of the script it had paused; answers other than Cancel or a lone OK need `confirm: true` | yes (reads its windows, not the API) |
| `topsolid_compare_documents` | Sorted list of what changed between two revisions of a part or assembly (material, parameters, operations, geometry); tells what a target document already has and applies the automatic part to it | yes |
| `topsolid_execute_script` | Compile and run arbitrary C# in the server process, outside a TopSolid modification transaction | yes |
| `topsolid_modify_script` | Compile and run arbitrary C# inside a modification transaction (Pattern D auto-wrapped) | yes |
| `topsolid_get_recipe` | Return the C# source of a recipe | no |
| `topsolid_compile` | Dry-run compile against the TopSolid assemblies (`CSharpCodeProvider`, C# 5) | no |
| `topsolid_search_examples` | Search user-local private corpora of C# samples | no |
| `topsolid_search_help` | FTS5 search over 5809 help pages (EN+FR) | no |
| `topsolid_search_commands` | Lookup UI commands in the 2428-command catalog | no |

### Security: do not auto-approve the script tools

`topsolid_execute_script` and `topsolid_modify_script` are **not** sandboxed, and "read-only" in this project has only ever meant *outside a TopSolid modification transaction* — it is not a permission level.

Both tools compile the C# they are handed and run it **in-process, fully trusted**, on your workstation. `System.IO` is available (export recipes need it), so a script can read and write files anywhere your user account can. A deny-list rejects a handful of symbols before compilation (`System.Diagnostics.Process`, `System.Net`, `System.Reflection`, `DllImport`, `File.Delete`, `Directory.Delete`, registry access, `Environment.Exit`); it is a guardrail against an LLM wandering off, not a security boundary, and `TOPSOLID_MCP_ALLOW_UNSAFE=1` removes it entirely.

Practical consequences:

- **Do not add `topsolid_execute_script` or `topsolid_modify_script` to the auto-approved / always-allow tool list of your MCP client.** Read each script before you let it run.
- Run the server with `--read-only` (or `TOPSOLID_MCP_READ_ONLY=1`) when you only need to query: `topsolid_modify_script` is then not registered at all, and recipes run in read-only mode.
- Since v1.8.24, the server watches TopSolid's windows while a script runs. A message box with a single button (an error such as "nothing to export") is closed and its text added to the result; a question (Yes/No, Save...) returns at once with `Error [topsolid_dialog]` and its text and buttons, instead of blocking until someone clicks. `TOPSOLID_MCP_DIALOG_POLICY=report` never clicks, `off` turns the watch off.
- Since v1.8.23, exports, batch changes, recipes that remove data and scripts that delete TopSolid data are refused until the agent calls again with `confirm: true`, which it should do only after asking you. `--no-confirm` (or `TOPSOLID_MCP_SKIP_CONFIRM=1`) removes that step for unattended automation.
- Do not expose the HTTP endpoint publicly without authentication — see the [HTTP guide](https://julien38300.github.io/topsolid-automation-mcp/guide/bridge-http).

## Data sources & attribution

All the knowledge this server exposes comes from **publicly available** TopSolid material:

- **API graph** (4119 edges, 1728 methods) — extracted by reflection from the TopSolid Automation `.dll` assemblies shipped with every TopSolid installation, cross-referenced with the official API reference at [help.topsolid.com](https://help.topsolid.com/).
- **Help index** (5809 pages, EN + FR) — converted to Markdown from the publicly shipped help site at [help.topsolid.com](https://help.topsolid.com/).
- **UI commands catalog** (2428 commands) — parsed from those same help pages (files ending in `*Command.md`).
- **Recipes** (224 C# snippets) — hand-written for this project, referring back to the public help and the graph for each API call.

No proprietary TopSolid SDK sample code, no customer project, and no identified individual's private code is included in anything that ships with this repo. Private corpora support (`topsolid_search_examples`) is opt-in via environment variables on the user's own machine — nothing is ever bundled.

## Why this exists

TopSolid ships a powerful .NET Automation API, but it is hard to discover: 1728 methods across 46 interfaces, ~10-20% of the product surface is only reachable via ribbon/menu commands, and half the "how do I..." answers are in help pages no one reads. This server collapses that discovery cost for an AI agent — and for a human developer who treats the MCP as a knowledge base for writing standalone TopSolid Automation apps.

## Repository layout

```
topsolid-automation-mcp/
├── server/        TopSolid MCP Server (.NET 4.8, stdio + native HTTP, 2 transports, 1 process)
│   ├── src/       Program.cs, Protocol/, Tools/, Utils/
│   ├── data/      Data shipped next to the .exe: graph.json, help.db,
│   │              commands-catalog.json, recipe-list.txt, recipes.md
│   ├── scripts/   build-release.ps1, update.ps1, sync-topsolid-api.py
│   └── models/    Ollama Modelfile for the local code sub-agent
├── graph/         API graph builder (.NET 4.8, reflection-based)
├── bridge/        Legacy HTTP/SSE bridge (v1.7, superseded by the native endpoint — kept for migration)
├── scripts/       Graph enrichment, help index, commands catalog, privacy scan (Python)
├── data/          Build-time artefacts: graph.json, api-index.json,
│                  recipe-name-mapping-fr-en.json, recipes.md
├── docs/          VitePress documentation site
├── tests/         Automated test harness (C# runner + PowerShell scripts)
└── skills/        Optional skill package for MCP-aware agents
```

`server/data/` is what gets packaged into the release zip and read at runtime (`help.db` in particular lives there, not in the top-level `data/`).

## Contributing

You do not need to write C# to help. Report a bug (the tray menu fills in the details), [request a recipe](https://github.com/Julien38300/topsolid-automation-mcp/issues/new?template=recipe_request.yml), share a script that worked as a [recipe proposal](https://github.com/Julien38300/topsolid-automation-mcp/issues/new?template=recipe_proposal.yml), tell the agent skills about an [API pitfall](https://github.com/Julien38300/topsolid-automation-mcp/issues/new?template=api_pitfall.yml), or say where it runs with a [compatibility report](https://github.com/Julien38300/topsolid-automation-mcp/issues/new?template=compatibility_report.yml). Questions go to [Discussions](https://github.com/Julien38300/topsolid-automation-mcp/discussions).

To change code, recipes, skills or docs, read [CONTRIBUTING.md](./CONTRIBUTING.md): only public material, signed-off commits (`git commit -s`), and a recipe is tested on a real TopSolid before it is merged. Good first tasks carry the [good first issue](https://github.com/Julien38300/topsolid-automation-mcp/labels/good%20first%20issue) label.

All interactions are governed by our [Code of Conduct](./CODE_OF_CONDUCT.md). Security problems: see [SECURITY.md](./SECURITY.md).

## License

[MIT](./LICENSE). Use commercially, fork, modify freely. TopSolid itself is proprietary — you need your own license from TOPSOLID SAS to run this against a live TopSolid instance. Trademark and source notice: [NOTICE](./NOTICE).
