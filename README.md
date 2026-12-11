# Melting Snowman (Eriyen Kardan Adam)

You control a small snowman on a winter night. Campfires melt you and make you smaller, snow piles freeze you back. Collect snow and stay away from the fires. If your cold value reaches 0, you melt and the game is over.

## Roles
- **Main character** = `Snowman` (moves with WASD / arrow keys)
- **Protected value** = `Cold` (always between 0 and MaxCold; `IsMelted` is a calculated property)
- **Decreases it** = `Campfire` (touching a fire removes cold)
- **Increases it** = `SnowPile` (touching snow adds cold, then the pile disappears)
- **Data class** = `SnowmanStats(name, maxCold, moveSpeed)`, created with `new` in `Snowman.Start()`
