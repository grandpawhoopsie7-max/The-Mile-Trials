CRISP UI - Free Sampler
=======================

20 clean, snappy sound effects for game menus, HUDs, inventories, dialogue, rewards and
mobile UI - plus 4 complete UI style sets (retro 8-bit, sci-fi, fantasy RPG, soft minimal)
that share one set of file names. Version 2.0.

GET THE FULL PACK
  This free sampler has 20 of the 583 sounds.
  The full pack adds the other 563: https://anipixels.itch.io/crisp-ui

WHAT'S NEW
  v2.0 (12 Nov 2026) - free update for everyone who owns Crisp UI
    - 583 sounds, up from 242: 341 added, none removed.
    - Every 1.x file is unchanged: same names, same folders, same audio, byte for byte.
    - 4 complete STYLE SETS with identical file names (36 files each): Retro 8-bit (C major), Sci-Fi (D Dorian), Fantasy RPG (G major), Soft minimal (F major).
    - New folders: Sliders & Drag, Inventory, Loops; new sounds in every 1.x folder except Pickups and Shop.
    - 3 seamless loops: charge, loading, scroll.
    - 102 of the 263 named sounds come in 3 or more takes.
    - Godot 4 sound bank (Godot/): one AudioStreamRandomizer per sound, play() and a style-aware play_ui().
    - sounds.csv (every file with its use, length, loudness and key), Unity notes (README_UNITY.txt).
    - The 341 new sounds also as a natively rendered 48 kHz / 24-bit WAV master (separate download).
  v1.1.1 (4 Nov 2026) - thank-you and rating line in the README.
  v1.1 (5 Oct 2026) - 102 -> 242 sounds.
  v1.0 (28 Sep 2026) - first release, 102 sounds.

FORMATS
  WAV/  44.1 kHz, 16-bit, stereo (for editing / highest quality)
  OGG/  Ogg Vorbis (small files for games and the web)

Every sound is loudness-matched and peaks at or below -1 dBFS; one-shots start on their first sample
(no dead air) and loops join without a click.

TUNING (so sounds do not clash)
  Style - Retro: C major - NES-style pulse, triangle and noise channels, stepped once per frame
  Style - Sci-Fi: D Dorian - FM tones, ring modulation, data chatter, power-up / power-down sweeps
  Style - Fantasy: G major - plucked harp and lute, cast hand bells, oak and iron, parchment and leather
  Style - Soft: F major - felt-mallet taps, rounded plucks and haptic double taps - the calm of a phone OS
  New sounds in the other folders: C major.
  1.x sounds: most chimes and jingles in C major / A minor; a few in E, A or D.

TIPS
  - Sounds ending in _01, _02, _03 ... are takes of one sound: pick one at random each time so repeated clicks and
  -     hovers never sound robotic (the Godot sound bank does this for you).
  - STYLE SETS: the four 'Style - ...' folders hold the SAME file names (click, hover, select, confirm, cancel, error, open, close, toggle_on, toggle_off, slider_tick, notify, text_blip, unlock).
  -     Point your game at another style folder and the whole UI changes sound. Each set is tuned to one key, so
  -     its sounds never clash: Retro 8-bit = C major; Sci-Fi = D Dorian; Fantasy RPG = G major; Soft minimal = F major.
  - Every new sound in the other folders is in C major, like most of the 1.x chimes and jingles. The 1.x sounds were
  -     not all tuned to one key (a few chimes sit in E, A or D): mix freely, they were made to sit together.
  - Tuned ladders are NOT takes: slider_step_01..08, combo_up_01..04, star_01..03 climb in order.
  - hover_*, tooltip_*, text_reveal and the slider / scroll ticks are quiet on purpose: they play constantly.
  - Pairs are made to match: pause / unpause, expand / collapse, modal_open / modal_close, tooltip_show / tooltip_hide,
  -     equip_ring / unequip_item, toggle_*_on / toggle_*_off, slider_grab / slider_release.
  - Loops: everything in the Loops folder loops seamlessly - set your player to loop.
  - sounds.csv lists every file with its folder, family, style, take, loop flag, suggested use, length, peak,
  -     loudness and musical key.

CONTENTS  (name xN = N files: name_01 .. name_0N)
  Buttons (3)
    click_soft  x1  - soft button click
    click_wood  x1  - wooden button click
    hover_soft  x1  - pointer over a button (soft)
  Toggles (2)
    toggle_on  - switch turned on
    toggle_off  - switch turned off
  Feedback (3)
    confirm  x1  - confirm / OK / accept
    cancel  x1  - cancel / back / no
    error  x1  - error / not allowed
  Notifications (1)
    notification  x1  - notification chime
  Menus (2)
    menu_open  - menu opens
    menu_close  - menu closes
  Rewards (3)
    achievement  - achievement unlocked
    level_up  - level up
    level_up_small  x1  - new  - quick level up
  Style - Retro (1)  - C major
    confirm  x1  - new  - confirm / OK
  Style - Fantasy (1)  - G major
    unlock  - new  - unlocked / access granted
  Style - Soft (1)  - F major
    toggle_on  x1  - new  - switch on
  Style - Sci-Fi (1)  - D Dorian
    notify  x1  - new  - notification
  Inventory (1)
    item_swap  x1  - new  - two items swap slots
  Text (1)
    voice_mumble_mid  x1  - new  - dialogue voice, soft mumble (mid)

See LICENSE.txt for usage terms.

Claude (an AI assistant) designed everything in this pack.
Every sound is synthesised from scratch by code it wrote: no recorded samples, no AI audio models.
