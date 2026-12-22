# AR Basketball

A mobile AR basketball game in Unity 6. A court appears in front of you, and you
shoot by timing a meter, like in console basketball games: release in the green
and it goes in.

<img src="docs/game.png" width="300" alt="Holding the ball in front of the hoop, with the shot meter and its green zone on screen">

*Rendered in the Unity editor. On a phone, the camera shows your room instead of the
dark background.*

## How it works

- **The shot meter** ([`ShotMeterController`](Assets/Scripts/ShotMeterController.cs)).
  Hold to start it and let go to shoot. The marker crosses the bar in about 1.3
  seconds and is in the green zone for about 0.3 of them.
- **A green release is real physics.** Instead of moving the ball along a fixed
  path, [`BasketballController`](Assets/Scripts/BasketballController.cs) works out the
  launch speed that gravity will carry to the net in 0.8 seconds, from wherever
  you stand:

  ```
  velocity = (distance to net - ½ · gravity · time²) / time
  ```

  The physics engine does the rest. In a test from five positions, the ball always
  passed within 8 cm of the middle of the net.
- **Miss the green** and the ball is thrown toward the hoop with a plain push. A
  sound plays and reaction cards pop up around you.
- **The ball follows the phone.** It's attached to the AR camera until you shoot,
  then becomes a physics object, and returns to your hands a few seconds later.
- **Easy to test.** The meter also works with the mouse and the space bar, so the
  shooting can be tried in the editor without a phone.

## Try it

The models come from free Unity Asset Store packs, which I can't share here.
Without them the project opens, but those objects are missing.

1. On the Asset Store, add these to your assets:
   [BasketBall stadium Environment](https://assetstore.unity.com/packages/slug/328984),
   [BasketballRing](https://assetstore.unity.com/packages/slug/297800) and
   [Basketball Realistic](https://assetstore.unity.com/packages/slug/313677).
2. Open the project in **Unity 6000.3** (6.3 LTS). In **Window > Package Manager >
   My Assets**, download and import each one. They land in the folders the scene
   expects.
3. If anything is pink, run **Window > Rendering > Render Pipeline Converter**.
4. Open `Assets/Scenes/LEBRONNNNNGAME.unity`.
5. Press Play and hold and release the space bar, or build it for an Android phone
   with ARCore.

## What I'd do next

- Tap to choose where the court goes. For now it appears in front of where you start.
- A higher arc. The ball now flies so flat that it enters the net from the front
  instead of dropping through the rim.
- Show the score on screen. Baskets are counted, but only in the log.
- Make near misses depend on how far from green you let go.

## Credits

The code linked above is mine. The sounds and the "MISS!" card were made for this
project. It started from Unity's Mobile AR template and uses [AR Foundation](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.5/manual/index.html).
The hoop, court and ball models are by MarioParadiso, MarpaStudio and TierrasDeRol.
