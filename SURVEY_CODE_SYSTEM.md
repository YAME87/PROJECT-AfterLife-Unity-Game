# Survey Code System — Team Guide

This guide is for the team. It explains how the survey code system works, how to test it, and how to check the codes after the survey.

**Why we have it:** we want to be sure that people who answer the survey really played the game. The game gives each player a code. The player pastes the code into the survey. We check all codes later.

---

## 1. When a code is given

| Situation | Result | Code starts with |
| --- | --- | --- |
| Player finishes the mission | Player gets a code with a time stamp | `W` |
| Player plays for **15 minutes** and does not finish | Player gets a code with a time stamp and play time | `T` |
| Player quits without playing | **No code** | — |

How play time is counted:

- Only Playing, Dialogue and Ending states count.
- The pause menu and the death screen do not count.
- Retry and going back to the main menu do **not** reset the time.
- Reloading the page (WebGL) or restarting the game resets the time.

---

## 2. Code format

Example: `W-1ND2PR3-016J-E62MZK`

| Part | Length | Meaning |
| --- | --- | --- |
| `W` or `T` | 1 | Finished or timed out |
| `1ND2PR3` | 7 | UTC time stamp (base32) |
| `016J` | 4 | Seconds played (base32) |
| `E62MZK` | 6 | Signature (short HMAC-SHA256) |

- The letters `I`, `L`, `O` and `U` are not used, so codes are easy to copy.
- The checker ignores upper or lower case and spaces. It also fixes `I/L → 1`, `O → 0` and `U → V`.
---

## 3. Google Form setup

Make the first question like this:

- Type: **Short answer**, **required**
- Description: say that players get a code when they finish, or after 15 minutes of play. They can press F8 to see it again
- Response validation: **Regular expression** → **Matches**:

```
(?i)^[WT]-[0-9A-HJKMNP-TV-Z]{7}-[0-9A-HJKMNP-TV-Z]{4}-[0-9A-HJKMNP-TV-Z]{6}$
```

- Error text: `Invalid code format. Please copy the code exactly as shown in the game.`

---

## 4. Check the codes after the survey

1. Download the responses as a `.csv` file from Google Form.
2. Open PowerShell in the project folder and run:

```powershell
./Tools/verify-survey-codes.ps1 -CsvPath responses.csv -Column "Code" -OutPath checked.csv
```

To check one code:

```powershell
./Tools/verify-survey-codes.ps1 -Code "W-1ND2PR3-016J-E62MZK"
```

Output columns:

| Column | Meaning |
| --- | --- |
| `Valid` | The signature is correct |
| `Kind` | `Completed` (W) or `TimedOut` (T) |
| `IssuedUtc` | When the code was made (UTC) |
| `PlayMinutes` | Minutes played when the code was made |
| `Note` | `bad format`, `signature mismatch`, `suspiciously fast`, or `duplicate` |

Please remove these answers from the data: `Valid = False`, `duplicate`, and `suspiciously fast`. A W code is "suspiciously fast" when play time is less than `-MinCompletedMinutes` (default 3 minutes).

---