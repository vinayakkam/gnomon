# GNOMON

A 3D pixel-art action RPG. *Gnomon: the part of a sundial that casts the shadow.*

**One line:** your shadow is your weapon, and the light decides what kind of weapon it is.

## The idea
The Hollows are creatures that lost their shadows, and they stole three Hours from the great
sundial to get them back. The sun is now falling. You are the Gnomon: you never touch an enemy,
your shadow does.

- **Low sun:** long shadow. Great reach, little power.
- **High sun:** short shadow. Almost no reach, huge power.
- The sun crosses the sky while you play, so the way you fight changes through the day.
- **Your lantern** is how you aim. Set it down and your shadow points away from it. Walk further
  from it and the shadow grows longer and weaker.
- **Stolen shadows** are your equipment. Every Hour you win back gives you another shadow to wear.
- **Dusk** is the time limit. When the sun sets, you have no shadow left.

## The loop
Talk to Vesper -> clear three places of Hollows -> take back their Hours -> the gate opens ->
beat the Noon King on the great dial before dusk.

The Noon King shines, so his own light always throws your shadow *away* from him. You can only
hurt him by putting your lantern behind you.

## Look
- Style: chunky pixel sprites in a blocky 3D world, drawn at 480x270 and scaled up unfiltered.
- Palette: meadow green, sandstone, plaster, teal cloak, violet shade, and gold for anything that
  is light or an Hour. All colours live in `Palette.cs`.
- Mood: one sun that really moves, warm light, cool violet shade.
