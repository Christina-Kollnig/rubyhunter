# RubyHunter

*🇬🇧 [English version below](#english)*

RubyHunter ist ein kleines 2D-Arcade-Spiel in C# mit SFML: Man steuert einen Charakter, der Rubine einsammeln muss, während Skull-Emitter aus den Ecken Projektile abfeuern, denen man ausweichen muss. Je höher der Score, desto schneller feuern die Emitter und desto schneller fliegen die Projektile.

Dieses Projekt ist ursprünglich als Assignment im Fach *Grundlagen Gamedevelopment* im Studiengang MultiMediaTechnology an der FH Salzburg entstanden. Ich habe es im Nachhinein noch selbst ein bisschen weiter verbessert (u.a. Umbenennung, automatische Schwierigkeitskurve, Pfeiltasten-Steuerung).

© 2024–2026 Christina Kollnig. Dies ist ein Studienprojekt ohne Gewährleistung und ohne Anspruch auf Support oder produktiven Einsatz.

## Voraussetzungen

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- Für macOS sind die nötigen nativen CSFML-Bibliotheken bereits im Repo enthalten (`native/osx-arm64`) und werden beim Build automatisch mitkopiert
- Für Windows lädt NuGet die nativen SFML/CSFML-Bibliotheken automatisch mit

## Lokales Setup

### macOS

1. .NET SDK installieren (mit [Homebrew](https://brew.sh)):
   ```bash
   brew install dotnet
   ```

2. Ins Projektverzeichnis wechseln und starten:
   ```bash
   dotnet run
   ```

### Windows

1. [.NET 8.0 SDK installieren](https://dotnet.microsoft.com/download)

2. Ins Projektverzeichnis wechseln und starten:
   ```cmd
   dotnet run
   ```

## Steuerung

- **WASD** oder **Pfeiltasten**: Bewegen
- **ESC**: Spiel beenden

---

## English

RubyHunter is a small 2D arcade game written in C# with SFML: you control a character who needs to collect rubies while skull emitters in the corners fire projectiles you have to dodge. The higher your score, the faster the emitters fire and the faster the projectiles travel.

This project originally started as an assignment for the course *Grundlagen Gamedevelopment* (Fundamentals of Game Development) in the MultiMediaTechnology program at FH Salzburg. I've since improved it a bit further on my own (renaming, an automatic difficulty curve, arrow-key controls).

© 2024–2026 Christina Kollnig. This is a student project provided without warranty and without any claim to support or fitness for production use.

### Requirements

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- For macOS, the required native CSFML libraries are already included in the repo (`native/osx-arm64`) and get copied automatically during the build
- For Windows, NuGet fetches the native SFML/CSFML libraries automatically

### Local setup

#### macOS

1. Install the .NET SDK (with [Homebrew](https://brew.sh)):
   ```bash
   brew install dotnet
   ```

2. Move into the project directory and run it:
   ```bash
   dotnet run
   ```

#### Windows

1. [Install the .NET 8.0 SDK](https://dotnet.microsoft.com/download)

2. Move into the project directory and run it:
   ```cmd
   dotnet run
   ```

### Controls

- **WASD** or **arrow keys**: move
- **ESC**: quit the game
