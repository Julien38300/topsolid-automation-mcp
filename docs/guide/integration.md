# Integration avec un client MCP

TopSolid MCP supporte deux modes de connexion. L'endpoint HTTP natif est recommande pour la majorite des cas.

## Deux modes de connexion

| | **HTTP natif** (recommande) | **Stdio direct** (alternatif) |
|---|---|---|
| Demarrage | `install\Installer_TopSolidMCP.bat` une fois (ou `TopSolidMcpServer.exe --http-standalone`) | Automatique par le client |
| Config client | `"url": "http://127.0.0.1:8080/mcp"` | `"command": "C:\...\TopSolidMcpServer.exe"` |
| Multi-clients simultanes | Oui | Non (singleton) |
| claude.ai web / app | Oui (via tunnel) | Non |
| Node.js requis | **Non** (natif dans l'exe) | Non |

**Le serveur vient dans le zip de release** : dezipper, double-clic sur `install\Installer_TopSolidMCP.bat` (voie noob) ou lancer l'exe avec `--http-standalone`. Laissez la console ouverte ; en usage quotidien, l'installer a deja cree la tache planifiee qui fait le travail.

---

## Clients compatibles

| Client | Stdio | HTTP natif | Notes |
|--------|-------|-----------------|-------|
| **Claude Desktop** | Oui | Oui | |
| **Claude Code** (terminal) | Oui | Oui | |
| **Cursor** | Oui | Oui | |
| **Windsurf** | Oui | Oui | |
| **VS Code + GitHub Copilot** | Oui | Oui | Mode Agent uniquement |
| **JetBrains + AI Assistant** | Oui | Oui | |
| **Antigravity / Cline / Roo Code** | Oui | Oui | |
| **Continue** | Oui | Oui | |
| **OpenClaw** | Via sous-agent | Via URL | Config `openclaw.json` |
| **claude.ai** (web + app) | Non | Oui (tunnel requis) | Voir [bridge-http](./bridge-http) |
| **ChatGPT Desktop / Codex** | Non | Oui | `%USERPROFILE%\.codex\config.toml`, cle par variable d'environnement (v1.8.24+ pour `127.0.0.1` et Bearer) |

---

## Claude Desktop

**Fichier de config :**
```
%APPDATA%\Claude\claude_desktop_config.json
```
Acces : Claude Desktop → menu hamburger → Settings → Developer → Edit Config.

::: code-group
```json [Via HTTP (recommande)]
{
  "mcpServers": {
    "topsolid": {
      "url": "http://127.0.0.1:8080/mcp"
    }
  }
}
```
```json [Via stdio]
{
  "mcpServers": {
    "topsolid": {
      "command": "C:\\TopSolidMCP\\TopSolidMcpServer.exe"
    }
  }
}
```
:::

Quittez completement Claude Desktop (clic droit icone notification > Quit) et relancez. L'icone marteau en bas du champ de saisie confirme la connexion.

---

## Claude Code (terminal)

::: code-group
```powershell [Via HTTP (recommande)]
claude mcp add --transport http topsolid http://127.0.0.1:8080/mcp
claude mcp list   # verification
```
```powershell [Via stdio]
claude mcp add topsolid C:\TopSolidMCP\TopSolidMcpServer.exe
```
:::

Ou en fichier `.mcp.json` a la racine du projet :

::: code-group
```json [Via HTTP]
{
  "mcpServers": {
    "topsolid": {
      "url": "http://127.0.0.1:8080/mcp"
    }
  }
}
```
```json [Via stdio]
{
  "mcpServers": {
    "topsolid": {
      "command": "C:\\TopSolidMCP\\TopSolidMcpServer.exe"
    }
  }
}
```
:::

---

## Cursor

**Option A — Via l'interface :**
1. Settings (`Ctrl+,`) → MCP → Add new MCP server
2. Remplissez :
   - **Name** : `topsolid`
   - **Type** : `http` (ou `sse` pour la compat legacy)
   - **URL** : `http://127.0.0.1:8080/mcp`

**Option B — Via fichier** `%USERPROFILE%\.cursor\mcp.json` :

::: code-group
```json [Via HTTP (recommande)]
{
  "mcpServers": {
    "topsolid": {
      "url": "http://127.0.0.1:8080/mcp"
    }
  }
}
```
```json [Via stdio]
{
  "mcpServers": {
    "topsolid": {
      "command": "C:\\TopSolidMCP\\TopSolidMcpServer.exe"
    }
  }
}
```
:::

---

## Windsurf

`Ctrl+Shift+P` → `Windsurf: Configure MCP Servers`, ou editez directement `%USERPROFILE%\.codeium\windsurf\mcp_config.json` :

::: code-group
```json [Via HTTP (recommande)]
{
  "mcpServers": {
    "topsolid": {
      "url": "http://127.0.0.1:8080/mcp"
    }
  }
}
```
```json [Via stdio]
{
  "mcpServers": {
    "topsolid": {
      "command": "C:\\TopSolidMCP\\TopSolidMcpServer.exe"
    }
  }
}
```
:::

---

## VS Code + GitHub Copilot

GitHub Copilot supporte MCP depuis VS Code 1.99+ (avril 2025), en mode **Agent** uniquement.

**Etape 1 :** Settings (`Ctrl+,`) → cherchez `mcp enabled` → cochez **Chat > Mcp: Enabled**

**Etape 2 :** Creez `.vscode/mcp.json` a la racine du projet :

::: code-group
```json [Via HTTP (recommande)]
{
  "servers": {
    "topsolid": {
      "type": "http",
      "url": "http://127.0.0.1:8080/mcp"
    }
  }
}
```
```json [Via stdio]
{
  "servers": {
    "topsolid": {
      "type": "stdio",
      "command": "C:\\TopSolidMCP\\TopSolidMcpServer.exe"
    }
  }
}
```
:::

::: warning Copilot Chat en mode Agent uniquement
Selectionnez le mode **Agent** en haut du panneau Chat (pas "Edit" ni "Ask").
:::

---

## JetBrains (IntelliJ, Rider, WebStorm...)

**File** > **Settings** > **Tools** > **AI Assistant** > **Model Context Protocol (MCP)** > **+** > **As JSON** :

::: code-group
```json [Via HTTP (recommande)]
{
  "mcpServers": {
    "topsolid": {
      "url": "http://127.0.0.1:8080/mcp"
    }
  }
}
```
```json [Via stdio]
{
  "mcpServers": {
    "topsolid": {
      "command": "C:\\TopSolidMCP\\TopSolidMcpServer.exe"
    }
  }
}
```
:::

::: tip Import depuis Claude Desktop
Si vous avez deja configure Claude Desktop, cliquez **Import from Claude Desktop** pour importer automatiquement.
:::

---

## Antigravity / Cline / Roo Code

Ces extensions VS Code ont leur propre gestion MCP. Ouvrez leur panel → Settings → MCP Servers → Edit Config :

::: code-group
```json [Via HTTP (recommande)]
{
  "mcpServers": {
    "topsolid": {
      "url": "http://127.0.0.1:8080/mcp",
      "disabled": false
    }
  }
}
```
```json [Via stdio]
{
  "mcpServers": {
    "topsolid": {
      "command": "C:\\TopSolidMCP\\TopSolidMcpServer.exe",
      "disabled": false
    }
  }
}
```
:::

Sauvegardez (`Ctrl+S`). L'extension detecte le changement automatiquement. Verifiez que les outils TopSolid apparaissent dans le panneau MCP.

---

## Continue (VS Code / JetBrains)

Editez `~/.continue/config.json` :

::: code-group
```json [Via HTTP (recommande)]
{
  "experimental": {
    "modelContextProtocolServers": [
      {
        "transport": {
          "type": "http",
          "url": "http://127.0.0.1:8080/mcp"
        }
      }
    ]
  }
}
```
```json [Via stdio]
{
  "experimental": {
    "modelContextProtocolServers": [
      {
        "transport": {
          "type": "stdio",
          "command": "C:\\TopSolidMCP\\TopSolidMcpServer.exe"
        }
      }
    ]
  }
}
```
:::

---

## OpenClaw

Configuration pour le framework multi-agents OpenClaw.

Dans `~/.openclaw/openclaw.json`, le serveur MCP TopSolid peut etre configure en HTTP ou stdio :

::: code-group
```json [Via HTTP (recommande)]
{
  "agents": {
    "topsolid": {
      "mcp": {
        "topsolid": {
          "url": "http://127.0.0.1:8080/mcp"
        }
      }
    }
  }
}
```
```json [Via stdio]
{
  "agents": {
    "topsolid": {
      "mcp": {
        "topsolid": {
          "command": "C:\\TopSolidMCP\\TopSolidMcpServer.exe"
        }
      }
    }
  }
}
```
:::

Le sous-agent TopSolid est configure dans `~/.openclaw/agents/topsolid/agent/system.md`. Le skill et les tool permissions ne dependent pas du mode de transport.

---

## claude.ai (web + app Windows)

claude.ai accepte uniquement des serveurs MCP distants via URL. L'endpoint HTTP natif, expose via un tunnel, permet cette connexion.

::: danger Ce que le tunnel expose
L'endpoint publielie sur Internet des outils qui **compilent et executent du code arbitraire sur votre poste** (`topsolid_execute_script`, `topsolid_modify_script`) ainsi que les recettes d'ecriture PDM. Une URL de tunnel nu, sans authentification, suffit a quiconque la connait pour piloter votre TopSolid et votre systeme de fichiers.

Mettez **Cloudflare Access** (ou un equivalent) devant le tunnel avant d'y brancher quoi que ce soit. Le tunnel nu `trycloudflare.com` n'est pas recommande, meme temporairement.
:::

Etapes resumees :
1. Demarrez le serveur (`install\Installer_TopSolidMCP.bat` ou `TopSolidMcpServer.exe --http-standalone`)
2. Publiez-le derriere un tunnel **nomme + Cloudflare Access** — procedure detaillee dans le [guide HTTP](./bridge-http#solution-recommandee-cloudflare-access-gratuit)
3. claude.ai → Settings → Connecteurs → Ajouter → `https://topsolid-mcp.votredomaine.com/mcp`

Voir le **[guide HTTP complet](./bridge-http)** pour l'installation pas-a-pas, la securite et le troubleshooting.

---

## ChatGPT Desktop et Codex

L'application ChatGPT Desktop (onglet Codex, page **Plugins > MCPs**) et Codex en ligne de commande lisent la meme configuration : `%USERPROFILE%\.codex\config.toml`. Elles se branchent sur l'endpoint HTTP natif.

**1. Mettre la cle dans une variable d'environnement.** Copiez la cle par le menu de l'icone TopSolid MCP (**Copier la cle API**), puis, dans PowerShell :

```powershell
setx TOPSOLID_MCP_API_KEY "tsmcp_votre_cle"
```

Fermez et relancez ChatGPT Desktop (ou ouvrez un nouveau terminal pour Codex) : une variable creee par `setx` n'est vue que des programmes lances apres. Le serveur lit aussi cette variable quand il n'a pas encore de cle enregistree.

**2a. Par l'interface** (Plugins > MCPs > Add, type *Streamable HTTP*) :

| Champ | Valeur |
|---|---|
| URL | `http://127.0.0.1:8080/mcp` |
| Headers from environment variables | `X-API-Key` → `TOPSOLID_MCP_API_KEY` |

Le champ **Bearer token env var** marche aussi (v1.8.24+) : mettez-y `TOPSOLID_MCP_API_KEY` a la place de l'en-tete. N'utilisez qu'un des deux.

**2b. Ou directement dans `config.toml` :**

```toml
[mcp_servers.topsolid]
url = "http://127.0.0.1:8080/mcp"
enabled = true
startup_timeout_sec = 30
tool_timeout_sec = 120

[mcp_servers.topsolid.env_http_headers]
"X-API-Key" = "TOPSOLID_MCP_API_KEY"
```

ou, en Bearer : `bearer_token_env_var = "TOPSOLID_MCP_API_KEY"` dans la section `[mcp_servers.topsolid]`, sans la section `env_http_headers`.

::: tip `tool_timeout_sec`
120 s laisse de la marge a une recette longue. Le serveur rend de lui-meme la main au bout de 60 s par script (`TOPSOLID_MCP_SCRIPT_TIMEOUT_SEC`) et des qu'une boite de dialogue de TopSolid attend une reponse (v1.8.24+) : gardez `tool_timeout_sec` au-dessus de ce delai.
:::

::: warning Avant la v1.8.24 : `localhost` au lieu de `127.0.0.1`
Sans droits administrateur, les versions anterieures n'ecoutent que sur `http://localhost:8080/` et repondent **400 Bad Request** a une URL en `127.0.0.1`. Avec une version anterieure, ecrivez `http://localhost:8080/mcp`. Depuis la v1.8.24, le serveur ecoute sur les deux.
:::

La cle est stockee en clair dans les variables d'environnement de votre session Windows, lisibles par les programmes que vous lancez. Elle ne protege que l'acces local au serveur : ne la reutilisez pas ailleurs.

---

## Modeles locaux (Ollama, Gemma 4, LM Studio, OpenWebUI) & Auto-Onboarding IA (v1.8.11+)

### 1. Donner directement le repo a votre IA (`AGENTS.md` & `CLAUDE.md`)
Le depot embarque a sa racine un fichier universel **`AGENTS.md`** (lu par Codex, Cursor, Windsurf, Cline, Continue, OpenCode, Antigravity) ainsi que **`CLAUDE.md`** (lu par Claude Code) et **2 skills** dans `skills/` :
- `skills/topsolid-mcp` : pilotage general et usage des recettes
- `skills/topsolid-mcp-modeling` : modelisation 3D, profilés (`Extruded Bar`), tôlerie et assemblages

Un troisième skill, `topsolid-api-knowledge` (règles C# 5 et unités SI), est en préparation ; en attendant, `topsolid_api_help` donne les signatures exactes et les règles de transaction de chaque méthode.

Il suffit de pointer votre agent sur le dépôt local pour qu'il sache comment installer le serveur ou quel skill charger avant d'appeler TopSolid.

### 2. Utiliser un petit modèle local (Gemma 4, Ministral 3B/8B, Llama 8B, Qwen 7B)
Depuis la **v1.8.11**, le serveur MCP injecte automatiquement des instructions **Recipe-First** lors du handshake `initialize` MCP :
- **Règle d'or pour les petits modèles (3B à 12B)** : ne leur faites **jamais** générer de C# (`topsolid_execute_script` / `topsolid_modify_script`). Désactivez ces deux outils dans votre client local (OpenWebUI / LM Studio) et laissez uniquement :
  1. `topsolid_list_recipes` (pour trouver le nom exact d'une recette),
  2. `topsolid_run_recipe` (pour exécuter une des 224 recettes pré-compilées),
  3. `topsolid_search_commands` (pour chercher parmi les 2 428 commandes ruban/menu et les lancer via `invoke_command`, qui résout désormais automatiquement la casse `.UI.` et accepte aussi bien le `FullName` complet que le nom court `CreateLayoutSketchCommand`).

---

## Outils disponibles

Une fois connecte, votre assistant IA dispose des outils suivants :

| Outil | Description |
|-------|-------------|
| `topsolid_get_state` | Etat de connexion, document actif, projet courant |
| `topsolid_run_recipe` | Execute une des 224 recettes pre-construites |
| `topsolid_list_recipes` | Catalogue des recettes, filtrable par categorie ou mot-cle |
| `topsolid_get_recipe` | Retourne le code source C# d'une recette |
| `topsolid_api_help` | Recherche dans l'API TopSolid (1728 methodes, synonymes FR) |
| `topsolid_execute_script` | Compile et execute du C# hors transaction de modification |
| `topsolid_modify_script` | Compile et execute du C# avec transaction (Pattern D auto) |
| `topsolid_compile` | Compile-check d'un script sans l'executer (`CSharpCodeProvider`, C# 5) |
| `topsolid_find_path` | Chemin Dijkstra entre types dans le graphe API |
| `topsolid_explore_paths` | Exploration BFS multi-chemins |
| `topsolid_search_help` | FTS5 sur 5809 pages de l'aide en ligne TopSolid |
| `topsolid_search_commands` | Recherche dans 2428 commandes UI TopSolid (Layer 2) |
| `topsolid_search_examples` | Recherche dans les corpora prives locaux (opt-in, env var) |

::: tip Pour la plupart des usages
`topsolid_run_recipe` suffit. Les 224 recettes couvrent PDM, parametres, export, assemblages, familles, mise en plan, nomenclature et plus. Demandez simplement en francais.
:::

::: danger N'auto-approuvez pas les outils de script
`topsolid_execute_script` et `topsolid_modify_script` compilent et executent du C# **en pleine confiance dans le processus du serveur**, sur votre poste. « Lecture seule » signifie seulement « hors transaction de modification TopSolid » — ce n'est pas un bac a sable.

Ne les ajoutez pas a la liste des outils toujours autorises de votre client MCP. Si vous n'avez besoin que de consulter, lancez le serveur avec `--read-only` : `topsolid_modify_script` n'est alors meme pas enregistre. Voir [Options de lancement](./quickstart#options-de-lancement-et-variables).
:::

---

## Troubleshooting

### `Graph data not found at expected locations`
Le fichier `graph.json` n'est pas au bon endroit. Le serveur cherche dans :
1. `data\graph.json` (sous-dossier a cote de l'exe)
2. `graph.json` (a cote de l'exe)
3. En remontant 3 niveaux (mode developpement)

### `Another TopSolidMcpServer instance is already running`
Le serveur est un singleton (un seul processus). Avec le mode HTTP natif, un seul processus sert tous les clients — ce message ne doit pas apparaitre.
En mode stdio avec plusieurs clients, forcez l'arret :
```powershell
Get-Process TopSolidMcpServer -ErrorAction SilentlyContinue | Stop-Process
```

### `400 Bad Request` sur `http://127.0.0.1:8080/mcp`
Serveur anterieur a la v1.8.24 lance sans droits administrateur : il n'ecoute que sur `localhost`, et Windows (`HttpListener`) rejette en 400 toute requete adressee a `127.0.0.1`, avant meme qu'elle atteigne le serveur. Mettez a jour, ou ecrivez `http://localhost:8080/mcp` dans le client.

### `401 Unauthorized`
La cle n'est pas arrivee ou ne correspond pas. Avec une cle par variable d'environnement (ChatGPT, Codex), verifiez que le client a ete relance apres `setx`. Le serveur accepte la cle dans l'en-tete `X-API-Key` ou en `Authorization: Bearer` (v1.8.24+).

### `Connect() retourne false`
Normal dans TopSolid v7.20 (bug connu). Le serveur verifie via `TopSolidHost.Version > 0` a la place. Si les outils fonctionnent, tout va bien.

### Les outils n'apparaissent pas
1. Verifiez que **TopSolid est ouvert** avant de lancer le client IA
2. En mode HTTP : verifiez que le serveur tourne (icone systray, ou `Get-NetTCPConnection -LocalPort 8080 -State Listen`)
3. En mode stdio : verifiez le **chemin vers l'exe** (doubles backslashs `\\`)
4. **Quittez completement** le client IA et relancez (pas juste fermer la fenetre)
