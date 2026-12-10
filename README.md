# Cinderwood

A [Unity 2D játékfejlesztés](https://github.com/JuhaszZoltan/Unity2DGameDev2026) jegyzet mintaprojektje: egy 2D platformer, amely a jegyzet fejezeteit követve épül fel. Egy varázslótanonc átverekszi magát egy elátkozott erdőn, hogy újra meggyújtsa az őrtorony jelzőtüzét.

**Unity:** 6.7 LTS (6000.7.0f1), Universal 2D

## A projekt fejezetről fejezetre

A `main` ág története a jegyzet fejezeteit követi: minden fejezet végén egy commit rögzíti a projekt aktuális állapotát. Ha elakadsz, vagy csak egy későbbi fejezettől szeretnél bekapcsolódni, a megfelelő commitból indulhatsz.

| Fejezet | Mi van benne |
|---|---|
| 1. | Üres Universal 2D projekt a saját `Assets/_Project` mappával; `Sandbox` scene a kísérletekhez: `Box`, `Ground`, `Coin` a `Spinner` scripttel |
| 2. | Az erdő grafikája (`Assets/ThirdParty/KarsioriWoods`); `Level01` scene hat háttérréteggel, sorting layerek, parallaxis (`ParallaxLayer`), ideiglenes kameramozgatás (`DebugCameraPan`) |
| 3. | A csempelap három sprite-ja 9-slicinghez; `Ground`, `Platform`, `PlatformStone` (variant) és `TestBall` prefab; az első pályaszakasz a `Level` alatt, `Ground` layer; `Bouncy` Physics Material 2D |
| 4. | A hős grafikája (`Assets/ThirdParty/LuizMeloWizard`, nyolc sprite sheet rácsra szeletelve, pivot a talpnál); `Player` a `Level01` scene-ben és prefabként: Rigidbody 2D, Capsule Collider 2D, `Player` tag |
| 5. | A hős animációi (`Assets/_Project/Animations/Player`): `Player_Idle` és `Player_Run` clip, `Player` Animator Controller a `Speed` paraméterrel és a két átmenettel; Animator a `Player` prefabon |
| 6. | A hős mozgása: `PlayerMovement` script (Input System *Move* akció, `linearVelocityX`, `flipX`, az Animator `Speed` paramétere); `NoFriction` Physics Material 2D a kapszulán; a `DebugCameraPan` kikapcsolva |
| 7. | Ugrás: a *Jump* akció, Gravity Scale 3, talajérzékelés (`Physics2D.OverlapBox`, `Ground` layer), coyote time, jump buffer, változó magasságú ugrás; `Player_Jump` és `Player_Fall` clip, az Animator `IsGrounded` és `VelocityY` paramétere, Any State átmenetek |
| 8. | Tűzgolyó: új *Cast* akció (K, jobb egérgomb, gamepad East), `Player` és `PlayerAttack` layer, Layer Collision Matrix, `Breakable` tag; `Firebolt` prefab (Kinematic Rigidbody 2D, trigger collider, `Trail` részecskék), `FireboltExplosion` részecskeprefab, szétlőhető `Crate`; `Firebolt` és `PlayerCaster` script (`Instantiate`, `Destroy`, `OnTriggerEnter2D`, cooldown) |
| 9. | Kamera: előbb saját `CameraFollow` script (`LateUpdate`, `Vector3.SmoothDamp`), aztán a Cinemachine csomag (6.7.0): `FollowCamera` (Cinemachine Camera, Position Composer holtsávval, csillapítással és előretekintéssel), Cinemachine Brain a `MainCamera` objektumon, pályahatár a `CameraBounds` objektummal (Box Collider 2D, saját `CameraBounds` layer) és a Cinemachine Confiner 2D bővítménnyel; a `ParallaxLayer` függőlegesen is követi a kamerát; a `DebugCameraPan` component lekerült a kameráról |
| 10. | Az első játék: `KillZone` objektum a pálya alatt (Box Collider 2D triggerként, 120×2), `KillZone` script (`OnTriggerEnter2D`, `CompareTag`, `Invoke`, `SceneManager.LoadScene`): a lezuhanó hős után egy másodperccel újraindul a pálya; rendrakás az 1. mérföldkőnél: a már nem használt `DebugCameraPan` és `CameraFollow` script kikerült a projektből |
| 11. | Sebzés és élet: `IDamageable` interface, általános `Health` component (`Damaged` és `Died` esemény, sebezhetetlenségi idő, `Kill`), a láda két tűzgolyót bír (a `Firebolt` 3-at sebez), `Spikes` prefab `DamageOnTouch` scripttel (2 sebzés, `OnTriggerStay2D`), a hős 10 életponttal: `PlayerHurt` (visszalökés a `PlayerMovement.Knockback` metódussal, villogás), `PlayerDeath` (az irányítás lekapcsol, a pálya egy másodperc múlva újraindul); a `KillZone` már csak a `Health.Kill` metódust hívja |
| 12. | Közelharc és akcióanimációk: `PlayerMelee` script (az *Attack* akció új J billentyűvel, `Physics2D.OverlapCircleAll`, `LayerMask`, piros gizmo a találati körről); a botütés a `Player_Attack` clip Animation Eventjére sebez (`Strike`, 2 sebzés, 0,4 mp cooldown), a tűzgolyó a `Player_Cast` clip eseményére indul (`ReleaseFirebolt`); `Player_Hit` és `Player_Death` clip; az Animator új `Actions` rétege (Override, Weight 1) üres `Empty` alapállapottal és négy Trigger paraméterrel (`Attack`, `Cast`, `Hurt`, `Die`); a hős halálát már animáció jelzi (a `PlayerDeath` nem színez) |

## Megnyitás

1. Telepítsd a Unity Hubot és benne a Unity 6.7 LTS szerkesztőt (a jegyzet 1. fejezete lépésenként leírja).
2. A Unity Hub **Projects** oldalán az **Add** gombbal add hozzá a letöltött mappát, majd nyisd meg.
3. Az első megnyitás percekig tart: a Unity ekkor építi fel a `Library` mappát, amely szándékosan nincs a repóban.
4. Ha a megnyitás után üres jelenetet látsz, nem hiányzik semmi: a Unity ilyenkor nem tudja, melyik jelenettel kezdjen. A Project ablakban nyisd meg az `Assets/_Project/Scenes` mappát, és kattints duplán a jelenetre.

Ha a Hub más szerkesztőverziót ajánl fel, válaszd a 6000.7-es sort: újabb verzióval megnyitva a projekt átalakul, és visszafelé már nem nyitható meg.

A `Library`, a `Temp`, a `Logs` és a `UserSettings` mappát a `.gitignore` kihagyja: ezeket a Unity minden gépen újra létrehozza.

## Felhasznált grafika

A projekt mások szabadon felhasználható (CC0) munkáira épül; a szerzők és a források a [CREDITS.md](CREDITS.md) fájlban vannak.

## Közreműködők

Összeállította: [Juhász Zoltán](https://www.linkedin.com/in/juhaszzoltan/).

Készült a [BMSZC Verebélÿ László Technikum](https://www.verebelyszki.hu/) számára.
