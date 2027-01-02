# Game sample

A small game with no view. It shows features that share live objects, and where content goes. Read it before you make a plugin with a `Model`.

## Modules

| Module | Has | Uses |
|---|---|---|
| Plugin `Attributes` | A value, its permanent changes and its modifiers | None |
| Plugin `Entities` | `Entity`, the list of entities, the request `Attack`, the event `EntityDied` | `Attributes` |
| Feature `Board` | The time and the list of entities for a host | `Entities` |
| Feature `Players` | The player, its attack and its levels | `Entities` |
| Feature `Monsters` | The monsters, their behavior and their spawn rule | `Entities`, the event of `Board` |
| Feature `Equipment` | Items, slots and modifiers | `Entities` |
| Feature `Skills` | Permanent changes at a level | `Entities`, the event of `Players` |

## Where each thing goes

| Thing | Form | Example |
|---|---|---|
| A start from outside | Command in a slice | `EquipItemCommand` |
| An operation that other modules must learn about | Request in `Contracts` | `Attack` |
| A fact that other modules react to | Event | `EntityDied`, `LevelReached`, `SecondPassed` |
| A rule about live objects | Method in `Domain` or `Model` | `Entity.StepTo`, `Loadout` |
| Content with its own behavior | Class in `Domain/Content` | `Goblin`, `Archer` |
| Content with only values | Data in `Domain/Content` | `Items`, `AllSkills` |

## Run it

`tests/Game.Tests` plays the game: `dotnet test --project tests/Game.Tests`.
