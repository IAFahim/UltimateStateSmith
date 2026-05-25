# StateSmith + PlantUML Tutorial

## A Complete Guide to Code Generation from State Machine Diagrams

> Learn how to generate production-ready C# code from PlantUML diagrams using StateSmith.

---

## Table of Contents

1. [Introduction](#introduction)
2. [Why PlantUML + StateSmith?](#why-plantuml--statesmith)
3. [Quick Start](#quick-start)
4. [Project Structure](#project-structure)
5. [Core Features](#core-features)
   - [Hierarchy](#1-hierarchy)
   - [History Vertices](#2-history-vertices)
   - [Transitions](#3-transitions)
   - [Guards](#4-guards)
   - [Behaviors (enter/exit/do)](#5-behaviors-enterexitdo)
   - [Self-Transitions](#6-self-transitions)
   - [Notes](#7-notes)
   - [TriggerMap](#8-triggermap)
   - [DefaultFuncExpTemplate](#9-defaultfuncexptemplate)
   - [ClassCode](#10-classcode)
6. [Configuration Reference](#configuration-reference)
7. [Tips & Gotchas](#tips--gotchas)
8. [Regeneration Workflow](#regeneration-workflow)
9. [Example Projects](#example-projects)

---

## Introduction

**StateSmith** is a code generator that transforms state machine diagrams into readable, maintainable code. It supports multiple diagram formats and multiple programming languages (C, C++, C#, Java, Python).

**This tutorial** focuses on:
- **PlantUML** as the diagram format (human-readable, text-based)
- **C#** as the target language
- **Full feature showcase** using the UltimateStateSmith example

---

## Why PlantUML + StateSmith?

### Advantages

| Aspect | PlantUML + StateSmith |
|--------|----------------------|
| **Visual** | Text-based but renders to PNG/SVG |
| **Version Control** | Diff-friendly diagram files |
| **No Lock-in** | Open source, single file diagram |
| **Type Safety** | Generated C# with full IntelliSense |
| **Callbacks** | Clean API integration pattern |
| **Simulator** | Auto-generated HTML simulator |

### Comparison

```
┌─────────────────────────────────────────────────────────────┐
│                    Traditional FSM                         │
├─────────────────────────────────────────────────────────────┤
│  ❌ Enormous switch statements                              │
│  ❌ Manual state enum + transition table                    │
│  ❌ Error-prone (forgot to update switch?)                  │
│  ❌ Hard to visualize complex hierarchies                   │
└─────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────┐
│               PlantUML + StateSmith                        │
├─────────────────────────────────────────────────────────────┤
│  ✅ Diagram is the source of truth                          │
│  ✅ Regenerate code when diagram changes                    │
│  ✅ Generated code handles all transitions                  │
│  ✅ 4-level deep hierarchies supported                      │
│  ✅ Auto-generated HTML simulator                           │
└─────────────────────────────────────────────────────────────┘
```

---

## Quick Start

### 1. Clone the Examples

```bash
git clone https://github.com/IAFahim/UltimateStateSmith.git
cd UltimateStateSmith/src
```

### 2. Build and Run

```bash
dotnet build
dotnet run
```

### 3. Regenerate from Diagram

```bash
cd ../../..  # Back to StateSmith root
dotnet run --project src/StateSmith.Cli/StateSmith.Cli.csproj -f net8.0 -- \
  run --no-ask --lang CSharp examples/UltimateStateSmith/src/UltimateStateSmith.plantuml
```

---

## Project Structure

```
UltimateStateSmith/
├── src/
│   ├── UltimateStateSmith.plantuml     ← 📝 YOUR SOURCE OF TRUTH
│   ├── UltimateStateSmith.cs            ← ⚙️  AUTO-GENERATED
│   ├── UltimateStateSmith.csproj
│   ├── UltimateStateSmithApi.cs         ← 📝 YOUR MANUAL FILE
│   ├── Program.cs                       ← 📝 YOUR MANUAL FILE
│   └── UltimateStateSmith.sim.html      ← 🔍 AUTO-GENERATED SIMULATOR
└── TUTORIAL.md
```

**Key Rule**: Only the `.plantuml` file is your source of truth. The `.cs` and `.sim.html` are regenerated from it.

---

## Core Features

### 1. Hierarchy

StateSmith supports **4+ levels** of nested states.

#### PlantUML Syntax

```plantuml
state MainRegion {
  [*] --> Idle
  
  state OperationalMode {
    [*] --> ManualMode
    
    state ManualMode {
      [*] --> ManualIdle
      ManualIdle --> ManualActive : ACTIVATE
    }
  }
  
  Idle --> OperationalMode : START_WORK
}
```

#### Generated C#

```csharp
public partial class UltimateStateSmith
{
    private enum StateId { MainRegion, Idle, OperationalMode, ManualMode, ManualIdle, ManualActive }
    
    // Auto-generated state handlers for each level
    void MANUALMODE_activate() { ... }
    void MANUALIDLE_activate() { ... }
    void OPERATIONALMODE_start_work() { ... }
}
```

#### Output

```
MainRegion
├── Idle
└── OperationalMode
    └── ManualMode
        ├── ManualIdle
        └── ManualActive
```

---

### 2. History Vertices

**Shallow History [H]**: Remembers last active sub-state when re-entering.

**Deep History $HC**: Remembers entire hierarchy of last active states.

#### PlantUML Syntax

```plantuml
state OperationalMode {
  [*] --> ManualMode    ' Default entry
  [H] --> ManualMode    ' History: return to last sub-state
  
  state ManualMode { [*] --> M1; M1 --> M2 : TRANS }
  state AutoMode { [*] --> A1; A1 --> A2 : TRANS }
}

' Deep History (inside a composite state)
state AutoProcess {
  [*] --> AutoInit
  state "$HC" as hc_auto<<hc>>  ' Deep history marker
  
  state AutoInit { [*] --> Init1 }
  state AutoRun { [*] --> Run1 }
}
```

#### How It Works

1. When entering `OperationalMode` via history (`[H]`):
   - If previously in `ManualMode`, returns to `ManualMode`
   - If previously in `AutoMode`, returns to `AutoMode`

2. Deep history `$HC` works similarly but for nested hierarchies:
   - Returns to the exact sub-state at each level

#### C# Output

```csharp
public enum InternalEventId
{
    _eh,
    // ...
}

// History state tracking (auto-generated)
private StateId _operational_mode_h_store = StateId.ManualMode;
```

---

### 3. Transitions

Transitions connect states and trigger state changes.

#### Basic Transition

```plantuml
Idle --> Active : START
```

#### Transition with Guard

```plantuml
RunPhase --> RunPhase : PAUSE [can_pause]
RunPhase --> Paused : PAUSE [not can_pause]
```

#### Transition with Behavior

```plantuml
Idle --> Active : START / on_transition_callback()
```

#### Transition with Event Alias (TriggerMap)

```plantuml
' In TOML config:
TriggerMap = """
    START_WORK => START_WORK, RESUME_WORK, BEGIN
"""
```

This means any of `START_WORK`, `RESUME_WORK`, or `BEGIN` triggers the same transition.

#### C# Generated

```csharp
public enum EventId { START_WORK, RESUME_WORK, BEGIN /* ... */ }

public void DispatchEvent(EventId eventId)
{
    switch (currentState)
    {
        case StateId.Idle:
            if (eventId == EventId.START_WORK || eventId == EventId.RESUME_WORK || eventId == EventId.BEGIN)
            {
                IDLE_start_work();  // Generated handler
            }
            break;
    }
}

void IDLE_start_work()  // Auto-generated from "START_WORK" in transition
{
    _api.on_start_work_enter();  // If DefaultFuncExpTemplate is set
    Transition(StateId.Active);
}
```

---

### 4. Guards

Guards are boolean conditions that must be true for a transition to fire.

#### PlantUML Syntax

```plantuml
MonitorCheck --> SafeOp : EVALUATE [is_safe]
MonitorCheck --> AlertOp : EVALUATE [can_alert && not_safe]
MonitorCheck --> EmergencyOp : EVALUATE [emergency && not_safe]
```

#### Guard Helpers in ClassCode

Because PlantUML guards use simple names, define helper properties in `ClassCode`:

```toml
[RenderConfig.CSharp]
ClassCode = """
    public bool is_safe => _api.IsSafe;
    public bool can_alert => _api.CanAlert;
    public bool not_safe => !_api.IsSafe;
    public bool emergency => _api.Emergency;
    public bool can_pause => _api.CanPause;
    public bool can_resume => _api.CanResume;
"""
```

#### [else] Guard

```plantuml
ManualMode --> AutomatedMode : MODE_SWITCH [can_switch]
ManualMode --> MonitoringMode : MODE_SWITCH [else]
```

The `[else]` guard fires only when previous guards on the same trigger are false.

#### C# Generated

```csharp
case EventId.MODE_SWITCH:
    if (_stateId_cur == StateId.ManualMode)
    {
        if (is_safe)  // Evaluates guard helper
        {
            MANUALMODE_evaluate();
            Transition(StateId.SafeOp);
        }
        else if (can_alert && !is_safe)
        {
            MANUALMODE_evaluate();
            Transition(StateId.AlertOp);
        }
        else
        {
            // [else] implicit - fires when no other guard matched
            MANUALMODE_evaluate();
            Transition(StateId.EmergencyOp);
        }
    }
    break;
```

---

### 5. Behaviors (enter/exit/do)

Behaviors execute code on state entry, exit, or continuously while active.

#### PlantUML Syntax

```plantuml
state RunPhase {
  RunPhase: enter / on_run_enter();
  RunPhase: do / on_run_do();        ' Called every cycle
  RunPhase: exit / on_run_exit();
}
```

#### Behavior Execution Order

1. **Exit behaviors** of current state (deepest first)
2. **Transition actions** (`/ action()`)
3. **Entry behaviors** of new state (shallowest first)

#### DefaultFuncExpTemplate

Instead of writing callbacks manually for each transition, use a template:

```toml
[RenderConfig]
DefaultFuncExpTemplate = "_api.{AutoNameCopy()}"
```

This transforms:
- `enter / on_enter_callback()` → `_api.on_enter_callback()`
- `exit / cleanup()` → `_api.cleanup()`
- `/ do_work()` → `_api.do_work()`

#### C# Generated

```csharp
void Transition(StateId targetStateId)
{
    var currentHierarchy = GetCurrentHierarchy();
    
    // Exit behaviors (deepest first)
    foreach (var state in currentHierarchy.Except(GetTargetHierarchy(targetStateId)))
    {
        switch (state)
        {
            case StateId.RunPhase: _api.on_run_phase_exit(); break;
        }
    }
    
    // Enter behaviors (shallowest first)
    foreach (var state in GetTargetHierarchy(targetStateId).Except(currentHierarchy))
    {
        switch (state)
        {
            case StateId.RunPhase: _api.on_run_phase_enter(); break;
        }
    }
    
    _stateId_cur = targetStateId;
}
```

---

### 6. Self-Transitions

A transition from a state to itself (triggers exit/enter of that state).

#### PlantUML Syntax

```plantuml
RunPhase --> RunPhase : PAUSE [can_pause]
RunPhase --> RunPhase : RESUME [can_resume]
```

#### Effect

When `PAUSE` fires on `RunPhase`:
1. Exit `RunPhase` (run exit behavior)
2. Transition (self)
3. Enter `RunPhase` (run entry behavior)

This is useful for refreshing state context without leaving the state.

#### C# Generated

```csharp
void RUNPHASE_pause()
{
    // Same as any other transition, but target is same as source
    _api.on_run_phase_exit();
    Transition(StateId.RunPhase);  // Self-transition
    _api.on_run_phase_enter();
}
```

---

### 7. Notes

Notes provide documentation directly in the diagram.

#### PlantUML Syntax

```plantuml
state CriticalSection {
  [*] --> Locked
  Locked --> Unlocked : UNLOCK
  
  note right of Locked
    This state represents the
    mutual exclusion lock.
    Only one thread can enter.
  end note
  
  ' Single-line inline note
  Locked : This is a critical resource
}
```

#### C# Output

Notes appear in comments in generated code:

```csharp
/// <summary>
/// Generated from: Locked state entry behavior
/// </summary>
/// <remarks>
/// This state represents the
/// mutual exclusion lock.
/// Only one thread can enter.
/// </remarks>
private void CRITICALSECTION_LOCKED_enter()
{
    _api.on_critical_section_locked_enter();
}
```

---

### 8. TriggerMap

TriggerMap creates **event aliases** - multiple event names that trigger the same transition.

#### PlantUML Syntax

```plantuml
' In TOML config block
/'
! $CONFIG : toml
[RenderConfig]
TriggerMap = """
    START_WORK => START_WORK, RESUME_WORK, BEGIN
    SHUTDOWN => SHUTDOWN, POWER_OFF, EMERGENCY_STOP, STOP
    MODE_SWITCH => SWITCH_MODE, CHANGE_MODE, TOGGLE_MODE
"""
'/
```

#### Usage

```plantuml
Idle --> OperationalMode : START_WORK
```

Now `START_WORK`, `RESUME_WORK`, or `BEGIN` all trigger the same transition.

#### C# Generated

```csharp
public enum EventId { START_WORK, RESUME_WORK, BEGIN, SHUTDOWN, POWER_OFF, /* ... */ }

void DispatchEvent(EventId eventId)
{
    switch (currentState)
    {
        case StateId.Idle:
            if (eventId == EventId.START_WORK || 
                eventId == EventId.RESUME_WORK || 
                eventId == EventId.BEGIN)
            {
                IDLE_start_work();
            }
            break;
    }
}
```

---

### 9. DefaultFuncExpTemplate

Transforms simple action names into API calls.

#### TOML Config

```toml
[RenderConfig]
DefaultFuncExpTemplate = "_api.{AutoNameCopy()}"
```

#### PlantUML Actions

```plantuml
Idle: enter / on_idle_enter()
RunPhase: do / execute_task()
ManualMode: exit / cleanup_resources()
```

#### Transformations

| PlantUML | Transformed |
|----------|-------------|
| `on_idle_enter()` | `_api.on_idle_enter()` |
| `execute_task()` | `_api.execute_task()` |
| `cleanup_resources()` | `_api.cleanup_resources()` |

#### C# Generated

```csharp
void IDLE_enter()
{
    _api.on_idle_enter();  // Template applied
}

void RUNPHASE_do()
{
    _api.execute_task();   // Template applied
}
```

---

### 10. ClassCode

Inject custom C# code directly into the generated class.

#### TOML Config

```toml
[RenderConfig.CSharp]
ClassCode = """
    private readonly IUltimateStateSmithApi _api;
    
    public UltimateStateSmith(IUltimateStateSmithApi api)
    {
        _api = api;
    }
    
    // Guard helper properties
    public bool is_safe => _api.IsSafe;
    public bool can_pause => _api.CanPause;
"""
```

#### Generated Output

```csharp
public partial class UltimateStateSmith
{
    // INJECTED FROM ClassCode
    private readonly IUltimateStateSmithApi _api;
    
    public UltimateStateSmith(IUltimateStateSmithApi api)
    {
        _api = api;
    }
    
    public bool is_safe => _api.IsSafe;
    public bool can_pause => _api.CanPause;
    
    // AUTO-GENERATED
    void IDLE_enter()
    {
        _api.on_idle_enter();
    }
}
```

#### Common Uses

1. **Constructor** - Accept API dependency
2. **Guard helpers** - Transform API values to boolean guards
3. **Variables** - Track internal counters, timers
4. **Helper methods** - Shared logic between behaviors

---

## Configuration Reference

### Complete TOML Configuration

```toml
/'! $CONFIG : toml
[SmRunnerSettings]
transpilerId = "CSharp"
outputCodeGenTimestamp = true
outputStateSmithVersionInfo = true

[SmRunnerSettings.smDesignDescriber]
enabled = true
outputDirectory = "."
outputAncestorHandlers = true

[SmRunnerSettings.smGraphJsonExporter]
enabled = true
outputDirectory = "."
outputFileNamePostfix = ".meta.json"
beforeTransformations = false
afterTransformations = true

[SmRunnerSettings.simulation]
lowerDiagramDetail = false

[RenderConfig]
DefaultFuncExpTemplate = "_api.{AutoNameCopy()}"
TriggerMap = """
    EVENT_A => EVENT_A, ALIAS_1, ALIAS_2
    EVENT_B => EVENT_B, ALIAS_3
"""

[RenderConfig.CSharp]
Usings = """
    using System;
    using System.Collections.Generic;
"""
ClassCode = """
    // Your custom C# code here
"""
'/
```

### Settings Explained

| Setting | Type | Purpose |
|---------|------|---------|
| `transpilerId` | string | Target language (CSharp, C, etc.) |
| `outputCodeGenTimestamp` | bool | Add timestamp to generated code |
| `outputStateSmithVersionInfo` | bool | Add version comment |
| `smDesignDescriber.enabled` | bool | Generate `.md` design doc |
| `smGraphJsonExporter.enabled` | bool | Generate `.meta.json` |
| `simulation` | bool | Generate `.sim.html` |
| `DefaultFuncExpTemplate` | string | Action transformation pattern |
| `TriggerMap` | string | Event alias mappings |
| `Usings` | string | C# using statements |
| `ClassCode` | string | Custom C# class members |

---

## Tips & Gotchas

### ✅ Do This

1. **Keep diagrams simple** - Start with flat states, add hierarchy gradually
