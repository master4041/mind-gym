# Mind Gym for Windows

This is a native WPF desktop prototype with six hand-authored thinking-skill tracks and four reviewed challenges per skill. Skill XP and first-attempt records are stored locally under `%LOCALAPPDATA%\MindGym`.

The app opens to a welcome screen. Its sidebar contains the six trainable skills from the mind map: Evidence Evaluation, Assumption Spotting, High-Value Questioning, Causal Reasoning, Perspective Shifting, and Confidence Calibration. Each skill has a separate progress track and four reviewed challenges. A fixed top bar stays mounted while pages, exercise reps, and local coach settings change below it. It contains progress, profile, a Local AI coach button, and an icon-only light/dark toggle; theme choice is saved on this laptop. The XP bar shows the selected skill’s total out of 40 and updates after each fresh rep. The interface borrows AXIOM's charcoal canvas, subtle teal-to-blue gradient, teal and slate accents, fine borders, and rounded panels. The six-skill sidebar collapses to numbered skill controls and remembers its state; the icon-only dark/light toggle is also saved. Exercises replace the page inside the same window.

## Run

- Launch `MindGym.exe`.
- If LM Studio is already running a local model server, Mind Gym detects loaded models automatically.
- Otherwise, in LM Studio load a model and start **Model Server**. The default address is `http://127.0.0.1:1234`.
- Use **Local AI** in the top bar to refresh/select a model or test coaching.

The coach uses LM Studio's local `/api/v1/chat` endpoint with reasoning disabled for the short prompt. Exercise scoring, XP, and levels are controlled by the reviewed exercise bank in the app. Coach replies that are long, unanchored, not a single question, or answer-revealing are rejected.

## XP and skill levels

- First completion of a fresh exercise earns 8 practice XP for attempting and recording confidence; a fully correct first attempt earns 2 additional XP.
- Replaying an exercise remains available for practice but earns no XP and does not change the mastery record.
- Level 2 requires 2 unique first attempts and at least 50% average score.
- Level 3 requires all 4 unique challenges and at least 75% average score.

These are prototype progression rules, not validated measures of cognitive ability. The app currently contains four hand-authored exercises per skill.

## Interface decisions

The skill layout follows the mind map’s principle of isolating one trainable thinking skill per rep. The local model remains an optional coach after the learner commits; reviewed exercise keys control scores and XP. The profile shows practice evidence rather than a composite “brain score.”

## Build details

`MindGym.exe` is compiled from `MindGym.cs` with the Windows .NET Framework C# compiler and WPF assemblies already present on this laptop. No package manager or internet dependency is required. To rebuild on this machine, run `build.ps1` after closing Mind Gym.
