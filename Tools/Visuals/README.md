# Tools/Visuals

Read-only scripts for checking scene lighting and rendering against the shipped build. They write nothing; each prints
a report. Run them with `python -I` from the repository root.

| Script | Use | Reads |
|---|---|---|
| `scene_inventory.py KORD` | per scene: lightmapped renderers, static-batch info, combined meshes, light probes | `KORD/Assets/Scenes/*.unity` |
| `render_settings.py KORD` | per scene: RenderSettings (fog, ambient, skybox, reflections) and LightingData links, with asset paths | `KORD/Assets/Scenes/*.unity` |

Results and renders are in [Docs/Reports/Visuals](../../Docs/Reports/Visuals/).
