# Assignment 03 – Bonus features

All bonus work lives on the `bonus` branch. The minimal version is frozen on the `minimum` branch.

## Build the scenes
1. Open the project in Unity 6000.3.11f1 (wait until scripts compile).
2. Menu bar → **Bonus → Build All Bonus Scenes**.
3. Scenes appear in `Assets/BonusScenes/`. Each one is a copy of `01_basicNavigation`
   (XR Origin, teleport floor, anchors). Your original scenes are not touched.

| Scene | Bonus | What to show in the video |
|---|---|---|
| B_a_HeavyAndUnderwater | a (0.3) | Brown cube lags behind the hand (heavy). Blue cube moves slowly and sinks slowly when released (underwater). |
| B_b_SuperheroThrow | b (0.3) | Kinematic cube, a light throw sends it flying far. |
| B_c_Space | c (0.3) | Release cubes in the air: they float. Push them, they drift and bump into each other. |
| B_d_TwoHandScale | d (0.3) | Grab with both controllers, pull apart / push together to scale. |
| B_e_Sphere | e (0.2) | Grab the Unity sphere. |
| B_f_AssetStoreProp | f (0.3) | Watering can from the Kitchen Set (Asset Store) on the table: grab it. |
| B_gh_ColorOnSelect | g (0.4), h (0.3) | Grey by default, green when grabbed, red when released. Left cube changes itself (g). Right cube also changes the cylinder next to it (h). Wired in Inspector → XR Grab Interactable → Interactable Events. |
| B_il_Kitchen | i (0.5), l (0.7) | Kitchen (fridge + counters along the back wall, dining table in the middle). 5 props on the shelf on the left: plate, bowl, cup, tea jar, spoon stand. Teleport around, then move them one by one onto the dining table. |
| B_j_SixCubes | j (0.6) | For each of the 6 cubes on the right: pick up, throw, catch with the other hand, place on the white area on the left. |
| B_k_Lighting | k (0.2) | Four coloured point lights (red, blue, green, amber). |
| B_m_RubiksCube | m (1.0) | 27 coloured grab-interactable cubes assembled as a 3x3x3 cube on a pedestal. |

Pink materials after importing an asset: Edit → Rendering → Materials → Convert Selected Built-In Materials to URP.

## Submission (zip, deadline 8 Jan 2027 23:59)
- One .mp4 recorded with OBS from **Oculus Mirror**, showing the features in order.
- `bonus.txt`:

```
Bonus points implemented: a, b, c, d, e, f, g, h, i, j, k, l, m
Notes:
- a: brown cube = very heavy, blue cube = underwater (slow, sinks slowly)
- g/h: grey default, green on select, red on deselect; right cube also changes the cylinder next to it
- m: 3x3x3 cube built from 27 XR Grab Interactable cubes
```
