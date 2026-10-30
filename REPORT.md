# Project 2 Report

Read the [project 2 specification](https://github.com/feit-comp30019/project-2-specification) for details on what needs
to be covered here. You may modify this template as you see fit, but please keep the same general structure and
headings.

Remember that you should maintain the Game Design Document (GDD) in the
`README.md` file (as discussed in the specification). We've provided a placeholder for it [here](README.md).

## Table of Contents

- [Evaluation Plan](#evaluation-plan)
- [Evaluation Report](#evaluation-report)
- [Shaders and Special Effects](#shaders-and-special-effects)
- [Summary of Contributions](#summary-of-contributions)
- [References and External Resources](#references-and-external-resources)

## Evaluation Plan

### Evaluation Goals

The evaluation is designed around five questions about the current demo. Every task, question and metric below links
back to one of these goals.

| ID     | Goal                              | What we want to find out                                                                                                          |
|--------|-----------------------------------|-----------------------------------------------------------------------------------------------------------------------------------|
| **G1** | Learnability of controls          | Can new players figure out movement, scan mode (`Q`) and scanning (left mouse button) without help?                               |
| **G2** | Readability of the oxygen system  | Do players understand the oxygen bar, the toxicity build-up and how scanning restores oxygen?                                     |
| **G3** | Difficulty and pacing             | Is 60s of maximum oxygen fair? Where do players run out of oxygen, and do the rarity rewards feel balanced?                      |
| **G4** | Resource discovery and navigation | Can players find **each of the six required resources**, and follow the route from the forest to the desert without getting lost? |
| **G5** | Narrative and atmosphere          | Do players understand the story and the ending twist, and does the setting feel engaging?                                         |

### Evaluation Techniques

We will use two techniques, each with a **different group of 5 participants**, following [Nielsen’s](#references-and-external-resources) (2000) recommendation for small, iterative usability tests, based on the model developed by [Nielsen and Landauer](#references-and-external-resources) (1993). Each member will also find a backup candidate so the two sets of results do not affect each other.

#### Group A: Think-Aloud + Semi-Structured Interview (observational)

- **Participants:** 5 university students
- **Setting:** In person, run by a facilitator and an observer from the team
- **Why:** Think-aloud shows *where* and *why* players get confused while it happens (G1, G2, G4, G5). The interview
  right afterwards asks about moments we observed.
- **Length:** About 25 minutes (15 min play + about 8 min interview)

#### Group B: Questionnaire with miniPXI (querying)

- **Participants:** 5 external friends of group members
- **Setting:** Remote and unmoderated, played through the WebGL link
- **Why:** Gives comparable scores on controls, difficulty and story (G3, G5) from players who have no facilitator
  present, which is closer to how the final game will be played. The questionnaire uses the miniPXI
  ([Haider et al., 2022](#references-and-external-resources)).
- **Length:** About 25 minutes (15 min play + 10 min form)

#### Tasks for think-aloud observation

The session uses three checklists:

1. **Tasks (T1–T6):** the overall flow of the session
2. **Observed behaviours (O1–O4):** understanding the observer watches for during the tasks
3. **Resource milestones (R1–R6):** T6 broken down into each of the six required resources, tracked separately

The facilitator starts with one opening instruction:

> "You are an explorer who has just landed on an unknown planet. Play the game the way you normally would, and say out
> loud what you are thinking."

**No control instructions are given**, because learning the controls is part of what we are testing (G1). The game's own tutorial prompts remain visible. The facilitator does not explain the controls at the start. The session ends when the ending plays or after **15 minutes**. If a participant is stuck for more than **60 seconds**, the
facilitator gives one standard hint and records it as an assist.

**Tasks**

Tasks are given one at a time, but **only if the participant has not already done it on their own**. A task completed before its instruction is given is recorded as *completed unprompted*. A task completed after the instruction is given is recorded as *completed after prompt*. Any additional hint from the facilitator is recorded as an assist. In-game prompts are not facilitator assists.

| Task | Instruction given to the participant                | Goals  |
|------|-----------------------------------------------------|--------|
| T1   | "Start a new game from the main menu."              | G1     |
| T2   | "Find and scan the tutorial resource."                | G1, G2 |
| T3   | "Keep exploring and stay alive as long as you can." | G2, G3 |
| T4   | "Interact with a dead body or an object in the scene." | G1, G5 |
| T5   | "Find your way into the desert."                    | G4     |
| T6   | "Try to complete the mission survey."               | G3, G5 |

For each task, the observer records: <br>

1. completed unprompted / completed after prompt / not completed
2. The time
3. The number of assists.
4. For T2, also record whether the player noticed the scan prompt and oxygen increase.


**Observed behaviours**

| ID | Behaviour                 | Counts as seen when the participant...                                               | Goals  |
|----|---------------------------|--------------------------------------------------------------------------------------|--------|
| O1 | Understands the objective | Says or shows that they need to find and scan resources                              | G1, G5 |
| O2 | Uses scan mode            | Discovers `Q` (scan mode) and the left mouse button (scan) on their own              | G1     |
| O3 | Encounters dialogue    | Approaches an object closely enough to trigger its dialogue, and notices that it starts | G1     |
| O4 | Notices oxygen            | Mentions oxygen, or changes their behaviour because oxygen is low                    | G2     |

**Examples of resources in the game**

T6 "complete the mission survey" means scanning six resources that count towards the checklist: two Common, two Rare, and two Epic. This is the core of the game. The tutorial plant and oxygen canisters do not count towards the checklist.

| ID | Resource                       | What makes it different                                  | What it mainly tests                |
|----|--------------------------------|----------------------------------------------------------|-------------------------------------|
| R1 | Ancient tech fragment          | A smaller, less obvious target than the tutorial resource.                | Applying what they learnt to scanning (G1)               |
| R2 | Alien flora sample             | Inside the toxic gas area                                | Toxicity and risk (G2, G3)          |
| R3 | Mineral deposit                | First resource after the level change                    | Navigation into the desert (G4)     |
| R4 | Fossils                        | Near the fossil skull landmark                           | Use of landmarks (G4)               |
| R5 | Energy generator               | Only visible with the scanning glasses on                | Using scan mode to search (G1, G4)  |
| R6 | Collectable environmental data | Thrown out of the tornado after the other five are found | Final challenge and ending (G3, G5) |

For every resource, the observer records:

- **Found:** yes / no
- **Order:** which number it was found in (1st–6th)
- **Assists:** number of hints needed before finding it


> This table will be updated if the resource placement changes before testing.

#### Interview guide

Every participant is asked the core questions. The facilitator then follows up on what was observed during the session,
so the follow-ups differ between participants.

| Core question                                      | Example follow-ups                                                      | Goals |
|----------------------------------------------------|-------------------------------------------------------------------------|-------|
| "How did you work out the controls?"               | "You paused for a while at the first resource. What were you thinking?" | G1    |
| "What did the bars on the screen mean to you?"     | "What did you think happened when you walked into the gas?"             | G2    |
| "How did you feel about the time you had?"         | "Did you ever feel rushed? When?"                                       | G3    |
| "Was it clear where to go next?"                   | "What made you choose that path?"                                       | G4    |
| "Which resource was the hardest to find, and why?" | "What were you looking for when you were near [resource]?"              | G4    |
| "In your own words, what happened at the end?"     | "How did you feel about it? Did anything earlier hint at it?"           | G5    |
| "If you could change one thing, what would it be?" | "Why that one?"                                                         | All   |

#### Questions for questionnaire

Participants receive the WebGL link and a **Google Form**, play for up to 15 minutes, then fill in the form. The form
has two parts: a **standard scale** first, then **our own questions**.

**Completion code**

To make sure respondents actually played the game, the game shows a **completion code** when a session ends. The
participant enters it in the Google Form, which checks it against the valid codes.

| Scenario                                      | Code              | Form response |
|-----------------------------------------------|-------------------|---------------|
| 1. Finishes the game                          | Starts with **W** | Counted       |
| 2. Does not finish within 15 minutes          | Starts with **T** | Counted       |
| 3. Quits before finishing                     | No code is given  | Not counted   |

**Standard scale**


| Scale                            | What it measures                                                                                                                                                      | Items                                 | Score                                      | Goals  |
|----------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------|---------------------------------------|--------------------------------------------|--------|
| **miniPXI** (short Player Experience Inventory; [Haider et al., 2022](#references-and-external-resources)) | Player experience in games: 5 functional constructs (such as ease of control and clarity of goals), 5 psychosocial constructs (such as curiosity and immersion), and enjoyment. We use it instead of a general usability scale because it is designed for games. | 11 statements, 7-point agree–disagree | One score per construct, from −3 to +3 | G1–G5 |

**Our own questions**

| Section              | Example questions                                                                                      | Format                             | Goals     |
|----------------------|--------------------------------------------------------------------------------------------------------|------------------------------------|-----------|
| Background           | Age range, how often you play games, favourite genres                                                  | Multiple choice                    | Screening |
| Controls             | "It was easy to learn how to scan resources."                                                          | 5-point Likert                     | G1        |
| Oxygen system        | "I always understood how much oxygen I had left." / "I understood what toxicity did."                  | 5-point Likert                     | G2        |
| Difficulty           | "The amount of oxygen felt fair." / "How many times did you run out of oxygen?"                        | 5-point Likert / number            | G3        |
| Navigation           | "I usually knew where to go next."                                                                     | 5-point Likert                     | G4        |
| Resource checklist   | For each resource R1–R6 (shown with a screenshot): "Did you find this?" and "How hard was it to find?" | Yes / No / Not sure, and 1–5 scale | G4        |
| Story and atmosphere | "The world felt immersive." / "In your own words, what happened at the end?"                           | 5-point Likert / open text         | G5        |
| Overall              | Most enjoyable part, most frustrating part, one thing you would change, overall rating (1–10)          | Open text / scale                  | All       |

##### Full Questionnaire

The Google Form follows this order: **Section A** (screening) → play the game → **Sections B–D**. Click each section
to expand it.

<details>
<summary><b>Section A: Background </b></summary>

| #  | Question                                                           | Options                                                         |
|----|--------------------------------------------------------------------|-----------------------------------------------------------------|
| A1 | What is your age?                                                  | Under 20 / 20–25 / 26–30 / Over 30                              |
| A2 | How often do you play video games?                                 | Never / A few times a year / Monthly / Weekly / Daily           |
| A3 | How comfortable are you with keyboard-and-mouse controls in games? | 1 (Not at all) – 5 (Very comfortable)                           |
| A4 | Which genres do you enjoy? (Select all that apply)                 | Exploration / Story-driven / Survival / Puzzle / Action / Other |
| A5 | Have you played or watched this game before?                       | Yes / No                                                        |
| A6 | Have you ever played a first-person game?                          | Yes / No                                                        |

</details>

<details>
<summary><b>Section B: miniPXI (Player Experience Inventory, short version)</b></summary>

The miniPXI ([Haider et al., 2022](#references-and-external-resources)) uses one item for each of the eleven PXI
constructs. The items and the scale are used with their original wording, taken from the official PXI item template.

| −3 | −2 | −1 | 0 | +1 | +2 | +3 |
| --- | --- | --- | --- | --- | --- | --- |
| Strongly disagree | Disagree | Slightly disagree | Neither disagree, neither agree | Slightly agree | Agree | Strongly agree |

| #   | Type         | Construct              | Statement                                                    | Goal    |
|-----|--------------|------------------------|--------------------------------------------------------------|---------|
| B1  | Functional   | Audiovisual Appeal (AA) | I liked the look and feel of the game                       | G5      |
| B2  | Functional   | Challenge (CH)         | The game was not too easy and not too hard to play           | G3      |
| B3  | Functional   | Ease of Control (EC)   | It was easy to know how to perform actions in the game       | G1      |
| B4  | Functional   | Clarity of Goals (GR)  | The goals of the game were clear to me                       | G1, G4  |
| B5  | Functional   | Progress Feedback (PF) | The game gave clear feedback on my progress towards the goals | G2     |
| B6  | Psychosocial | Autonomy (AUT)         | I felt free to play the game in my own way                   | G4      |
| B7  | Psychosocial | Curiosity (CUR)        | I wanted to explore how the game evolved                     | G5      |
| B8  | Psychosocial | Immersion (IMM)        | I was fully focused on the game                              | G5      |
| B9  | Psychosocial | Mastery (MAS)          | I felt I was good at playing this game                       | G3      |
| B10 | Psychosocial | Meaning (MEA)          | Playing the game was meaningful to me                        | G5      |
| B11 | Overall      | Enjoyment (ENJ)        | I had a good time playing this game                          | Overall |

**Scoring:** each item is the score for its construct (−3 to +3). There is no single total score. We report the mean
of each construct across the 5 participants.

</details>

<details>
<summary><b>Section C: Game-specific questions</b></summary>

Scale for C1–C12: 1 (Strongly disagree) – 5 (Strongly agree).

| #   | Statement                                                 | Goal |
|-----|-----------------------------------------------------------|------|
| C1  | I understood how to move and look around without help.    | G1   |
| C2  | It was easy to learn how to switch to scan mode.          | G1   |
| C3  | It was easy to learn how to scan resources.               | G1   |
| C4  | I always understood how much oxygen I had left.           | G2   |
| C5  | I understood that scanning a resource restores oxygen.    | G2   |
| C6  | I understood what happened when I entered a toxic area.   | G2   |
| C7  | The amount of oxygen I started with felt fair.            | G3   |
| C8  | The difficulty increased at a good pace.                  | G3   |
| C9  | I usually knew where to go next.                          | G4   |
| C10 | The resources were easy to recognise once I saw them.     | G4   |
| C11 | The world felt immersive.                                 | G5   |
| C12 | I wanted to find out what would happen next in the story. | G5   |

| #   | Question                                             | Format                    | Goal |
|-----|------------------------------------------------------|---------------------------|------|
| C13 | How many times did you run out of oxygen?            | 0 / 1 / 2 / 3 / 4 or more | G3   |
| C14 | Did you reach the desert?                            | Yes / No / Not sure       | G4   |
| C15 | Did you see the ending?                              | Yes / No                  | G5   |
| C16 | If yes: in your own words, what happened at the end? | Open text                 | G5   |

</details>

<details>
<summary><b>Section D: Resource checklist and overall feedback</b></summary>

For each resource, the form shows a screenshot of it.

| #  | Resource                       | Question 1                               | Question 2 (only if found)                           |
|----|--------------------------------|------------------------------------------|------------------------------------------------------|
| D1 | Ancient tech fragment          | Did you find this? (Yes / No / Not sure) | How hard was it to find? (1 Very easy – 5 Very hard) |
| D2 | Alien flora sample             | Did you find this?                       | How hard was it to find?                             |
| D3 | Mineral deposit                | Did you find this?                       | How hard was it to find?                             |
| D4 | Fossils                        | Did you find this?                       | How hard was it to find?                             |
| D5 | Energy generator               | Did you find this?                       | How hard was it to find?                             |
| D6 | Collectable environmental data | Did you find this?                       | How hard was it to find?                             |

| #   | Question                                         | Format               |
|-----|--------------------------------------------------|----------------------|
| D7  | Which resource was the hardest to find, and why? | Open text            |
| D8  | What was the most enjoyable part of the game?    | Open text            |
| D9  | What was the most frustrating part of the game?  | Open text            |
| D10 | If you could change one thing, what would it be? | Open text            |
| D11 | Overall, how would you rate the game?            | 1 – 10               |
| D12 | Any other comments?                              | Open text (optional) |

</details>

### Participants

#### Target

The target audience in the GDD is **18–25-year-old casual to intermediate players** who like exploration or story-driven
games. However, to follow research policies, we adjusted the participant age range to **20–30**.

| Criterion         | Requirement                                                      | 
|-------------------|------------------------------------------------------------------|
| Age               | 20–30                                                            | 
| Gaming experience | Plays video games at least occasionally (casual to intermediate) | 
| Familiarity       | Has never played or watched our game before                      | 
| Exclusions        | Team members, and anyone who has seen the game in development    | 

#### Recruitment

| Group                                 | Who                                               | How                                                                                                              |
|---------------------------------------|---------------------------------------------------|------------------------------------------------------------------------------------------------------------------|
| **Group A** (Think-Aloud + Interview) | University students and friends                   | Each team member invites people from their own network.                                                          |
| **Group B** (Questionnaire)           | Online friends and friends outside the university | Team members send the WebGL link and Google Form through social media and messaging apps from their own network. |

#### Ethics and Consent

- Participants are told the purpose of the test, that they can stop at any time, and that the **game is being tested,
  not them**.
- Screen and voice are recorded only with verbal consent. Recordings are stored in the team's private drive and deleted
  after the project.
- The names of participants stay anonymous.

### Data Collection

#### Group A: Think-Aloud + Semi-Structured Interview

**Data collected**

| Data                                                                          | Type                       | Evidence      | How it is collected                                                        |
|-------------------------------------------------------------------------------|----------------------------|---------------|----------------------------------------------------------------------------|
| Task result (T1–T6): unprompted / after prompt / not completed, time, assists | Quantitative               | Observed      | Observation sheet (timestamp)                                              |
| Observed behaviours (O1–O4) and when                                          | Quantitative               | Observed      | Observation sheet                                                          |
| Per resource (R1–R6): found, order, assists                                   | Quantitative               | Observed      | Observation sheet, one row per resource                                    |
| Number of oxygen deaths and where they happened                               | Quantitative               | Observed      | Observation sheet, marked on a printed map                                 |
| Path taken between resources                                                  | Qualitative                | Observed      | Drawn on a printed map, checked against the screen recording               |
| Stuck points: where on the map the player was stuck or lost for more than 60s | Quantitative / qualitative | Observed      | Screen recording review after the session (see Stuck-point tracking below) |
| Think-aloud comments and visible reactions (frustration, surprise)            | Qualitative                | Observed      | Screen and voice recording, observer notes                                 |
| Interview answers                                                             | Qualitative                | Self-reported | Interview audio recording, observer notes                                  |
| Issue log: one row per issue with severity, frequency and evidence            | Qualitative                | Both          | Filled in after the affinity diagram (see Data Analysis)                   |

**Evidence:** *Observed* data (behaviour seen in the recording or on the observation sheet) can support a **Critical**
rating. *Self-reported* data (interview and questionnaire opinions) is capped at **Major** unless it is backed by
observed behaviour or a missed quantitative target.


**Stuck-point tracking**

A player is **stuck** when they ask for the hints

1. **During the session:** mark the player's **map grid cell** and note **what they were asking**. The timestamp is only
   used to find the moment in the recording.
2. **After the session:** replay each timestamp to check the location and fill in one row per stuck point.

**When a participant asks for help**

The facilitator does not answer questions like "where is it?". We answard them: "If you are the gamemaker, where will you put the target?"

- The question counts as a **stuck point**. Record the map cell and what the player was asking.
- Still stuck after **60 seconds**: give one standard hint and record it as an **assist**.
- About to give up: the hint can be given earlier, recorded as an assist with the note "early".

**Tools**

- **OBS Studio** to record the screen and microphone
- **Observation sheet** with a task checklist (T1–T6), a behaviour checklist (O1–O4), one row per resource (R1–R6), and an event log: timestamp, event type, note
- **Top-down map** of each level, with the six resource locations and a labelled grid (A1, A2, B1, ...), for
  drawing the player's path and marking deaths and stuck points

#### Group B: Questionnaire (Querying)

All answers come from the Google Form and are **self-reported**:

| Data                                                                   | Type                       | How it is collected                      |
|------------------------------------------------------------------------|----------------------------|------------------------------------------|
| miniPXI scores (11 constructs, −3 to +3)                               | Quantitative               | Google Form, Section B                   |
| Likert answers on controls, oxygen, difficulty, navigation, atmosphere | Quantitative               | Google Form, Section C                   |
| Number of oxygen deaths, desert reached, ending seen                   | Quantitative               | Google Form, Section C                   |
| Per resource (R1–R6): found, how hard to find (1–5)                    | Quantitative               | Google Form, Section D                   |
| Open-text answers (hardest resource, most enjoyable and frustrating part, one change) | Qualitative | Google Form, Section D                   |

### Data Analysis

#### Quantitative

The quantitative data answers three questions.

**1. How did players feel? (Group B questionnaire)**

| Data                 | What we calculate                                                              | What it tells us                                                                    |
|----------------------|--------------------------------------------------------------------------------|-------------------------------------------------------------------------------------|
| miniPXI              | The average score (−3 to +3) of each of the 11 constructs                      | Which part of the experience is weak, for example a low **Ease of Control** or **Clarity of Goals** score |
| Our Likert questions | The middle score (median) of each question, and how spread out the answers are | Which goal (G1–G5) players rated lowest                                             |

**2. What did players do? (Group A observation)**

| Data             | What we calculate                                                                                            | What it tells us                                                                  |
|------------------|--------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------|
| Tasks T1–T6      | For each task: how many players did it on their own, needed a prompt, or did not finish, and the median time | Which task the game does not teach well enough                                    |
| Behaviours O1–O4 | How many players showed each behaviour                                                            | Whether players understand the objective, scan mode, interaction and oxygen without being told |

**3. Could players find each resource? (both groups)**

Each of the six resources (R1–R6) gets its own set of numbers, so we can see exactly which resource is the problem.

| For each resource                                            | Group   | What it tells us                                    |
|--------------------------------------------------------------|---------|-----------------------------------------------------|
| **Find rate:** how many of the 5 players found it            | A and B | Whether players miss this resource                  |
| **Assists and oxygen deaths** while searching for it         | A       | Whether players need help or run out of oxygen here |
| **Difficulty rating** (1–5)                                  | B       | How hard players felt it was to find                |

We will also make two visuals:

- **Resource chart:** a bar chart of the find rate for R1–R6.
- **Map overlay:** all players' paths, deaths and stuck points drawn on one map per level.

#### Qualitative

- Transcribe the key think-aloud quotes, interview answers and open-ended questionnaire answers onto sticky notes
  (Miro / FigJam), then group them into themes in an **affinity diagram**.

- Tag each **issue** with its **frequency** and **severity** the severity will be based on researchers' objective:
    - **Critical:** blocks progress or causes the player to quit
    - **Major:** causes repeated frustration or misunderstanding
    - **Minor:** cosmetic or a small annoyance

#### Success Criteria

These targets tell us whether a goal is met. A goal that misses its target becomes a candidate for changes.

| Goal   | Metric                                                                                            | Target                    |
|--------|---------------------------------------------------------------------------------------------------|---------------------------|
| G1     | Group A players who scan their first resource in tutorial stage within 2 minutes without assists | ≥ 4 of 5                  |
| G1, G2 | Mean miniPXI score for Ease of Control, Clarity of Goals and Progress Feedback (Group B)          | ≥ +1 each (scale −3 to +3) |
| G5     | Mean miniPXI score for Curiosity and Immersion (Group B)                                          | ≥ +1 each                 |
| G1, G2 | Median Likert score for control and oxygen statements (Group B)                                   | ≥ 4 / 5                   |
| G3     | Mean miniPXI score for Challenge (Group B)                                                        | ≥ +1                      |
| G3     | Average oxygen deaths per player in the forest  (GroupA)                                          | ≤ 2 times / person        |
| G3     | Average oxygen deaths per player in the desert  (GroupA)                                          | ≤ 3 times / person                      |
| G4     | Players who find **each** resource R1–R6 (checked per resource)                                   | ≥ 4 of 5 per group        |
| G4     | Median "how hard was it to find" rating for each resource (Group B)                               | ≤ 3 / 5                   |
| G5     | Players who correctly describe the ending (interview and questionnaire)                           | ≥ 3 of 5 per group        |

#### Necessary Changes

1. Changes are driven mainly by the **quantitative results**. 
2. Any resource (R1–R6) found by **2 or fewer of 5** participants in a group, and any map location where **3 or more of
   5** Group A players got stuck, counts as a critical issue.
3. Issues from think-aloud comments, interviews and open-text answers are tagged by severity and frequency.
   **Critical** issues are placed first on the change list, then **major** issues seen in at least 2 participants.
   Because these issues rely on what players said, the team decides in the analysis meeting, by judgement, which of
   them are changed.
4. Major design changes are only made if the evaluation shows a significant design problem.

> Acknowledgement: some participants may use a language other than English during the evaluation. In that case, we
> will translate their answers with an LLM.

### Timeline

| Date                    | Week    | Activity                                                                                                      |
|-------------------------|---------|---------------------------------------------------------------------------------------------------------------|
| **Tue 6 – Fri 9 Oct**   | Week 10 | Pilot session with 1 participant to test the session script, forms and recording setup, then fix any problems |
| Fri 9 Oct               | Week 10 | M1 deadline (we aim to submit early): demo build and evaluation plan finalised                                |
| **Mon 12 – Sun 18 Oct** | Week 11 | Run Group A think-aloud and interview sessions; send the WebGL link and questionnaire to Group B              |
| **Wed 21 Oct**          | Week 12 | Data collection closes                                                                                        |
| Thu 22 – Fri 23 Oct     | Week 12 | Analysis meeting: affinity diagram, metrics, agreed change list                                               |
| Sat 24 – Wed 28 Oct     | SWOTVAC | Content improvement                                                                                           |
| Sun 1 Nov               | SWOTVAC | Evaluation Report section drafted                                                                             |
| Wed 4 Nov               | Exam Week 1 | Final submission for Game and Report                                                                          |

### Responsibilities

Every member runs sessions and recruits participants for both groups, so the workload is shared equally. Each member
also analyses the goal closest to the system they own. Sessions are run in pairs: one facilitator (gives the tasks and
runs the interview) and one observer (takes notes).

| Team Member   | Main Responsibility                                                                                | Analysis Focus            |
|---------------|----------------------------------------------------------------------------------------------------|---------------------------|
| Jia-Ying Lee  | Coordinate the schedule, deploy the WebGL build, prepare the level maps, combine the final results | G4 Navigation             |
| Joey Sun      | Set up OBS recording, write the session script and interview guide                                 | G1 Controls               |
| Junlin Yang   | Observation sheet template and quantitative metrics                                                | G2 Oxygen, G3 Difficulty  |
| Chenqian Zhao | Design the Google Form, run the affinity diagram workshop                                          | G5 Narrative, UI feedback |

- Each member will be in charge of 1 to 2 evaluation sessions for each group. Ideally, the in-person evaluations will be
  conducted by two people, so that notes can be taken effectively.

## Evaluation Report

This section reports **Group B (questionnaire)**. Group A (think-aloud and interview) results are not included yet
and are marked *pending* where the success criteria depend on them.

### Group B: Participants and Data Quality

Five people completed the Google Form between 21 and 29 October 2026 (n = 5). All gave consent and entered a valid,
distinct completion code.

| Item | Result |
|------|--------|
| Age | 20–25: 3, 26–30: 2 |
| Play frequency | Daily: 1, Weekly: 3, Monthly: 1 |
| Comfort with keyboard and mouse (1–5) | 3, 3, 4, 5, 5 |
| Played a first-person game before | 5 of 5 |
| Had played or watched this game before | 0 of 5 |
| Completion codes | **5 of 5 start with T** (did not finish within 15 minutes); counted |
| Reached the desert (C14) | 3 of 5 |
| Saw the ending (C15) | **0 of 5** |
| Game build played | *To be confirmed by the team (date or commit)* |

**Data issues.** All Group B answers are self-reported, and three inconsistencies are handled as follows.

- Participants 1 and 5 gave a difficulty rating for resources they said they had **not** found. Participant 5's comment
  shows they were rating how hard the search was; the same is assumed for participant 1. These values are **excluded**
  from the "difficulty once found" figures.
- Participant 3 said they did not reach the desert but reported finding the Mineral deposit and Fossils. Both answers
  are kept as given.
- No participant saw the ending, so the ending-comprehension criterion (G5) cannot be assessed from this group.

With n = 5, all results below are given as counts (for example "2 of 5") and medians. They show direction, not
statistical significance.

### Group B: Results

#### Player experience (miniPXI)

Mean score of each construct, scale −3 to +3. Constructs marked **\*** have a success target of ≥ +1.

<p align="left">
  <img src="Images/eval-minipxi.svg" width="720" alt="Bar chart of the mean miniPXI score for each of the 11 constructs"><br>
  <em>Figure 1: miniPXI construct means (Group B, n = 5)</em>
</p>

| Construct | Item | Mean | Range | Target | Result |
|-----------|------|------|-------|--------|--------|
| Audiovisual Appeal | B1 | +1.0 | −1 to +2 | — | — |
| Challenge \* | B2 | +0.8 | −2 to +3 | ≥ +1 | **Not met** |
| Ease of Control \* | B3 | **+1.6** | 0 to +3 | ≥ +1 | Met |
| Clarity of Goals \* | B4 | +0.8 | −2 to +3 | ≥ +1 | **Not met** |
| Progress Feedback \* | B5 | +0.6 | −1 to +3 | ≥ +1 | **Not met** |
| Autonomy | B6 | +0.2 | −1 to +1 | — | — |
| Curiosity \* | B7 | **+1.4** | −2 to +3 | ≥ +1 | Met |
| Immersion \* | B8 | +0.8 | −2 to +3 | ≥ +1 | **Not met** |
| Mastery | B9 | **−0.6** | −2 to +1 | — | — |
| Meaning | B10 | +0.4 | −1 to +1 | — | — |
| Enjoyment | B11 | +0.8 | −2 to +2 | — | — |

Overall rating (D11, 1–10): 7, 7, 8, 7, 3 (mean 6.4, median 7).

#### Our own questions (5-point Likert, 1 = strongly disagree, 5 = strongly agree)

| Goal | Statement | Median | Range |
|------|-----------|--------|-------|
| G1 | C1. Understood how to move and look around without help | **5** | 4–5 |
| G1 | C2. Easy to learn how to switch to scan mode | **5** | 4–5 |
| G1 | C3. Easy to learn how to scan resources | **5** | 2–5 |
| G2 | C4. Always understood how much oxygen was left | **5** | 3–5 |
| G2 | C5. Understood that scanning restores oxygen | **5** | 3–5 |
| G2 | C6. Understood what happened in a toxic area | **4** | 2–5 |
| G3 | C7. Starting oxygen felt fair | 5 | 2–5 |
| G3 | C8. Difficulty increased at a good pace | 4 | 3–5 |
| G4 | C9. Usually knew where to go next | **2** | 1–3 |
| G4 | C10. Resources easy to recognise once seen | 3 | 2–4 |
| G5 | C11. The world felt immersive | 4 | 2–4 |
| G5 | C12. Wanted to find out what happens next | 5 | 1–5 |

**Oxygen deaths (C13, self-reported):** "4 or more" for 4 participants and "2" for 1 participant.

#### Resource discovery (G4)

<p align="left">
  <img src="Images/eval-resource-find-rate.svg" width="720" alt="Bar chart of how many of 5 participants found each of the six required resources"><br>
  <em>Figure 2: Resource find rate (Group B, n = 5)</em>
</p>

| Resource | Found | Difficulty once found (1–5, median) | Find-rate target (≥ 4 of 5) | Difficulty target (≤ 3) |
|----------|-------|-------------------------------------|-----------------------------|-------------------------|
| R1 Ancient tech fragment | **2 of 5** | 3.5 (n = 2) | Not met | Not met |
| R2 Alien flora sample | **2 of 5** | 1.5 (n = 2) | Not met | Met |
| R3 Mineral deposit | 4 of 5 | 2.5 (n = 4) | Met | Met |
| R4 Fossils | 4 of 5 | 2 (n = 4) | Met | Met |
| R5 Energy generator | **2 of 5** | 3 (n = 2) | Not met | Met |
| R6 Collectable environmental data | **2 of 5** | 3.5 (n = 2) | Not met | Not met |

The two participants who reached the desert and found five of the six resources (participants 2 and 5) both missed the
**Alien flora sample**, and neither saw the ending. Participant 5 wrote: *"I still can't find any Alien flora
sample."*

#### Open-ended answers

| Theme | Participants | Quotes (shortened) |
|-------|--------------|--------------------|
| Most enjoyable: dialogue, scanning, world and desert | 4 of 5 | "Dialogue"; "Scanning mechanism, 3D and freedom to explore"; "The environment of different world"; "This desert area is pretty cool." |
| Most frustrating: running out of oxygen and restarting | 4 of 5 | "oxygen"; "Running out of oxygen"; "time too limited, not enough time to check the progress and design strategies"; "Starting over and over again." |
| Requested changes: slower oxygen loss, a pause, camera and map edges | 3 of 5 | "Don't make oxygen be depleted so fast"; "Pause"; "The camera feels too close … The boundaries of the map are super obvious." |
| Did not know where to go or what to scan | 1 of 5 | "I have no idea. I've just been scanning randomly …"; "I keep mashing the Q key and scanning randomly." |

### Success Criteria Results (Group B part)

| Goal | Metric | Target | Result | Outcome |
|------|--------|--------|--------|---------|
| G1 | Ease of Control (miniPXI) | ≥ +1 | +1.6 | **Met** |
| G1 | Median of C1–C3 | ≥ 4 / 5 | 5, 5, 5 | **Met** |
| G2 | Clarity of Goals (miniPXI) | ≥ +1 | +0.8 | Not met |
| G2 | Progress Feedback (miniPXI) | ≥ +1 | +0.6 | Not met |
| G2 | Median of C4–C6 | ≥ 4 / 5 | 5, 5, 4 | **Met** |
| G3 | Challenge (miniPXI) | ≥ +1 | +0.8 | Not met |
| G3 | Oxygen deaths per player (Group A, forest / desert) | ≤ 2 / ≤ 3 | *Group A pending* (self-report: 4 of 5 reported 4 or more) | Not met on self-report |
| G4 | Players who found each of R1–R6 | ≥ 4 of 5 | R3, R4: 4 of 5; R1, R2, R5, R6: 2 of 5 | **Not met** for 4 of 6 |
| G4 | Median difficulty once found, per resource | ≤ 3 | R1 and R6: 3.5; others ≤ 3 | Not met for 2 of 6 |
| G5 | Curiosity (miniPXI) | ≥ +1 | +1.4 | **Met** |
| G5 | Immersion (miniPXI) | ≥ +1 | +0.8 | Not met |
| G5 | Players who correctly describe the ending | ≥ 3 of 5 | 0 of 5 saw the ending | **No data** |

### Issues Found

Severity follows the plan: a resource found by **2 or fewer of 5** participants is **Critical**. Other issues that rely on
what players said are capped at **Major**.

| ID | Issue | Goal | Evidence | Frequency | Severity |
|----|-------|------|----------|-----------|----------|
| I1 | Four of six required resources (R1, R2, R5, R6) were found by only 2 of 5 | G4 | Find rate (Figure 2) | 3 of 5 missed each | **Critical** |
| I2 | The Alien flora sample blocks the ending: both participants who found the other five did not find it and did not see the ending | G4, G5 | D2a, C15, D7 | 2 of 5 | **Critical** |
| I3 | Repeated oxygen deaths and restarts | G3 | C13, D9, D10 | 4 of 5 reported 4 or more deaths | Major |
| I4 | Players do not know where to go next | G4 | C9 median 2, comments | 4 of 5 rated C9 ≤ 2 | Major |
| I5 | Goals and progress feedback are only weakly clear | G2 | Clarity of Goals +0.8, Progress Feedback +0.6 | Below target | Major |
| I6 | Challenge felt uneven: ratings from −2 to +3 | G3 | Challenge (miniPXI) | Spread of answers | Major |
| I7 | A participant asked for a pause | G1 | D10 | 1 of 5 | Minor |
| I8 | Camera felt too close and map edges are obvious | G5 | D10 | 1 of 5 | Minor |

### Limitations

- Only five participants answered and all were friends of the team, so results are indicative only.
- All five completion codes start with T (not finished within 15 minutes), and nobody reached the ending, so the
  ending itself was not evaluated.
- The two figures that depend on Group A observation (oxygen deaths per area, first scan in the tutorial) are still
  pending.
- Open-ended answers were short, and one participant left all of them blank.

## Shaders and Special Effects

TODO - see specification for details

## Summary of Contributions

TODO - see specification for details

## References and External Resources

- Haider, A., Harteveld, C., Johnson, D., Birk, M. V., Mandryk, R. L., Seif El-Nasr, M., Nacke, L. E., Gerling, K., &
  Vanden Abeele, V. (2022). miniPXI: Development and validation of an eleven-item measure of the Player Experience
  Inventory. *Proceedings of the ACM on Human-Computer Interaction*, 6(CHI PLAY), Article 244, 1–26.
  https://doi.org/10.1145/3549507
- Nielsen, J., & Landauer, T. K. (1993). A mathematical model of the finding of usability problems. In *Proceedings of the INTERACT ’93 and CHI ’93     conference on human factors in computing systems* (pp. 206–213). Association for Computing Machinery. https://doi.org/10.1145/169059.169166
- Nielsen, J. (2000, March 18). *Why you only need to test with 5 users*. Nielsen Norman Group. https://www.nngroup.com/articles/why-you-only-need-     to-test-with-5-users/
