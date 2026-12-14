# Melting Snowman (Eriyen Kardan Adam)

You control a small snowman on a winter night. Campfires melt you and make you smaller, snow piles and ice crystals freeze you back. Collect snow and stay away from the fires. If your cold value reaches 0, you melt and the game is over.

## Step 1 roles
- **Main character** = `Snowman` (moves with WASD / arrow keys)
- **Protected value** = `Cold` (always between 0 and MaxCold; `IsMelted` is a calculated property)
- **Decreases it** = `Campfire` (touching a fire removes cold)
- **Increases it** = `SnowPile` (touching snow adds cold)
- **Data class** = `SnowmanStats(name, maxCold, moveSpeed)`, created with `new` in `Snowman.Start()`

## Step 2: inheritance
- **Base class** = `WinterItem : MonoBehaviour`
  - shared touch code (`OnTriggerEnter`, `GetComponent`, `Destroy`) is written only here
  - `protected float amount` is used by the children
  - `protected virtual void Apply(Snowman snowman)` is the virtual method
- **Child classes** (each overrides `Apply`):
  - `Campfire : WinterItem` → melts the snowman (also calls `base.Apply()`)
  - `SnowPile : WinterItem` → freezes the snowman
  - `IceCrystal : WinterItem` → freezes the snowman twice as much
