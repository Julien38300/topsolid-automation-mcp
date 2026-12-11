# Démarrage rapide

Deux étapes. Vous autorisez TopSolid à être piloté, puis votre assistant IA installe et configure le reste.

**Il vous faut** : un PC Windows 10 ou 11 avec TopSolid 7.15 ou plus récent, et un assistant IA qui accepte les serveurs MCP (Claude Code, Claude Desktop, ChatGPT Desktop, Cursor, VS Code…).

## 1. Autoriser l'accès dans TopSolid

À faire une seule fois. Dans TopSolid : **Outils › Options › Général**, section **Automation** tout en bas.

1. Cochez **Gérer l'accès distant**.
2. Laissez le port **8090**.
3. Validez, puis **redémarrez TopSolid**.

## 2. Confier l'installation à votre assistant

Copiez le texte ci-dessous (bouton en haut à droite du cadre) et collez-le dans votre assistant IA. Il vous dit ce qu'il va faire, télécharge le serveur, en vérifie l'empreinte, lance l'installation, configure votre client et fait un essai. Vous aurez une touche à presser dans la fenêtre d'installation.

<div class="agent-prompt">

```text
Installe le serveur MCP « TopSolid MCP » sur ce PC, branche-le sur ce client IA, puis vérifie qu'il marche. L'utilisateur n'est pas forcément informaticien : explique simplement, une étape à la fois, et fais toi-même ce que tes outils te permettent. Réponds dans sa langue.

CE QU'IL FAUT SAVOIR
- Le serveur tourne sur ce PC Windows, à côté de TopSolid 7. Une fois installé : icône « TopSolid MCP » près de l'horloge, démarrage automatique à l'ouverture de session.
- Versions publiées : https://github.com/Julien38300/topsolid-automation-mcp/releases/latest (fichiers TopSolidMcpServer-vX.Y.Z.zip et SHA256SUMS.txt). L'API https://api.github.com/repos/Julien38300/topsolid-automation-mcp/releases/latest donne leurs liens de téléchargement (assets[].browser_download_url).
- Adresse MCP : http://127.0.0.1:8080/mcp (Streamable HTTP ; l'ancien transport SSE est accepté sur la même adresse).
- État du serveur, sans clé : GET http://127.0.0.1:8080/status, qui répond {"service":"TopSolid-MCP-Server","version":"...","http":"up",...}.
- Chaque requête MCP exige la clé : en-tête « X-API-Key: <clé> », ou « Authorization: Bearer <clé> ». Sans clé ou avec une clé fausse : 401.
- La clé est secrète : tu ne dois jamais la voir ni l'afficher. L'installateur l'enregistre dans la variable d'environnement utilisateur TOPSOLID_MCP_API_KEY. Lis-la seulement à l'intérieur d'un script qui l'écrit directement dans la configuration sans l'imprimer, par exemple en PowerShell : [Environment]::GetEnvironmentVariable('TOPSOLID_MCP_API_KEY','User').
- TopSolid doit avoir l'accès distant activé : Outils > Options > Général > Automation > « Gérer l'accès distant », port 8090, puis redémarrage de TopSolid.

ÉTAPES
1. Vérifie si le serveur répond sur /status. S'il répond, passe à l'étape 3.
2. Installation. Dis d'abord à l'utilisateur ce que tu vas faire (télécharger le serveur depuis GitHub, l'installer dans C:\TopSolidMCP, le faire démarrer avec Windows) et attends son accord. Puis, si tu as un terminal PowerShell :
   a. Télécharge le zip et SHA256SUMS.txt de la dernière version dans un dossier temporaire.
   b. Compare l'empreinte SHA-256 du zip (Get-FileHash) à celle écrite dans SHA256SUMS.txt. Si elles diffèrent, arrête-toi et préviens l'utilisateur.
   c. Dézippe dans C:\TopSolidMCP (crée le dossier ; s'il contient déjà autre chose qu'une ancienne installation, demande avant).
   d. Lance l'installateur dans SA PROPRE fenêtre, jamais dans ton terminal (il affiche la clé, que tu ne dois pas voir) :
      Start-Process -FilePath "C:\TopSolidMCP\install\Installer_TopSolidMCP.bat" -WorkingDirectory "C:\TopSolidMCP\install"
      Dis à l'utilisateur qu'une fenêtre s'ouvre, qu'il doit y appuyer sur une touche, puis la laisser se fermer seule.
   e. Attends une vingtaine de secondes et revérifie /status.
   Sans terminal : guide l'utilisateur pour faire ces étapes lui-même (télécharger le zip sur la page des versions, le dézipper dans C:\TopSolidMCP, double-cliquer sur install\Installer_TopSolidMCP.bat).
3. Ajoute le serveur sous le nom « topsolid » dans la configuration de CE client, avec la clé lue dans TOPSOLID_MCP_API_KEY comme indiqué plus haut. Avant de modifier un fichier, garde une copie et conserve son contenu existant.
   - Claude Code (PowerShell) :
     claude mcp add --transport http topsolid http://127.0.0.1:8080/mcp --header "X-API-Key: $([Environment]::GetEnvironmentVariable('TOPSOLID_MCP_API_KEY','User'))"
   - Claude Desktop (%APPDATA%\Claude\claude_desktop_config.json), Cursor, Windsurf, Antigravity :
     {"mcpServers":{"topsolid":{"url":"http://127.0.0.1:8080/mcp","headers":{"X-API-Key":"<clé>"}}}}
   - VS Code (.vscode/mcp.json) :
     {"servers":{"topsolid":{"type":"http","url":"http://127.0.0.1:8080/mcp","headers":{"X-API-Key":"<clé>"}}}}
   - ChatGPT Desktop et Codex (%USERPROFILE%\.codex\config.toml) : la variable existe déjà, il suffit de l'indiquer, puis de relancer ChatGPT :
       [mcp_servers.topsolid]
       url = "http://127.0.0.1:8080/mcp"
       tool_timeout_sec = 120
       [mcp_servers.topsolid.env_http_headers]
       "X-API-Key" = "TOPSOLID_MCP_API_KEY"
   - Autre client : cherche dans sa documentation comment ajouter un serveur MCP HTTP avec un en-tête.
   Si la variable est vide, ou si le serveur répond 401 : la clé a pu être changée depuis l'icône. Demande alors à l'utilisateur de faire clic droit sur l'icône TopSolid MCP > « Copier la clé API » et de la coller lui-même dans la configuration (donne-lui le fichier et l'endroit exact) ; en dernier recours, qu'il te la donne, et ne la répète pas.
   Si tu ne peux pas écrire toi-même la configuration, donne à l'utilisateur le bloc exact et dis-lui où le coller.
4. Fais redémarrer le client si nécessaire. Vérifie que les outils topsolid_* apparaissent, puis appelle topsolid_get_state. S'il dit que TopSolid n'est pas connecté : TopSolid est fermé, ou l'accès distant n'est pas activé.
5. Essai final : avec une pièce ouverte dans TopSolid, appelle topsolid_run_recipe avec la recette « read_designation » et montre le résultat.

EN CAS DE PROBLÈME
- 401 : clé absente ou fausse, ou client pas relancé après l'installation.
- 400 avec 127.0.0.1 : serveur antérieur à la version 1.8.24. Mettre à jour (icône > « Vérifier les mises à jour… ») ou écrire localhost à la place de 127.0.0.1.
- Windows bloque l'installateur ou l'exécutable (SmartScreen, antivirus) : ne contourne rien, explique à l'utilisateur ce qui s'affiche et laisse-le décider.
- Port changé : l'adresse exacte est dans l'icône > « Paramètres du serveur MCP… ».
- Journal du serveur : %LOCALAPPDATA%\TopSolidMcp\logs\server.log
- Documentation : https://julien38300.github.io/topsolid-automation-mcp/guide/integration

ENSUITE, POUR TRAVAILLER DANS TOPSOLID
- Utilise d'abord les recettes : topsolid_list_recipes pour trouver, topsolid_run_recipe pour lancer.
- Avant de modifier, d'exporter ou de supprimer quoi que ce soit, dis ce que tu vas faire et attends l'accord de l'utilisateur.
- Ne mets jamais topsolid_execute_script ni topsolid_modify_script dans les outils autorisés d'office : ils exécutent du code sur ce PC.
```

</div>

::: details Votre assistant n'a pas accès à votre PC ? Installez le serveur vous-même
Certains assistants (Claude Desktop sans extension, ChatGPT en mode conversation) ne peuvent ni télécharger ni lancer de programme. Faites alors l'installation, puis collez le texte ci-dessus : l'assistant passera directement à la configuration.

1. Téléchargez `TopSolidMcpServer-vX.Y.Z.zip` sur la [page des versions](https://github.com/Julien38300/topsolid-automation-mcp/releases/latest).
2. Dézippez-le, par exemple dans `C:\TopSolidMCP\`.
3. Double-cliquez sur `install\Installer_TopSolidMCP.bat` et suivez la fenêtre.

Le serveur démarre, puis repartira tout seul à chaque ouverture de session Windows. Une icône **TopSolid MCP** apparaît près de l'horloge, et la **clé d'accès** est copiée dans le presse-papiers (vous la retrouverez par clic droit sur l'icône › **Copier la clé API**).
:::

Quand c'est fait, demandez-lui par exemple : *« Quelle est la désignation de la pièce ouverte dans TopSolid ? »*

::: tip Votre assistant vous demandera la permission
Avant de modifier, d'exporter ou de supprimer quoi que ce soit dans TopSolid, l'assistant doit vous dire ce qu'il va faire et attendre votre accord. Gardez cette habitude : n'autorisez pas d'office les outils qui exécutent du code (`topsolid_execute_script`, `topsolid_modify_script`).
:::

Un souci ? Voir le [guide de dépannage](./troubleshooting).

---

## Configuration à la main

Pour configurer vous-même votre client, lancer le serveur sans l'installateur ou régler ses options.

### Ce que fait l'installateur

`install\Installer_TopSolidMCP.bat` génère la clé API (rangée dans la variable d'environnement utilisateur `TOPSOLID_MCP_API_KEY` et copiée dans le presse-papiers ; le serveur la reprend ensuite, chiffrée par Windows, dans `settings.json`), crée la tâche planifiée qui lance le serveur à l'ouverture de session, et nettoie une éventuelle ancienne installation v1.7. Un seul processus tourne : le serveur, qui répond en stdio et sur le port 8080. Détails dans [`install/README.md`](https://github.com/Julien38300/topsolid-automation-mcp/blob/main/install/README.md).

::: details Le menu de l'icône
- **Clé API** : générer, copier, régénérer ou révoquer la clé `X-API-Key` (stockée chiffrée DPAPI dans `settings.json`, jamais en clair).
- **Connexion automatique** : le serveur se reconnecte seul à TopSolid s'il a été lancé avant TopSolid ou si TopSolid est relancé (15 s, puis 30 s, puis 60 s). Activable depuis le menu, état mémorisé.
- **Nouveautés** : ouvre la page GitHub de la version installée.
- **Nouvelle version (v1.8.21+)** : le serveur vérifie les versions au démarrage puis toutes les heures. Quand une version plus récente sort, une fenêtre apparaît en bas à droite de l'écran, une seule fois par version : **Télécharger et installer** (vérifie l'empreinte SHA-256 et garde vos réglages), **Nouveautés** ou **Plus tard**.
- **Démarrer avec Windows (v1.8.21+)** : case dans *Paramètres du serveur MCP › Comportement & sécurité*, qui active ou désactive la tâche planifiée `TopSolidMcpServer`, ou la recrée si elle manque.
- **Signaler un bug / Suggérer une évolution** : ouvre le formulaire GitHub pré-rempli (version, OS, état de connexion). La clé API est retirée, et tout chemin sous `C:\Users\<nom>` est remplacé par `%USERPROFILE%`.
- **Langue (v1.8.19)** : l'interface suit la langue d'affichage de Windows (français sur les systèmes `fr-*`, anglais ailleurs), avec un sélecteur `Automatique / Français / English` dans les *Paramètres du serveur MCP*.
:::

::: details Lancer le serveur sans l'installateur (développeurs, postes sans session graphique)
```powershell
cd C:\TopSolidMCP
.\TopSolidMcpServer.exe --http-standalone
```

Sortie attendue :
```
[MCP-INFO] Native HTTP MCP endpoint started on port 8080
[MCP-INFO] http-standalone mode: the process persists after stdin EOF while the HTTP listener is alive
[MCP-INFO] API key: read from settings.json (DPAPI) / TOPSOLID_MCP_API_KEY / auto-generated
```

Le serveur tourne tant que cette fenêtre reste ouverte ; l'installateur crée la tâche planifiée qui fait la même chose sans console.

Pour compiler depuis les sources :
```bash
git clone https://github.com/Julien38300/topsolid-automation-mcp.git
cd topsolid-automation-mcp/server
dotnet build TopSolidMcpServer.sln
```
L'exécutable est dans `server/src/bin/Debug/net48/TopSolidMcpServer.exe`.
:::

## Configurer votre client

### La clé API et l'URL, d'abord

Le serveur HTTP exige la clé `X-API-Key` sur **chaque requête**. Deux informations à récupérer, toutes deux visibles dans le tray :

1. **L'URL** : `http://127.0.0.1:8080/mcp` par défaut — le port se change dans **Paramètres du serveur MCP…** (appliqué à chaud, l'URL exacte s'affiche directement avec un bouton **Copier l'URL**).
2. **La clé API** : clic droit sur l'icône tray → **Copier la clé API** (ou **Paramètres du serveur MCP…** pour l'afficher, la copier ou la régénérer).

Sans le header `X-API-Key`, tout client HTTP reçoit `401`. Testez votre serveur sans clé :

```powershell
curl http://127.0.0.1:8080/status
# -> {"service":"TopSolid-MCP-Server","version":"1.8.25","http":"up",...}
```

### Mode HTTP natif (recommande) — une URL pour tous

Une fois le serveur demarre (ou via l'installer), la config est identique pour tous les clients — **avec la clé** :

::: code-group
```json [Claude Desktop]
// %APPDATA%\Claude\claude_desktop_config.json
{
  "mcpServers": {
    "topsolid": {
      "url": "http://127.0.0.1:8080/mcp",
      "headers": { "X-API-Key": "VOTRE-CLE" }
    }
  }
}
```
```powershell [Claude Code CLI]
claude mcp add --transport http topsolid http://127.0.0.1:8080/mcp --header "X-API-Key: VOTRE-CLE"
```
```json [Cursor / Windsurf]
{
  "mcpServers": {
    "topsolid": {
      "url": "http://127.0.0.1:8080/mcp",
      "headers": { "X-API-Key": "VOTRE-CLE" }
    }
  }
}
```
```json [VS Code + Copilot]
// .vscode/mcp.json
{
  "servers": {
    "topsolid": {
      "type": "http",
      "url": "http://127.0.0.1:8080/mcp",
      "headers": { "X-API-Key": "VOTRE-CLE" }
    }
  }
}
```
```json [Antigravity]
{
  "mcpServers": {
    "topsolid": {
      "url": "http://127.0.0.1:8080/mcp",
      "headers": { "X-API-Key": "VOTRE-CLE" },
      "disabled": false
    }
  }
}
```
:::

::: warning Sans le header X-API-Key : 401
Un client configuré avec l'URL seule (sans header) reçoit `401 Unauthorized`. La clé est obligatoire dès qu'une clé existe sur le serveur — ce qui est le cas par défaut.
:::

### Petits modeles locaux et clients SSE (OpenWebUI, Gemma, LM Studio…)

Depuis la **v1.8.10**, l'endpoint supporte les **deux transports HTTP du protocole MCP** :

| Transport | Protocole | Clients typiques |
|---|---|---|
| **Streamable HTTP** | MCP 2025-03-26 : `POST /mcp`, session via header `Mcp-Session-Id` | Claude Desktop, Cursor, VS Code |
| **SSE legacy** | MCP 2024-11-05 : `GET /mcp` ouvre le flux, le serveur annonce l'endpoint messages, reponses poussees dans le flux | OpenWebUI, vieilles versions des SDK, nombreuses gateways de petits modeles |

Configurations pour un petit modele local :

```json [OpenWebUI — mode SSE]
// OpenWebUI > Settings > Tools > MCP Servers
{
  "url": "http://127.0.0.1:8080/mcp",
  "key": "VOTRE-CLE"
}
```
```json [Gateway SSE generique]
{
  "mcpServers": {
    "topsolid": {
      "url": "http://127.0.0.1:8080/mcp",
      "headers": { "X-API-Key": "VOTRE-CLE" },
      "transport": "sse"
    }
  }
}
```

::: tip Le test de connexion echoue avec un code 400/401 ?
1. Verifiez le serveur : `curl http://127.0.0.1:8080/status` doit repondre.
2. Verifiez la **cle** (401 = cle absente ou fausse) — elle est dans le tray, Parametres > Cle API.
3. Verifiez le **port** : si vous l'avez change dans Gérer…, l'URL change aussi.
4. Chaque requete recue est tracee dans `logs/server.log` (`[MCP-HTTP] GET/POST …`) : le log montre exactement ce que le client envoie et le statut renvoye.
:::

### Mode stdio (alternatif) — un client a la fois

Si vous preferez piloter le serveur depuis un seul client (sans HTTP) :

```json
{
  "mcpServers": {
    "topsolid": {
      "command": "C:\\TopSolidMCP\\TopSolidMcpServer.exe"
    }
  }
}
```

::: warning Limite du mode stdio
Le serveur est un singleton — un seul client IA peut l'utiliser a la fois. Le deuxieme client recevra `TopSolidMcpServer is already running`.
:::

---

## Options de lancement et variables

Toutes ces options se passent soit en argument de ligne de commande, soit par variable d'environnement (pratique dans un fichier de configuration MCP, qui accepte un bloc `env`).

| Option | Variable | Effet |
|---|---|---|
| `--read-only` | `TOPSOLID_MCP_READ_ONLY=1` | `topsolid_modify_script` et `topsolid_dismiss_dialog` ne sont pas enregistres ; les recettes tournent en lecture seule |
| `--profile small` | `TOPSOLID_MCP_PROFILE=small` | N'expose que 4 outils (`topsolid_run_recipe`, `topsolid_list_recipes`, `topsolid_get_state`, `topsolid_search_help`) pour les petits modeles locaux |
| `--no-confirm` | `TOPSOLID_MCP_SKIP_CONFIRM=1` | Supprime l'etape `confirm: true` des exports, modifications en masse et suppressions (v1.8.23+), pour l'automatisation sans personne pour confirmer |
| `--no-tray` | `TOPSOLID_MCP_NO_TRAY=1` | Pas d'icone dans la zone de notification (serveur headless, session 0, CI) |
| `--port <n>` | — | Port Automation de TopSolid (defaut 8090). Sans `--port` ni port enregistre : le serveur **detecte automatiquement le premier TopSolid lance** et cible son port Automation |
| `--compile <fichier>` | — | Compile un fichier sans l'executer, puis sort (code 0 = OK) |
| `--version` / `-v` | — | Affiche la version et sort |
| — | `TOPSOLID_BIN_PATH` | Dossier contenant `TopSolid.Kernel.Automating.dll`, quand la detection automatique echoue |
| — | `TOPSOLID_MCP_SCRIPT_TIMEOUT_SEC` | Delai max d'execution d'un script, en secondes (defaut 60) |
| — | `TOPSOLID_MCP_DIALOG_POLICY` | Boites de dialogue pendant un script (v1.8.24+) : `ack` (defaut, ferme les messages a un seul bouton et rend la main sur une question), `report` (ne clique jamais), `off` (pas de surveillance) |
| — | `TOPSOLID_MCP_DIALOG_GRACE_MS` | Temps qu'une boite doit rester ouverte avant d'etre traitee, en millisecondes (defaut 1500) |
| — | `TOPSOLID_MCP_SCRIPT_MAX_OUTPUT_CHARS` | Taille max du texte renvoye par `topsolid_execute_script` et `topsolid_modify_script` (defaut 30000 caracteres, minimum 1000) |
| — | `TOPSOLID_MCP_ALLOW_UNSAFE=1` | Desactive le controle des APIs interdites — debug uniquement, jamais en usage courant |

Exemple de configuration en lecture seule, sans icone de notification, avec un chemin TopSolid force :

```json
{
  "mcpServers": {
    "topsolid": {
      "command": "C:\\TopSolidMCP\\TopSolidMcpServer.exe",
      "args": ["--read-only", "--no-tray"],
      "env": {
        "TOPSOLID_BIN_PATH": "C:\\Missler\\V627\\bin",
        "TOPSOLID_MCP_SCRIPT_TIMEOUT_SEC": "120"
      }
    }
  }
}
```

::: danger N'auto-approuvez pas les outils de script
`topsolid_execute_script` et `topsolid_modify_script` compilent le C# recu et l'executent **en pleine confiance dans le processus du serveur**, sur votre poste, avec `System.IO` disponible. « Lecture seule » veut dire « hors transaction de modification TopSolid » — ce n'est pas un bac a sable.

Ne les mettez pas dans la liste des outils toujours autorises de votre client MCP, et relisez chaque script avant de le laisser tourner. Si vous n'avez besoin que de consulter, `--read-only` supprime purement et simplement `topsolid_modify_script`.
:::

---

### claude.ai (web + app Windows)

claude.ai accepte uniquement des MCP distants via URL. Il faut donc exposer le serveur via un tunnel — et l'exposer **authentifie**.

::: danger Le tunnel donne un acces distant a votre machine
Publier l'endpoint, c'est publier `topsolid_execute_script` et `topsolid_modify_script`, qui executent du code arbitraire sur votre poste. Un tunnel nu `trycloudflare.com`, sans authentification, suffit a quiconque connait l'URL.

Passez par un **tunnel nomme derriere Cloudflare Access** — procedure detaillee dans le [guide HTTP](./bridge-http#solution-recommandee-cloudflare-access-gratuit). Le tunnel nu n'est pas recommande.
:::

Une fois l'application Cloudflare Access en place, dans claude.ai : **Settings → Connecteurs → Ajouter un connecteur personnalise** → `https://topsolid-mcp.votredomaine.com/mcp`
