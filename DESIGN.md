# GNOMON

A 3D pixel-art action RPG. *Gnomon: the part of a sundial that casts the shadow.*

**One line:** your shadow is your weapon, and the light decides what kind of weapon it is.

## The story
A hundred years ago the King's daughter was ill, and the physician said she would go when the sun
went. So the King climbed the great dial, broke off its hand, and the sun stopped at noon. Under a
noon that never ends shadows shrink to nothing, and the people who cast them became the Hollows.

- **You** are the hand he broke off. You only ever wanted to turn.
- **The Noon King** has held up the sun for a century, and shines with it.
- **Pip**, the village child with no shadow, is his daughter: eight years old for a hundred years.
- **Vesper** was the physician. **Bram** the smith made the crown that keeps the light in.
- Each **Hour** holds a memory of what happened, shown as a short scene when you take it.

After the fight you choose. **Let the sun set** (Daybreak): it was that one day that was killing her,
and it only needed to end. **Keep the noon** (Endless Noon): nothing is lost again, or found.

## The idea
Your shadow is your weapon. You never touch an enemy, your shadow does.

- **Low sun:** long shadow. Great reach, little power.
- **High sun:** short shadow. Almost no reach, huge power.
- The sun crosses the sky while you play, so the way you fight changes through the day.
- **Your lantern** is how you aim. Set it down and your shadow points away from it. Walk further
  from it and the shadow grows longer and weaker.
- **Stolen shadows** are your equipment. Every Hour you win back gives you another shadow to wear.
- **Dusk** is the time limit. When the sun sets, you have no shadow left.

## The loop
Talk to Vesper -> clear three places of Hollows -> take back their Hours -> the gate opens ->
beat the Noon King on the great dial -> choose how it ends.

On the way:
- Hollows drop **dial shards**. Bram sells four upgrades for them at his forge.
- **Five lost shadows** lie trembling around the valley. Cover one with your shadow and strike.
  Each has its own reward, and three of them bring a neighbour back to the village.

## The Noon King
He shines, so his own light always throws your shadow *away* from him. You can only hurt him from
the right side, or by putting your lantern behind you. The sun stands still while you fight.

- Every blow is marked on the ground first. The mark fills up; when it is full, it lands.
- Phase 1: a three-cut sword combo, a ground slam with a shockwave, rings of light.
- Phase 2: adds charges, falling sun spears and the turning hands of the clock.
- Phase 3: the sky darkens. Everything is faster, and the overhead cut throws a wave too.
- Strong shadows fill his **stagger bar**. When it is full he kneels and takes 1.8 times the damage.
- If you fall you stand up again at the dial, with everything you had. He starts over too.

## Look
- Style: figures sculpted from small stepped blocks, every block its own shade, in a detailed world
  that is drawn at 960x540 and scaled up with hard pixels.
- Figures are chunky and heroic: broad shoulders, thick forearms, big boots, straps and belts, strong
  brows. `Voxel.cs` turns simple volumes into blocks (about 0.03 units, finer for heads), varies the
  colour and darkens the creases. `Figures.cs` holds the models, `Body.cs` moves them, `Poses.cs` holds
  the King's sword work and what people do in scenes.
- Textures are painted by code in `Art.cs` at about the same pixel size as the blocks. Each gets a lit
  upper-left edge, darker hollows, and brightness cut into steps, so it reads as drawn, not as noise.
- Palette: moss green, sandstone, plaster, red tiles, teal cloak, violet for shadow, and gold for
  anything that is light or an Hour. Shared colours live in `Palette.cs`.
- Danger is always orange on the ground. Violet on the ground is a lost shadow.
- Mood: one sun that really moves, warm light, cool shade, and one night, at the very end.

## After the King
- **The castle.** When the Noon King falls, the hill behind the Great Dial opens and the Evening Castle builds itself:
  gatehouse, garden yard, great hall and throne, library, armoury, feast hall, a garden for Ilse, and a room that hums.
  It is Gothic: steep slate spires, pointed stained-glass windows, flying buttresses, and stone ribs over the hall (`Gothic.cs`).
  The Dial becomes a market with six stalls.
- **The night plate.** Three of the deep folk forge it, and it puts itself on you in the air. It is strong, and it is a
  curse: it never comes off, and every weapon power costs a little health.
- **Skycleaver let loose.** X is a beam through everything in front, Z a leap that ends in an earthquake,
  T five seconds of storm in which nothing can touch the ruler, and every third swing sends a shockwave
  along the ground. It is meant to be too strong. Bosses feel less than half of X, Z, T and the shockwave.
- **Skycleaver.** A steel axe that calls golden lightning. C calls the storm, G throws it and calls it back from
  anywhere, H plants it to stand guard, and B opens the evening road, which either falls on enemies or carries you
  across the valley.
- **The reign.** Five days of judgements, building, rides and night raids, ending with the Empty Crown.
- **The mask.** A year later the Empress of Noon comes for Pip. The mask shows the one evening where everybody lives.
  It costs three memories (or three pieces of the valley's joy) to raise the engines, and then she arrives: three
  phases, each adding attacks and taking none away. When she falls,
  the noon falls into the plate that already holds midnight.
- **The end.** The ruler changes into the King of All Hours, walks the whole length of a new palace
  through a cheering crowd, and sits. The axe flies in at the front door by itself and burns its
  shape into the round window over the throne. Then the camera pulls back over the kingdom.
- **After the end.** The story is over but the reign is not. It goes on in the grand palace: G calls the
  axe out of the window, B takes the rainbow road to the valley and back, and the axe flies home to its
  window each time. Rest at either throne, or ring for challengers in the plaza.
- **The last fight** (`Empress.cs`). A red sky, the noon hanging over the plaza and a ring of fire that grows with each
  phase. She has a three-cut combo, a crushing blow, a leap, lines of sun spears, and later a spiral of light and the
  whole noon at once: everything burns except a few pools of shadow. When the engines answer she goes down, and that is
  the time to hit her.
