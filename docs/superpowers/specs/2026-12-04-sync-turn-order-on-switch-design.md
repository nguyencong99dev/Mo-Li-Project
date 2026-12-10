# Sync Turn Order on Monster Switch

## Intent

Switching a monster must update `TurnOrder` so combat logic and the displayed active monster refer to the same slot.

## Goals and constraints

- Replace the outgoing actor's entry with the selected monster, keeping its current turn-order position.
- Keep the change in `SwitchCommand`; do not make combat data depend on UI event handling.
- Do not reorder turns by speed or refactor unrelated code.
- Keep edits surgical because the related combat files already contain uncommitted changes.

## Approaches

- **Replace in `SwitchCommand` (chosen):** update the matching `TurnOrder` entry before assigning the selected monster to the context. This keeps combat state as the source of truth.
- **Replace in `CombatUIManager`:** easy to attach to the existing event, but couples turn data to visual handling.
- **Re-sort after switching:** changes turn scheduling, which was not requested.

## Scope

Update the turn-order entry during switching and compact only directly related code where behavior stays unchanged. Leave broader cleanup and UI subscription changes out of scope.
