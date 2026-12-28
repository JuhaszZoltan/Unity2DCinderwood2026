# Cinderwood: Game Design Document

<!-- pdf-cover-begin -->
<!-- pdf-only
<div class="gdd-cover-art"><img src="img/gdd-cover.jpg" alt="Cinderwood: the wizard's apprentice at the edge of the forest"></div>
<p class="cover-title">Cinderwood</p>
<p class="cover-sub">Game Design Document · version 0.22</p>
<p class="gdd-cover-line">A wizard's apprentice fights through a cursed forest with a staff, a firebolt and a handful of embers to relight the watchtower beacon.</p>
-->

<div class="credits">

Author: [Zoltán Juhász](https://www.linkedin.com/in/juhaszzoltan/)

Licence: [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/)

</div>

<!-- pdf-only
<p class="cover-year">2026</p>
-->
<!-- pdf-cover-end -->

## Document control

| | |
|---|---|
| Working title | Cinderwood |
| Document version | 0.22 |
| Date | 2026-12-28 |
| Status | Released: playable from start to finish; balancing continues in patches |
| Engine | Unity 6.7 LTS (6000.7), Universal 2D |

> This document describes the guided sample project of the Unity 2D course. It is also the example of what a design document looks like: the one-pager in section 1 is what a team writes first, the rest is what the team agrees on before production starts.
>
> **How it is organised.** Part I (sections 1–9) is the game design: what the player does and why, in the player's words. Part II (sections 10–11) is the art and audio direction, which a larger team keeps in a separate document. Part III (sections 12–15) is the production side: technology, scope, assets, and how the game reaches its players. The exact numbers behind Part I live in Appendix A, the tuning sheet: they are starting values, marked **(T)**, and are expected to change after every playtest, while the design in Part I should not.

**Change log**

| Version | Date | Change |
|---|---|---|
| 0.1 | 2026-12-08 | First draft |
| 0.2 | 2026-12-08 | Android port added as a bonus milestone after release (touch controls, section 7.1) |
| 0.3 | 2026-12-08 | Screen size and pixel density fixed after checking the art packs: the camera shows 16 × 9 tiles; characters are imported at 48 pixels per unit (sections 6.1 and 10) |
| 0.4 | 2026-12-08 | Art direction expanded (section 10): palette, scale table, references, two mockups from the project |
| 0.5 | 2026-12-09 | Engine changed to Unity 6.7 LTS, released on this day (document control and section 12) |
| 0.6 | 2026-12-21 | Level 1 built (6.2): checkpoint distance exception noted. Licence rule widened: plain CC BY is allowed when no CC0 asset fits, with a Credits screen in the game (section 14). Asset list updated with the chosen sounds, music, decorations and crate |
| 0.7 | 2026-12-24 | Restructured into three parts after a review: game design (1–9), art and audio direction (10–11), production (12–15). Exact values moved from sections 3–5, 8 and 9 into Appendix A (tuning sheet); the design sections now describe behaviour in the player's words. New section 15: market and release. The glossary became Appendix B. Section numbers 1–14 are unchanged. Level 1 as built: locked gate before the goblin camp, key carried by the first goblin, potions and coins placed (6.2) |
| 0.8 | 2026-12-25 | Changes after the first full playtest: button prompts at locked things, a message for every new item, shard sockets in the portal, D-pad for the quick slots, swinging logs are safe from above |
| 0.9 | 2026-12-25 | Checkpoints built (section 5): what the level remembers and what comes back, places on both levels, Restart leads to the last checkpoint |
| 0.10 | 2026-12-25 | Character select and the Warrior built (3.4, 9.2, A.4): Shield Dash became Dash, stamina values fixed, hero chosen for a new game only |
| 0.11 | 2026-12-25 | A small dialogue system and one friendly character (2.1, 3.7): the first playtest showed that the purpose of the rune shards is not clear from play alone |
| 0.12 | 2026-12-25 | Level 2 got its own look: tower tiles, backgrounds, colder light and its own music (6.3, 14) |
| 0.13 | 2026-12-25 | Flying Eye and Skeleton built (4, A.6): the skeleton has 10 health instead of 8 |
| 0.14 | 2026-12-25 | The Beacon Room and the Evil Wizard built (4.1, 6.4, A.7): the game can be won. After the first tests: 60 health instead of 40, bolts do 1 damage |
| 0.15 | 2026-12-25 | Three difficulty levels (new section 3.8, A.10) |
| 0.16 | 2026-12-25 | Screen shake with a switch, hit stop, low-health vignette and the lose jingle built (8, 9.1, 9.2) |
| 0.17 | 2026-12-25 | Windows and Web builds measured (12), P as a second pause key (7), milestones matched to the finished course chapters (13.2) |
| 0.18 | 2026-12-25 | Touch controls as built (7.1, A.9), the game pauses when it goes to the background |
| 0.19 | 2026-12-25 | The Huntress built (3.4, A.4): a charged bow instead of collected arrows and a dagger; pack chosen (14) |
| 0.20 | 2026-12-25 | Crouch (3.1, 6.1, 7, A.1) and its two places in the levels (6.2, 6.3) |
| 0.21 | 2026-12-25 | The document catches up with the released game: status, milestones (13.2), asset list (14), Web page (15.3) |
| 0.22 | 2026-12-28 | First public playtest evaluated (new section 13.5): the camera follows the ground level, looks down while falling and crouching, and shows a wider area (8, 10.3, A.9) |

---

<!-- pdf-page-break -->

## Part I: Game design

> What the player does, sees and learns. Nothing here depends on the engine, and a reader who has never opened Unity should be able to picture the game from this part alone. Where a behaviour needs a number to be built, the number is in Appendix A.

## 1. One-pager

| | |
|---|---|
| **High concept** | A wizard's apprentice fights through a cursed forest with a staff, a firebolt and a handful of embers to relight the watchtower beacon. |
| **Genre** | 2D side-scrolling action platformer |
| **Platform** | Windows (PC), Web (browser); Android port as a bonus after release |
| **Players** | Single player |
| **Target audience** | Players aged 12+ who enjoy short, skill-based platformers; session length 10–15 minutes |
| **Camera and view** | Side view, pixel art, smooth follow camera |
| **Input** | Keyboard and mouse, gamepad; touch in the Android port |
| **Scope** | 2 levels and a boss arena, 4 enemy types, 3 active abilities, a small inventory |
| **Comparable games** | *Shovel Knight* (readable pixel-art combat), *Hollow Knight* (melee plus a resource-based spell), *Rogue Legacy* (class-based heroes) |

**Design pillars**

1. **Readable action.** The player always understands why they were hit. Every attack has a visible wind-up, every hit has feedback.
2. **Three tools, three rhythms.** Staff, firebolt and ember burst are paid for in different ways (time, mana, collected charges). The fun is in choosing the right tool.
3. **Small world, full loop.** Short levels, but a complete game: menu, levels, items, boss, win and lose screens.

**Core loop**

```
        explore the level
              |
              v
   fight or avoid enemies  <------+
              |                   |
              v                   |
  collect embers, potions,        |
   keys and rune shards           |
              |                   |
              v                   |
  open the way forward  ----------+
   (door, portal)
```

**Unique selling points**

- One hero, three resource models, visible on a single ability bar.
- Physics-driven traps (swinging logs, trapdoors, rope bridges) built from standard engine parts.
- Designed to be extended: new heroes (warrior, huntress) reuse the same ability system.

---

## 2. Game overview

### 2.1 Setting and story

Cinderwood was a quiet forest until its watchtower beacon went out. Without the light, goblins and stranger things moved in. The tower's old wizard has not been seen since. His apprentice, the player, sets out with a training staff to climb the tower and relight the beacon.

The story is told through the environment and three short text panels (intro, before the boss, ending). One friendly character, the Old Ranger, can be talked to on Level 1 (section 3.7).

### 2.2 Objectives

| Level of goal | Objective |
|---|---|
| Game | Relight the beacon by defeating the Evil Wizard in the tower. |
| Level | Reach the exit portal. The portal opens when all 3 rune shards of the level are collected. |
| Moment to moment | Survive, keep mana and embers for the fights that need them. |

### 2.3 Win and lose conditions

- **Win:** the boss is defeated and the player touches the beacon.
- **Lose:** health reaches 0, or the player falls out of the level. The current level restarts from its last checkpoint with the inventory the player had at that checkpoint.

### 2.4 Game flow

```
 [Main Menu] --Play--> [Character Select]* --> [Level 1: Whispering Woods]
      ^                                                 |
      |                                               portal
      |                                                 v
   [Credits]                                  [Level 2: The Old Watchtower]
      ^                                                 |
      |                                               portal
      |                                                 v
 [Victory] <-----------beacon lit-----------  [Boss: The Beacon Room]

 Any level:  Esc --> [Pause]      health 0 --> [Game Over] --> retry / menu

 * Character Select is a stretch feature; without it the Wizard is the only hero.
```

---

## 3. Player

### 3.1 Movement

The hero is quick and exact rather than floaty: the player should feel that every missed jump was their own mistake.

- **Run:** crosses the screen in a little over two seconds. There is no acceleration: the hero is at full speed at once and stops when the input is released.
- **Jump:** a little over three tiles high, and far enough to clear a five-tile gap at full speed. The hero falls faster than a default physics body would.
- **Variable height:** a tap is a hop, a held button is a full jump.
- **Forgiving input:** a jump still counts just after the hero has left a ledge (coyote time) and just before landing (jump buffer).
- **Air control:** full; the hero can turn around in the air.
- **Crouch:** on the ground only, while Down is held. The hero is lower and slower, every attack starts lower, and every ability still works. The hero stands up only where there is room, and cannot jump from a place where standing up is impossible.

1 tile = 1 unit = 32 pixels. The level rules that follow from these are in 6.1, the exact values in Appendix A.1.

### 3.2 Health and resources

| Resource | Size | How it is gained | How it is spent |
|---|---|---|---|
| Health | survives about five ordinary hits | health potion, checkpoint (full) | enemy and hazard damage |
| Mana | enough for five Firebolts; refills by itself in about ten seconds | regenerates over time, mana potion | Firebolt |
| Embers | at most three charges | awarded for about half of the defeated enemies | Ember Burst |

After taking damage the hero flashes, is knocked back, and cannot be hurt again for a moment, so one mistake never costs two hits.

### 3.3 Abilities

| Ability | Input | Paid with | Rhythm | Effect |
|---|---|---|---|---|
| **Staff Strike** (melee) | Attack | nothing | about two swings a second | a short arc in front of the hero; the hit lands partway through the swing, not at its start |
| **Firebolt** (ranged) | Cast | mana | slightly slower than the staff | a straight projectile that hits harder than the staff and explodes on the first thing it touches |
| **Ember Burst** (area) | Burst | one ember | a clear pause after each use | heavy damage to every enemy around the hero, and pushes them away |

Design intent:

- Staff Strike is always available but puts the player in danger.
- Firebolt is safe but drains mana faster than it returns: about six shots in a row, then the player has to wait or fight in melee.
- Ember Burst is the "panic button". It has to be earned by fighting.
- An ability is paid for when the button is pressed. A Firebolt interrupted by a hit is lost together with its mana: casting next to an enemy is a risk.
- Embers are not items. They go straight to the hero when the enemy falls, so a kill from a distance is rewarded too.
- Ember Burst passes through walls and floors.

An ability that cannot be paid for gives feedback: a short "denied" sound and a shake of its icon. During a cooldown the press is simply ignored; the icon already shows the wait.

Costs, cooldowns, damage and ranges: Appendix A.3.

### 3.4 Hero classes (stretch)

All heroes share the movement rules and the ability slots. Only the numbers and the abilities differ.

| &nbsp; | Wizard (default) | Warrior | Huntress |
|---|---|---|---|
| Role | balanced caster | close-range tank | fragile ranged |
| Toughness | medium | high | low |
| Speed | medium | a little slower | a little faster |
| Secondary resource | Mana (regenerates) | Stamina (regenerates fast, spent fast) | Focus (regenerates at a medium pace) |
| Slot 1 | Staff Strike | Sword Combo (3 hits) | Bow (hold to draw, release to shoot) |
| Slot 2 | Firebolt (mana) | Dash (stamina) | Backstep (focus) |
| Slot 3 | Ember Burst (ember) | Ground Slam (ember) | Arrow Volley (ember) |

Values: Appendix A.4.

As built (0.10, 0.19): all three heroes can be played. The hero is chosen when a new game starts and belongs to the save; a hero cannot be changed on the way.

- **Sword Combo:** three swings, each started by its own press. The third one hits twice as hard. A hit taken by the hero ends the combo.
- **Dash:** a short, fast move that passes through enemies; nothing can hurt the hero while it lasts. The first plan was a dash with a shield that also hits. The chosen artwork has no shield, and a dash that only moves already gives the Warrior what the Wizard has in the Firebolt: a way to decide the distance.
- **Ground Slam:** the same rules as Ember Burst, with a smaller circle and more damage.
- **No projectile:** the mushroom on the high ledge is reached by the Warrior with a strike at the top of a jump. Every new level has to be checked with every hero.
- **Bow:** the longer it is drawn, the faster the arrow flies and the harder it hits. The hero stands still on the ground while drawing, keeps the momentum in the air, and loses the shot when hit. A fully drawn arrow goes through a shield. The price does not depend on the draw, so patience pays.
- **Backstep:** the Dash backwards. The hero keeps facing the enemy and cannot be hurt on the way.
- **Arrow Volley:** five arrows in a fan, for one ember.
- **No collected arrows, no dagger.** The first plan had both. Arrows as items would need their own counter, pickups and a rule for running out in the middle of a level; a dagger would take away the one thing that makes this hero different: she has to keep her distance.

### 3.5 Inventory

- A small grid of 8 slots. Stackable items share a slot up to their stack limit.
- The inventory panel opens with the Inventory input and pauses the game.
- Slots 1–4 are also shown on the HUD as a quick bar and can be used with the number keys.
- The inventory, health, mana and embers carry over between levels.

| Item | Type | Effect |
|---|---|---|
| Health Potion | consumable | restores half of the health bar |
| Mana Potion | consumable | restores half of the mana bar |
| Iron Key | key | opens one locked door, then is removed |
| Rune Shard | quest | all 3 open the level's exit portal; removed when the level ends |
| Lantern | quest | belongs to the Old Ranger; given back in the dialogue |
| Coin | counter (no slot) | score; a full purse of coins restores a little health |

Stack limits and amounts: Appendix A.5.

As built (0.7): the contents of two slots can be swapped on the panel, so the player decides what sits on the quick bar. As built (0.8): on a gamepad the D-pad uses quick slots 1–4 during play; while the panel is open, it moves between the slots, and the Use button uses the selected item. When an item enters the inventory, its name and description appear at the bottom of the screen for four seconds.

### 3.6 Interactions

| Object | Interaction |
|---|---|
| Pickup | collected on touch |
| Locked door | Interact while standing in front of it; needs an Iron Key |
| Checkpoint (brazier) | lights up on touch, restores health, becomes the respawn point |
| Exit portal | inactive until 3 rune shards are held; then touch to finish the level |
| Chest | Interact to open; drops 1–3 items |
| Friendly character | Interact to talk; the game stands still during the dialogue |

As built (0.9): a brazier lights up, heals and saves once. After a defeat the hero returns to the last lit brazier. **What the player has earned stays, what is dangerous comes back:** coins, items, broken crates and opened gates collected before the brazier are not repeated, everything after it is undone, and the enemies return. A shard or a key carried by an enemy or a crate is given only once; if it was left on the ground, its carrier comes back with it.

### 3.7 Friendly characters and dialogue

Up to 0.10 this document said that the game has no dialogue system. The first playtest changed that: the player finished Level 1 without learning what the rune shards are for. A character can say it before the first shard is found. To keep the feature small, it has limits:

- One character, on Level 1. Talking is never required.
- At most four answers at a time, and every text fits in three lines.
- Nothing is said that the player could not find out by playing. Dialogue helps; it does not lock anyone out.

**The Old Ranger** stands before the first gap, next to an empty lantern post. The goblins took his lantern. He explains the three rune shards and gives a hint for each. If the player brings the lantern back from the goblin camp, he gives two health potions, the lantern lights up on its post, and from then on he greets the player differently.

| Rule | Value |
|---|---|
| Answers that need an item | shown only while the hero carries it |
| Leaving the dialogue | with an answer, or with the Pause input at any time |
| Defeat before the next checkpoint | the lantern, the reward and the ranger's memory are all undone together |
| Attacks | the ranger cannot be hurt |

### 3.8 Difficulty

Chosen together with the hero when a new game starts, and stored in the save.

| Level | For whom? |
|---|---|
| Easy | players who came for the story, or who play their first platformer |
| Normal | the way the game was balanced |
| Hard | players who finished the game once |

Three things change: the hero's maximum health, the time enemies rest between two attacks, and the chance of random drops. Three things never change: the health of enemies (a longer fight is not a harder one), the length of a wind-up (pillar 1), and the levels themselves. Keys, shards and coins do not depend on luck, so they do not depend on the difficulty either.

Values: Appendix A.10.

---

## 4. Enemies

Every enemy shows its state: a wind-up animation before an attack, a flash when hit, a health bar that appears after the first hit.

| Enemy | Appears | Toughness | Behaviour |
|---|---|---|---|
| **Goblin** | Level 1, 2 | three staff hits or two Firebolts | Patrols a platform. When the player enters its detection zone it turns, pauses for a moment (wind-up), then charges until the player leaves the zone or it reaches a ledge. Hurts on contact. |
| **Spore Mushroom** | Level 1, 2 | two hits of either kind | Stationary. When the player is within about half a screen it fires a slow spore at regular intervals, aimed at where the player was at the moment of firing. A spore can be outrun. |
| **Flying Eye** | Level 2 | one Firebolt | Hovers along a short path. Dives at the player when directly above, then returns. Ignores platforms. Weak, but arrives where the player cannot stand still. |
| **Skeleton** | Level 2 | the toughest regular enemy | Walks towards the player and attacks at close range with the hardest hit in the game. Raises its shield for a moment after being hit: Firebolt is blocked from the front, Staff Strike and Ember Burst are not. |
| **Evil Wizard** (boss) | Boss arena | a long fight in two phases | See 4.1. |

Enemy state machine (Goblin):

```
            player enters zone           wind-up is over
  [Patrol] -------------------> [Wind-up] --------------> [Charge]
      ^                                                       |
      |          player leaves zone or ledge ahead            |
      +-------------------------------------------------------+

  any state --health 0--> [Dead] (death animation, drop, destroy)
```

Defeated enemies always drop a few coins, often an ember, and sometimes a potion.

As built (0.13): a Flying Eye that dies falls to the ground; it gives an ember directly to the hero and drops nothing, because coins would fall into the gaps below it. The attack of the Skeleton cannot be interrupted, and its shield protects only the side it is facing. On Level 2 a Skeleton took the place of the second goblin, so the number of walking enemies did not grow.

Health, damage, ranges, timings and drop chances: Appendix A.6.

### 4.1 Boss: the Evil Wizard

A single-screen arena with three platforms. The boss teleports between four fixed points.

| Phase | When | Pattern |
|---|---|---|
| 1 | first half of its health | teleports, pauses, fires a fan of three bolts, and repeats at a steady pace |
| 2 | second half | teleports faster, summons two goblins once, and fires a wider fan of five bolts |

The boss is vulnerable at all times; the pause after each teleport is the safe moment for melee. Embers drop from the summoned goblins, so Ember Burst is available for phase 2.

As built (0.19): bolts pass through one-way platforms. The highest platform used to be a safe place; that was harmless until a hero could hit the boss from there, and the arrows of the Huntress fall.

As built (0.14): the wizard does not hurt on contact, because he may arrive right next to the hero. While he is casting, a hit damages him but does not interrupt him. When he dies, the goblins he summoned die with him.

Values: Appendix A.7.

---

## 5. Hazards and level elements

| Element | Effect | Built from |
|---|---|---|
| Spikes | hurt as much as a goblin and knock the hero back | trigger collider |
| Kill zone | instant death below the level | large trigger |
| Swinging log | its spiked sides and bottom hurt more than spikes and push the player; its top is safe to stand on | hinge joint with motor, one-way top |
| Trapdoor | opens under the player's weight | hinge joint with limits |
| Rope bridge | sags and sways when walked on | chain of hinge joints |
| Bounce mushroom | launches the player about twice as high as a jump | area effector |
| Wind rune | pushes everything sideways in its area | area effector |
| One-way platform | can be jumped through from below | platform effector |
| Moving platform | travels between two points and carries the player | kinematic body |
| Locked door | blocks the path until opened with a key | collider, switched off when opened |
| Crate | pushable, breaks after a couple of hits, may hide a pickup | dynamic body |

Values: Appendix A.8.

As built (0.7): the bounce mushroom sets the speed of the character directly instead of using an area effector, because an effector throws a fast-falling hero to a different height than a slow one. The wind rune is not built yet.

---

## 6. Level design

### 6.1 Metrics

These follow from how the hero moves (3.1, Appendix A.1). Unlike the values in the appendix, they are design rules: level designers must keep to them so every jump is possible, and they change only if the movement itself is redesigned.

| Rule | Value |
|---|---|
| Highest step the player can jump onto | 3 tiles |
| Widest gap on the same height | 5 tiles (6 is possible, reserved for secrets) |
| Minimum ceiling height above a walkable floor | 3 tiles |
| Minimum platform length where an enemy patrols | 6 tiles |
| Distance between checkpoints | 40–60 tiles |
| Screen size in tiles | 20 × 11.25 (until 0.21: 16 × 9) |

### 6.2 Level 1: Whispering Woods

Purpose: teach movement, both basic attacks and the shard-and-portal rule. Length: about 150 tiles, 3–4 minutes.

As built (0.6): 140 tiles. **Exception to 6.1:** start to checkpoint is 63 tiles and checkpoint to portal 65, above the 60-tile maximum. The plateau is the natural resting point of the level, so the checkpoint stays there. The first playtest had no complaint about the distance.

As built (0.7): a locked gate closes the goblin camp (tiles 32–44); the first goblin, patrolling in front of it, always drops the Iron Key. The Old Ranger stands before the first gap (0.11), his lantern lies in the camp. Four potions stand at fixed places, and coins mark the intended route (an arc of three shows the jump over the chasm). The three rune shards stand on the edge of the plateau, behind the mushroom ledge and under the bridge; the exit portal stands on the final hill. Until the Old Watchtower is built, the portal leads to a short stand-in level (the same forest at dusk), whose portal leads to the Victory screen; the beacon of section 2.3 comes with the tower.

```
 start      first gap     goblin     spikes+     checkpoint   mushroom     bridge      portal
   |           |            |        platforms       |          |            |           |
   v           v            v           v            v          v            v           v
  P___    ____   ______G______   _^^_ --  --   ___B___    ____M____  ~~~~~~~~~~~   ___O___
      \__/    \_/             \_/     shard1          \__/  shard2      shard3
                                                                     (under bridge)
```

| Beat | What the player learns |
|---|---|
| 1 | Run and jump over a harmless gap. |
| 2 | First goblin on flat ground: Staff Strike. |
| 3 | Spikes below small platforms: precise jumps; shard 1 is the reward. |
| 4 | Checkpoint. |
| 5 | Spore mushroom on a ledge that melee cannot reach: Firebolt. Shard 2 behind it. |
| 6 | Rope bridge; shard 3 is under it, reached by a bounce mushroom. |
| 7 | Portal. Three sockets in the arch and the HUD counter show how many shards are missing. |

As built (0.20): a fallen trunk lies before the portal. Crouching leads under it to a mana potion, jumping leads over it, so nobody gets stuck. A short text above it tells the input: this is the only place in the game where the level explains a move in words.

### 6.3 Level 2: The Old Watchtower

Purpose: keys and doors, vertical movement, traps, the remaining enemies. Length: about 200 tiles including the climb, 5–6 minutes.

| Beat | Content |
|---|---|
| 1 | Tower gate: locked door, the key is in a chest guarded by two goblins. |
| 2 | Climb with one-way platforms and flying eyes. |
| 3 | Swinging logs corridor. Shard 1. |
| 4 | Checkpoint. |
| 5 | Skeleton guarding shard 2: teaches that Firebolt is blocked by the shield. |
| 6 | Trapdoor drops the player into a side room with a wind rune puzzle. Shard 3. |
| 7 | Moving platforms to the portal. |

As built (0.12): the level has the look of the watchtower. The layout, the enemies and the traps did not change: the tiles were swapped for a second set with the same rules, the forest backgrounds for three tower layers. Inside the tower it is much darker than in the forest, so the six braziers show the way.

As built (0.20): the pit under the trapdoor is no longer a dead end. A low tunnel leads right from its floor; a beam forces the hero to crouch, and a crate behind it can only be broken with a crouching attack. A small room with a potion and coins is the reward.

### 6.4 Boss arena: The Beacon Room

One screen, no scrolling. A full-health checkpoint at the entrance. See 4.1.

As built (0.14): a short corridor with the checkpoint and three potions (four since 0.19: one mana, three health) leads to the arena. A gate closes behind the hero when the fight begins, the camera moves to a fixed view of the whole room, and the music changes. The beacon stands on the highest platform. After the fight it waits for the hero: **the game is won by lighting it**, not by the last hit.

---

## 7. Controls

| Action | Keyboard and mouse | Gamepad |
|---|---|---|
| Move | A / D or Left / Right | left stick |
| Crouch | S or Down (hold) | left stick down (hold) |
| Jump | Space | South button |
| Staff Strike (Attack) | Left mouse button or J | West button |
| Firebolt (Cast) | Right mouse button or K | East button |
| Ember Burst (Burst) | E or L | North button |
| Interact | W or Up | Right shoulder |
| Quick item 1–4 | 1, 2, 3, 4 | D-pad Up, Right, Down, Left |
| Inventory | Tab or I | Select |
| Pause | Esc or P | Start |

Abilities fire in the direction the hero is facing. The mouse position is not used for aiming.

### 7.1 Touch controls (Android port)

The game is designed and tuned for keyboard and gamepad. The Android port does not change the levels or the rules; it only adds an on-screen control layer that feeds the same input actions.

| Action | Touch control |
|---|---|
| Move | virtual stick, bottom left (horizontal axis only) |
| Jump | large button, bottom right |
| Staff Strike, Firebolt, Ember Burst | three buttons in an arc around Jump: larger copies of the ability bar icons, with the same cooldown and cost display |
| Interact | button above the ability buttons, always visible; the prompt above the object tells when it works |
| Quick items | tap the item slot on the HUD |
| Inventory | button in the top right corner, left of Pause |
| Pause | button in the top right corner |

Rules for the port: landscape orientation only; the main buttons are at least 9 mm wide (Appendix A.9); the HUD respects the safe area (notch, rounded corners); the on-screen layer exists only on phones and tablets (including the Web build opened on a phone) and is hidden on desktop computers. The full screen switch and the key rebinding rows are hidden on phones. When the game goes to the background, it pauses.

---

## 8. Camera

- Sideways it follows the hero with a small dead zone, so short movements do not move the camera.
- Up and down it follows **the ground the hero stands on**, not the hero. A jump does not move the view, and after landing the view always returns to the same place above the ground.
- When the hero falls below the last ground, the view follows at once and moves a little further down. Standing on the ground, the player sees 3.6 units below the feet; during a fall of four units it stays above 3, and even after a longer fall or a mushroom bounce above 2.
- Crouching doubles as looking down: after a short moment the view moves lower. A quick duck does not trigger it.
- Looks a little ahead in the facing direction, so the player sees more of what is coming than of what is behind.
- Never shows the area outside the level: each level defines a boundary.
- A very high bounce (mushroom) lifts the view only when the hero would leave the screen.
- Screen shake on Ember Burst, on taking damage and on boss teleports; can be switched off in the options. Never on frequent events such as landing or a normal hit.

The second, third and fourth rule are the result of the first public playtest (13.5).

Values: Appendix A.9.

---

## 9. User interface

### 9.1 HUD

```
+--------------------------------------------------------------------------+
| [HP ##########----]                                    Shards: * * o     |
| [MP ######--------]                                    Coins: 37         |
| Embers: (o)(o)( )                                                        |
|                                                                          |
|                                                                          |
|                              (game world)                                |
|                                                                          |
|                                                                          |
|  [1 potion x2][2 mana x1][3 key x1][4    ]        [Staff][Fire][Burst]   |
+--------------------------------------------------------------------------+
```

- Ability icons show the remaining cooldown as a clockwise dark overlay; an icon is greyed out when its resource is missing.
- A red vignette fades in when the player is hit and stays faintly visible while health is low.
- Hit stop (0.16): the game almost stops for a moment when the hero is hit (0.08 s) and when a melee hit lands (0.04 s).
- Enemy health bars float above enemies and are hidden until the first hit.

### 9.2 Screens

| Screen | Content |
|---|---|
| Main Menu | Play, Options, Credits, Quit (Quit is hidden in the Web build) |
| Character Select | one card for each hero (portrait, name, one sentence); choosing a card starts the new game; Back |
| Pause | Resume, Restart from checkpoint, Options, Main Menu |
| Dialogue | speaker, text, up to four answers; at the top, so both characters stay visible |
| Inventory | 8 slots, item name and description, Use, Close |
| Options | Music volume, Sound volume, Screen shake on/off, Fullscreen |
| Game Over | "The light fades…", Retry, Main Menu |
| Victory | time, coins, difficulty, Credits, Main Menu |

The HUD and all menus live in their own UI scene, loaded on top of the level scene, so levels contain no UI objects.

As built (0.7): the UI scene holds the HUD with all its panels, the game manager and the event system. Every level loads it on start, and it finds the hero of that level by itself.

As built (0.7): the Options screen also lets the player rebind five actions (jump, staff strike, firebolt, ember burst, inventory) on the keyboard. The screen shake switch arrived together with the screen shake (0.16).

As built (0.7): *Play* opens a list of three save slots (continue, new game, delete). The game saves by itself at the start of every level; there is no manual save.

---

<!-- pdf-page-break -->

## Part II: Art and audio direction

> **Usually a separate document.** A larger team keeps this part outside the GDD, in an *art bible* (and an audio brief) with full palettes, character sheets and animation timing; it has its own owner, the art lead, and its own change log, and the GDD only links to it. In a project of this size it travels with the design document, but it is written so that it could be cut out and handed to an artist on its own: it refers to Part I only for what the game is about.

## 10. Art direction

### 10.1 Style and mood

- **Style:** pixel art, side view, medium detail, no outlines on the environment.
- **Mood:** dusk in an old forest. The environment is cool and quiet (blue-green, near-black silhouettes); everything the player should notice is warm (fire, embers, pickups, the portal).
- **Depth:** six background layers move at different speeds behind the playfield (parallax); the nearest trees are pure silhouettes, the farthest are the lightest.

### 10.2 Palette

The environment colours are taken from the art itself; new art made by the team has to stay inside these families.

| Role | Colours | Where |
|---|---|---|
| Sky and far forest | <span class="swatch" style="background:#63C1C4"></span> `#63C1C4` <span class="swatch" style="background:#59B2B6"></span> `#59B2B6` | camera background, farthest tree layer |
| Mid forest | <span class="swatch" style="background:#39737F"></span> `#39737F` <span class="swatch" style="background:#265A68"></span> `#265A68` | middle tree layers, vines |
| Near forest | <span class="swatch" style="background:#1C363D"></span> `#1C363D` <span class="swatch" style="background:#0A090B"></span> `#0A090B` | bushes, nearest trunks (silhouettes) |
| Earth | <span class="swatch" style="background:#251613"></span> `#251613` <span class="swatch" style="background:#40241F"></span> `#40241F` <span class="swatch" style="background:#5D3A33"></span> `#5D3A33` | ground body, stones |
| Grass | <span class="swatch" style="background:#5B6820"></span> `#5B6820` <span class="swatch" style="background:#808D45"></span> `#808D45` <span class="swatch" style="background:#ACBD62"></span> `#ACBD62` | top edge of ground and platforms |
| Hero | <span class="swatch" style="background:#6E49CD"></span> `#6E49CD` <span class="swatch" style="background:#99369E"></span> `#99369E` <span class="swatch" style="background:#E8BC61"></span> `#E8BC61` | robe, hat, gold trim: the only violet on screen |
| Signal (to be made) | <span class="swatch" style="background:#E8590C"></span> `#E8590C` <span class="swatch" style="background:#FFC857"></span> `#FFC857` | firebolt, embers, pickups, portal, hazards **(T)** |

Rule of thumb: **cool = scenery, warm = gameplay.** If a prop is only decoration, it must not use the signal colours.

### 10.3 Resolution and scale

| | Value | Consequence |
|---|---|---|
| Camera | orthographic, size 5.625, 16:9 (until 0.21: 4.5) | the screen shows **20 × 11.25 units**. On a 1080-line screen one tile pixel is exactly 3 × 3 screen pixels and one character pixel 2 × 2 |
| Background layers | drawn for 16 × 9 units (512 × 288), scaled by 1.25 | one image fills the screen again |
| Environment art (tiles, backgrounds, props) | 32 pixels per unit | one tile is one unit |
| Characters | 48 pixels per unit | the hero (about 86 pixels tall in the source art) stands about 1.8 units tall |
| Import settings | point filtering, no compression | pixels stay sharp |

Characters therefore have smaller pixels than the environment (mixed pixel density). This is accepted for the sample project: it keeps the hero in proportion to the platforms without redrawing any art.

### 10.4 References

- **Environment:** *Woods Tileset and Background* by karsiori sets the look of level 1; the tower (level 2) and the boss arena have to match its palette and its 32-pixel tile size.
- **Characters:** the LuizMelo packs (hero, monsters, boss) share one drawing style and one frame layout, so all characters use the same scale and the same animation list.
- **Games:** see the comparable games in section 1; for art, the reference is the readability of *Shovel Knight*: flat backgrounds, bright characters, clear silhouettes.

### 10.5 Mockups

Both pictures show the Game view of the sample project at the end of chapter 3 of the course: final art at final scale, before the hero is added.

**Figure 1:** the start of level 1, drawn for the first camera size: one screen is 16 × 9 tiles; the top of the ground is 2 tiles above the bottom edge of the screen.

<p class="figure"><img class="shot" src="img/gdd-mockup-01-start.jpg" alt="Mockup: the start of level 1" width="560"></p>

**Figure 2:** the raised ground and the first stone platform (around x = 31). The top of the platform is 2 tiles above the raised ground, inside the 3-tile jump limit (section 6.1).

<p class="figure"><img class="shot" src="img/gdd-mockup-02-platform.jpg" alt="Mockup: raised ground and a stone platform" width="560"></p>

Open questions after the mockups: the ground is very dark against the near bushes (a lighter rim or a light on the hero may be needed, see lighting below); the signal colours are not on screen yet.

### 10.6 Readability, lighting, animation

- **Readability rules:** the hero and the enemies are always brighter than the background; hazards use red or orange; interactable objects glow or animate.
- **Lighting:** a dim global light with point lights on the hero's staff, braziers, firebolts and the portal.
  As built (0.7): two dim global lights per level, one for the playfield and a darker one for the background, so the hero stays brighter than the scenery. The portal, the ember shards and the spores glow too. The checkpoint braziers are dark until the hero touches them; all others are scenery and always lit.
- **Animation list (hero):** idle, run, jump, fall, attack 1 (staff), attack 2 (cast), hit, death.

All art in the sample project comes from CC0 packs (section 14). Packs may be recoloured to fit the palette.

---

## 11. Audio

| Category | Content |
|---|---|
| Music | one loop per level (calm forest, tense tower), boss theme, short win and lose jingles |
| Hero | footsteps, jump, land, staff swing, firebolt cast, burst, hit, death |
| Enemies | goblin alert and death, spore shot, eye dive, skeleton block, boss teleport |
| World | pickup, potion, key, door, chest, checkpoint, portal hum |
| UI | hover, click, denied, pause |

Music and sound effects have separate volume controls. Sound effects vary slightly in pitch so repeated sounds do not become tiring.

---

<!-- pdf-page-break -->

## Part III: Production

> How the game gets built and how it reaches its players: the technology, the scope and schedule, the borrowed assets, and the release. This part changes most often during the project.

## 12. Technical overview

| Topic | Decision |
|---|---|
| Engine | Unity 6.7 LTS (6000.7), Universal 2D template (URP, 2D Renderer) |
| Language | C# |
| Packages | Input System, Cinemachine, TextMeshPro (uGUI), 2D Tilemap Extras, 2D Pixel Perfect |
| Target platforms | Windows x64, Web |
| Target frame rate | 60 FPS |
| Input | Input System, one Input Actions asset with a Player and a UI action map |
| Physics | 2D physics; fixed timestep 0.02 s |
| Version control | Git, hosted on GitHub; one tag per finished chapter of the course |

**Scenes**

| Scene | Content | Loaded |
|---|---|---|
| `MainMenu` | menu UI | single |
| `Core` | game manager, audio manager, event system | additively, stays loaded during play |
| `UI` | HUD, pause, inventory, game over | additively, on top of a level |
| `Level01`, `Level02`, `Boss` | tilemaps, enemies, pickups, spawn point, camera boundary | additively, one at a time |

As built (0.7): `Core` and `UI` are one scene (`UI`), because the game manager only drives the panels and the clock. A level is loaded normally (single) and then pulls the UI scene in next to itself, so a level can also be started directly in the editor. The music object lives in the levels and survives scene changes.

**Builds** (measured at version 0.17, 1 MB = 1,000,000 bytes)

| Build | Folder | Zip or download | Notes |
|---|---|---|---|
| Windows, release (Mono) | 151 MB | 47 MB | the engine is about two thirds of it |
| Windows, development | 228 MB | 80 MB | never given to players |
| Web, Brotli | 23 MB | 23 MB | itch.io limits: 1,000 files, 500 MB in total, 200 MB per file |

- Scene List order: `MainMenu`, `Level01`, `Level02`, `Boss`, `Victory`, `UI`. `Sandbox` is never built.
- The Web build uses its own page template (`Assets/WebGLTemplates/Cinderwood`). Without its `autoSyncPersistentDataPath` line the saves are lost when the page is reloaded.
- `P` is the second pause key, because browsers use Esc to leave full screen.
- Company Name must be final before the first public build: save folders depend on it.

**Physics layers:** Default, Ground, Player, Enemy, PlayerAttack, EnemyAttack, Pickup, Hazard, Trigger.

**Sorting layers (back to front):** Background, Midground, World, Characters, Effects, Foreground.

**Tags:** Player, Enemy, Checkpoint.

**Data assets (ScriptableObject):** item definitions, ability definitions, hero definitions. Balancing values in sections 3–4 live in these assets and in prefab fields, not in code.

**Folder structure**

```
Assets/
  _Project/
    Art/            Sprites, Tiles, Animations, Materials
    Audio/          Music, Sfx
    Data/           Items, Abilities, Heroes
    Prefabs/        Player, Enemies, Hazards, Pickups, UI, Effects
    Scenes/
    Scripts/        Player, Combat, Enemies, Items, Abilities, Core, UI
    Settings/       Input, Rendering
  ThirdParty/       unchanged downloaded packs, each with its licence file
```

**Naming**

| What | Rule | Example |
|---|---|---|
| Scripts, classes | PascalCase, noun | `PlayerHealth` |
| Private fields | `_camelCase` | `_currentHealth` |
| Public members | PascalCase | `MaxHealth`, `TakeDamage()` |
| Events | past tense | `Died`, `HealthChanged` |
| Interfaces | `I` + adjective | `IDamageable` |
| Prefabs, scenes | PascalCase | `Goblin`, `Level01` |
| Sprites, audio | lowercase with hyphens, category first | `hero-run`, `sfx-firebolt-cast` |
| Animator parameters | PascalCase | `Speed`, `IsGrounded`, `Attack` |

---

## 13. Production

### 13.1 Scope

| Tier | Content |
|---|---|
| **Minimum (must ship)** | Wizard with movement, Staff Strike, Firebolt; Goblin, Spore Mushroom; spikes, kill zone; Level 1; HUD with health and mana; game over and restart; Windows and Web build |
| **Target** | Ember Burst and ability bar; inventory with potions, keys, shards; Level 2 with Flying Eye, Skeleton and physics traps; scene flow with Core and UI scenes; main menu, pause, options; checkpoints; audio |
| **Stretch** | Boss arena; hero classes and character select; lights and post-processing; chests and crates; coins as score |
| **Bonus (after release)** | Android port: on-screen controls, HUD scaled for phones, Android build installed on a device |

### 13.2 Milestones

| Milestone | Deliverable | Course chapters |
|---|---|---|
| M1 First playable | the hero runs, jumps, shoots, dies and restarts in a test level | 0–10 |
| M2 Combat | melee, two enemies, HUD, sound, Level 1 built with tilemaps | 11–17 |
| M3 Systems | abilities, inventory, two levels, menus, options, saves | 18–24 |
| M4 Content complete | traps, lights, checkpoints, second hero, dialogue, Level 2 finished, boss, difficulty, game feel | 25–34 |
| M5 Release | Windows and Web builds, playtest fixes, published page | 35 |
| M6 Android port (bonus) | touch controls, phone-sized HUD, Android build, tested on an emulator | 36 |
| M7 Post-production | third hero (the Huntress), crouching, two new places in the levels | 38–39 |

### 13.3 Risks

| Risk | Impact | Response |
|---|---|---|
| Art packs from different authors do not match | the game looks inconsistent | one author for all characters; recolour the environment to the palette; replace a pack early if it does not fit |
| Scope grows (more enemies, more levels) | nothing gets finished | the tier table in 13.1 decides; stretch items start only after the target tier is playable |
| Scene and prefab merge conflicts in Git | lost work | one person edits a scene at a time; everything reusable is a prefab |
| Web build performance (lights, particles) | low frame rate in the browser | lights are a stretch item; particle counts are limited |
| Touch controls make precise platforming harder | the Android port feels unfair | the port keeps coyote time and jump buffering, uses large buttons, and is tested on a real phone before it is called done |
| Balancing takes longer than building | the game is unfair or boring | all numbers are in data assets; a 15-minute playtest after every milestone |

### 13.4 Playtest questions

1. Did the player understand, without being told, when to use Firebolt instead of the staff?
2. Where did the player die most often, and did they think it was fair?
3. Did the player notice the shard counter before reaching the portal?
4. How long did Level 1 take? Target: 3–4 minutes on the second try.

### 13.5 Playtest results

A playtest is worth as much as what it changes. Every remark gets one line here: what the player said, what we found when we measured it, and what we decided. The design sections are updated afterwards, and the change log names the version.

**First playtest, before release (2026-12-25, development build)**

| What the player said | What we found | What we decided |
|---|---|---|
| "I found the button for the gate by accident." | the Use button was not shown anywhere near a locked thing | button prompts at the gate, the portal and people (3.6) |
| "It is not clear what the rune shards are for." | no message at pickup, nothing on the portal shows that shards are missing | pickup messages, shard sockets in the portal, a friendly character who explains it (3.7) |
| "The swinging log should not hurt from above." | the whole log was one hazard | the top is safe and can be ridden (5) |
| "The quick slots belong on the D-pad." | the D-pad was unused | quick slots on the D-pad (7) |

**First public playtest, after release (2026-12-28, Web build of 0.39.1)**

| What the player said | What we found | What we decided |
|---|---|---|
| "Often I can't see whether there is a platform below me." | only 1.1 units were visible below the feet after a jump (1.9 before it), and falling from a high ledge the feet left the screen | the view follows the ground level and falls with the hero: 3.6 units below the feet on the ground, more than 3 while falling from the same ledge (8) |
| "If I climb high and come back, the camera does not return." | the vertical dead zone was 1.8 units high, and the camera stopped at its edge: 0.84 units above its original place | no vertical dead zone; the resting place is fixed above the ground (8) |
| "When crouching, the camera could look lower." | the hero had no way to look down on purpose | crouching for 0.4 s moves the view 3 units down (8) |
| "It could be a little further away." | 16 × 9 units, and at 1080 lines a tile pixel was 3.75 screen pixels wide | 20 × 11.25 units, whole pixels (10.3) |

**What we did not change:** the horizontal camera (nobody complained), the size of the boss arena view, and the levels themselves. A camera problem is solved in the camera, not by moving platforms.

---

## 14. Asset list

Licences were checked on the source pages (2026-12-08, the additions on 2026-12-21). Every pack keeps its licence file in `Assets/ThirdParty/`, and all of them are listed in `CREDITS.md`.

**Licence rule:** CC0 first. Plain CC BY (3.0 or 4.0) is allowed when no CC0 asset fits; the author must then also be credited inside the game, on a Credits screen in the main menu. Not allowed: CC BY-SA, CC BY-NC, Asset Store assets, and anything without a stated licence unless the author gave written permission.

| Use | Pack | Author | Source | Licence |
|---|---|---|---|---|
| Hero (Wizard) | Wizard Pack | LuizMelo | luizmelo.itch.io/wizard-pack | CC0 1.0 |
| Hero (Warrior) | Fantasy Warrior | LuizMelo | luizmelo.itch.io/fantasy-warrior | CC0 1.0 |
| Hero (Huntress) | Huntress 2 (two extra frames and a recoloured arrow by the team) | LuizMelo | luizmelo.itch.io/huntress-2 | CC0 1.0 |
| Goblin, Mushroom, Flying Eye, Skeleton | Monsters Creatures Fantasy | LuizMelo | luizmelo.itch.io/monsters-creatures-fantasy | CC0 1.0 |
| Boss | Evil Wizard 2 | LuizMelo | luizmelo.itch.io/evil-wizard-2 | CC0 1.0 |
| Bolt and teleport flash of the boss | Evil Wizard 3 | LuizMelo | luizmelo.itch.io/evil-wizard-3 | CC0 1.0 |
| Forest tiles, backgrounds, props | Woods Tileset and Background | karsiori | karsiori.itch.io/woods-tileset-and-background | CC0 1.0 |
| Sound effects | RPG Audio, Digital Audio, Interface Sounds, Impact Sounds | Kenney | kenney.nl/assets | CC0 1.0 |
| Music (Level 1) | Calm Track | pmiller | opengameart.org/content/calm-track | CC0 1.0 |
| Crate (whole and broken) | Wooded Crate | GrumpyDiamond | opengameart.org/content/wooded-crate | CC0 1.0 |
| Forest decorations (bushes, pines, rocks, camp props) | Enviroment decorations | CDmir | opengameart.org/content/enviroment-decorations | CC0 1.0 |
| Foreground trees | Sideview Trees Platformer (Tree Set #1) | hernandack | opengameart.org/content/sideview-trees-platformer | CC BY 3.0 |
| Tower tiles and backgrounds (rearranged) | GothicVania Church Pack | ansimuz | opengameart.org/content/gothicvania-church-pack | CC0 1.0 |
| Music (Level 2) | Castle Cellar | Bobjt | opengameart.org/content/castle-cellar | CC0 1.0 |
| Music (boss) | Boss Battle Loop | Pro Sensory | opengameart.org/content/boss-battle-loop | CC0 1.0 |
| Win and lose jingles | Music Jingles | Kenney | kenney.nl/assets | CC0 1.0 |

Made by the team: all ability, item and hero icons, touch buttons; ember, coin, key, potions, rune shard; exit portal, teleport stone, brazier, beacon, gates; bridge, trapdoor, moving platform, swinging log, bounce mushroom, fallen trunk, low beam; goblin hut, old ranger, lantern and its post; the crouching frames of the heroes (rearranged from the packs); two sounds of the boss and two of the bow.

---

## 15. Market and release

> **Why this section is short here.** Cinderwood is free, non-commercial, and exists as the companion project of a course, so it has no sales targets and no marketing budget. A design document still needs this section: who the game is for, where they will find it and why they would come back decide the scope as much as the technology does. A team that builds a game for a competition, a portfolio or a store fills in every point below for real, and usually much earlier than it feels necessary.

### 15.1 Audience

| | |
|---|---|
| Primary audience | players aged 12 and over who like short, skill-based platformers and finish a game in one sitting |
| Secondary audience | students and teachers of the course, who read the project as much as they play it |
| Content | mild fantasy violence, no blood, no chat, no purchases, no data collected |
| Age rating | none applied for. A store assigns one from a content questionnaire; the content above is written to stay in the lowest bands |
| Session | 10–15 minutes for a full run, playable in a browser without installing |
| Languages | English interface; very little text, so translation is cheap |

### 15.2 Positioning

- **One sentence for the store page:** the high concept from section 1.
- **What the first screenshot must show:** the three tools on one ability bar, with an enemy in mid wind-up. That is the picture of design pillar 2.
- **Next to the comparable games** (section 1): shorter and simpler than any of them; its selling point is that it is small, complete and open.

### 15.3 Business model and distribution

| | |
|---|---|
| Price | free; no ads, no in-app purchases |
| Licence | non-commercial; the project and this document are published with the course |
| Web build | a static page: [juhaszzoltan.github.io/cinderwood](https://juhaszzoltan.github.io/cinderwood/) |
| Windows build | built and measured, not published yet; planned as a zip file attached to a release |
| Android build (bonus) | tested on an emulator, not published; planned as an installable file, not submitted to a store |
| What a commercial version would add | a store page with a rating, a price or a demo, and the store's review and refund rules in the schedule |

### 15.4 Release plan

Marketing starts when there is something to show, not when the game is finished. Each milestone of 13.2 produces one thing that can be shown.

| Milestone | What can be shown | Where |
|---|---|---|
| M1 First playable | a ten-second clip of run, jump and Firebolt | course page, class |
| M2 Combat | three screenshots of Level 1, a clip of a goblin fight | repository page |
| M3 Systems | a playable web demo of Level 1 with a feedback form | game page (unlisted) |
| M4 Content complete | a 30–45 second trailer cut from real play, the final description | game page (public) |
| M5 Release | the full game page: description, five screenshots, trailer, controls, credits | game page, repository release |
| After release | a list of fixes from player comments; the Android port as an update | game page |

### 15.5 Keeping players interested

A fifteen-minute game is not played for weeks, so the aim is a second and a third run, and a reason to look at the page again.

- **A better run:** the Victory screen shows time and coins. Both invite a retry.
- **Secrets:** the widest jumps (6.1) are reserved for hidden pickups that a first run will miss.
- **A different hero:** the stretch classes (3.4) change the rhythm of every fight without new levels.
- **Updates as events:** Level 2, the boss and each hero class arrive as separate updates, each with its own short post.

### 15.6 Measuring

| Question | How we find out |
|---|---|
| Do players finish Level 1? | playtests after every milestone (13.4); later the share of feedback forms that mention the portal |
| Where do they stop? | observation in playtests; comments on the game page |
| Does anyone come back? | a second feedback form from the same tester; page views after an update |

For the course the real measure is different: every student finishes a version of their own.

---

<!-- pdf-page-break -->

## Appendix A: Tuning sheet

> **Starting values, not promises.** Everything in this appendix is marked **(T)**, a tuning target: the value the first build starts from. In a studio these numbers do not live in the design document at all but in a spreadsheet or in data files that designers change several times a week, and the document only says what they should feel like (Part I). They are printed here because the chapters of the course build the game from them, and each chapter names the value it uses. In the project they are the serialized fields of the components, set in the Inspector.

### A.1 Movement

| Parameter | Value (T) | Note |
|---|---|---|
| Run speed | 7 units/s | no acceleration curve in the first version |
| Jump height | 3.2 units | about 3 tiles |
| Gravity scale | 3 | faster fall than default, less "floaty" |
| Jump velocity | 13.7 units/s | derived from height and gravity |
| Air time (flat jump) | about 0.93 s | derived |
| Horizontal jump distance | about 6.5 units | derived, at full run speed |
| Crouch height | 1.3 units instead of 1.7 | a gap of 1.5 units can only be passed while crouching |
| Crouch speed | 40% of the run speed | |
| Crouch attack height | 0.4 units lower | the same loss as the height |
| Coyote time | 0.1 s | |
| Jump buffer | 0.1 s | |
| Variable jump | releasing the button early cuts upward speed by 50% | |

The derived and the feel rows show why most of these numbers do not belong in Part I: only the first three are decisions. The rest follow from them, or exist only to make the decision feel right.

### A.2 Health and resources

| Resource | Max (T) | Details (T) |
|---|---|---|
| Health | 10 | a checkpoint restores it fully |
| Mana | 50 | regenerates 5 per second |
| Embers | 3 | awarded for a defeated enemy with a 50% chance |

Invulnerability after taking damage: 0.8 s.

### A.3 Abilities

| Ability | Cost | Cooldown (T) | Effect (T) |
|---|---|---|---|
| Staff Strike | none | 0.4 s | 2 damage in a 1.2-unit arc in front of the player; hits on the 4th frame of the animation |
| Firebolt | 10 mana | 0.5 s | projectile, 14 units/s, 3 damage, lives 2 s, explodes on first hit |
| Ember Burst | 1 ember | 1.0 s | 5 damage to every enemy within 2.5 units, knocks them back |

### A.4 Hero classes (stretch)

| &nbsp; | Wizard | Warrior | Huntress |
|---|---|---|---|
| Health | 10 | 14 | 8 |
| Run speed | 7 | 6.5 | 7.5 |
| Secondary resource | Mana, max 50, 5 per second | Stamina, max 30, 10 per second | Focus, max 40, 6 per second |
| Slot 1 | Staff Strike: 2 damage | Sword Combo: 2, 2, 4 damage | Bow: 8 focus; 0.2 to 0.8 s draw, 1 to 4 damage, 12 to 24 units/s |
| Slot 2 | Firebolt: 10 mana, cooldown 0.5 s | Dash: 15 stamina, cooldown 0.6 s, 16 units/s for 0.2 s | Backstep: 10 focus, cooldown 0.8 s, 14 units/s for 0.18 s |
| Slot 3 | Ember Burst: 5 damage within 2.5 units | Ground Slam: 6 damage within 2 units | Arrow Volley: 5 arrows in 40 degrees, 2 damage each |

### A.5 Inventory and items

| Item | Stack | Effect (T) |
|---|---|---|
| Health Potion | 5 | restores 5 health |
| Mana Potion | 5 | restores 25 mana |
| Iron Key | 3 | – |
| Rune Shard | 3 | – |
| Lantern | 1 | – |
| Coin | – | 100 coins restore 1 health |

Inventory size: 8 slots. A chest drops 1–3 items.

### A.6 Enemies

| Enemy | Health (T) | Damage (T) | Ranges and timings (T) |
|---|---|---|---|
| Goblin | 6 | 2 (contact) | wind-up 0.35 s |
| Spore Mushroom | 4 | 2 (spore) | fires within 8 units, every 2 s; spore speed 6 units/s |
| Flying Eye | 3 | 1 (contact) | wind-up before the dive; aims at the place where the player was when the dive began |
| Skeleton | 10 (0.13; it was 8, but one combo of the Warrior does 8 damage) | 3 (sword) | one strike every 1.8 s at most; shield up for 1 s after being hit |
| Evil Wizard (boss) | 60 (0.14; 40 made the fight too short) | 1 (bolt; it was 2–4, too much for a fight of this length) | see A.7 |

Drops: ember 50%, health potion 15%, mana potion 15%, coin 1–3 always (the Flying Eye: only an ember).

### A.7 Boss

| Phase | Health (T) | Pattern (T) |
|---|---|---|
| 1 | 60–31 | teleport, 1 s pause, 3 bolts in a fan, repeats every 3 s; a bolt does 1 damage |
| 2 | 30–1 | teleports every 2 s, summons 2 goblins once, 5 bolts |

### A.8 Hazards and level elements

| Element | Value (T) |
|---|---|
| Spikes | 2 damage and knockback |
| Swinging log | 3 damage |
| Bounce mushroom | launches the player 6 units up |
| Crate | breaks after 2 hits |

### A.9 Camera and interface

| Element | Value (T) |
|---|---|
| Visible area | 20 × 11.25 units (boss arena: 21.3 × 12) |
| Camera look-ahead | 2 units in the facing direction |
| Height of the view's centre above the ground | 2 units; 3.6 units are visible below the feet |
| Rise without camera movement | 4 units (a jump is 3.2) |
| Look down while falling | as far as the hero has fallen, at most 2 units |
| Look down while crouching | 3 units, after 0.4 s |
| Time to reach a new height | about 0.25 s, 0.15 s while falling |
| Low-health vignette | stays visible at or below 30% health |
| Hit stop | 0.08 s when the hero is hit, 0.04 s when a melee hit lands |
| Touch buttons (Android port), on a 6.3-inch screen | stick 18 mm, Jump 11.6 mm, main abilities 9.5 mm, quick item slots 6 mm (too small, to be improved) |

### A.10 Difficulty

| Multiplier (T) | Easy | Normal | Hard |
|---|---|---|---|
| Hero's maximum health | 1.5 | 1 | 0.7 |
| Rest of enemies between attacks | 1.4 | 1 | 0.7 |
| Chance of random drops | 1.5 | 1 | 0.5 |

---

## Appendix B: Glossary

| Term | Meaning |
|---|---|
| Core loop | the short sequence of actions the player repeats throughout the game |
| Cooldown | the time an ability is unavailable after use |
| Coyote time | a short period after leaving a ledge during which a jump is still accepted |
| Dead zone | the area around the hero in which movement does not move the camera |
| Design pillar | one of the few principles every design decision is checked against |
| Dialogue tree | the texts of a conversation and the answers that lead from one to the next |
| HUD | head-up display: the information shown on screen during play |
| Knockback | a short push away from the source of damage |
| NPC | non-player character: anyone in the game who is not controlled by a player |
| Playtest | a session where someone who did not build the game plays it and the team observes |
| Art bible | the separate document that fixes the look of a game: palettes, character sheets, animation rules |
| Positioning | what the game is next to the games its audience already knows |
| Retention | whether players come back, and what brings them back |
| Scope | how much content and how many features the project includes |
| Stretch goal | a feature that is built only if the planned content is finished early |
| Tuning | changing the numbers of a game after watching people play, without changing its design |
| Vertical slice | a small part of the game finished to final quality |
| Wind-up | the visible preparation before an attack |
