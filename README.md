# Maze Escape

A 2D adventure puzzle game for Windows, built in Unity 6 and C#. Explore five underground chambers, collect the brass key and reach the gate before time or lives run out.

## Project highlights

- Five playable puzzle chambers with traps, pickups and timed challenges.
- Movement and collision logic, a centralized game state and level progression.
- Local persistence for unlocked levels, records, stars and settings.
- A Unity editor tool to regenerate scenes and build the Windows player.
- A standalone .NET verification project for the C# game rules and maps.

## Play or build

For the prebuilt Windows version, see [Releases](https://github.com/Vanil-CEO/MazeEscape/releases). Extract the complete archive and run **MazeEscape.exe**.

To open the source, add the repository folder in Unity Hub with **Unity 6000.0.39f1**. Open **Assets/Scenes/MazeEscape.unity** and press **Play**. The Unity editor menu **Tools > Maze Escape > Build Windows** creates a standalone Windows build.

Move with WASD or the arrow keys. Press Esc to pause. Walk up to the key to collect it and to the gate to exit.

## Technical notes

[Architecture](Documentation/Architecture.md) · [Game design](Documentation/GameDesignDocument.md) · [Testing](Documentation/Testing.md)

Run the verification project from the repository root with .NET 10:

    dotnet run --project Verification

Created by Ivan Zlotkovskyi.
