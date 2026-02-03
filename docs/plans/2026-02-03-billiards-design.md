# Billiards 3D (macOS) Design

Date: 2026-02-03

## Summary
Build a Unity 3D billiards game for macOS with semi-realistic feel. Use Unity physics plus light tuning. Support Free Play, 8-ball house rules (APA-inspired but relaxed), and trick-shot challenges with tiered unlocks. Local hot-seat only for MVP.

## Goals
- Desktop 3D billiards on macOS.
- Semi-realistic feel, fun over strict accuracy.
- Keyboard-driven aim and power with mouse optional for fine aim.
- Fixed overhead 3D camera.
- 8-ball house rules without call shots.
- Free Play and 20-30 hand-built trick shots with scoring.
- Realistic visual style.

## Non-Goals (MVP)
- Online multiplayer.
- AI opponent.
- Full tournament-grade physics.
- Jump shots and advanced trick-shot editors.

## Selected Approach
Unity physics (PhysX) with a thin tuning layer. Unity handles rigidbodies and collision detection. PhysicsTuning adjusts friction, spin decay, restitution, and pocket behavior in FixedUpdate to reach the desired feel without a custom solver.

## Architecture
- TableConfig: table dimensions, cushion planes, pocket geometry, ball radius/mass, friction constants, tuning knobs.
- PhysicsTuning: rolling vs sliding friction, spin decay, cushion restitution, pocket funnel tweaks.
- ShotController: keyboard aim + power, plus spin offsets, then cue impulse.
- RulesEngine: house-rule 8-ball logic, head-string-only ball-in-hand after fouls, turn switching, win checks.
- GameModes: Free Play, 8-ball, Trick Shot challenges.
- UI/UX: aim assist lines, power bar, turn/foul indicators, challenge progress.

Data flow:
- Unity physics updates rigidbodies.
- PhysicsTuning runs in FixedUpdate and nudges results.
- RulesEngine consumes pocket and contact events at turn end to decide legality and next player.

## Gameplay and Rules
Modes:
- Free Play: no rules enforced.
- 8-ball house rules (APA-inspired, no call shots).
- Trick Shot challenges: 20-30 hand-built setups, tiered unlocks.

Break:
- Break from behind the head string.
- Legal break requires pocketed ball or 4 balls to cushions.
- Illegal break re-racks and re-breaks by same player.

Fouls (relaxed):
- Use APA-style fouls, but penalty is head-string-only ball-in-hand.
- Scratch gives opponent cue ball placement behind the head string.
- 8-ball pocketed on a foul is spotted and play continues.

Win:
- Clear your group, then pocket the 8-ball. No call shot required.

Turn flow:
- End a turn when all balls stop.
- If no foul and player pockets their group, they continue. Otherwise, turn switches.

## Controls, Camera, and UI
Camera:
- Fixed overhead 3D view with small configurable tilt.

Controls:
- Keyboard aim and power are primary.
- A/D rotate aim left/right.
- Power adjusted with Left/Right keys; Space confirms the shot.
- Mouse can fine-tune aim optionally.

Spin:
- 2D reticle on cue ball for English.
- I/J/K/L move the reticle; Shift for fine adjustment.

Aim assist:
- Standard assist showing cue ball line and first object ball line.
- Toggleable in settings.

UI and scoring:
- Turn banner, foul indicator, pocketed ball tracker.
- Trick shots scored by strokes, time, and fouls.

## Trick Shot System
Challenges:
- Each setup defines ball positions, cue ball position, objectives, par, and optional time goal.
- Objectives include: sink target, sink all, bank target, combo, avoid scratch.
- Tiered unlocks by completing the current tier.

Scoring:
- Score = Base - (strokes * S) - (seconds * T) - (fouls * F).
- Constants stored in config assets for tuning.

## Data and Persistence
- ScriptableObjects: TableConfig, PhysicsTuning, RulesConfig, ChallengeSet, RackPreset.
- Settings stored as JSON in Application.persistentDataPath.
- Progress per profile: completed tiers, best scores, last unlocked tier.

## Error Handling
- Clamp NaN or infinite velocities and angles.
- Resolve overlaps with small separation impulse.
- If cue ball placed illegally, snap to nearest legal point and show a hint.

## Testing
Physics micro-tests (deterministic):
- Straight-line stop distance.
- Cushion reflection angle.
- Ball-ball energy loss.
- Spin decay.

Rules tests:
- Break legality.
- Foul detection.
- Ball-in-hand placement constraints.
- Win conditions and turn switching.

Challenge tests:
- Objective completion for each objective type.

## Risks and Mitigations
- Frame-rate variance: use fixed timestep and interpolation.
- Over-tuning: keep tuning knobs minimal and compare to baseline PhysX.
- Trick-shot difficulty: provide clear objectives and gentle guidance.
