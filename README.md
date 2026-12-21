# Cinderwood

A [Unity 2D játékfejlesztés](https://github.com/JuhaszZoltan/Unity2DGameDev2026) jegyzet mintaprojektje: egy 2D platformer, amely a jegyzet fejezeteit követve épül fel. Egy varázslótanonc átverekszi magát egy elátkozott erdőn, hogy újra meggyújtsa az őrtorony jelzőtüzét.

**Unity:** 6.7 LTS (6000.7.0f1), Universal 2D

**A játék terve (GDD):** [docs/cinderwood-gdd.pdf](docs/cinderwood-gdd.pdf)

## A projekt fejezetről fejezetre

A `main` ág története a jegyzet fejezeteit követi: minden fejezet végén egy commit rögzíti a projekt aktuális állapotát, és ez a commit címkét is kap (`v0.N` az N. fejezet vége). Ha elakadsz, vagy csak egy későbbi fejezettől szeretnél bekapcsolódni, a megfelelő állapotból indulhatsz.

A táblázat **Állapot** oszlopában a címke a projekt fájljaihoz visz úgy, ahogy a fejezet végén álltak, a „változások” pedig megmutatja, mit adott hozzá az a fejezet az előzőhöz képest.

A teljes történet egyben: [a `main` ág commitjai](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/commits/main).

| Fejezet | Állapot | Mi van benne |
|---|---|---|
| 1. | [v0.1](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.1) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/commits/v0.1) | Üres Universal 2D projekt a saját `Assets/_Project` mappával; `Sandbox` scene a kísérletekhez: `Box`, `Ground`, `Coin` a `Spinner` scripttel |
| 2. | [v0.2](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.2) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/compare/v0.1...v0.2) | Az erdő grafikája (`Assets/ThirdParty/KarsioriWoods`); `Level01` scene hat háttérréteggel, sorting layerek, parallaxis (`ParallaxLayer`), ideiglenes kameramozgatás (`DebugCameraPan`) |
| 3. | [v0.3](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.3) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/compare/v0.2...v0.3) | A csempelap három sprite-ja 9-slicinghez; `Ground`, `Platform`, `PlatformStone` (variant) és `TestBall` prefab; az első pályaszakasz a `Level` alatt, `Ground` layer; `Bouncy` Physics Material 2D |
| 4. | [v0.4](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.4) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/compare/v0.3...v0.4) | A hős grafikája (`Assets/ThirdParty/LuizMeloWizard`, nyolc sprite sheet rácsra szeletelve, pivot a talpnál); `Player` a `Level01` scene-ben és prefabként: Rigidbody 2D, Capsule Collider 2D, `Player` tag |
| 5. | [v0.5](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.5) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/compare/v0.4...v0.5) | A hős animációi (`Assets/_Project/Animations/Player`): `Player_Idle` és `Player_Run` clip, `Player` Animator Controller a `Speed` paraméterrel és a két átmenettel; Animator a `Player` prefabon |
| 6. | [v0.6](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.6) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/compare/v0.5...v0.6) | A hős mozgása: `PlayerMovement` script (Input System *Move* akció, `linearVelocityX`, `flipX`, az Animator `Speed` paramétere); `NoFriction` Physics Material 2D a kapszulán; a `DebugCameraPan` kikapcsolva |
| 7. | [v0.7](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.7) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/compare/v0.6...v0.7) | Ugrás: a *Jump* akció, Gravity Scale 3, talajérzékelés (`Physics2D.OverlapBox`, `Ground` layer), coyote time, jump buffer, változó magasságú ugrás; `Player_Jump` és `Player_Fall` clip, az Animator `IsGrounded` és `VelocityY` paramétere, Any State átmenetek |
| 8. | [v0.8](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.8) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/compare/v0.7...v0.8) | Tűzgolyó: új *Cast* akció (K, jobb egérgomb, gamepad East), `Player` és `PlayerAttack` layer, Layer Collision Matrix, `Breakable` tag; `Firebolt` prefab (Kinematic Rigidbody 2D, trigger collider, `Trail` részecskék), `FireboltExplosion` részecskeprefab, szétlőhető `Crate`; `Firebolt` és `PlayerCaster` script (`Instantiate`, `Destroy`, `OnTriggerEnter2D`, cooldown) |
| 9. | [v0.9](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.9) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/compare/v0.8...v0.9) | Kamera: előbb saját `CameraFollow` script (`LateUpdate`, `Vector3.SmoothDamp`), aztán a Cinemachine csomag (6.7.0): `FollowCamera` (Cinemachine Camera, Position Composer holtsávval, csillapítással és előretekintéssel), Cinemachine Brain a `MainCamera` objektumon, pályahatár a `CameraBounds` objektummal (Box Collider 2D, saját `CameraBounds` layer) és a Cinemachine Confiner 2D bővítménnyel; a `ParallaxLayer` függőlegesen is követi a kamerát; a `DebugCameraPan` component lekerült a kameráról |
| 10. | [v0.10](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.10) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/compare/v0.9...v0.10) | Az első játék: `KillZone` objektum a pálya alatt (Box Collider 2D triggerként, 120×2), `KillZone` script (`OnTriggerEnter2D`, `CompareTag`, `Invoke`, `SceneManager.LoadScene`): a lezuhanó hős után egy másodperccel újraindul a pálya; rendrakás az 1. mérföldkőnél: a már nem használt `DebugCameraPan` és `CameraFollow` script kikerült a projektből |
| 11. | [v0.11](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.11) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/compare/v0.10...v0.11) | Sebzés és élet: `IDamageable` interface, általános `Health` component (`Damaged` és `Died` esemény, sebezhetetlenségi idő, `Kill`), a láda két tűzgolyót bír (a `Firebolt` 3-at sebez), `Spikes` prefab `DamageOnTouch` scripttel (2 sebzés, `OnTriggerStay2D`), a hős 10 életponttal: `PlayerHurt` (visszalökés a `PlayerMovement.Knockback` metódussal, villogás), `PlayerDeath` (az irányítás lekapcsol, a pálya egy másodperc múlva újraindul); a `KillZone` már csak a `Health.Kill` metódust hívja |
| 12. | [v0.12](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.12) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/compare/v0.11...v0.12) | Közelharc és akcióanimációk: `PlayerMelee` script (az *Attack* akció új J billentyűvel, `Physics2D.OverlapCircleAll`, `LayerMask`, piros gizmo a találati körről); a botütés a `Player_Attack` clip Animation Eventjére sebez (`Strike`, 2 sebzés, 0,4 mp cooldown), a tűzgolyó a `Player_Cast` clip eseményére indul (`ReleaseFirebolt`); `Player_Hit` és `Player_Death` clip; az Animator új `Actions` rétege (Override, Weight 1) üres `Empty` alapállapottal és négy Trigger paraméterrel (`Attack`, `Cast`, `Hurt`, `Die`); a hős halálát már animáció jelzi (a `PlayerDeath` nem színez) |
| 13. | [v0.13](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.13) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/compare/v0.12...v0.13) | Az első ellenség és a szünet: goblin a Monsters Creatures Fantasy csomagból (32-es Pixels Per Unit, négy clip, saját Animator Controller `Speed`, `Hurt`, `Die` paraméterrel), `Goblin` script állapotgéppel (`enum`, `switch`: járőrözés, felvezetés, roham, sérülés, halál; észlelés `OverlapBox`, perem és fal `OverlapCircle` vizsgálattal), `Goblin` prefab `TouchDamage` gyerekkel (2 sebzés érintésre); új `Enemy` és `EnemyAttack` layer a Layer Collision Matrixban; a `PlayerMelee` az `Enemy` layert is eltalálja; `GameManager` objektum `PauseController` scripttel: új *Pause* akció (Esc, gamepad Start), `Time.timeScale`, szünet alatt a `Player` action map kikapcsol |
| 14. | [v0.14](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.14) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/compare/v0.13...v0.14) | A lövő ellenség: spóragomba a Monsters Creatures Fantasy csomagból (négy clip, saját Animator Controller `Attack`, `Hurt`, `Die` triggerrel), `SporeMushroom` script (észlelés `Physics2D.OverlapCircle` körrel, időzítő, lövés Animation Eventre, célzás irányvektorral), `Spore` lövedék (`Launch(direction)`, Kinematic test, trigger, két clip); `SporeMushroom` és `Spore` prefab; a Layer Collision Matrixban a Ground és az EnemyAttack layer ütközik (a spóra elakad a talajon); új `Platform_D` kőpárkány a pálya végén, rajta a gomba |
| 15. | [v0.15](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.15) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/compare/v0.14...v0.15) | A HUD és a szünetpanel: `HUD` vászon (Canvas, Scale With Screen Size 1920 × 1080) a hős életcsíkjával (`HealthBar` script, Filled típusú Image, TextMeshPro felirat), sebzésjelzővel (`DamageFlash`) és gombos szünetpanellel (Resume, Restart; a `PauseController` új `Resume` és `RestartLevel` metódusa); a `Health` új `HealthChanged` eseménye; lebegő életcsík az ellenségek fölött (`EnemyHealthBar` prefab World Space vászonnal, a `Goblin` és a `SporeMushroom` prefabba ágyazva, az első találatig rejtve); `HUD` prefab; a TextMesh Pro alapkellékei (`Assets/TextMesh Pro`) |
| 16. | [v0.16](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.16) · [változások](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/compare/v0.15...v0.16) | Hang: CC0 hangok a Kenney RPG Audio, Digital Audio és Interface Sounds csomagjából és zene (Calm Track) az `Assets/ThirdParty` mappában; `MainMixer` Audio Mixer `Music` és `Sfx` csoporttal; `Music` objektum (Play On Awake, Loop); a hős hangjai: `PlayerSounds` script (`PlayOneShot`; a `PlayerMovement` új `Jumped` és `Landed` eseménye; lépés, suhintás és varázslat Animation Eventre a `Player_Run`, a `Player_Attack` és a `Player_Cast` clipen); a `FireboltExplosion` és a `Spore` prefab Play On Awake hangja; `HealthSounds` script és `OneShotSound` prefab a sérülés és a halál hangjához a `Player`, a `Goblin`, a `SporeMushroom` és a `Crate` prefabon; a felület hangjai (a gombok On Click () listája, a `PauseController` szünet- és folytatáshangja); a hős Restart Delay értéke 1,5 |

## Csatlakozás egy fejezetnél

Ha a jegyzet egy későbbi fejezeténél kezdenéd, abból az állapotból indulj, ahol az előző fejezet véget ért: az N. fejezet kiindulóállapota a `v0.(N-1)` címke. Az 1. fejezet üres projektből indul, ahhoz nem kell semmit letölteni.

| Ezt a fejezetet követnéd | Kiindulóállapot | Letöltés Gittel | Git nélkül |
|---|---|---|---|
| 2. | [v0.1](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.1) | `git clone --branch v0.1 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.1.zip) |
| 3. | [v0.2](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.2) | `git clone --branch v0.2 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.2.zip) |
| 4. | [v0.3](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.3) | `git clone --branch v0.3 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.3.zip) |
| 5. | [v0.4](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.4) | `git clone --branch v0.4 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.4.zip) |
| 6. | [v0.5](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.5) | `git clone --branch v0.5 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.5.zip) |
| 7. | [v0.6](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.6) | `git clone --branch v0.6 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.6.zip) |
| 8. | [v0.7](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.7) | `git clone --branch v0.7 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.7.zip) |
| 9. | [v0.8](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.8) | `git clone --branch v0.8 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.8.zip) |
| 10. | [v0.9](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.9) | `git clone --branch v0.9 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.9.zip) |
| 11. | [v0.10](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.10) | `git clone --branch v0.10 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.10.zip) |
| 12. | [v0.11](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.11) | `git clone --branch v0.11 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.11.zip) |
| 13. | [v0.12](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.12) | `git clone --branch v0.12 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.12.zip) |
| 14. | [v0.13](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.13) | `git clone --branch v0.13 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.13.zip) |
| 15. | [v0.14](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.14) | `git clone --branch v0.14 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.14.zip) |
| 16. | [v0.15](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.15) | `git clone --branch v0.15 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.15.zip) |
| 17. | [v0.16](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/tree/v0.16) | `git clone --branch v0.16 https://github.com/JuhaszZoltan/Unity2DCinderwood2026.git` | [zip](https://github.com/JuhaszZoltan/Unity2DCinderwood2026/archive/refs/tags/v0.16.zip) |

A klón a címke állapotán áll, ág nélkül („detached HEAD”). Ha innen saját munkát kezdesz, előbb hozz létre egy ágat: `git switch -c sajat-munka`. A zip csak a fájlokat tartalmazza, történet nélkül.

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
