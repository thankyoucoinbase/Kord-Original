# Tools

Scripts for working on KORD. Python, run with `python -I <script>` from any folder (`Deploy/` is shell), and find the repository
from their own location. Read-only unless the description says otherwise.

| Folder | What | Writes? |
|---|---|---|
| [Build/](Build/README.md) | Unity batchmode compile with a memory cap | logs to `Logs/` |
| [Deploy/](Deploy/README.md) | build, install and check Kord's relay on the server | the server |
| [Validation/](Validation/README.md) | repository checks, the original-path evidence, the two-client online test | logs to `Logs/` |
| [Visuals/](Visuals/) | render and settings scripts of the visual restore | reports |

Environment variables: see [Setup.md](../Docs/Development/Setup.md#6-environment-variables).
