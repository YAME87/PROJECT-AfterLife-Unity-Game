<div align="center">

<img src="Images/title.png" alt="Project AFTERLIFE main menu" width="820">

# PROJECT: AFTERLIFE

**A first-person sci-fi exploration game where every scan buys you more air, and brings you closer to the truth.**

[![Unity](https://img.shields.io/badge/Unity-6000.3.20f1-000000?style=for-the-badge&logo=unity&logoColor=white)](https://unity.com/)
[![C#](https://img.shields.io/badge/C%23-Gameplay-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](Assets/_Shared/Scripts)
[![HLSL](https://img.shields.io/badge/HLSL-ShaderLab-5586A4?style=for-the-badge)](Assets/_Shared/Shaders)
[![WebGL](https://img.shields.io/badge/Platform-WebGL-990000?style=for-the-badge&logo=webgl&logoColor=white)](#run-the-project)

![Render Pipeline](https://img.shields.io/badge/Render_Pipeline-Built--in-444444?style=flat-square)
![Genre](https://img.shields.io/badge/Genre-Narrative_Survival-2e7d5b?style=flat-square)
![Team](https://img.shields.io/badge/Team-4_people-4a6fa5?style=flat-square)
![Blender](https://img.shields.io/badge/Blender-5.2-E87D0D?style=flat-square&logo=blender&logoColor=white)

### [▶ Watch the gameplay video](https://youtu.be/RtwTRGhFRX8)

<a href="https://youtu.be/RtwTRGhFRX8"><img src="https://img.youtube.com/vi/RtwTRGhFRX8/hqdefault.jpg" alt="Gameplay video" width="480"></a>

[Gameplay](#gameplay) · [Shaders](#shaders-and-effects) · [My Role](#my-role) · [Playtesting](#playtesting) · [Team](#team) · [Documents](#documents)

</div>

---

## About

The year is 2200. Earth's **Project AFTERLIFE** promises the poor a new life if they survey an unknown planet and prove it has usable resources. You are sent alone, with limited oxygen. Find resources, scan them to stay alive, and cross a foggy alien forest and a dusty desert. When the survey is complete, you learn what the company's promise was really worth.

| | |
| --- | --- |
| **Type** | University team project (COMP30019 Graphics and Interaction, University of Melbourne) |
| **Timeline** | September – November 2026 |
| **Engine** | Unity 6000.3.20f1, Built-in Render Pipeline |
| **Platform** | Desktop web browser (WebGL) |
| **My role** | Jia-Ying Lee: art lead, gameplay implementation, shaders |

## Gameplay

**Explore → Scan → Breathe → Repeat**

- **Scan-to-breathe loop:** each resource restores oxygen, and rarer finds restore more.
- **Two biomes:** a misty forest and a harsh desert, each with its own atmosphere.
- **Hazards:** toxic spore clouds build up toxicity that eats into your oxygen bar.
- **Resource book:** pictures and hints help you work out what to look for.
- **Narrative twist:** dialogue and environmental storytelling lead to the final reveal.
- **Player settings:** adjustable field of view, mouse sensitivity and audio.

| Action | Input |
| --- | --- |
| Move / Run / Jump | `W` `A` `S` `D` / `Shift` / `Space` |
| Look | Mouse |
| Scan mode / Scan | `Q` / Left click |
| Resource book | Hold `E` |
| Pause | `Esc` |

## Shaders and Effects

<table>
  <tr>
    <td width="50%"><img src="Images/shader-forest-fog.gif" alt="Gradient fog"><br><b>Gradient fog</b><br><sub>Depth-based full-screen fog with drifting noise and sun glow, tuned per biome.</sub></td>
    <td width="50%"><img src="Images/shader-waterfall.gif" alt="Stylised water"><br><b>Stylised water</b><br><sub>Depth colour, foam, scrolling normals and sparkles. The same shader also drives acid and lava.</sub></td>
  </tr>
  <tr>
    <td><img src="Images/resource-glitch-near-rare.gif" alt="Resource glitch"><br><b>Resource glitch</b><br><sub>A lit shader whose effect reacts to the player's distance.</sub></td>
    <td><img src="Images/toxic-fog-desert.gif" alt="Toxic spore fog"><br><b>Toxic spore fog</b><br><sub>Three layered particle systems with a custom soft-edge shader.</sub></td>
  </tr>
</table>

The project also includes shaders for wind-swayed foliage, ground mist, the scanner reveal, a hologram screen, the tornado and the settings lens. See [`Assets/_Shared/Shaders`](Assets/_Shared/Shaders) and the technical write-up in [REPORT.md](REPORT.md#shaders-and-special-effects).

## My Role

**Jia-Ying Lee** ([@YAME87](https://github.com/YAME87))

- Led the art direction and most of the game's visuals.
- Did much of the game implementation and the later changes.
- Wrote most of the shaders.
- Managed the project files and Git repository.
- Ran user-testing sessions and co-wrote the evaluation plan and report.

## Playtesting

We tested the game with **10 participants** using two methods: think-aloud with interviews (5) and a miniPXI questionnaire (5). We then changed the game based on what we found.

| Finding | What changed |
| --- | --- |
| Players could not tell what was scannable | Added a reveal effect in scan mode, a scanned appearance and a resource book |
| Dying felt too punishing | Slower oxygen drain, respawn at the last scan with progress kept, clearer low-oxygen warnings |
| Players were unsure where to go | Persistent tutorial prompts and a gate that stops players leaving the forest too early |
| The finale was not read as a destination | The tornado and final data now appear after the other resources, with dialogue and a camera cue |

Full method and results are in [REPORT.md](REPORT.md#evaluation-report).

## Run the Project

1. Clone the repository.
2. Open it in **Unity 6000.3.20f1** through Unity Hub.
3. Open `Assets/_Shared/Scenes/StartScene_P.unity` and press **Play**.

## Team

| Member | Contribution |
| --- | --- |
| **Jia-Ying Lee** | Art lead, gameplay implementation, most shaders, evaluation |
| **Junlin Yang** | Game flow, forest-to-desert transition, tutorial oxygen zone, evaluation |
| **Chenqian Zhao** | UI content, particle systems, dialogue, settings and audio |
| **Joey Sun** | Walking head bob, configurable player controls |

<p align="center">
  <img src="Images/us2.jpg" alt="The team in a meeting" width="480">
</p>

## Documents

- [Game Design Document](GDD.md): story, mechanics, level and art design
- [Project Report](REPORT.md): evaluation, shader and particle write-ups
- [Credits](CREDITS.md): third-party assets, fonts and sounds
