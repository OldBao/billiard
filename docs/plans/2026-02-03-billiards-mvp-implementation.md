# Billiards 3D MVP Implementation Plan
> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Build a Unity 3D macOS MVP for billiards with Free Play, house-rule 8-ball, and trick-shot challenges.

**Architecture:** Use Unity physics with a thin tuning layer. Keep rules and scoring in pure C# classes so they are testable with Unity EditMode tests, while scene logic lives in MonoBehaviours.

**Tech Stack:** Unity 2022.3 LTS, C#, Unity Test Framework, macOS build target.

---

### Task 1: Repository + Unity Project Scaffolding

**Files:**
- Modify: `.gitignore`
- Create: `unity/Billiards3D/` (Unity project)

**Step 1: Add Unity ignores**

Add standard Unity ignore entries to `.gitignore` (keep existing lines):
```
Library/
Temp/
Obj/
Build/
Builds/
Logs/
UserSettings/
*.csproj
*.sln
```

**Step 2: Create Unity project**

Use Unity Hub to create a 3D (URP or built-in) project at `unity/Billiards3D/`.

**Step 3: Create folder structure**

Create folders in `unity/Billiards3D/Assets/`:
- `Scripts/Config`
- `Scripts/Physics`
- `Scripts/Gameplay`
- `Scripts/UI`
- `Tests/EditMode`
- `Tests/PlayMode`

**Step 4: Commit**

```bash
git add .gitignore unity/Billiards3D
git commit -m "chore: scaffold Unity project"
```

---

### Task 2: Core Config ScriptableObjects

**Files:**
- Create: `unity/Billiards3D/Assets/Scripts/Config/TableConfig.cs`
- Create: `unity/Billiards3D/Assets/Scripts/Config/PhysicsTuningConfig.cs`
- Create: `unity/Billiards3D/Assets/Scripts/Config/RulesConfig.cs`
- Test: `unity/Billiards3D/Assets/Tests/EditMode/ConfigTests.cs`

**Step 1: Write the failing test**

```csharp
using NUnit.Framework;
using UnityEngine;

public class ConfigTests
{
    [Test]
    public void TableConfig_Has_Defaults()
    {
        var cfg = ScriptableObject.CreateInstance<TableConfig>();
        Assert.Greater(cfg.BallRadius, 0f);
        Assert.Greater(cfg.TableLength, 0f);
    }
}
```

**Step 2: Run test to verify it fails**

Run:
```bash
/Applications/Unity/Hub/Editor/2022.3.xf1/Unity \
  -projectPath unity/Billiards3D \
  -runTests -testPlatform editmode -logFile -
```
Expected: FAIL with CS0246 (type or namespace `TableConfig` not found).

**Step 3: Write minimal implementation**

```csharp
using UnityEngine;

[CreateAssetMenu(menuName = "Billiards/Table Config")]
public class TableConfig : ScriptableObject
{
    public float BallRadius = 0.0285f;
    public float TableLength = 2.54f;
    public float TableWidth = 1.27f;
}
```

Repeat for `PhysicsTuningConfig` and `RulesConfig` with simple defaults.

**Step 4: Run tests to verify they pass**

Expected: PASS for `ConfigTests`.

**Step 5: Commit**

```bash
git add unity/Billiards3D/Assets/Scripts/Config \
  unity/Billiards3D/Assets/Tests/EditMode/ConfigTests.cs
git commit -m "feat: add core config ScriptableObjects"
```

---

### Task 3: Ball Registry and Pocket Sensors

**Files:**
- Create: `unity/Billiards3D/Assets/Scripts/Gameplay/Ball.cs`
- Create: `unity/Billiards3D/Assets/Scripts/Gameplay/BallRegistry.cs`
- Create: `unity/Billiards3D/Assets/Scripts/Gameplay/PocketSensor.cs`
- Test: `unity/Billiards3D/Assets/Tests/PlayMode/BallRegistryTests.cs`

**Step 1: Write the failing test**

```csharp
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class BallRegistryTests
{
    [UnityTest]
    public IEnumerator Ball_Registers_OnEnable()
    {
        var go = new GameObject("Ball");
        go.AddComponent<Ball>();
        yield return null;
        Assert.AreEqual(1, BallRegistry.Count);
    }
}
```

**Step 2: Run test to verify it fails**

Run:
```bash
/Applications/Unity/Hub/Editor/2022.3.xf1/Unity \
  -projectPath unity/Billiards3D \
  -runTests -testPlatform playmode -logFile -
```
Expected: FAIL with CS0246 (type or namespace `Ball` not found).

**Step 3: Write minimal implementation**

Create `BallRegistry` as a static list and `Ball` to register in `OnEnable` and unregister in `OnDisable`. `PocketSensor` should raise an event when a `Ball` enters its trigger.

**Step 4: Run tests to verify they pass**

Expected: PASS for `BallRegistryTests`.

**Step 5: Commit**

```bash
git add unity/Billiards3D/Assets/Scripts/Gameplay \
  unity/Billiards3D/Assets/Tests/PlayMode/BallRegistryTests.cs
git commit -m "feat: add ball registry and pocket sensors"
```

---

### Task 4: Aim Math, Shot Controller, and Power Input

**Files:**
- Create: `unity/Billiards3D/Assets/Scripts/Gameplay/AimMath.cs`
- Create: `unity/Billiards3D/Assets/Scripts/Gameplay/ShotController.cs`
- Test: `unity/Billiards3D/Assets/Tests/EditMode/AimMathTests.cs`

**Step 1: Write the failing test**

```csharp
using NUnit.Framework;
using UnityEngine;

public class AimMathTests
{
    [Test]
    public void AngleToDirection_ZeroDegrees_IsForward()
    {
        var dir = AimMath.AngleToDirection(0f);
        Assert.That(dir, Is.EqualTo(Vector3.forward).Using(Vector3ComparerWithEqualsOperator.Instance));
    }
}
```

**Step 2: Run test to verify it fails**

Expected: FAIL with CS0246 (type or namespace `AimMath` not found).

**Step 3: Write minimal implementation**

Implement `AimMath.AngleToDirection` using `Mathf.Sin/Cos`. `ShotController` reads keyboard input (A/D for aim, Left/Right for power, Space to shoot) and applies an impulse to the cue ball rigidbody.

**Step 4: Run tests to verify they pass**

Expected: PASS for `AimMathTests`.

**Step 5: Commit**

```bash
git add unity/Billiards3D/Assets/Scripts/Gameplay \
  unity/Billiards3D/Assets/Tests/EditMode/AimMathTests.cs
git commit -m "feat: add aim math and shot controller"
```

---

### Task 5: Rules Engine and Turn Flow

**Files:**
- Create: `unity/Billiards3D/Assets/Scripts/Gameplay/RulesEngine.cs`
- Create: `unity/Billiards3D/Assets/Scripts/Gameplay/TurnManager.cs`
- Test: `unity/Billiards3D/Assets/Tests/EditMode/RulesEngineTests.cs`

**Step 1: Write the failing test**

```csharp
using NUnit.Framework;

public class RulesEngineTests
{
    [Test]
    public void Scratch_Grants_HeadStringBallInHand()
    {
        var rules = new RulesEngine(new RulesConfig());
        var result = rules.EvaluateShot(new ShotReport { IsScratch = true });
        Assert.AreEqual(BallInHandMode.HeadStringOnly, result.BallInHand);
    }
}
```

**Step 2: Run test to verify it fails**

Expected: FAIL with CS0246 (type or namespace `RulesEngine` not found).

**Step 3: Write minimal implementation**

Implement `RulesEngine` as a pure class that consumes a `ShotReport` (scratch, first-contact, pocketed list) and produces a `ShotResult` (foul, ball-in-hand mode, turn-continue). `TurnManager` is a MonoBehaviour that feeds reports at end of turn.

**Step 4: Run tests to verify they pass**

Expected: PASS for `RulesEngineTests`.

**Step 5: Commit**

```bash
git add unity/Billiards3D/Assets/Scripts/Gameplay \
  unity/Billiards3D/Assets/Tests/EditMode/RulesEngineTests.cs
git commit -m "feat: add rules engine and turn flow"
```

---

### Task 6: Trick Shot Definitions and Scoring

**Files:**
- Create: `unity/Billiards3D/Assets/Scripts/Gameplay/ChallengeDefinition.cs`
- Create: `unity/Billiards3D/Assets/Scripts/Gameplay/ChallengeEvaluator.cs`
- Create: `unity/Billiards3D/Assets/Scripts/Gameplay/ScoreCalculator.cs`
- Test: `unity/Billiards3D/Assets/Tests/EditMode/ScoreCalculatorTests.cs`

**Step 1: Write the failing test**

```csharp
using NUnit.Framework;

public class ScoreCalculatorTests
{
    [Test]
    public void Score_Decreases_With_Strokes_And_Time()
    {
        var score = ScoreCalculator.Calculate(1000, 3, 20, 1, 50, 2, 100);
        Assert.AreEqual(1000 - (3 * 50) - (20 * 2) - (1 * 100), score);
    }
}
```

**Step 2: Run test to verify it fails**

Expected: FAIL with CS0246 (type or namespace `ScoreCalculator` not found).

**Step 3: Write minimal implementation**

Implement ScriptableObject data for challenge setups and a simple evaluator for objective completion. `ScoreCalculator` is a static class.

**Step 4: Run tests to verify they pass**

Expected: PASS for `ScoreCalculatorTests`.

**Step 5: Commit**

```bash
git add unity/Billiards3D/Assets/Scripts/Gameplay \
  unity/Billiards3D/Assets/Tests/EditMode/ScoreCalculatorTests.cs
git commit -m "feat: add trick shot definitions and scoring"
```

---

### Task 7: Physics Tuning Pass

**Files:**
- Create: `unity/Billiards3D/Assets/Scripts/Physics/PhysicsTuning.cs`
- Modify: `unity/Billiards3D/Assets/Scripts/Config/PhysicsTuningConfig.cs`
- Test: `unity/Billiards3D/Assets/Tests/EditMode/PhysicsTuningTests.cs`

**Step 1: Write the failing test**

```csharp
using NUnit.Framework;
using UnityEngine;

public class PhysicsTuningTests
{
    [Test]
    public void ApplyRollingFriction_ReducesSpeed()
    {
        var v = new Vector3(1f, 0f, 0f);
        var v2 = PhysicsTuning.ApplyRollingFriction(v, 0.5f, 1f);
        Assert.Less(v2.magnitude, v.magnitude);
    }
}
```

**Step 2: Run test to verify it fails**

Expected: FAIL with CS0246 (type or namespace `PhysicsTuning` not found).

**Step 3: Write minimal implementation**

Implement `PhysicsTuning.ApplyRollingFriction` and a MonoBehaviour that runs in `FixedUpdate` to apply small tuning to ball rigidbodies using config values.

**Step 4: Run tests to verify they pass**

Expected: PASS for `PhysicsTuningTests`.

**Step 5: Commit**

```bash
git add unity/Billiards3D/Assets/Scripts/Physics \
  unity/Billiards3D/Assets/Tests/EditMode/PhysicsTuningTests.cs
git commit -m "feat: add physics tuning layer"
```

---

### Task 8: Scene Assembly and UI Wiring

**Files:**
- Create: `unity/Billiards3D/Assets/Scenes/BilliardsMain.unity`
- Create: `unity/Billiards3D/Assets/Scripts/UI/HudController.cs`
- Create: `unity/Billiards3D/Assets/Scripts/UI/PowerBarView.cs`
- Create: `unity/Billiards3D/Assets/Scripts/UI/TurnBannerView.cs`
- Create: `unity/Billiards3D/Assets/Scripts/UI/FoulBannerView.cs`

**Step 1: Build the scene**

Place table, pockets (trigger colliders), rack of balls, cue ball, and UI canvas. Add scripts for ShotController, TurnManager, RulesEngine, and PhysicsTuning to appropriate GameObjects. Wire references via Inspector.

**Step 2: Smoke test**

Press Play and verify:
- Cue ball can be aimed and shot.
- Turn switches after a miss.
- Pocketed balls are detected.

**Step 3: Commit**

```bash
git add unity/Billiards3D/Assets/Scenes/BilliardsMain.unity \
  unity/Billiards3D/Assets/Scripts/UI
git commit -m "feat: assemble scene and wire UI"
```

---

### Task 9: Trick Shot Content Pass

**Files:**
- Create: `unity/Billiards3D/Assets/Challenges/` (ScriptableObject assets)
- Modify: `unity/Billiards3D/Assets/Scripts/Gameplay/ChallengeEvaluator.cs`

**Step 1: Create 20-30 challenge assets**

Author Tier 1–3 setups with objectives and par values. Link to a `ChallengeSet` asset.

**Step 2: Smoke test**

Verify each challenge loads and completes when objective is met.

**Step 3: Commit**

```bash
git add unity/Billiards3D/Assets/Challenges
git commit -m "content: add trick shot challenge sets"
```

---

### Task 10: macOS Build

**Files:**
- Modify: `unity/Billiards3D/ProjectSettings/`

**Step 1: Build**

Switch build target to macOS and create a local build.

**Step 2: Smoke test**

Launch build and verify Free Play and 8-ball modes work.

**Step 3: Commit**

```bash
git add unity/Billiards3D/ProjectSettings
git commit -m "chore: configure macOS build settings"
```

---

## Test Commands Summary
- EditMode: `Unity -projectPath unity/Billiards3D -runTests -testPlatform editmode -logFile -`
- PlayMode: `Unity -projectPath unity/Billiards3D -runTests -testPlatform playmode -logFile -`

Replace `Unity` with your Unity binary path, for example:
`/Applications/Unity/Hub/Editor/2022.3.xf1/Unity`
