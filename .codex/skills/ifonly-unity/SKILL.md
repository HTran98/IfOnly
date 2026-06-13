---
name: ifonly-unity
description: Unity 6 workflow for the IfOnly project, a portrait Android 2D visual novel/life-sim. Use when implementing project tasks from IfOnly/Docs, creating dialogue nodes, UI, art/audio placeholders, Unity Editor tools, save/load, shipper route loops, or checking project-specific conventions for Neu Nhu...
---

# IfOnly Unity

Use this skill for `D:/Project/dreams/IfOnly`.

## Project Rules

- Treat the project as Unity 6, URP 2D, portrait Android, New Input System.
- Follow `IfOnly/Docs/task_breakdown.md` as backlog and update `IfOnly/Docs/progress_report.md` after each meaningful task group.
- Keep gameplay dialogue/choice driven. Do not add roaming, ads, IAP, or full route-finding for the MVP.
- Put game code and assets under `Assets/_Game`.
- Prefer Unity Editor tools for generated UI/scenes/assets instead of hand-editing scene YAML.

## Folder Conventions

- Runtime scripts: `Assets/_Game/Scripts/Core`, `Dialogue`, `UI`, `Shipper`.
- Editor tools: `Assets/_Game/Scripts/Editor`.
- Dialogue data: `Assets/_Game/Data/Nodes`.
- UI prefabs: `Assets/_Game/Prefabs/UI`.
- Art: `Assets/_Game/Sprites/Backgrounds`, `Assets/_Game/Sprites/Characters`.
- Audio: `Assets/_Game/Audio/Music`, `Assets/_Game/Audio/Ambience`, `Assets/_Game/Audio/SFX`.
- Scenes: `Assets/_Game/Scenes`.

## Workflow

1. Read the relevant docs in `IfOnly/Docs` before editing.
2. Implement the smallest playable slice first: core state, dialogue runner, UI, test nodes.
3. For UI, add or extend an Editor menu under `IfOnly/Setup` so Unity can generate the screen.
4. For art, use prompts from `IfOnly/Docs/asset_prompts_image.md`; save final project assets into the proper `Sprites` folder.
5. Keep text short, Vietnamese, grounded, and non-preachy.
6. Validate by compiling/opening Unity when possible; otherwise run local static checks and clearly report the limitation.

## Current Architecture

- `GlobalStateManager` owns `GameState` and stat change events.
- `DialogueNodeSO` stores node ID, type, lines, choices, effects, and transitions.
- `DialogueRunner` advances lines, shows choices, applies effects, and loads the next node.
- `DialogueView` renders speaker/body text, choices, stats, and ending screen.
- `BackgroundRenderer` and `CharacterDisplay` swap visual assets by ID.
- `IfOnlySetupTool` creates the MVP scene and sample nodes from the Unity menu.

## Reference

Read `references/project-doc-map.md` when choosing which docs are relevant to a task.
