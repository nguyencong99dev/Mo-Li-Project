# Sync Turn Order on Monster Switch Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Keep the active monster in `TurnOrder` synchronized with the monster selected during a switch.

**Architecture:** `SwitchCommand` replaces the outgoing actor's existing list entry before changing `Context.Actor`. This preserves that side's turn-order position and leaves visual handling in `CombatUIManager`.

**Tech Stack:** Unity, C#

**Spec:** `docs/superpowers/specs/2026-12-04-sync-turn-order-on-switch-design.md`

## Global Constraints

- Replace the outgoing actor's entry with the selected monster, keeping its current turn-order position.
- Keep the change in `SwitchCommand`; do not make combat data depend on UI event handling.
- Do not reorder turns by speed or refactor unrelated code.
- Keep edits surgical because the related combat files already contain uncommitted changes.

## Review Focus

- Player and enemy switches both replace the matching actor, not a hard-coded side or index.
- The replacement keeps the existing turn-order position.
- No sorting or unrelated changes alter turn scheduling.

---

### Task 1: Synchronize the active turn-order entry

**Files:**
- Modify: `Assets/Scripts/Systems/Combat/CombatState/ExcuteState/ActionCommand/SwitchCommand.cs`
- Modify: `Assets/Scripts/Systems/Combat/Manager/CombatUIManger.cs` (remove unused imports only)
- Modify: `Assets/Scripts/Systems/Combat/Manager/CombatDataManager.cs` (remove unused import only)

**Interfaces:**
- Consumes: `CombatCommand.Actor`, `CombatCommand.Controller`, `CombatCommand.Context`, and `CombatController.TurnOrder`.
- Produces: the existing `TurnOrder` entry for `Actor` points to `Context.Monster` before `Context.Actor` changes.

- [ ] **Step 1: Update `SwitchCommand.Execute`**

Replace the `Actor` entry in `Controller.TurnOrder` with `Context.Monster` before assigning `Context.Actor`. Find the entry with `IndexOf(Actor)` so the current turn position stays unchanged.

- [ ] **Step 2: Remove unused imports**

Remove unused `using` directives from the two manager files; do not alter their behavior or other in-progress changes.

- [ ] **Step 3: Build the Unity C# project**

Run: `dotnet build Assembly-CSharp.csproj --no-restore`
Expected: build succeeds without new compiler errors.

- [ ] **Step 4: Review the final diff**

Confirm the turn-order replacement happens before context reassignment, both manager edits only remove unused imports, and no unrelated user changes were modified.
