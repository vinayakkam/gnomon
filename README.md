# GNOMON

**Your shadow is your weapon, and the light decides what kind of weapon it is.**

A 3D pixel-art action RPG made in Unity 6. *Gnomon: the part of a sundial that casts the shadow.*

![A ruler walks up a long red carpet through a cheering crowd, under stained glass](docs/palace.jpg)

A hundred years ago a king stopped the sun at noon to save his daughter. Under a noon that never ends,
shadows shrink to nothing, and the people who cast them became the Hollows. You are the hand he broke
off the great dial. You only ever wanted to turn.

## How it plays

You never touch an enemy. Your shadow does.

- **Low sun:** a long shadow, with great reach and little power.
- **High sun:** a short shadow, with almost no reach and huge power.
- **Your lantern is how you aim.** Set it down and your shadow points away from it.
- **Stolen shadows are your equipment.** Win back an Hour and you get another shadow to wear.
- **Dusk is the time limit.** When the sun sets, you have no shadow left.

![Fighting the Noon King, with the player's violet shadow striking across the dial](docs/fight-king.jpg)

There are three heroes, six weapons with a power each, errands for the villagers, five lost shadows to
find, and a boss who shines, so his own light always throws your shadow away from him.

| | |
|---|---|
| ![The Noon King raises his golden sword](docs/noon-king.jpg) | ![The market in front of the castle](docs/plaza.jpg) |
| The Noon King | The market, where he used to stand |
| ![The castle gate at night under a glowing clock](docs/castle.jpg) | ![The hero in dark armour among the dwarfs at their forge](docs/forge.jpg) |
| The Evening Castle | The night plate, which never comes off |

## After the King

Beating him is the middle of the story. A castle builds itself, dwarfs forge you a cursed suit of armour
and a storm axe, and the valley asks you to rule it: judgements by day, building in the afternoon, raids at night.

![Golden lightning strikes all around the hero in the plaza](docs/fight-storm.jpg)

A year later, the Empress of Noon comes up the road.

![The Empress of Noon attacks with a wide orange warning on the ground](docs/fight-empress-2.jpg)

<details>
<summary><b>Pictures from the ending (spoilers)</b></summary>

![The crowning in the great hall](docs/crowning.jpg)
![The axe burned into the round window](docs/window.jpg)
![The whole kingdom around the grand palace](docs/kingdom.jpg)

</details>

## Controls

| Key | Action |
|---|---|
| WASD, mouse | Walk, look |
| Click or Space | Strike (keep going for combos) |
| C | Your weapon's power |
| F | Put down or pick up the lantern |
| Shift | Roll |
| Q, or 1 to 7 | Change shadow |
| R | Change weapon |
| E | Talk |
| Esc | Map and list of things to do |

Once you own the axe, **Skycleaver**:

| Key | Action |
|---|---|
| X | Thunder blast |
| Z | Skyfall |
| T | The last storm |
| G | Throw it, or call it back from anywhere |
| H | Plant it to stand guard |
| B | Open the rainbow road |

A gamepad works for most of this too. Music and sound start muted; turn them up in the main menu.

## Build it

There is no download yet, so you build it yourself. You need **Unity 6000.6.8f1** with Windows build support.

1. Clone this repository and open the folder in Unity. The first import takes a few minutes.
2. Choose **Gnomon > Build Windows game** in the menu bar.
3. Run `Build/Gnomon.exe`.

To jump ahead, the main menu has **TRY THE AXE**, **FIGHT THE EMPRESS** and **THE LAST SCENE**.

## How it is made

The world, the figures and the textures are all made by code when the game starts: there are no model or
texture files to download. The figures are sculpted from small blocks in `Assets/Scripts/Voxel.cs` and
`Figures.cs`, and the textures are painted in `Art.cs`.

- [DESIGN.md](DESIGN.md): the story, the rules and the look (full spoilers)
- [TESTING.md](TESTING.md): the test player, which plays the game by itself

## License

[MIT](LICENSE)
