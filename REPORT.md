# Project 2 Report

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
| R6 | Collectable environmental data | Only appears after the other five are found | Final challenge and ending (G3, G5) |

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

The facilitator does not answer questions like "where is it?". We answer them: "If you are the gamemaker, where will you put the target?"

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

This section reports the two groups in order: **Group A (think-aloud and interview, 5 participants)** first, then
**Group B (questionnaire, 5 participants)**. The results of both groups are then combined into one issue log and a summary of how
they improved the game.

**Tested builds and the planned design.** The evaluation plan has Environmental Data (R6) appearing only after the other five resources are found. This rule was not yet in place in the builds both groups tested, so the tornado and R6 were available from the start and resources could be found in any order. The R6 results below therefore show whether players could find it, not whether they could reach it after finding the other five. The rule was added after the evaluation.

### Group A: Participants and Data Quality

Five participants completed the think-aloud session (n = 5), and four of them also completed the interview. Participant
codes are shortened to P1–P5 below.

| Participant | Original code | Age | Play frequency | Date | Session length (as written) |
|-------------|---------------|-----|----------------|------|-----------------------------|
| P1 | P-1020-001 | 20–25 | Weekly | 20 Oct 2026 | 11:56 – 12:12 |
| P2 | A3 | 20–25 | Weekly | 23 Oct 2026 | 1:34 pm – 1:46 pm |
| P3 | A4 | 20–25 | Weekly | 25 Oct 2026 | Start 2:37 pm, end not recorded |
| P4 | P-1027-002 | 20–25 | Weekly | 27 Oct 2026 | 15:48 – 16:10 (22 minutes) |
| P5 | A5 | 20–25 | Weekly | 23 Oct 2026 | 8:45 pm – 8:52 pm |

**Data notes.** The observation sheets were checked against the session recordings or transcripts.

- **Times** are elapsed play time from the start of the session. P3 restarted the game at about 6:30; P3's later times
  are still counted from the first start.
- **T6** is the instruction "try to complete the mission survey". All five participants tried it on their own; the T6
  time records when they **started** it.
- **P4 played for 22 minutes**, past the 15-minute limit, because they stayed in the forest for a long time. Their results
  are recorded as played.
- **Assists.** P1 received the standard hint for R6 and, a minute later, a direct hint, as the plan allows; this counts
  as 2 assists. P3's assist at 6:20 was the facilitator telling P3 to restart the game, so it is not linked to a task.
- **P4's Alien flora sample (R2).** P4 knew where it was but could not scan it in scan mode, so it counts as not found.
- **P5's session did not fully follow the think-aloud plan.** The facilitator answered P5's questions and gave hints during
  play, for example "Yeah, basically scan it" and "You're close". P5's tasks and resources after these exchanges are
  therefore marked as **assisted**, but the number of assists cannot be counted, and P5's short session time should be read
  with this in mind. P5's times are estimates, and P5's T3 time is when the mission was completed.
- **P5 was not interviewed**, so P5 has no interview answers and is not counted as describing the ending.
- **P5's oxygen deaths.** The transcript shows one retry at about 3:40, so P5 is counted as 1 death. Where it happened was
  not recorded, so P5 is left out of the forest and desert figures.

### Group A: Quantitative Results

#### Tasks T1–T6

U = completed before the instruction, P = after the instruction, N = not completed. Times are elapsed play time; for T6,
U means the participant started the survey before the instruction, and the time is when they started.

| Task | P1 | P2 | P3 | P4 | P5 | Completed unprompted | Median time |
|------|----|----|----|----|----|----------------------|-------------|
| T1 Start a new game | U 0:07 | U 0:23 | U 0:10 | U 0:20 | U ~0:26 | 5 of 5 | 0:20 |
| T2 Scan the tutorial resource | U 1:44 | U 2:16 | U 2:00 | P 5:00 (1 assist) | U ~1:47 (assisted) | 4 of 5 | 2:00 |
| T3 Explore and stay alive | U 1:50 | U 4:45 | U 4:28 | U 3:23 | U ~5:30 | 5 of 5 | 4:28 |
| T4 Interact with a body or object | U 2:00 | U 2:47 | U 3:07 | U 4:15 | U ~1:51 | 5 of 5 | 2:47 |
| T5 Find the way into the desert | U 3:12 | P 9:45 (1 assist) | U 5:07 | U 17:08 | U ~3:16 | 4 of 5 | 5:07 |
| T6 Try to complete the mission survey | U 1:50 | U 5:25 | U 9:00 | U (time not recorded) | U ~2:24 | 5 of 5 | 3:55 (4 times) |

Session outcome: all five reached the desert (5 of 5), and three reached the ending (P2, P3 and P5, 3 of 5).

#### Observed behaviours O1–O4

| Behaviour | Seen | Notes |
|-----------|------|-------|
| O1 Understands the need to find and scan resources | 5 of 5 | P2 and P3 said so aloud and scanned the tutorial sample; P5: "I have to find all of them" |
| O2 Uses Q scan mode and left click on their own | 4 of 5 on their own | P4 pressed Q only **after** the instruction; P5 found Q on their own, then asked the facilitator to confirm what to scan |
| O3 Approaches an object, triggers dialogue, notices it | 5 of 5 | P3: "Didn't they say no one was here?" |
| O4 Mentions oxygen or changes behaviour because it is low | 5 of 5 | P3: "I'm dying, what do I do"; P4: "O2 consume too fast"; P5: "my oxygen is still dropping" |

#### Resource discovery (G4)

Found (order found, 1st–6th) per participant, next to the Group B find rate (Figure 3, in the Group B results below). Group A numbers are assisted.

| Resource | P1 | P2 | P3 | P4 | P5 (assisted) | Group A found | Group B found | Both groups |
|----------|----|----|----|----|---------------|---------------|---------------|-------------|
| R1 Ancient tech fragment | Y (1) | Y (1) | Y (1) | Y (1) | Y (2) | 5 of 5 | 2 of 5 | 7 of 10 |
| R2 Alien flora sample | **N** | Y (2, 1 assist) | Y (2, 1 assist) | **N** (1 assist) | Y (1) | **3 of 5** | 2 of 5 | 5 of 10 |
| R3 Mineral deposit | Y (3) | Y (4) | Y (3) | Y (4) | Y (4) | 5 of 5 | 3 of 5 | 8 of 10 |
| R4 Fossils | Y (4) | Y (6) | Y (5) | Y (2) | Y (3) | 5 of 5 | 3 of 5 | 8 of 10 |
| R5 Energy generator | Y (2) | Y (3) | Y (4) | Y (3) | Y (5) | 5 of 5 | 2 of 5 | 7 of 10 |
| R6 Collectable environmental data | Y (5, 2 assists: standard + direct hint) | Y (5) | Y (6) | **N** | Y (6) | 4 of 5 | 2 of 5 | 6 of 10 |

R2 (Alien flora sample) is the weakest resource in **both** groups. P1 entered the desert before reaching it and could not
go back. P4 knew where it was (inside the toxic fog) and received an assist, but could not scan it.

#### Oxygen deaths

| Participant | Forest | Desert | Total |
|-------------|--------|--------|-------|
| P1 | 1 | 10 | 11 |
| P2 | 3 | 2 | 5 |
| P3 | 6 | 5 | 11 |
| P4 | 16 | 5 | 21 |
| P5 | Not recorded | Not recorded | 1 |
| **Mean** | **6.5** (n = 4) | **5.5** (n = 4) | **9.8** (n = 5) |
| **Median** | 4.5 (n = 4) | 5 (n = 4) | 11 (n = 5) |

#### Stuck points

| Participant | Level and cell        | Time | Looking for | What happened | Assist |
|-------------|-----------------------|------|-------------|---------------|--------|
| P2 | Forest B3             | 4:25 | Next resource | Could not find the cave; did not realise there is a second map | Y |
| P2 | Desert A2–A3          | 12:00 | Fossil | Could not easily locate the fossil | N |
| P3 | Transition A2         | 6:20 | Exploring | Went to the second map before any scan; the facilitator told P3 to restart the game | Y |
| P3 | Desert B2             | 12:30 | Fossil | Found the fossil but could not scan it | N |
| P4 | Forest G1, G2, H1, H2 | 1:51 – 5:01 | Wandering | Beginner tutorial not noticed | Y |
| P4 | Forest D5             | 8:22 | Alien flora sample (R2) | Knew something was in there, but the item was hard to find | Y |
| P4 | Forest H4             | 15:24 | — | Dropped out of the map; needs a physical wall | N |

* **P4** also wrote, without cells: "something inside the toxic fog" (11:09), "thought O2 tank is things to scan" (12:59) and
"can't find the things inside the fog" (14:00).
* **P1** has no stuck-point rows, but walked around the desert "for a long, long
time" (interviewer note). 
* **P5** has no stuck-point rows, but asked "How do I know where should I go next?" (2:54) and was unsure about scanning the
fossil: "I have to walk really close to click, right?" (3:49).
* **No map cell had 3 or more players stuck**; the fossil area (desert A2–A3 and B2) had 2.

### Group A: Qualitative Results

#### Interview answers (core questions)

P5 was not interviewed, so this table covers P1–P4 (n = 4).

| Question | P1 | P2 | P3 | P4 |
|----------|----|----|----|----|
| How did you work out the controls? | Plays games, so used WASD, Shift and Space by habit; also looked through Settings before starting | Tutorial at the start; common keys | Tutorial panel, top-left | "Mouse problem, ignore"; did not know Space skips dialogue |
| What did the bars mean? | Asked about the UI overall, not the bars: noticed the "information" text at the bottom only halfway through the desert and wants it more eye-catching; the objectives at the top right were clear but do not say which area they are in | Left: how far I can move; right: toxic area | Left: oxygen and life | Oxygen zone and poison zone; did not notice at first, then "kept staring" |
| The time you had? | "A bit short", which they put down to not finding things; after a retry, they had to find the resources again | Pretty good | Just right | "O2 depletes too fast" |
| Was it clear where to go next? | Knew **what** to do from the objectives, but not **where** the items were | "Not quite"; add a hint on where to scan | "Nah. Path wasn't clear"; did not know what interactable items would look like | "Bad at directions" |
| Hardest resource | Fossil ("not marked clearly enough"); the item in the tornado (thought it was a stone tower, and would not expect to go inside). Did not count the Alien flora sample, as they entered the desert before looking for it | Energy generator ("not look like it") and flora ("unclear in toxic") | Environmental data | The one in the toxic fog; two left |
| The ending | Did not reach it, so was asked about the story instead: something went wrong on the way to investigate, the character crashed on a planet humans have never landed on, and now has to investigate it. Found the opening "reasonably OK" | "Abandon body and no comment" (partly right) | "Dead and replaced by a clone of me" (partly right) | Did not reach it |
| One thing to change | Make the items to scan stand out: a slight glow when looking at them in scan mode, so players can be sure what to scan | More cues on interactive items; cave more obvious and enterable only after scanning everything in the forest | Clearer map boundary (minimap, resource hints); vertical, more detailed tutorial panel | Slower oxygen depletion |

P2 also suggested: hints on the bodies about the toxic area and resource locations, background story on the bodies, and a
wider toxic area.

#### Themes (affinity grouping)

The think-aloud notes, interview answers and observation sheets were grouped into five main themes in an affinity diagram
(Figure 1). The table below lists each theme and its sticky notes.

<p align="left">
  <img src="Images/eval-affinity-group-a.webp" width="900" alt="Affinity diagram in FigJam with five main themes and a group of other themes, each with its sticky notes"><br>
  <em>Figure 1: Affinity diagram of the main qualitative themes (Group A, n = 5)</em>
</p>

| Theme | Participants | Summary | Sticky notes |
|-------|--------------|---------|--------------|
| **Unclear what can be scanned** | 5 of 5 | Players cannot tell scannable objects from non-scannable ones | P3: Found the fossil but could not scan it<br>P1: "I basically had no way of knowing what could be scanned"<br>P4: "Can I scan this?"<br>P1: "not marked clearly enough"<br>P5: "I have to walk really close to click, right?"<br>Stuck points at desert A2–A3 and B2 trying to find where the fossil is<br>Fossils are hard to recognise<br>2 did not scan it, 4 needed help to find or scan the Alien Flora sample<br>P4 spent time "inside the toxic fog" but cannot collect Alien Flora sample |
| **The cave: entered too early or not found** | 3 of 5 | The one-way cave gives no advance warning, and one player could not find it | P1 entered the desert by accident and could not collect R2<br>P3 entered the second map before any scan and was told to restart the game<br>P2 did not notice the cave (assist)<br>P1's recording shows they read "There is no way back" only while crossing |
| **Does not know where to go next** | 5 of 5 | All five participants lacked a clear sense of direction | P1: Assumed all six objectives were in the desert; the checklist does not say which area<br>P3 noticed the checklist covers both maps<br>P1: "Knew what to do, but not where"<br>P4 wandering for about 3 minutes<br>P5: "How do I know where should I go next?"<br>P5: "How do I know, like, if there's any remaining forest samples" |
| **Tutorial and info panel go unnoticed** | 3 of 5 | Tutorial prompts and the info panel were overlooked | P4: "sometimes I didn't notice the oxygen had run out, and then I died"<br>P1 saw the bottom "information" text only halfway through the desert<br>P4 missed the beginner tutorial and Space-to-skip<br>P3 wants a more detailed tutorial |
| **Map boundary** | 2 of 5 | The boundary is not obvious | P4: Actually fell out of the map<br>P3: Asked for a clearer boundary |

**Other themes:**

- P1, P3: Did not see the tornado as something to enter (P1 thought it was a stone tower)
- P4: Oxygen drains too fast
- P4: Mouse look and screen transitions do not feel smooth

### Group A: Success Criteria Results

| Goal | Metric | Target | Result | Outcome |
|------|--------|--------|--------|---------|
| G1 | Scan the first resource in the tutorial within 2 minutes without an assist | ≥ 4 of 5 | 2 of 5 (P1 at 1:44, P3 at exactly 2:00) | **Not met** |
| G3 | Oxygen deaths per player, forest | ≤ 2 | Mean 6.5, n = 4 (1 of 4 within target; P5 not recorded) | **Not met** |
| G3 | Oxygen deaths per player, desert | ≤ 3 | Mean 5.5, n = 4 (1 of 4 within target; P5 not recorded) | **Not met** |
| G4 | Players who found each of R1, R3, R4, R5 | ≥ 4 of 5 | 5 of 5 each | **Met** |
| G4 | Players who found R6 | ≥ 4 of 5 | 4 of 5 | **Met** |
| G4 | Players who found R2 | ≥ 4 of 5 | 3 of 5 | **Not met** |
| G5 | Players who correctly describe the ending | ≥ 3 of 5 | 0 of 5 fully; 2 of 5 partly (P2, P3); P5 not interviewed | **Not met** |
| G1, G2 | Observed behaviours O1–O4 | (no target) | 5 of 5 for O1, O3, O4; 4 of 5 for O2 on their own | Informative |

For G5, the ending has two main points:

1. The player was drawn into the mission by false promises. They were only ever expendable, and the promised reward was never going to be given.
2. The player is executed once the mission is complete.

P2's answer matches part of the first point (being abandoned), and P3's matches the second (being killed). Neither mentioned the
false promises. P5 reached the ending but was not interviewed.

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
| Completion codes | **5 of 5 start with T** (did not finish within 15 minutes) |
| Reached the desert (C14) | 3 of 5 |
| Saw the ending (C15) | **0 of 5** |
| Game build played |Commit 8aa1769|

**Data issues.** All Group B answers are self-reported, and these points are handled as follows.

- Participants 1 and 5 gave a difficulty rating for resources they said they had **not** found. These values are
  **excluded** from the "difficulty once found" figures.
- Participant 3 did not reach the desert, but reported finding the Mineral deposit and Fossils, which are only in the
  desert. These two resources are therefore counted as **not found** for this participant, and their difficulty ratings
  are excluded. The rest of this response is kept, but it has **low reliability**, as it was submitted more than a day
  after playing.
- No participant saw the ending, so the ending-comprehension criterion (G5) cannot be assessed from this group.

With n = 5, all results below are given as counts (for example "2 of 5") and medians. They show direction, not
statistical significance.

### Group B: Results

#### Player experience (miniPXI)

Mean score of each construct, scale −3 to +3. Constructs marked * have a success target of ≥ +1.

<p align="left">
  <img src="Images/eval-minipxi.svg" width="720" alt="Bar chart of the mean miniPXI score for each of the 11 constructs"><br>
  <em>Figure 2: miniPXI construct means (Group B, n = 5)</em>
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
  <em>Figure 3: Resource find rate (Group B, n = 5)</em>
</p>

| Resource | Found | Difficulty once found (1–5, median) | Find-rate target (≥ 4 of 5) | Difficulty target (≤ 3) |
|----------|-------|-------------------------------------|-----------------------------|-------------------------|
| R1 Ancient tech fragment | **2 of 5** | 3.5 (n = 2) | Not met | Not met |
| R2 Alien flora sample | **2 of 5** | 1.5 (n = 2) | Not met | Met |
| R3 Mineral deposit | 3 of 5 | 3 (n = 3) | Not met | Met |
| R4 Fossils | 3 of 5 | 2 (n = 3) | Not met | Met |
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

### Group B: Success Criteria Results

| Goal | Metric | Target | Result | Outcome |
|------|--------|--------|--------|---------|
| G1 | Ease of Control (miniPXI) | ≥ +1 | +1.6 | **Met** |
| G1 | Median of C1–C3 | ≥ 4 / 5 | 5, 5, 5 | **Met** |
| G2 | Clarity of Goals (miniPXI) | ≥ +1 | +0.8 | Not met |
| G2 | Progress Feedback (miniPXI) | ≥ +1 | +0.6 | Not met |
| G2 | Median of C4–C6 | ≥ 4 / 5 | 5, 5, 4 | **Met** |
| G3 | Challenge (miniPXI) | ≥ +1 | +0.8 | Not met |
| G3 | Oxygen deaths per player (Group A, forest / desert) | ≤ 2 / ≤ 3 | Group A: mean 6.5 (forest), 5.5 (desert); Group B self-report: 4 of 5 reported 4 or more | **Not met** |
| G4 | Players who found each of R1–R6 | ≥ 4 of 5 | R3, R4: 3 of 5; R1, R2, R5, R6: 2 of 5 | **Not met** for 6 of 6 |
| G4 | Median difficulty once found, per resource | ≤ 3 | R1 and R6: 3.5; others ≤ 3 | Not met for 2 of 6 |
| G5 | Curiosity (miniPXI) | ≥ +1 | +1.4 | **Met** |
| G5 | Immersion (miniPXI) | ≥ +1 | +0.8 | Not met |
| G5 | Players who correctly describe the ending | ≥ 3 of 5 | 0 of 5 saw the ending | **No data** |

### Group B: Issues Found

Severity follows the plan: a resource found by **2 or fewer of 5** participants is **Critical**. Other issues that rely on
what players said are capped at **Major**.

| ID | Issue | Goal | Evidence | Frequency | Severity |
|----|-------|------|----------|-----------|----------|
| I1 | Four of six required resources (R1, R2, R5, R6) were found by only 2 of 5 | G4 | Find rate (Figure 3) | 3 of 5 missed each | **Critical** |
| I2 | The Alien flora sample blocks the ending: both participants who found the other five did not find it and did not see the ending | G4, G5 | D2a, C15, D7 | 2 of 5 | **Critical** |
| I3 | Repeated oxygen deaths and restarts | G3 | C13, D9, D10 | 4 of 5 reported 4 or more deaths | Major |
| I4 | Players do not know where to go next | G4 | C9 median 2, comments | 4 of 5 rated C9 ≤ 2 | Major |
| I5 | Goals and progress feedback are only weakly clear | G2 | Clarity of Goals +0.8, Progress Feedback +0.6 | Below target | Major |
| I6 | Challenge felt uneven: ratings from −2 to +3 | G3 | Challenge (miniPXI) | Spread of answers | Major |
| I7 | A participant asked for a pause | G1 | D10 | 1 of 5 | Minor |
| I8 | Camera felt too close and map edges are obvious | G5 | D10 | 1 of 5 | Minor |

### Combined Issue Log (Group A and Group B)

Severity follows the plan: **observed** behaviour can support Critical; **self-reported** data is capped at Major unless it
backs a missed quantitative target. The team confirms severity in the analysis meeting.

| ID | Issue | Goals | Group A | Group B | Evidence | Severity |
|----|-------|-------|---------|---------|----------|----------|
| C1 | The cave to the desert: an early one-way entry makes R2 unreachable or forces a restart, and one player could not find it | G4 | 3 of 5 (2 too early, 1 not found) | 2 of 5 did not reach the desert (reason not recorded) | Observed | **Critical** |
| C2 | Players cannot tell what is scannable (no feedback in scan mode) | G1, G4 | 5 of 5 | 1 of 5 ("scanning randomly"); C10 median 3 | Observed | **Critical** |
| C3 | The Alien flora sample (toxic fog) is not found: 2 of 5 did not scan it, 4 of 5 needed help | G4, G5 | 3 of 5 found | 2 of 5 found | Observed, missed target | **Critical** (Group B rule) |
| C4 | R1, R5 and R6 were found by only 2 of 5 unassisted in Group B, and the tornado is not recognised as enterable | G4 | R6 found 4 of 5 (assisted) | R1, R5, R6: 2 of 5 | Missed target | **Critical** (Group B rule) |
| C5 | Players do not know where to go next | G4 | 5 of 5 | C9 median 2; 4 of 5 rated ≤ 2 | Self-reported | Major |
| C6 | Oxygen runs out too quickly and players die repeatedly | G3 | Mean 9.8 deaths; 1 of 4 interviewed says too fast | 4 of 5 reported 4 or more deaths | Observed deaths, self-report | Major |
| C7 | Tutorial and information panels are not noticed; goals and progress feedback are only weakly clear | G1, G2 | 3 of 5 | Clarity of Goals +0.8, Progress Feedback +0.6 | Observed and self-reported | Major |
| C8 | The map boundary is unclear and a player fell out of the map | G5 | 2 of 5 | — | Observed (P4) and self-reported | Major |
| C9 | The fossil is hard to identify | G4 | 4 of 5, two stuck points | R4 found 3 of 5 | Observed | Major |
| C10 | The checklist does not say which area each resource is in | G2, G4 | 2 of 5 (P1, linked to C1; P5) | — | Self-reported | Major |
| C11 | Challenge felt uneven | G3 | — | Challenge +0.8, range −2 to +3 | Self-reported | Major |
| C12 | The low oxygen warning is easy to miss | G2 | 1 of 5 | — | Self-reported | Minor |
| C13 | Mouse look and screen transitions feel choppy | G1 | 1 of 5 | — | Self-reported | Minor |
| C14 | Pause is not available or not found; Space to skip dialogue is not discoverable | G1 | 1 of 5 (Space) | 1 of 5 (pause) | Self-reported | Minor |
| C15 | Camera felt too close and map edges look obvious | G5 | — | 1 of 5 | Self-reported | Minor |

### How the Results Improved the Game

Combining both groups, these are the main areas the results pointed to, with Critical issues first. The last column shows
what we changed in the finished game, and what we chose to keep.

| What the results showed | Why | Group A | Group B | Issues | What we did |
|-------------------------|-----|---------|---------|--------|-------------|
| **Players could not tell what can be scanned.** | Players often could not tell whether an object could be scanned, so they scanned at random. | 5 of 5 | Recognising resources: median 3 of 5; 1 of 5 "scanning randomly" | C2, C9 | **Changed.** Resources now stand out with a reveal effect in scan mode and change appearance once scanned. A new resource book shows a picture and description of each one. |
| **The Alien flora sample was hard to find and scan.** | It is the most-missed resource across both groups, and missing it stops players reaching the ending. | 3 of 5 scanned it; 4 of 5 needed help | 2 of 5 found it | C3 | **Changed.** It now has the same reveal effect, and the resource book shows players what it looks like. |
| **Players could leave the forest too early, and some could not find the cave.** | The way back is closed, so any forest resource left behind could no longer be collected. Some players entered too early, while another could not find the way in. | 2 of 5 too early; 1 of 5 not found | 2 of 5 did not reach the desert (reason not recorded) | C1 | **Partly changed.** Players are now stopped with a warning if forest resources are still missing. We kept the cave as it is: only 1 of 5 observed players could not find it, and Group B's answers do not show whether the cave was the reason. |
| **Players did not see the tornado as somewhere to go, and other resources were hard to notice.** | Players took the tornado for something else or thought they could not enter it. Three resources were found by only 2 of 5 in Group B. | Tornado: 2 of 5 | R1, R5, R6: 2 of 5 each | C4 | **Changed.** In the tested builds, the tornado and Environmental Data were available from the start. They now appear only after the other five resources are found, as originally designed. Dialogue introduces the moment, the tornado grows, the view turns towards it, and the data rises with a blue glow. |
| **Players lacked a clear sense of where to go next.** | Players usually knew what to do but not where to do it. The objectives do not say which area they belong to, and the tutorial and on-screen information were easy to miss. | 5 of 5 unclear; 3 of 5 missed information | Knowing where to go: median 2 of 5 | C5, C7, C10 | **Changed.** Tutorial prompts now stay on screen until the player does what they ask, and they point to the resource book and scanning goggles. The book does not give exact locations, but its pictures show what to look for, and some descriptions hint at where or how to find a resource. Players also cannot enter the desert until the forest resources are collected, so they know to finish the forest first. |
| **Running out of oxygen felt too punishing, and the warning was easy to miss.** | Players died often and disliked having to start their search again. One player sometimes did not notice their oxygen had run out. | Mean 9.8 deaths per player; 1 of 5 missed the warning | 4 of 5 ran out 4 or more times | C6, C12 | **Changed.** Oxygen now drains more slowly, while toxicity stays the same. After dying, players now return to where they last scanned a resource and keep what they have scanned, so they no longer have to search again. When oxygen is low, the view now blurs, and fast breathing plays when it is nearly gone. |
| **The edge of the map was unclear.** | One player fell out of the map, and another asked for a clearer boundary. | 2 of 5 | — | C8 | **Changed.** The desert is larger with a softer edge, and a player who falls out of the map now dies and restarts from the normal death flow. |
| **The view and controls did not suit every player.** | One player felt the camera was too close, one found mouse look and screen transitions choppy, one asked for a pause, and one did not find how to skip dialogue. | Mouse and transitions: 1 of 5; skipping dialogue: 1 of 5 | Camera: 1 of 5; pause: 1 of 5 | C13, C14, C15 | **Changed.** The default view is now wider, and players can adjust their field of view and mouse sensitivity in the settings. The pause menu, opened with Esc, was also rebuilt. |
| **Players read the ending in different ways.** | No one gave the full meaning of the ending. Three players reached it; the two who were interviewed each described a different part of what happened. | 0 of 5 fully; 2 of 5 partly; P5 not interviewed | 0 of 5 saw it | G5 | **Not changed.** We see this as different readings of the story rather than a problem to fix. |




## Shaders and Special Effects

### 1. Gradient Fog Shader

**Shader source:** [GradientFog.shader](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Shaders/GradientFog.shader)

**What the shader does**

Our gradient fog shader sets the visual mood of each region. A layer of drifting haze, made from scrolling noise, gives the forest the feel of misty rain and the desert the feel of a dust storm. The fog itself uses the camera's depth texture to fade distant scenery into colours from a gradient ramp, so distance reads as a change in colour and the scene gains a sense of depth. A soft, warm glow towards the sun adds to the atmosphere. All of this runs as a full-screen post-process over the rendered scene.

**How it is used in our game**

The shader is attached through a camera component in both [scene_forest.unity](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Scenes/scene_forest.unity) and [scene_desert.unity](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Scenes/scene_desert.unity). Its settings are saved separately in each scene, so no script switches them during gameplay. The forest uses a blue ramp with slow, pale cyan haze, while the desert uses a purple-to-sand ramp with faster orange haze and a stronger sun glow.

This shift in colour marks the player's progress from a cool alien forest to a warmer, harsher desert, and reinforces the sense of isolation as they explore.

**Gameplay GIFs**

<table>
  <tr>
    <td><img src="Images/shader-forest-fog.gif" alt="Gradient fog in forest"><br><sub>Forest: cool distance fog softens the trees and scenery in the background.</sub></td>
    <td><img src="Images/shader-desert-fog.gif" alt="Warm fog and dust in desert"><br><sub>Desert: warm haze creates a dusty atmosphere and separates nearby rocks from distant landmarks.</sub></td>
  </tr>
</table>

**Setup and script-controlled parameters**

[GradientFog.cs](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Scripts/Renderings/GradientFog.cs) must be attached to the rendering camera, with the shader, fog ramp and noise texture assigned. A full-screen effect has no mesh to hold a saved material, so the script creates the material itself. Each frame, `OnRenderImage()` sends the parameters to the shader and applies it with `Graphics.Blit`. The parameters are updated every frame because the frustum rays depend on where the camera is looking. This approach relies on Unity's Built-in Render Pipeline.

Both scenes also attach [EnableDepthTexture.cs](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Scripts/Renderings/EnableDepthTexture.cs) to the same camera. It is a separate script because the water, ground mist and spore fog shaders need the camera's depth texture too.

The atmospheric layer uses the `_Rain*` uniforms in both scenes, including for the desert dust.

| Uniforms | Purpose and how they are supplied |
| --- | --- |
| `_MainTex`, `_CameraDepthTexture` | Camera image from `Graphics.Blit`, and the depth texture enabled by `EnableDepthTexture`. |
| `_FogRamp` | Colour-and-alpha ramp assigned on the camera component. |
| `_FogStart`, `_FogEnd` | Depth range used to map the ramp, kept at least 0.01 apart by the script. |
| `_FogDensity` | Computed as `2.15 / interval`, so fog coverage reaches about 99% at the fog end. |
| `_FogIntensity`, `_SkyFog` | Overall fog strength and a multiplier for the sky. |
| `_RainNoise`, `_RainColor` | Texture and tint of the atmospheric layer. |
| `_RainScale`, `_RainSpeed`, `_RainStrength`, `_RainDistance` | Noise size, scrolling speed, strength and the depth at which the layer reaches full strength. |
| `_FrustumRays` | World-space rays through the screen corners, recalculated so the sun glow follows the camera's view. |
| `_SunDir`, `_SunColor`, `_SunStrength`, `_SunPower` | Direction to the sun, glow colour, strength and concentration. The script uses `RenderSettings.sun` if no light is assigned. |

The saved scene settings illustrate how one shader produces two different environments:

| Setting | Forest | Desert |
| --- | --- | --- |
| Fog ramp | [DistanceFog_Forest_001.png](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Textures/Fogs/DistanceFog_Forest_001.png) | [DistanceFog_Dessert_002.png](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Textures/Fogs/DistanceFog_Dessert_002.png) |
| Fog start / end | −1.62 / 85.4 | 1.4 / 109.9 |
| Fog intensity / sky multiplier | 0.427 / 0.881 | 0.842 / 0.946 |
| Atmospheric-noise colour | Pale cyan | Orange |
| Atmospheric-noise texture | `Seamless_Noise_002.png` | `Seamless_Noise_001.png` |
| Atmospheric-noise scale | 0.05 | 0.07 |
| Atmospheric-noise speed | (0.01, 0.01) | (0.08, 0.05) |
| Atmospheric-noise strength / distance | 0.94 / 69 | 1 / 76 |
| Sun strength / power | 0.137 / 3.6 | 0.386 / 1 |

**External resources**

The fog's visual design was inspired by [Firewatch](https://www.firewatchgame.com/about/) (Campo Santo, 2016), particularly its use of coloured distance haze to create atmospheric depth.

Technical references checked for this report are Unity's [camera depth texture documentation](https://docs.unity3d.com/6000.3/Documentation/Manual/SL-CameraDepthTexture.html) and [OnRenderImage documentation](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/MonoBehaviour.OnRenderImage.html). 

### 2. Stylised Water Shader

**Shader source:** [Water.shader](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Shaders/Water.shader)

**What the shader does**

Our water shader combines depth-based colours, animated normal-map waves and stylised highlights. The depth difference between the water surface and the scene behind it controls shallow-to-deep colouring and a noise-based foam mask. Two scrolling normal-map samples create moving surface detail without displacing mesh vertices, using world-space coordinates for broad water surfaces or mesh UVs for flowing water. Thresholded specular lighting produces sharp sparkles, while a distance fade blends distant water towards the environment palette. Background sampling also supports refraction, although the current materials use opaque colour settings that hide the captured background.

**How it is used in our game**

The shader is used by five materials. Three are assigned to water meshes in the [forest scene](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Scenes/scene_forest.unity):

- [Ocean.mat](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Materials/Waters/Ocean.mat) is assigned to the `Ocean` object and uses world-space wave sampling for a broad water surface.
- [River.mat](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Materials/Waters/River.mat) is assigned to the river mesh, including `River (1)`, and enables UV-flow mode so the animated surface follows the mesh's UV layout.
- [WaterFall.mat](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Materials/Waters/WaterFall.mat) is assigned to the `Waterfall` mesh. It uses animated surface patterns to suggest flowing water.

Two are assigned to pool surfaces in the [desert scene](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Scenes/scene_desert.unity):

- [Acid.mat](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Materials/Acid.mat) is assigned to the `Plane (1)` object and the `Hazadrous region` object. It turns off the normal-map waves, refraction and sparkles, so its yellow-green look comes mainly from the depth colours.
- [Lava.mat](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Materials/Lava.mat) is assigned to the `Plane` object. It also turns off the waves, refraction and sparkles, and combines orange depth colours with a near-black foam colour that scrolls very slowly.

The ocean, river and waterfall make the forest feel less static and give the player a clear sense of its waterways, while the acid and lava pools give the desert a harsher, more hostile look. Reusing one shader with different material parameters gives each surface its own colour and motion without needing a separate shader for each.

**Gameplay GIFs**

<table>
  <tr>
    <td><img src="Images/shader-water.gif" alt="Animated water surface during gameplay"><br><sub>Ocean</sub></td>
    <td><img src="Images/shader-waterfall.gif" alt="Waterfall surface animation during gameplay"><br><sub>Waterfall</sub></td>
  </tr>
  <tr>
    <td><img src="Images/shader_acid.gif" alt="Acid pool during gameplay"><br><sub>Acid</sub></td>
    <td><img src="Images/shader_lava.gif" alt="Lava pool during gameplay"><br><sub>Lava</sub></td>
  </tr>
</table>

**Setup and material parameters**

Each surface needs a material using `Custom/Water`, with a seamless foam-noise texture and a normal map set to repeat so they can scroll. The camera must also generate a depth texture through [EnableDepthTexture.cs](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Scripts/Renderings/EnableDepthTexture.cs), which the depth colours and foam rely on.

| Parameters | Purpose |
| --- | --- |
| `_ShallowColor`, `_DeepColor`, `_Density` | Depth colour gradient and how quickly it changes. |
| `_FarColor`, `_FadeStart`, `_FadeEnd` | Colour and range of the distance fade. |
| `_FoamNoise`, `_FoamSpeed` | Foam pattern and scrolling speed. |
| `_FoamColor`, `_FoamDistance`, `_FoamCutoff` | Foam colour, depth range and noise threshold. |
| `_NormalMap`, `_NormalStrength` | Surface detail and its strength. |
| `_NormalScale`, `_NormalSpeed` | World-space wave scale and scrolling speeds, used when UV flow is off. |
| `_UseUVFlow`, `_FlowTiling`, `_FlowSpeed` | Switch to mesh-UV flow, with its tiling and speed. |
| `_SparkleColor`, `_Shininess`, `_SparkleCutoff` | Sparkle colour, size and threshold. |
| `_RefractionStrength` | Strength of the background offset, visible only where the colour alpha is below 1. |

The saved materials use these values:

| Setting | Ocean | River | Waterfall | Acid | Lava |
| --- | --- | --- | --- | --- | --- |
| UV-flow mode | Off | On | On | Off | Off |
| Normal strength | 2 | 0.57 | 0.37 | 0 | 0 |
| Flow tiling | Not used | (1, 4) | (1, 0) | Not used | Not used |
| Flow speed | Not used | 0.66 | 1 | Not used | Not used |
| Foam scroll speed | (0, 0.001) | (0, 0.05) | (0, 0.5) | (0.03, 0.02) | (0.001, 0.002) |
| Depth density | 0.35 | 0.27 | 0 | 3.74 | 5 |
| Foam distance / cutoff | 0.83 / 0.657 | 0.9 / 0.575 | 1.74 / 0.555 | 0.01 / 1 | 0.01 / 0.573 |
| Refraction strength | 0.0652 | 0.013 | 0.0289 | 0 | 0 |
| Shininess / sparkle cutoff | 15 / 0.161 | 84 / 0.478 | 41 / 0.744 | 1 / 1 | 1 / 1 |

The river mesh's V coordinate must run along the direction of flow, there is no C# script changes the material settings during gameplay.



**External resources**

Technical references checked for this report are Unity's [GrabPass documentation](https://docs.unity3d.com/6000.3/Documentation/Manual/SL-GrabPass.html), which describes capturing the rendered background for subsequent sampling, and its [camera depth texture documentation](https://docs.unity3d.com/6000.3/Documentation/Manual/SL-CameraDepthTexture.html).

### 3. Particle System: Toxic Spore Fog

**Prefab source:** [Forest Spore Fog.prefab](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Prefabs/SporeFogs/Forest%20Spore%20Fog.prefab)

**What the particle system does**

The Toxic Spore Fog prefab is used in both the forest and desert to make toxic areas visible to the player. Three overlapping particle systems (`Dense clouds`, `Drifting edges` and `Glowing spores`) combine to create a continuous patch of drifting fog with occasional glowing spores. This gives players a visual warning before they enter the area. The particles provide the visual effect, while a separate hazard trigger, [HazardousArea.cs](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Scripts/GameManagers/HazardousArea.cs), handles oxygen consumption and toxicity.

**Gameplay GIFs**

<table>
  <tr>
    <td><img src="Images/toxic-fog-forest.gif" alt="Forest toxic in gameplay"><br><sub>Forest: magenta toxic fog</sub></td>
    <td><img src="Images/toxic-fog-desert.gif" alt="Desert toxic in gameplay"><br><sub>Desert: yellow-green toxic fog</sub></td>
  </tr>
</table>

**Particle attributes**

| Attribute | Setting in the prefab | Purpose                                                  |
| --- | --- |----------------------------------------------------------|
| Start speed | 0 | The fog stays over the hazard instead of flowing away.   |
| Noise | Strength 0.22 (clouds), 0.12 (spores) | Adds gentle, irregular drift with no clear direction.    |
| Start lifetime | 6.3–11 s (clouds), 4.9–7 s (spores) | Particles overlap, so coverage stays continuous.         |
| Start size | 1.82–4.78 (clouds), 0.05–0.10 (spores) | Large clouds form the body, and small spores add detail. |
| Emission rate | 30.8 and 11 (clouds), 8.8 (spores) | Clouds look dense, while spores stay occasional.         |
| Prewarm | On | The fog is already visible when the scene starts.        |
| Alpha over lifetime | Fades in over the first 18%, fades out at the end | Particles do not pop in or out.                          |
| Size over lifetime | 0.65× to 1.15× | Each cloud slowly expands as it drifts.                  |
| Start colour | Random between two tones (clouds)| The fog stands out from its surroundings.                |

The [SporeFog script](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Scripts/SporeFogs/SporeFog.cs) allows the radius, height, density and boundary softness to be adjusted for each location. The desert fog covers a wider area and uses a higher density than the smaller forest fog areas. It also uses yellow-green colours instead of the prefab's magenta.

Particles spawn inside a box, and the [SporeCloud shader](https://github.com/feit-comp30019/2026s2-project-2-kings/blob/main/Assets/_Shared/Shaders/SporeCloud.shader) clips and fades them at the edge, so the patch reads as a loose, rounded cloud.

**Randomness**

Each particle picks a random lifetime, size and rotation between two set values, and spawns at a random position inside a box. Cloud particles also pick a random colour between two tones and spin at a random speed, and the Noise module makes all movement irregular. Fixed random seeds keep the pattern the same between runs.

## Summary of Contributions

| Team Member | Game Development | Evaluation and Report |
| --- | --- | --- |
| Jia-Ying Lee | Much of the game implementation and later changes, and most of the shaders. | Ran 1 Group A and 2 Group B sessions. Wrote the evaluation plan and report. |
| Junlin Yang | Game flow, including the forest-to-desert transition and tutorial oxygen zone. | Facilitated and recorded 2 Group A sessions, and ran 2 Group B sessions. Wrote the evaluation plan and report. |
| Chenqian Zhao | UI content, the particle systems (toxic spore fog and energy generator), dialogue, and settings and audio. | Ran 1 Group A and 1 Group B session. |
| Joey Sun | Walking head bob and configurable player controls. | Ran 1 Group A session. |

## References and External Resources

- Campo Santo. (2016). *Firewatch* [Video game]. [Official website](https://www.firewatchgame.com/about/). Visual reference for the gradient fog design, particularly coloured distance haze and atmospheric depth.
- Haider, A., Harteveld, C., Johnson, D., Birk, M. V., Mandryk, R. L., Seif El-Nasr, M., Nacke, L. E., Gerling, K., &
  Vanden Abeele, V. (2022). miniPXI: Development and validation of an eleven-item measure of the Player Experience
  Inventory. *Proceedings of the ACM on Human-Computer Interaction*, 6(CHI PLAY), Article 244, 1–26.
  https://doi.org/10.1145/3549507
- Nielsen, J., & Landauer, T. K. (1993). A mathematical model of the finding of usability problems. In *Proceedings of the INTERACT ’93 and CHI ’93     conference on human factors in computing systems* (pp. 206–213). Association for Computing Machinery. https://doi.org/10.1145/169059.169166
- Nielsen, J. (2000, March 18). *Why you only need to test with 5 users*. Nielsen Norman Group. https://www.nngroup.com/articles/why-you-only-need-     to-test-with-5-users/
