# Horse Valley

A 3D horse farm and breeding sim built in Godot 4 with C#. Horses behave from a simulated internal state, and players learn to read body language and use pressure and release, the way real horse training works.

## Status

Milestone 0: project setup and first pressure and release prototype.

## Running the project

1. Install Godot 4.7 (.NET version) and the .NET SDK (8.0 or later).
2. Open Godot, click **Import**, and select `project.godot` in this folder.
3. In the editor, go to **Project > Tools > C# > Create C# solution** (first time only).
4. Click the **Build** button (hammer icon) at the top right.
5. Press **F5** to run.

## Prototype controls

Hold **Space** to apply pressure to the horse. When the label says the horse is giving, release Space. Well timed releases raise trust and calm the horse; releasing late makes it tense.

## Project structure

```
scenes/          Godot scenes
scripts/Core/    Engine independent game logic (horse state, later genetics and economy)
scripts/Horse/   Godot scripts that connect the core logic to the scene
data/            Data driven content (behaviours, breeds, items)
assets/          Models, textures and audio (stored with Git LFS)
```

Core logic is kept free of Godot code so it can be unit tested on its own.
