# Project AFTERLIFE — Game Design Document

<p align="left">
  <img src="Images/intorClip.png" width="500"><br>
  </p>
## Table of Contents

- [Document Information](#document-information)
- [Game Overview](#game-overview)
- [Story and Narrative](#story-and-narrative)
- [Gameplay and Mechanics](#gameplay-and-mechanics)
- [Levels and World Design](#levels-and-world-design)
- [Art and Audio](#art-and-audio)
- [User Interface (UI)](#user-interface-ui)
- [Technology and Tools](#technology-and-tools)
- [Team Communication, Timelines and Task Assignment](#team-communication-timelines-and-task-assignment)
- [Possible Challenges](#possible-challenges)
- [Revision History](#revision-history)

---

## Document Information

| Document Information | Details |
| --- | --- |
| Working title | Project AFTERLIFE |
| Setting | Year 2200 |
| Genre | First-person science-fiction adventure; narrative exploration and survival |
| Platform | Computer web browser (WebGL) |
| Engine | Unity 6.3 LTS |
| Team members | Joey Sun, Chenqian Zhao, Jia-Ying Lee, Junlin Yang |

---

## Game Overview

### Summary

_Project AFTERLIFE_ is a single-player, first-person adventure set in the year 2200. Humanity has achieved an extraordinary level of technological development, but finite resources and extremely long life expectancy have created severe resource and population pressures. Finding new usable energy sources and materials elsewhere in the universe has become one of humanity's most important goals.

Earth's rulers establish Project AFTERLIFE, an exploitative planetary-survey program targeting primarily poor and vulnerable people. Its propaganda promises participants wealth, glory and a completely new life if they travel to an unknown planet and confirm that it contains usable resources. Before departure, each participant is implanted with what is presented as a tracking chip.

The player accepts the mission and explores an unknown planet with a limited oxygen supply. To remain operational, the player must locate and scan resources before their oxygen runs out. Resources of different rarity provide different amounts of additional oxygen. Once the required amount of usable resources has been identified and the planet is confirmed as viable, Project AFTERLIFE congratulates the player. The tracking chip is then detonated, revealing that the promised new life was propaganda and that the explorer was considered disposable from the begining.

<p align="left">
  <video src="https://github.com/user-attachments/assets/4fb40fcb-e8d8-4a05-af62-408db7c7e793" controls width="500"></video><br>
  <small><em>Propaganda of the corporation's project</em></small>
</p>


### Related Genres

- First-person adventure
- Narrative exploration
- Science-fiction survival
- Resource-search gameplay

#### Similar Games and Inspirations


  <p align="left">
  <img src="Images/Firewatch.gif" width="500"><br>
  <small><em> Firewatch — developed by Campo Santo and published by Campo Santo and Panic, 2016. </em></small>
  </p>

  <p align="left">
  <img src="Images/outerWilds.gif" width="500"><br>
  <small><em>Outer Wilds — developed by Mobius Digital and published by Annapurna Interactive, 2019.</em></small>
  </p>

  <p align="left">
  <img src="Images/peak.gif" width="500"><br>
  <small><em>PEAK — developed and published by Aggro Crab and Landfall, 2025.</em></small>
  </p>

#### Differences from Similar Games

_Project AFTERLIFE_ shares the first-person exploration of _Firewatch_, the science-fiction discovery of _Outer Wilds_, and the survival tension of _PEAK_. However, unlike _Firewatch_, it focuses on resource scanning and oxygen management on an alien planet. 
Unlike _Outer Wilds_, it presents one compact mission instead of open-ended exploration and a repeating time loop.
Unlike _PEAK_, it is a narrative-driven solo experience rather than a cooperative climbing challenge based on physics, stamina, and teamwork. 
Its main distinction is its deceptive mission: finding resources appears to bring the player closer to a new life, but actually helps the government confirm the planet's value before killing them.

|                    | _Firewatch_            | _Outer Wilds_              | _PEAK_                        | **Project AFTERLIFE**                         |
| ------------------ | ---------------------- | -------------------------- | ---------------------------- | -------------------------------------------- |
| Borrowed strength  | First-person exploration | Sci-fi discovery         | Survival tension             | — (combines all three)                       |
| Core activity      | Dialogue-driven hiking | Free-form space travel     | Co-op climbing (physics, stamina) | Resource scanning + oxygen management   |
| Structure          | Open-ended story beats | Open world + time loop     | Repeatable procedural climbs | One compact ~10-minute mission               |
| Players            | Solo                  | Solo                       | Co-operative                 | Solo                                         |
| Defining hook      | Emotional two-hander  | Knowledge as progression   | Friction-filled ascent       |Scan-to-breathe loop |

### Unique Selling Points

- A false heroic mission that is recontextualised by a tragic final reveal.
- Resource rarity connects the narrative directly to the central gameplay system.
- Scanning resources provides different amounts of oxygen, linking exploration, risk and survival.
- Futuristic propaganda contrasts with the actual exploitation of vulnerable people.
- The double meaning of Project AFTERLIFE supports the game's narrative twist.
- A compact experience in which the complete narrative and all major mechanics can be encountered within ten minutes.

### Target Audience

_Project AFTERLIFE_ targets players aged 18-25 who enjoy short, atmospheric, narrative-driven first-person games such as _Firewatch_ and _Outer Wilds_. 
It is designed for **casual to intermediate** players interested in **science fiction, exploration and mystery** rather than combat or complex survival systems.
University students also provide a practical audience for user testing.
<p align="left">
  <img src="Images/persona1.jpg" width="300">
  <img src="Images/persona2.jpg" width="380">
  <br>
  <small><em>Note:The pictures are generated by Gemini
  </em></small>
  </p>
<!-- Promt: Please generate a persona picture, approximate 18 - 25 years old. A university student who is a casual game player. female/male, interested with exploration games -->

---

## Story and Narrative

### Stroy Background

By the year 2200, technology has advanced far beyond present-day capabilities. However, technological progress has not removed humanity's dependence on finite resources. At the same time, greatly extended human life expectancy has increased population pressure. Earth's rulers therefore seek both new resources beyond Earth and a way to control the population.
<p align="left">
  <img src="Images/space.jpg" width="300">
  <img src="Images/city.jpg" width="300"><br>
  <small><em>Created by: Cyberscapes </em></small>
  
  </p>

Project AFTERLIFE is publicly presented as an opportunity for poor citizens to escape their current lives. Participants are promised a prosperous new existence if they volunteer to explore unknown planets and identify usable resources. In reality, the program treats these explorers as expendable. The implanted tracking chip allows the authorities to monitor each participant and kill them after they have completed the tasks.

The game takes place during a single Project AFTERLIFE expedition on an unknown planet. 

<p align="left">
  <img src="Images/planet.jpg" width="600"><br>
  <small><em>Generated by Gemini </em></small>
  </p>
<!-- Promt: a planet in the center. covered by jungles and deserts, with land covering approximately 60% of its surface and ocean 40%. Weather appears unfavorable, shrouded in sandstorms and dense fog. Low oxygen levels. spaceship navigation interface, with surrounding information. -->

During the expedition, the player encounters obstacles such as hazardous terrain, unstable environments, and blocked paths while trying to complete the survey with a limited oxygen supply. These challenges force the player to choose between taking dangerous routes to scan valuable resources and conserving oxygen to survive. The larger conflict is between the player's hope for a better future and the hidden intentions of the system controlling the mission.


### Narrative Progression

1. The player begins the expedition believing Project AFTERLIFE's promise of a new life, wealth, and glory.
2. The player enters the "unknown" planetary environment with a limited initial oxygen supply.
3. The player searches for and scans potentially valuable materials.
4. Each successful scan provides additional oxygen, with the amount determined by the resource's rarity.
5. The player may encounter environmental obstacles or hazards that inflict temporary debuffs, making exploration more challenging and increasing oxygen consumption.
6. The expedition continues until the required number of resources has been found and the planet is confirmed as viable.
7. Project AFTERLIFE congratulates the player on completing the mission.
8. The implanted tracking chip detonating, killing the player, revealing the program's true purpose.

```mermaid
flowchart LR
    N1(["Player believes that Project AFTERLIFE guarantees a life of prosperity"]) --> N2["Lands on unknown planet"]
    N2 --> N3["Explores and survives<br>to gather required resources"]
    N3 --> N4["Scans the final<br>required resource"]
    N4 --> N5(["Tracking chip detonates immediately -<br>player dies, screen cuts to black"])

    N1:::startEnd
    N2:::action
    N3:::action
    N4:::completion
    N5:::startEnd

    classDef action fill:#eef2ff,stroke:#818cf8,stroke-width:2px
    classDef completion fill:#f0f9ff,stroke:#38bdf8,stroke-width:2px
    classDef startEnd fill:#f0fdf4, stroke:#4ade80, stroke-width:2px
```
<p align="left">
  <small><em>Story line</em></small>
</p>

### Narrative Delivery

1. Propaganda text hidden throughout the environment **(Environmental)**
2. Seeing corpses while exploring the planet triggers corresponding dialogue for the player **(Dialogue)**
3. Broadcasts and calls during gameplay **(Audio)**
4. A simple Real-time animation during start and end of the game

### Dialogue

<details>
<summary><strong>Scene 1 — Landing Sequence</strong></summary>

_The cabin is almost completely dark. In front of James, a bulky retro monitor flickers to life. Lines of green text crawl across the curved screen, accompanied by the low hum of the spacecraft's machinery._

```text
UECA NAVIGATION SYSTEM
DESTINATION REACHED

PLANET: [PLANET NAME]
STATUS: ORBITAL DESCENT COMPLETE
INITIATING LANDING PROCEDURE...
```

_The spacecraft begins to shake. A warning light flashes above the exit hatch._

**AGENT 33:** Atmospheric entry complete. Landing procedure initiated. Please remain secured until the spacecraft reaches a stable position.

_The ship hits the ground with a heavy metallic crash._

**JAMES:** Well… that was smooth.

**AGENT 33:** Landing completed successfully. No critical damage detected.

_The cabin lights slowly switch on._

**AGENT 33:** Please equip your spacesuit and proceed to the airlock.

**JAMES:** No welcome party, then?

**AGENT 33:** No other humans are present on the planet.

**JAMES:** Yeah. I was joking.

**AGENT 33:** James, your mission is to explore the surrounding area and investigate the objects designated by the UECA. Find each listed object, activate scan mode, and record all available biological, chemical, and structural data. Your findings will determine whether this planet can support future human operations. And, of course, you are the first human ever sent to this planet. Congratulations.

_The outer hatch slowly opens with sirens._

</details>
<p align="left">
  <img src="Images/scene 1.jpg" width="500"><br>
  <sub><em>Generated by Gemini</em></sub>
</p>


<details>
<summary><strong>Scene 2 — Dead Body I</strong></summary>

James notices something lying between the roots of an enormous tree. He moves closer. It is a UECA spacesuit, partially covered by moss and fallen leaves. The helmet visor is cracked, and the suit is completely still.

**JAMES (to himself):** That's strange. I thought I was the first human here.

**JAMES:** Agent 33, I found a UECA spacesuit. There might be someone inside.

**AGENT 33:** No comment.

**JAMES:** No comment? Is this normal?

**AGENT 33:** As previously stated, you are the only human on this planet.

**JAMES (to himself):** Fine. Very helpful.

</details>
<p align="left">
  <img src="Images/scene 2 .jpg" width="500"><br>
  <sub><em>Generated by Gemini</em></sub>
</p>


<details>
<summary><strong>Scene 3 — The Shining Device</strong></summary>

_A delicate metallic device lies beneath the fog, surrounded by a faint blue glow._

**JAMES (to himself):** Okay… something definitely left their fancy gadget behind.

</details>
<p align="left">
  <img src="Images/scene 3.jpg" width="500"><br>
  <sub><em>Generated by Gemini</em></sub>
</p>


<details>
<summary><strong>Scene 4 — Dead Body II</strong></summary>

_He notices something lying beside a group of dark rocks. He moves closer. It is a UECA spacesuit, half-buried in the dust. The helmet visor is cracked, and the suit is completely still._

**JAMES (to himself):** That's not an empty suit. Agent 44.

**AGENT 33:** Your mission does not require an investigation.

**JAMES:** You knew something, didn't you?

**AGENT 33:** Continue to your next scan target.

**JAMES (to himself):** That sounds like a yes.

</details>
<p align="left">
  <img src="Images/scene 4.jpg" width="500"><br>
  <sub><em>Generated by Gemini</em></sub>
</p>



<details>
<summary><strong>Scene 5 — Encounter The Tornado</strong></summary>

_James's scanner begins to crackle. In the distance, dust rises into the air and slowly forms a towering spiral._

**JAMES (to himself):** Two dead explorers and now hostile weather. Great planet.

</details>
<p align="left">
  <img src="Images/scene 5.jpg" width="500"><br>
  <sub><em>Generated by Gemini</em></sub>
</p>

<details>
<summary><strong>Scene 6 — The End</strong></summary>

_James completes the final scan, and green text appears on his helmet display._

**AGENT 33:** Congratulations, James. Your mission is complete. UECA thank you for your service.

**JAMES:** What?

BEEP. BEEP. BEEP.

_Blood splatters across the inside of James's helmet visor._

_Cut to black._

_The darkness fades into the interior of the spacecraft. A new explorer, Jade, is secured in the same chair. The retro monitor flickers to life._

**AGENT 33:** Welcome, Jade. Your mission is to explore the planet and scan every assigned object.

_Cut to black._

</details>
<p align="left">
  <img src="Images/scene 6.png" width="500"><br>
  <sub><em>Generate by Gemini</em></sub>
</p>

<sub><em>The images are for reference only. </em></sub>

### Main Conflict

**Visible conflict : survival** - the player must locate enough resources _before their oxygen is depleted_ while navigating environmental hazards and hostile alien plant life.
 Exposure to these hazards may inflict debuffs such as poisoning, _reduced movement speed, or increased oxygen consumption_. 
 
**Hidden conflict : systemic exploitation** - the authorities _never intend to provide the promised reward_, regardless of how successfully the player completes the mission.

### Characters

#### Main Character - The player

The player is a poor citizen who has agreed to participate in Project AFTERLIFE. The game is experienced through this character's first-person perspective.
<p align="left">
  <img src="Images/jams.jpg" width="300"><br>
  <sub><em>Appearance of main character</em></sub>
</p>

| Character Detail | Description |
| --- | --- |
| Name | James (No.66) |
| Age | 22 |
| Appearance | Wears a space suit |
| Personal history | An orphan living in poverty with few opportunities |
| Reason for accepting the mission | He sees the mission as a chance to escape his current life and start over |
| Specific promised reward | A permanent place in the “Afterlife” program, advertised as a newly established world where participants can begin a new life |
| Personality | Desperate but hopeful, seeing Project AFTERLIFE as his last chance for a better life |

#### Earth's Rulers / Project AFTERLIFE Authority

The rulers of Earth created and control Project AFTERLIFE. They also created an AI assistant to monitor participants’ progress, provide instructions, and ensure that they follow the program’s orders.
<p align="left">
  <img src="Images/Ai.jpg" width="300"><br>
  <sub><em>Appearance of the AI Agent 33 (Image for reference only)</em></sub>
</p>

| Character or Organisation Detail | Description |
| --- | --- |
| Official name | United Earth Continuance Authority (UECA) |
| Public motivation | Opportunity for disadvantaged citizens to become heroic pioneers and earn a prosperous new life beyond Earth |
| Hidden motivation | Resource discovery and population control |
| Voice or representative | AI Agent 33 |


### Ending Presentation

After the player secures the final artifact, Mission Authority breaks its long silence with a warm, almost human words of congratulations. In the distance, the player sees another spaceship approaching the planet. 

```text
Your service has been invaluable. The UECA thanks you for your contribution.
```

Before the player can respond, Mission Authority remotely activates the implanted tracking chip. A sharp warning tone sounds — and the chip detonates. The screen cuts to black.

> **Note:** 
> The ending delivery is still under discussion. The final result may vary, but the key idea remains the same: the player will be killed by the company once they have completed the mission and is no longer useful to Project AFTERLIFE.

---

## Gameplay and Mechanics

### Core Gameplay Loop

1. Explore the unknown planet.
2. Search for a usable resource before the current oxygen supply is depleted.
3. Locate and scan the resource.
4. Receive additional oxygen based on the rarity of the discovered resource.
5. Continue exploring and repeat the process.
6. Reach the required resource survey quota to confirm that the planet is viable.
7. Scanning the final required resource immediately triggers the ending: the tracking chip detonates and the player dies.

<p align="left">
  <img src="Images/coreGameplay.png" width="600"><br>
  <sub><em>Game loop</em></sub>
</p>

### Player Perspective and Controls

- Player Camera
  * first-person perspective. 
  * Controlling the camera with mouse-look. 
  * the player's body is not visible.
  * FOV - 60
  
| Action | Key / Input |
| --- | --- |
| Move | W / A / S / D |
| Look around | Mouse move (default sensitivity) |
| Scan or unlock a resource | Q to switch to scan mode / left mouse button to scan |
| Resource Book (hold) | E |
| Pause | ESC |
| Run | Shift |
| Jump | Space |

### Progression

The mission progresses as the player identifies useful materials. 
When the required amount has been found, the player completes the mission and confirms the viability of the planet. 
Scanning the final required resource immediately triggers the ending, and the player dies on the spot.

| Progression Detail | Design |
| --- | --- |
| Initial oxygen duration | 60s |
| Required resource amount | 6 |
| Number of stages or areas | 2 |
| How difficulty increases | Encounters obstacles / hazardous environment |
| Restart behaviour | Oxygen depletion |

### Oxygen & Toxicity Mechanism

- Successful scans restore the player’s oxygen.
- In toxic areas, toxicity gradually builds up from the opposite end of the oxygen bar. After leaving the area, toxicity gradually decreases.
- Oxygen and toxicity cannot overlap. If restored oxygen reaches the toxicity portion of the bar, the overlapping amount is used to reduce toxicity, leaving the neutralised portion empty.* Successful scans restore the player’s oxygen.

<p align="left">
  <img src="Images/oxygen.png" width="500"><br>
  <sub><em>Oxygen & Toxicity Mechanism</em></sub>
</p>

### Environmental Hazards

- Toxic gas area (generated by unknown plants)
- Extreme temperatures
- Tornados
- ...TBD

> **Note:**
>  The Environmental Hazard remain TBD, we will add / delete depends on our production progress 
---

## Levels and World Design





### Game World

The game takes place in a three-dimensional environment on an unknown planet named **FA48-Alpha**.

Number of Levels
 * Forest(tropical) / Atmosphere: Foggy
 * Deserts(rain shadow) / Atmosphere: Dusty

<p align="left">
  <img src="Images/forest.jpg" width="400">
  <img src="Images/Dusty.png" width="400"><br><em>Forst & Deserts</em>
</p>

### Levels Design
The map is a single connected path: the player leaves the tutorial area near the landing site, crosses the forest (Stage 1) and continues into the desert (Stage 2). The game ends wherever the player scans the final required resource; there is no return to the landing site.

<p align="left">
  <img src="Images/GameworldConcept.jpg" width="600"><br>
  <sub><em>Game world concept</em></sub>
</p>

 Difficulty follows this layout — it stays low near the spawn, rises through the forest with occasional hazard spikes, climbs further in the harsher desert and peaks at the tornado, just before the final scan triggers the ending.
<p align="left">
  <img src="Images/difficulty-curve.png" width="600"><br>
  <em>Difficulty curve</em>
</p>

#### Resource Rarity and Oxygen Rewards

The player is rewarded with oxygen supply once they have scanned usable resources, based on resource rarity.

| Resource | Rarity | Oxygen Provided | Location |
| --- | --- | --- | --- |
| Ancient tech fragment | Rare (3) | 60s | Forest |
| Alien flora sample | Rare (3) | 60s | Forest — in the toxic gas area |
| Mineral deposit | Common (5) | 30s | Desert |
| Fossils | Common (5) | 30s | Desert |
| Energy generator | Epic (1) | 90s | Desert — only becomes visible with scanning glasses on |
| Collectable environmental data | Epic (1) | 90s | Desert — optionally unlocked once all checkpoints are visited (TBD) |

<p align="left">
  <img src="Images/appearence.png" width="500"><br>
  <em>Resource appearance (Image for reference only)</em>
</p>

### Objects

| Object | Function | Interaction with Player |
| --- | --- | --- |
| Usable resources | Contribute to the planetary survey and provide oxygen according to scarcity. | The player locates and scans or unlocks them. |
| Oxygen system | Limits the time available for exploration. | The player replenishes oxygen by finding resources. |
| Left bodies | The bodies of previous explorers reveal environmental storytelling and foreshadow the true purpose of Project AFTERLIFE. | Players can inspect or scan them to discover information and potentially recover limited supplies. |
| Alien plants | Alien plants create environmental hazards and obstacles. | Contact with some plants may inflict debuffs such as poisoning, reduced movement speed, impaired vision, or increased oxygen consumption, while rare plants may contain valuable resources. |
| Space ship | Sends James to the planet he's assigned to at the beginning of the game. | Its interior is used as the main menu background; the player lands next to it at the start. |
| Scanning glasses | To scan for resources. | Player puts on / takes off the glasses; once a resource is successfully scanned, the player is rewarded with oxygen supply. |
| Natural obstacles|Provide environmental detail. | The player must walk around them while exploring. Might becomes a landmarks. |
| Tornado | Acts as an environmental hazard in the dust region, increases tension, and creates a moving obstacle that makes exploration more challenging. | The player must avoid the tornado and adjust their movement to stay out of its path. Contact with it may push the player away, obscure visibility, or cause death. |

>Note:
Depends on our progress, the Objects might increase or decrese.

---

## Art and Audio
### Art Direction

The visual style draws on stylised, low-poly look with less hand-paint texture, prioritising mood and atmosphere over realism. Lighting and colour are used to carry emotion rather than just describe the environment. The forest is dominated by cool blue tones with bioluminescent; the desert shifts to warm red-orange tones to signal danger and rising tension. Fog, dust, and long shadows reinforce the player's sense of solitude and the unknown, and this colour shift between regions marks the story's emotional turning points rather than just marking terrain type.

### Main Color Palette

<p align="left">
  <img src="Images/CP1.png" width="400">
</p>



### Shading Style

<p align="left">
  <img src="Images/demoshader2.jpg" width="500">
  <img src="Images/demoshader4.jpg" width="500">
  <img src="Images/demoshader5.jpg" width="500">
</p>

#### Planned Shading

| Shader / Effect | Description |
| --- | --- |
| Stylized Environment Shader | 1. Simplified lighting<br>2. Flat colour blocks |
| Rock / Terrain | 1. Smooth Shading<br>2. Smooth normals + diffuse lighting |
| Sand | 1. Sand Ripple, or<br>2. Footstep Displacement (TBD) |
| Water | 1. Specular Sparkle (posterized highlights)<br>2. Vertex Wave Displacement<br>3. Depth-based Foam at object edges<br>4. Depth-based colour gradient (deeper areas appear darker and obscure submerged objects) |
| Wind Vertex Shader | 1. Vertex animation<br>2. Sways grass/leaves |
| Bioluminescent Flora Glow | 1. Constant low-intensity emissive glow<br>2. Reinforces the forest's fantastical atmosphere |
| Shining Device Glow | 1. Scene 3 device<br>2. Glow effect |
| Monitor Glitch | 1. Retro monitor display (Scene1) |

#### Scene Atmosphere / Rendering

| Shader / Effect | Description |
| --- | --- |
| Region Colour Grading / Lighting Tint | 1. Shifts overall colour tone by region<br>2. Cool blue tint in the forest, warm red-orange tint in the desert |
| Distance Fog | 1. Blends fog colour by distance for spatial depth<br>2. Fog tint follows the region (cool blue haze in forest, dusty warm haze in desert) |
| Ground Mist / Dust Storm | 1. Low-lying ground fog<br>2. Echoes the Tornado scene |
| Environmental Particles | 1. Drifting leaves<br>2. Dust particles |
| Shadow / Lighting Style | 1. Long shadows paired with region-based light colour<br>2. Reinforces solitude in the forest, tension in the desert |

#### Character-bound Visual

| Shader / Effect | Description |
| --- | --- |
| Danger and Damage | 1. Danger/damage<br>2. Screen effect |
| Tracking Chip Detonation | 1. Death ending<br>2. Screen effect |
| Oxygen Low Warning | 1. Low-oxygen alert<br>2. HUD effect |
| Scanning Glow | 1. Triggered when using scanning glasses<br>2. Screen effect |

### Sound and Music
| Audio Element | Description | Source / Creation Method | Audio Preview |
| --- | --- | --- | --- |
| Background music | Slow, atmospheric music that creates a sense of isolation and mystery during exploration. | Free music from Pixabay or Mixkit edited with Audacity, or using GenAI. | [▶ Opening background](https://github.com/user-attachments/files/31824235/Dusty.Frontier.-.Opening.background.mp3)<br>[▶ Second scene](https://github.com/user-attachments/files/31824237/Mossblind.Evidence.-.Second.scene.mp3) |
| Environmental ambience | Wind sound representing a tornado or strong wind. | 1. *Inside a Tornado.wav* by RogerBoyX69 — https://freesound.org/s/338721/ — License: Attribution 4.0<br>2. *lg wind2.wav* by lgarrett — https://freesound.org/s/17140/ — License: Attribution 3.0 | [▶ Tornado](https://github.com/user-attachments/files/31824233/G-.Inside.Tornado.mp3)<br>[▶ Wind](https://github.com/user-attachments/files/31824236/G-wind.mp3) |
| Scanner sound | A short electronic activation sound, followed by a continuous scanning hum and completion beep. | 1. *sci-fi long scan* by pyth0n11 — https://freesound.org/s/706447/ — License: CC0<br>2. *beepbeep.wav* by leviclaassen — https://freesound.org/s/107786/ — License: Attribution 4.0 | [▶ Play scanner sound](https://github.com/user-attachments/files/31824240/G-ScanSound.mp3) |
| Low-oxygen warning | Repeating warning beeps. | *Sci-fi Warning Alert* by rfgefgwe3 — https://freesound.org/s/456244/ — License: CC0 | [▶ Play warning](https://github.com/user-attachments/files/31824238/G-LowO2.mp3) |
| Mission authority dialogue | Calm, formal messages that guide the player. | *RadioStatik1.wav* by deleted_user_270 — https://freesound.org/s/493/ — License: Attribution 3.0 | Audio to be added |
| Ending sound | Includes the chip's warning tone, sudden impact and immediate cut to silence. | 1. *Light-bulb overloading and filament burning through* by EdEditz — https://freesound.org/s/165562/ — License: Attribution 4.0<br>2. *Guns & Explosions Album – Bullet Impact 21.wav* by OGsoundFX — https://freesound.org/s/423106/ — License: Attribution 4.0 | [▶ Play impact](https://github.com/user-attachments/files/31824234/G-Boom.mp3) |
| Engine sound | At the beginning, spaceship landing sounds. | Audacity & Freesound | Audio to be added |
| Footstep sounds | Footstep sounds are played. | *Right Gravel Footstep 5* by Ali_6868 — https://freesound.org/s/384880/ — License: CC0 | [▶ Play footsteps](https://github.com/user-attachments/files/31824239/G-Footstep.mp3) |

---

## User Interface (UI)

The gameplay requires the player to understand their remaining oxygen, current resource-survey progress and the result of each scan. The exact visual design and screen layout have not yet been determined.

### In-Game HUD

<p align="left">
  <img src="Images/HUD.png" width="600">
</p>

| UI Element | Information / Function |
| --- | --- |
| Oxygen indicator | Displays the player's remaining oxygen. |
| Resource progress | Displays progress toward the mission's required resource amount. |
| Scanner feedback | Communicates whether a resource has been detected or successfully scanned. |
| Resource scarcity | Communicates the scarcity and oxygen value of a discovered resource. |
| Mission messages | Communicates instructions and the final congratulatory message. |

### Menus and Screens

<p align="left">
  <img src="Images/title.png" width="450">
  <img src="Images/Option1.png" width="490">
  <br>
  <em>Title & configer page Concept</em>
</p>


---

## Technology and Tools

| Technology / Tool | Version | Purpose |
| --- | --- | --- |
| Unity | 6000.3.20f1 | Game development, scenes, gameplay, shaders and WebGL build | 
| GitHub | | Version control and team collaboration | 
| WebGL | | Browser deployment target |
| Meshy AI | | Generate objects | 
| Blender | 5.2 | Simple modeling, material making, retopology and animation if needed. | 
| Adobe Photoshop | 27.9.1 | Simple 2D graphics if needed and/or mask painting for shaders. | 
| SUNO | | Generate soundtracks | 
| Audacity | | Edit sound |
| Tripo AI | | Game object creation |
| free3d |   |Game objects | 

---

## Team Communication, Timelines and Task Assignment

<p align="left">
  <img src="Images/brainstorming.png" width="500
  "><br>
  <em>Brainstorming</em>
</p>

### Responsibilities

| Team Member | Primary Responsibilities | Secondary Responsibilities |
| --- | --- | --- | 
| Joey Sun | Player Feature Lead: player movement, mouse-look, scanning objects, object interaction | N/A |
| Jia-Ying Lee | Art lead, in charge of most of the visuals in the game | Project and file management and Git repo |
| Junlin Yang | Gameplay Systems Lead: resource data, rarity levels, oxygen calculation, mission quota, success and failure states (via GameManager) | GameManager system design |
| Chenqian Zhao | UI, Narrative: oxygen HUD, resource progress, mission messages, ending placeholder, shader-demonstration controls | Story and visual style design; documentation |

### Team Members and Shader in Charge (Milestone 3)

| Team Member | Primary Responsibilities | 
| --- | --- | 
| Joey Sun | Scanner Reveal Shader|
| Jia-Ying Lee |  Vegetation Wind Shader| 
| Junlin Yang | Resource Lighting Shader|
| Chenqian Zhao | Low-Oxygen Visor Shader
### Meeting Schedule

- **Meeting type:** In-person
- **Meeting Time**Every Friday 3:00pm – 5:00pm
- **General discussion:** Instagram group

### Timeline

The table below is a big-picture view of the schedule for each phase. Detailed per-member tasks are designed from it.

| Period / Milestone | Planned Work | Responsible Team Member(s) | Deliverable |
| --- | --- | --- | --- |
| **Milestone 3: Working Prototype and Shaders** | Basic Player — implement basic first-person movement | Joey Sun | Player can move. |
| | Basic Game Management System — core system and basic oxygen calculation | Junlin Yang | Functional GameManager with working oxygen logic. |
| | 1. Main Level blocking — basic greybox scene, no texturing needed.<br>2. Shading showcase scene — entry-block triggers to demonstrate each shader. | Jia-Ying Lee | 1. Playable greybox level.<br>2. Member's shader can be demonstrated. |
| | Implement Oxygen system on player — connect Player to GameManager oxygen data. | Joey Sun | Player responds correctly to oxygen state. |
| | 1. Demo UI / HUD — simple placeholder blocks showing HUD element positions.<br>2. Dialogue Design — draft mission authority and narrative dialogue. | Chenqian Zhao | 1. Placeholder HUD layout in scene.<br>2. Draft dialogue / narrative text. |
| **Project 2: Final Prototype and Report (Milestone 4)** | Scanning and interaction need to actually work together with the level, not just be tested in isolation. | Joey Sun | Player can scan and interact with objects seamlessly within the level. |
| | 1. Mission quota checks, game states, resource rarity logic all wired together.<br>2. Game restart and pause mechanism. | Junlin Yang | Mission success / failure states trigger correctly; game can restart and pause properly. |
| | 1. Finished environment, lighting, shader.<br>2. Integrate everyone's system into a finished build. | Jia-Ying Lee | 1. Level is visually complete with lighting and shaders applied, difficulty is well-balanced.<br>2. Full game runs as one integrated build. |
| | Actual HUD layout, well connected with the game system. | Chenqian Zhao | HUD displays live, accurate player / game state. |
| | Complete narrative and dialogue that can be used in the dialogue box. | Chenqian Zhao | Dialogue box shows complete, finalized narrative text. |

### Todo (Milestone 4)

> Last updated 29/09/2026. Tick items off as they are merged into `main`.

**Player**
- [ ] Camera head-bob while moving
- [ ] Footstep sounds, low-oxygen warning sound, scanner sound
- [ ] Interaction with objects
- [x] Expose FOV, mouse sensitivity and key bindings to the settings menu
- [ ] Link the ending to the player: disable all player controls when the game ends

**UI**
- [ ] Helmet visor frame for the HUD (not decided yet: 3D model or a 2D visual frame)
- [ ] Polish the UI and add icons (as much as possible)
- [ ] Clean up the blood overlay texture (remove background)
- [ ] Simplify the settings menu: keep Language, Controls and Audio only
- [ ] Dialogue box and dialogue lines
- [ ] Character dialogue voice
- [ ] Ending screen presentation (black screen with specific text, or jump straight back to the start screen)
- [ ] Volume control
- [ ] "Test mode" option on the main menu that shows an arrow above every collectable as a hint
- [ ] Background music
- [ ] Toxicity bar display
- [ ] HUD mission checklist uses the actual resource names (each collectable may need a public name field for the system to read)
- [ ] In-game control instructions / tutorial prompts
- [ ] Localisation text table

**Audio**
- [ ] Ending explosion sound
- [ ] Spaceship engine sound

**GM**
- [ ] Apply the settings menu to the game
- [ ] Connect the dialogue box UI to interactable story objects
- [ ] Implement hazardous areas
- [ ] Ambient sound (mainly world sounds)
- [ ] Level connection between forest and desert
- [ ] Weather system (decides when sandstorms, tornadoes and rain happen)
- [ ] Mission success handling (e.g. force the player's health to zero, disable further control)
- [ ] Implement `ResourceProximity` (to be discussed)
- [ ] Tornado status effects
- [ ] *(Optional)* Checkpoint system: a resource that only appears after all other collectables have appeared

**Scene**
- [ ] Finish planting the forest (many plants needed)
- [ ] Model: Ancient tech fragment
- [ ] Model: Alien flora sample
- [ ] Model: Mineral deposit
- [ ] Model: Fossils
- [ ] Model: Energy generator
- [ ] Model: Collectable environmental data
- [ ] Model: dead bodies
- [ ] Large rocks
- [ ] Spaceship interior (main menu)
- [ ] Place all collectables
- [ ] Desert scene dressing
- [ ] Model: shining device (Scene 3)
- [ ] Place hazardous areas, dead bodies and landmarks (following the difficulty curve)
- [ ] Lighting setup for forest / desert

**Shader**
- [ ] Water (waterfall, river, acid pool)
- [ ] Rain fog
- [ ] Sand
- [ ] Gradient fog
- [ ] Glowing plants (also needs to work with scanning)
- [ ] Scanner effect redesign — Joey (to be discussed)
- [ ] Monitor glitch
- [ ] Sand dust or ground mist
- [ ] Light beam
- [ ] Atmosphere colour grading

**Particle**
- [ ] Sand tornado
- [ ] Toxic gas
- [ ] Raindrops
- [ ] Sandstorm
- [ ] Forest fireflies (small glowing points)

### To Discuss with Junlin (Game Systems)

> Raised while laying out the forest level (`scene_forest`). Needed before collectables and hazards can be balanced.

- [x] **Max oxygen:** decided 60s (matches the GDD). Note: the saved `GameManager` in `scene_forest` still overrides it to 30; update the scene.
- [ ] **Rarity rewards are capped:** `AddOxygen()` clamps oxygen to `maxOxygen` (60s), so an Epic (90s) reward can never give more than a Rare (60s). Raise the cap, or allow rewards to go over it?
- [ ] **Extra oxygen pickups:** a small component that only calls `GameManager.AddOxygen(amount)` with a configurable amount (e.g. 10–15s) and does not count towards the mission quota. These optional pickups need their own "small and frequent" label so players can tell them apart from required resources. Used along the river path.
- [x] **Oxygen on level change:** decided: oxygen carries over from forest to desert. → A refill is needed near the cave exit (Scene).
- [ ] **Forest exit:** the cave at the end of the main road leads to the desert; this is where the forest → desert level connection goes.
- [x] **Resource distribution:** decided: every resource named in the GDD is required (forest: Ancient tech fragment, Alien flora sample; desert: Mineral deposit, Fossils, Energy generator, Collectable environmental data), which matches the 2 Common / 2 Rare / 2 Epic quota. Anything else is an optional "small and frequent" extra oxygen pickup. → The Common resources currently in the forest scene should become extra oxygen pickups.
- [ ] **Tornado trigger (desert finale):** the tornado appears, and throws out the Collectable environmental data inside it, only after the other 5 required resources have all been collected. Do not tie it to the Fossils: in the planned desert route (entrance → fossil skull landmark → Fossils → tall rocks → Energy generator) the Fossils are usually collected first, which would spawn the tornado too early. The tornado's appearance needs to be noticeable from anywhere in the desert (size, sound, movement), and it relates to the existing "Tornado status effects" task.

### Project 2 Timeline

> Rows marked 🔹 are internal team checkpoints (suggested). All other dates are official deadlines (11:59 pm Melbourne time).

| Date | Week | Milestone | Deliverable | Responsible |
| --- | --- | --- | --- | --- |
| Wed 23 Sep | Week 9 | **M0 — Project Setup** (team) | Submit `metadata.json` to Gradescope; copy GDD into the new Project 2 repo; everyone clones and runs a WebGL build | Team leader, all verify |
| 28 Sep – 2 Oct | Mid-sem break | 🔹 Evaluation plan meeting | Agree on evaluation techniques, tasks, recruitment, data collection and analysis | All |
| 28 Sep – 2 Oct | Mid-sem break | 🔹 Playable start to finish | Merge desert scene, ending, audio and HUD into `main` | All, integration by Jia-Ying Lee |
| Mon 5 Oct | Week 10 | 🔹 Test submission | Trial Gradescope submission, check WebGL link and full-screen mode | Jia-Ying Lee |
| Fri 9 Oct | Week 10 | **M1 — User Evaluation Launch** (team) | Playable WebGL demo (environment, mechanics, UI and sounds); Evaluation Plan in `REPORT.md`; add `gameTitle` and `gameBlurb` to `metadata.json` | All, team leader submits |
| 12 – 23 Oct | Week 11 – 12 | **M2 — Interactive Oral Assessment** (individual) | 5-minute IOA in tutorial: explain the demo and evaluation plan, walk the tutor through as a test user | Each member |
| 10 – 21 Oct | Week 10 – 12 | 🔹 Run user evaluation | Collect data from 10+ participants (5+ per technique) | All |
| Fri 16 Oct | Week 11 | **M3 — Gameplay Video** (team) | 1:00 – 1:30 YouTube video; add `videoUrl` to `metadata.json` | TBD |
| Fri 23 Oct | Week 12 | 🔹 Evaluation analysis done | Analyse results and agree on the list of improvements | All |
| Wed 28 Oct | SWOTVAC | 🔹 Feature freeze | Improvements applied; 2 shaders + 1 particle system integrated; bug fixing only after this | All |
| Sun 1 Nov | SWOTVAC | 🔹 Report draft complete | Evaluation Report, Shader and Particle reports, Summary of Contributions, References | All |
| Wed 4 Nov | Exam Week 1 | **M4 — Finished Game and Report** (team) | Final bug-free WebGL build and completed `REPORT.md`. Repo locks at the deadline; late penalty is 6 marks per day | All, team leader submits |
| Fri 6 Nov | Exam Week 1 | **M5 — Team Member Evaluation** (individual) | FeedbackFruits peer evaluation | Each member |


---

## Possible Challenges

### Gameplay Risks

<details>
<summary><strong>Risk 1.</strong> Keeping the scanning loop engaging</summary>

**Reason:** Repeatedly locating and scanning objects may become repetitive without meaningful decisions or variation.

**Response:**
1. Introduce different object types.
2. Distribute story pieces throughout the gameplay.

</details>

<details>
<summary><strong>Risk 2.</strong> Balancing oxygen and resource scarcity</summary>

**Reason:** Poorly balanced timings could make the game either frustrating or remove all tension.

**Response:**
1. Conduct frequent playtests and adjust oxygen consumption.
2. Provide clear warnings before oxygen reaches a critical level.
3. Use visual effects to provide a hint of each object's oxygen reward.

</details>

<details>
<summary><strong>Risk 3.</strong> Communicating the narrative clearly</summary>

**Reason:** The player must understand the promise, mission and final betrayal within a short playtime.

**Response:**
1. Use both dialogue and a chat box for narrative delivery.
2. Use UI to navigate the game's progress.
3. Since the story is a hidden layer, we prefer to deliver it indirectly. It is acceptable if the player does not fully understand the story background.

</details>

<details>
<summary><strong>Risk 4.</strong> First-person player comfort</summary>

**Reason:** Camera movement and visual effects may cause discomfort if they are not configurable and tested.

**Response:**
1. Use a proper FOV (60, based on testing) and player height.
2. Decrease the camera's shake amplitude during movement.
3. Provide adjustment options for camera shake, mouse sensitivity, and FOV.

</details>

### Production Risks

<details>
<summary><strong>Risk 5.</strong>Creating and integrating shaders</summary>

**Reason:** The shaders must be clearly visible, serve the game's design and remain practical for the team's experience level.

**Response:**
1. Prioritise shader production; if a shader proves too difficult to complete, postpone it or use online assets, once each member has finished their own shader.
2. Categorise the shaders and determine which dimension is the most important part of our visual effects.

</details>

<details>
<summary><strong>Risk 6.</strong> WebGL performance</summary>

**Reason:** A complex environment, large assets or expensive visual effects may perform poorly in a browser.

**Response:**
1. Reduce the scale of the scene by separating the landscape into two distinct scenes.
2. Reuse assets where possible.
3. Avoid a photorealistic visual style.
4. Use fewer dynamic visual effects, keeping only the necessary ones (e.g. sine wave for water waves/wind).
5. Keep track of particle effects (only use if needed).
6. Use small textures (512×512) rather than 2K or 4K texture maps.
7. Optimise scripts properly; avoid putting too many functions inside Update().

</details>

<details>
<summary><strong>Risk 7.</strong> Showing every feature within ten minutes</summary>

**Reason:** Tutors must be able to encounter all mechanics, effects and the ending during a short assessment session.

**Response:**
1. Limit map size and the number of resources in the game.
2. Provide tutors with a FastPass feature using a special code.

</details>

<details>
<summary><strong>Risk 8.</strong> Git merge conflicts in Unity</summary>

**Reason:** Unity scenes, prefabs and project files can be difficult to merge when edited simultaneously.

**Response:** Allocate a branch to each team member.

</details>

<details>
<summary><strong>Risk 9.</strong> Single point of failure on each position</summary>

**Reason:** Each team member is responsible for a specific domain of tasks, and there is no backup system — meaning that if one person fails to complete a task on time, no one else can cover it.

**Response:**
1. Ensure everyone knows what others are doing during production.
2. Honestly report the current situation at every meeting.
3. Report issues as soon as they occur.

</details>

<p align="left">
  <img src="Images/us2.jpg" width="500
  "><br>
  <em>This is us doing the meeting :D</em>
</p>

---

## Revision History

| Version | Date | Author(s) | Changes |
| --- | --- | --- | --- |
| 0.1 | 02/09/2026 |Jia-Ying Lee | Optimize GDD from draft |
| 0.2 | 03/09/2026 |Jia-Ying Lee | Optimizing infomraitons |
| 0.3 | 29/09/2026 |Jia-Ying Lee | Ending simplified: the player dies immediately after collecting the final resource (no return to spawn); added Todo and Project 2 timeline |
