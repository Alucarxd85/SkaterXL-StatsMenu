# Skater XL Stats Menu

A mod for **Skater XL**. It adds a menu on the right side of the screen. With it you can change how the game feels, light the skater with a camera light, and make clothes and hair move.

This is a fan-made mod. It is not made by the Skater XL developers.

**Version 0.10.5. Tested on the Skater XL beta, version 1.2.7.8**, on Linux with Proton. It should also work on Windows, but nobody has tested that yet. If something does not work on another version of the game, please tell us.

## What it does

- **Sliders for the game's settings:** gravity, pump, push, pop, flip, grinds and trucks. A slider means "times the normal value". **1.00x is normal.** Flips and body spin can go faster than the game allows.
- **Presets:** save your settings so they come back every time you start the game. **Recommended settings** loads the settings of the person who made the mod. There are also four slots with names you type.
- **Straight pop off grinds:** stops the sideways kick when you ollie out of a grind.
- **Steeze / Style:** where your feet stand and how your legs look in tricks.
- **Time of day:** morning, noon, afternoon, evening or night. Night adds a moon and lights. *(Experimental.)*
- **Camera:** move the camera up, down, left and right, zoom in and out, and turn on a **camera light**. The light shines the way the camera looks, like someone filming you from behind with a flashlight, so the skater is lit from the back. It only shines at night.
- **Animation:** clothes, hair and dreadlocks move a little while you skate. *(Experimental.)*

## What you need first

The mod needs **BepInEx 5**. BepInEx is a free tool that lets Skater XL load mods. It is made by the [BepInEx project](https://github.com/BepInEx/BepInEx) (download page: <https://github.com/BepInEx/BepInEx/releases>). You only install it once.

Then you add the mod itself:

- **Linux:** you build the mod from the source code. One small script (`install.sh`) can do it all for you, including installing Mono if it is missing.
- **Windows:** you copy the ready-made file, `SkaterXLStatsMenu.dll`, into the game.

---

# Linux (Steam)

These steps were written on CachyOS (Arch Linux). On Linux, Steam runs Skater XL with a tool called **Proton**. Proton is made for Windows games, so you need the **Windows** version of BepInEx, even on Linux.

## Part 1: Install BepInEx

**Step 1. Open the game folder.**
In Steam, right-click **Skater XL**, click **Manage**, then **Browse local files**. This is the **game folder**. It has a file called `SkaterXL.exe`. Leave it open.

Usually it is here:

```
~/.local/share/Steam/steamapps/common/Skater XL
```

(With Steam as a Flatpak it is here: `~/.var/app/com.valvesoftware.Steam/.local/share/Steam/steamapps/common/Skater XL`)

**Step 2. Download BepInEx.**
Go to the BepInEx download page: <https://github.com/BepInEx/BepInEx/releases>. Pick the newest version that starts with **5** (for example 5.4.23.x). Do **not** pick a version that starts with 6.

Under **Assets**, download **`BepInEx_win_x64_5.4.23.x.zip`**. The last numbers can be different. The important part is `win_x64`.

**Step 3. Unzip it into the game folder.**
Everything inside the zip must go **straight into the game folder**. Next to `SkaterXL.exe` you must now see:

- `winhttp.dll`
- `doorstop_config.ini`
- a folder called `BepInEx`

Use your file manager ("Extract to...") or this command (change the file name to the one you downloaded):

```bash
unzip ~/Downloads/BepInEx_win_x64_5.4.23.5.zip -d "$HOME/.local/share/Steam/steamapps/common/Skater XL"
```

If it says `unzip: command not found`, type `sudo pacman -S unzip` and try again.

**Step 4. Tell Steam to start BepInEx.**
In Steam, right-click **Skater XL**, click **Properties**, and stay on the **General** tab. Copy this line into the **Launch Options** box exactly as it is:

```
WINEDLLOVERRIDES="winhttp=n,b" %command%
```

Without this line, the game does not load any mods.

**Step 5. Start the game once, then close it.**
BepInEx makes its folders the first time the game starts. Then the game folder should have:

- `BepInEx/core/BepInEx.dll`
- `BepInEx/config/`
- `BepInEx/LogOutput.log`

If you see them, BepInEx works.

## Part 2: Build and install the mod

**First, get the files.** You need `StatsMenu.cs`, `build.sh` and `install.sh` from this project. Put all three in the **same folder**. On this page, click the green **Code** button, then **Download ZIP**, and unzip it. Or use git:

```bash
git clone https://github.com/Alucarxd85/SkaterXL-StatsMenu.git
```

Here we use the `Downloads` folder, so copy the three files there.

### The easy way: one script

Open a terminal and type:

```bash
cd ~/Downloads
bash install.sh
```

Typing `bash install.sh` works even when the file is not marked as "executable". If you would rather start it with a double-click or with `./install.sh`, first make it executable: in your file manager, right-click `install.sh`, open **Properties**, then **Permissions**, and turn on the option that lets the file run as a program. Or type `chmod +x install.sh`.

The script does everything for you:

1. It finds your game and checks that BepInEx is installed (Part 1).
2. It checks if Mono is installed. If it is, it does nothing. If it is not, it installs Mono for you. It works with `pacman` (Arch, CachyOS), `apt` (Debian, Ubuntu), `dnf` (Fedora) and `zypper` (openSUSE), and it asks for your password.
3. It builds the mod and copies it into the game.

When it works, the last lines look like this:

```
Built against the game's own .NET libraries.
Installed: /home/YOUR-NAME/.local/share/Steam/steamapps/common/Skater XL/BepInEx/plugins/SkaterXLStatsMenu.dll

== Done. Start the game and press F9 to open the menu (on a laptop: Fn + F9).
```

Then start the game and press **F9**. If your game is **not** in the normal Steam folder, tell the script where it is:

```bash
GAME="/path/to/Skater XL" bash install.sh
```

### The step-by-step way

Use this if you want to do each step yourself.

**Step 1. Install Mono.**
Mono has the program (`mcs`) that turns the source code into the mod file. Type:

```bash
sudo pacman -S mono
```

On Debian or Ubuntu, type `sudo apt install mono-mcs` instead.

**Step 2. Check that Mono works.**

```bash
mcs --version
```

You should see a version number, like `Mono C# compiler version 6.12`. If you see `command not found`, Mono is not installed. Go back to step 1.

**Step 3. Build the mod and install it.**
Type these three lines, one after the other:

```bash
cd ~/Downloads
chmod +x build.sh
./build.sh
```

- `cd ~/Downloads` goes to the folder with your files.
- `chmod +x build.sh` lets the script run. You only need this the first time.
- `./build.sh` builds the mod and copies it into the game for you.

When it works, the last two lines look like this:

```
Built against the game's own .NET libraries.
Installed: /home/YOUR-NAME/.local/share/Steam/steamapps/common/Skater XL/BepInEx/plugins/SkaterXLStatsMenu.dll
```

If your game is **not** in the normal Steam folder, tell the script where it is:

```bash
GAME="/path/to/Skater XL" ./build.sh
```

**Step 4. Start the game and press F9** to open the menu. (On a laptop, hold **Fn** and press **F9**.)

### To update later

Put the new `StatsMenu.cs` in the same folder and run `bash install.sh` (or `./build.sh`) again. It replaces the old mod.

## If something goes wrong (Linux)

| What you see | What to do |
|---|---|
| `STOP: The Skater XL folder was not found` | Use `GAME="/path/to/Skater XL" bash install.sh`. |
| `STOP: BepInEx is not installed in the game folder yet` | Do Part 1 first, and start the game once. |
| `STOP: No known package manager was found` | Install Mono yourself (Step 1 of the step-by-step way), then run `bash install.sh` again. |
| `mcs not found` | Mono is missing. Run `bash install.sh`, or do Step 1 of the step-by-step way. |
| `Managed folder not found` | The script cannot find your game. Use `GAME="/path/to/Skater XL" ./build.sh`. |
| `BepInEx not found` | BepInEx is not installed yet, or you did not start the game once. Do Part 1, steps 3 and 5. |
| `Permission denied` | Type `chmod +x build.sh` and try again. |
| `bad interpreter` or `^M` | The file was saved on Windows. Type `sed -i 's/\r$//' build.sh` and try again. |
| The game starts, but there is no menu and no `LogOutput.log` | The launch option from Part 1, step 4 is missing or has a typing mistake. |
| The build says it is "retrying" | That is normal. If you see errors about something that "does not exist", copy them and open an issue. |

---

# Windows

You do not need a terminal on Windows. You only copy the ready-made file.

## Part 1: Install BepInEx

**Step 1. Open the game folder.**
In Steam, right-click **Skater XL**, click **Manage**, then **Browse local files**. A File Explorer window opens. This is the **game folder**. It has a file called `SkaterXL.exe`. Leave it open.

Usually it is here: `C:\Program Files (x86)\Steam\steamapps\common\Skater XL`

**Step 2. Download BepInEx.**
Go to the BepInEx download page: <https://github.com/BepInEx/BepInEx/releases>. Pick the newest version that starts with **5** (for example 5.4.23.x). Do **not** pick a version that starts with 6. Under **Assets**, click **`BepInEx_win_x64_5.4.23.x.zip`**. The important part is `win_x64`.

**Step 3. Unzip it into the game folder.**
Open your **Downloads** folder and double-click the zip file. Press **Ctrl + A** to select everything inside it, and drag it into the game folder window. Next to `SkaterXL.exe` you must now see:

- `winhttp.dll`
- `doorstop_config.ini`
- a folder called `BepInEx`

If you see one folder named like the zip file (`BepInEx_win_x64_...`) instead, you went one folder too deep. Open it and move everything inside up into the game folder.

**Step 4. Start the game once, then close it.**
BepInEx makes its folders the first time the game starts. Then the `BepInEx` folder has a `config` folder and a file called `LogOutput.log`. If you see them, BepInEx works.

## Part 2: Add the mod

1. Go to the [Releases](../../releases) page of this project and download **`SkaterXLStatsMenu.dll`**.
2. Open the `BepInEx` folder in the game folder. If there is no `plugins` folder, make one: right-click an empty spot, click **New**, then **Folder**, and call it `plugins`.
3. Drag `SkaterXLStatsMenu.dll` into the `plugins` folder.
4. Start the game and press **F9** to open the menu. (On a laptop, hold **Fn** and press **F9**.)

Nobody has tested the Windows steps yet. If a step does not match what you see, please open an issue and tell us which step it was.

---

# Using the menu

Press **F9** to open the menu. Press it again, or click the blue **X**, to close it.

- Click a page in the list, then move the sliders.
- **Right-click** a slider to put it back to 1.00x (normal).
- **Reset this menu** (at the bottom of each page) puts all the sliders on that page back to normal.
- While your mouse is over the menu, you cannot click the game's own menu behind it.

**Presets page**

- **Save as default:** your settings come back every time you start the game. They are saved in `BepInEx/config/skaterxl-statsmenu.cfg`.
- **Recommended settings:** press **Load** to use the settings of the person who made the mod. Press **Save as default** to keep them. A fresh install starts with these settings (for example gravity 1.54x, flip speed 1.6x, body spin speed 5x). You can press **Load** again at any time to get them back.
- **Reverse to Vanilla:** the game goes back to normal at once. Every slider goes to 1.00x and everything this mod adds is off. Click it again to get your settings back. It is not saved, so the game always starts with it OFF.
- **Save your presets:** four rows. Each row has a name box, a **Save** button and a **Load** button. Click the box, type a name (up to 24 letters) and press **Enter**. **Save** keeps your sliders in that row. **Load** puts them back. **Load** is grey while the row is empty. While you type, the game's keys are paused.

**Camera page**

- The middle of each move or zoom slider is the game's own camera.
- **Keep looking at the skater:** when you move the camera, it turns to keep the skater in view.
- **Camera light:** use the switch and the **Camera light brightness** slider (0 to 200 %, where 100 % is normal). Above 200 % the light looks blocky, so the slider stops there. The light only shines at **night**. For any other time of day it switches off by itself, and it comes back when you pick **Night** again.

# The menu font

The menu uses the **Bebas Neue** font. The letters are built into the mod, so you do not need to install anything. Bebas Neue has capital letters only, so all the text in the menu is in capitals. The font licence is at the end of this file.

# Good to know

- **Clothes, hair and time of day are experimental.** Some custom clothes may look strange. If something looks wrong, open the Animation page and turn **Clothing physics** off, or pick **Default (game)** in Time of day.
- **Time of day:** light that is already built into a map cannot be changed while the game runs. So night is made by darkening the sun, sky and light, and adding lights. It may need the night sliders to look right. If the light looks blocky, lower **Night light limit**. If lights far away stay dark, raise it.
- **The mod only moves your own skater's clothes and hair.** It leaves the pictures in the gear editor alone.
- **Edit skater menu, loading screens and pauses:** the mod takes its clothes and hair off the skater and switches itself off there. It comes back a few seconds after you return to the game. This stops the editor from crashing the game.
- **Pro skaters** get moving clothes and hair too. Some pro skater clothes still go through the pants. This is still being worked on.
- **Short freezes:** if the game stops for a moment now and then, a newer Proton can help.

# Credits

- **[BepInEx](https://github.com/BepInEx/BepInEx)**: the free modding tool that this mod runs on. Get it here: <https://github.com/BepInEx/BepInEx/releases>. Thank you to the BepInEx team.
- **Bebas Neue**: the font of the menu. Its licence is below.


# Licence of the Bebas Neue font

Copyright 2019 The Bebas Neue Project Authors (https://github.com/dharmatype/Bebas-Neue)

This Font Software is licensed under the SIL Open Font License, Version 1.1.
This license is copied below, and is also available with a FAQ at: http://scripts.sil.org/OFL

-----------------------------------------------------------
SIL OPEN FONT LICENSE Version 1.1 - 26 February 2007
-----------------------------------------------------------

PREAMBLE
The goals of the Open Font License (OFL) are to stimulate worldwide development of collaborative font projects, to support the font creation efforts of academic and linguistic communities, and to provide a free and open framework in which fonts may be shared and improved in partnership with others.

The OFL allows the licensed fonts to be used, studied, modified and redistributed freely as long as they are not sold by themselves. The fonts, including any derivative works, can be bundled, embedded, redistributed and/or sold with any software provided that any reserved names are not used by derivative works. The fonts and derivatives, however, cannot be released under any other type of license. The requirement for fonts to remain under this license does not apply to any document created using the fonts or their derivatives.

DEFINITIONS
"Font Software" refers to the set of files released by the Copyright Holder(s) under this license and clearly marked as such. This may include source files, build scripts and documentation.

"Reserved Font Name" refers to any names specified as such after the copyright statement(s).

"Original Version" refers to the collection of Font Software components as distributed by the Copyright Holder(s).

"Modified Version" refers to any derivative made by adding to, deleting, or substituting -- in part or in whole -- any of the components of the Original Version, by changing formats or by porting the Font Software to a new environment.

"Author" refers to any designer, engineer, programmer, technical writer or other person who contributed to the Font Software.

PERMISSION & CONDITIONS
Permission is hereby granted, free of charge, to any person obtaining a copy of the Font Software, to use, study, copy, merge, embed, modify, redistribute, and sell modified and unmodified copies of the Font Software, subject to the following conditions:

1) Neither the Font Software nor any of its individual components, in Original or Modified Versions, may be sold by itself.

2) Original or Modified Versions of the Font Software may be bundled, redistributed and/or sold with any software, provided that each copy contains the above copyright notice and this license. These can be included either as stand-alone text files, human-readable headers or in the appropriate machine-readable metadata fields within text or binary files as long as those fields can be easily viewed by the user.

3) No Modified Version of the Font Software may use the Reserved Font Name(s) unless explicit written permission is granted by the corresponding Copyright Holder. This restriction only applies to the primary font name as presented to the users.

4) The name(s) of the Copyright Holder(s) or the Author(s) of the Font Software shall not be used to promote, endorse or advertise any Modified Version, except to acknowledge the contribution(s) of the Copyright Holder(s) and the Author(s) or with their explicit written permission.

5) The Font Software, modified or unmodified, in part or in whole, must be distributed entirely under this license, and must not be distributed under any other license. The requirement for fonts to remain under this license does not apply to any document created using the Font Software.

TERMINATION
This license becomes null and void if any of the above conditions are not met.

DISCLAIMER
THE FONT SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO ANY WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT OF COPYRIGHT, PATENT, TRADEMARK, OR OTHER RIGHT. IN NO EVENT SHALL THE COPYRIGHT HOLDER BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, INCLUDING ANY GENERAL, SPECIAL, INDIRECT, INCIDENTAL, OR CONSEQUENTIAL DAMAGES, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF THE USE OR INABILITY TO USE THE FONT SOFTWARE OR FROM OTHER DEALINGS IN THE FONT SOFTWARE.
