# ProcGenToy

A small Unity project where I explore procedural generation for landscapes. It grows a field of rock cliffs on grass with **cellular automata**, then cleans the result up with **flood fill**, step by step, so you can watch each technique change the map.

![The pipeline running: random noise settles into cliffs, small islands disappear, and edges are added](Docs/procgen.gif)

## How it works

The map is a 30 × 30 grid. Each cell is grass (empty), or a rock block. Each step runs on its own key, so you can see what it does:

1. **Create the grid.** Every cell starts empty, on top of a grass floor.
2. **Seed it at random.** Each cell becomes rock or stays empty, with chances set in the settings (40% rock, 60% empty).
3. **Run the cellular automata.** For a fixed number of iterations (50 by default), every cell looks at its 8 neighbors: a rock with fewer than 3 rock neighbors becomes empty, and an empty cell with more than 4 becomes rock. The noise settles into cliffs.
4. **Keep one open area.** Flood fill finds every separate empty region, keeps the biggest one and fills the rest with rock, so there are no sealed-off pockets.
5. **Delete small islands.** Flood fill again, this time on the rock: clumps smaller than 25 cells are removed.
6. **Fill dead ends.** An empty cell with rock on 3 sides is hard to build edges for, so it's filled in.
7. **Add edges.** Empty cells next to rock get a cliff-top piece for one side or a corner for two, rotated to face the right way.

## How it's built

- **The rules are data.** A rule set is a ScriptableObject with one method: given a cell and its neighbors, return the cell's new state. There are two: the cave rule above, and a Game of Life variant. You can switch rules, and choose 8 neighbors or 4, without touching code.
- **The settings are data too:** grid size, starting chances, number of iterations, and minimum island size all live in ScriptableObjects you edit in the Inspector.
- **Steps talk through event channels.** The input script doesn't know the generators exist: each key raises an event channel (a ScriptableObject), and the grid, the cellular automata, and the landscape generator each listen for their own. The grid itself is shared the same way, as a ScriptableObject variable. You can also trigger a step from an event channel's context menu in the Inspector.
- **The automata double-buffer.** Each iteration computes every new state first, then applies them all at once, so a cell never reacts to a neighbor that already changed this turn.

## Running it

Open the project in Unity 6 and the `LandscapeGeneration` scene, press Play, then use these keys:

| Key | Step |
| --- | --- |
| Q | Create the grid |
| W | Reset the grid |
| A | Seed it at random |
| S | Run the cellular automata |
| D | Stop the cellular automata |
| C | Keep one open area (flood fill) |
| X | Delete small islands |
| Z | Fill dead ends |
| V | Add edges |

Q, A and S, then C, X, Z and V, goes through the whole pipeline.

## Credits

3D models from [Kenney's Nature Kit](https://www.kenney.nl/assets/nature-kit) (CC0).
