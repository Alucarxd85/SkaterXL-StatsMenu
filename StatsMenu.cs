// Skater XL Stats Menu v0.10.5 - BepInEx 5 plugin.
//
// A right-side, two-level in-game menu (F9 key; Fn + F9 on laptops) that scales Skater XL's own gameplay settings live.
// Main list -> pick a category -> a second page opens with the sliders. Blue X (top right) closes it.
//
// Every slider is a MULTIPLIER on the value the game started with, so no knowledge of the game's units
// is needed. 1.00x = stock. Right-click a slider to reset it. The tick mark on each slider is 1.00x.
// "Save as default" (Presets) writes BepInEx/config/skaterxl-statsmenu.cfg, which is re-applied on launch.
//
// 0.10.5 (0.10.4 with one slider removed): "Baby pop force" (Pop settings) is gone: the game's babyPopForce has no effect in the game. A saved
//    value for it in a default or a preset is ignored. The unused field sStyleDetail (a build warning) is gone too.
//
// 0.10.4 (0.10.3 with the texts of the menu simplified): written in short, plain English so that anyone can follow them: the explanations
//    under the sliders, the notes, the messages at the bottom and the status lines (Time of day, Style, Hem collision, Straight pop). Technical
//    details (the counts of lamps found, error names) stay in LogOutput.log. Removed: the note about skinny jeans and NoPhysicsWords on the
//    Animation page, the long camera light note and the "Camera light on." message (the slider note says the light works at night only; one
//    short line shows when it is off for that reason). "Scan skater meshes" is now "Save clothes report". The names of the sliders are
//    NOT changed (they are the keys of the saved presets), nor the ON / OFF word at the end of the switch rows.
//
// 0.10.3 (0.10.2 with one change): the camera light only shines at night. With any other time of day (Default, Morning, Noon, Afternoon,
//    Evening) it is switched off by itself, and it comes back when Night is picked again. The switch keeps the position you gave it. Under
//    the light slider the menu says so when the light is off for that reason. (CamLightNight: the menu asked for Night and the map is at night.)
//
// 0.10.2 (0.10.1 with one change): the "Camera light brightness" slider now stops at 200 % (it went to 400 %). Tested in the game: above 200 %
//    the light is so strong that it blocks up and pixelates. A saved value above 200 % is brought down to 200 % when the settings load.
//
// 0.10.1 (0.10.0 plus a camera light; fisheye and first person view are gone again). Written from the game's code, NOT tried in the game yet:
//    Fisheye and First person view were taken out (the sliders for them, the two switches and all the code behind them). New in the Camera menu:
//    "Camera light": a switch and a "Camera light brightness" slider. It adds a spot light (HDRP, in candela) that sits on the camera and shines
//    the way the camera looks, like someone filming you from behind with a light on, so the skater is lit from the back. The brightness is
//    counted from the sun's strength and the night exposure, the same way the street lamps of the night mode are, so 100 % is a sensible light
//    in the daytime and at night (the slider went from 0 to 400 % in 0.10.1; since 0.10.2 it stops at 200 %). The light follows the camera after the move / zoom sliders were applied.
//    The switch is saved in the config (Camera section, "Light"); the slider goes into presets and defaults like the other sliders.
//
// 0.10.0 (0.9.11 plus a new "Camera" menu): Camera up / down, Camera left / right (up to 6 m each way) and Camera zoom (1/5x to 5x, a lens zoom).
//    The middle of a slider is the game's own camera. "Keep looking at the skater" (default on) turns the camera to keep the skater in the
//    picture while it moves. The game writes the camera's local position and rotation into its own data every physics step (CameraController.
//    CollectData / ApplyData), so the camera is never changed for good: StatsMenuLateHook (execution order 32000) calls CameraLate after every
//    other LateUpdate, which moves the camera for that frame's picture, and CamEndOfFrame (WaitForEndOfFrame) puts everything back after the
//    picture was drawn, before the next physics step. Nothing is changed while Reverse to Vanilla is on or a scene is changing.
//
// 0.9.11 (0.9.10 plus two small changes): the "(ON)" next to the time of day that is on (Time of day menu) is blue like the other ON / OFF words,
//    and the explanation line under "Save your presets" (Click a box, type a name...) is gone, the boxes say it themselves.
//
// 0.9.10 (0.9.9 plus the colours below; nothing else was touched):
//    The Save and Load buttons are the same blue as the X (they were black; a darker blue under the mouse), and the word ON or OFF at the end of
//    every switch row ("Clothing physics: ON", "Reverse to Vanilla: OFF" ...) is drawn in that blue too (white while the row is under the mouse,
//    since the row turns blue then).
//
// 0.9.9 (0.9.8 plus the changes below; only the Presets page of the menu was touched, nothing about the skater, cloth, hair or light):
//    (1) Presets > "Recommended settings" with a Load button: puts every slider on the author's own values (the same ones a fresh install
//    starts with, see ShippedDefaults). Only the sliders change; "Save as default" keeps them.
//    (2) Presets > "Save your presets": four rows, each with a name box, a Save button and a Load button on the same line (it was three slots
//    with two long rows each). The Load button is grey while the slot is empty. Slot files 1-3 of 0.9.8 are still read. Messages
//    ("Saved to ...", "Loaded ...") are shown at the bottom of the menu where they stay in view while the list is scrolled.
//
// 0.9.8 (0.9.5 plus the changes below; the 0.9.6 and 0.9.7 builds were not kept, so this is built on 0.9.5. Only the look of the menu was touched: the
//    skater, cloth, hair and time-of-day code is exactly as in 0.9.5):
//    (1) Font. Bebas Neue v2.000 (2018, SIL Open Font License) is BUILT INTO the plugin as a glyph picture (an atlas, see BuildBitmapFont), so
//    nothing has to be installed. The menu draws its text itself through Txt (a textured rectangle per letter, with kerning and word wrap);
//    Bebas Neue has capitals only, so lower case is drawn as capitals. Setting Appearance/UseBuiltInFont (default true); when it is off, or the
//    picture cannot be built, an installed font is looked for as before (PreferredFont, then FontNames, then the game's default font).
//    (2) Save slots have names: Presets > Slots shows a text box per slot (drawn by the menu itself) ("Save to <name>", "Load <name>"). The names are in
//    config/skaterxl-statsmenu-slotnames.cfg. While a name field has the focus the game's keyboard input (Rewired) is paused so the typed keys do
//    not reach the game; it is given back when the field loses the focus, the menu closes or the plugin is disabled. Setting
//    Typing/PauseGameKeys (default true).
//    (3) Click-through. While the mouse is over the menu, the game's own menu cannot be clicked: the game's GraphicRaycasters (Unity UI) are switched
//    off for as long as the mouse is on the menu, and switched on again when it leaves or the menu closes. Setting Appearance/BlockClicksBehind
//    (default true). The menu is as wide as the game's own menu now, and its width is a setting: Appearance/PanelWidth (default 640 = the width of the game's own menu on a 1080-high screen, measured on the user's screenshot).
//
//    (4) Shipped defaults = the author's own settings (from his config files): every slider starts where he keeps it (see ShippedDefaults) when
//    there is no config/skaterxl-statsmenu.cfg yet ("Save as default" still writes that file and then wins), and Clothing/Enabled, Hair/DreadsMove and
//    GrindPop/AlsoOnCoping are on by default. A config file that already exists keeps its own values (BepInEx never changes them).
//
// 0.9.5 (0.9.4 plus the changes below; from the 0.9.4 log (LogOutput 288a6047) and the user's message: the game freezes for about a second now and
//    then; the preset pro skaters (Evan Smith, Tom Asta, Brandon Westgate, Tiago Lemos) get no animation and their shirts and hoodies clip through
//    their pants):
//    (1) Freezes. In the log every "its cloth was reset" line of the spike guard (a hoodie, 3311 particles) is followed by "Slow frame: 1-2 s"
//    (12 of 12 slow frames after the map load, and the same in the 0.9.3 log): switching a Cloth off and on re-creates it, which is slow
//    under Proton. The second step of the spike guard is now a "settle": every particle is held at the model's position for half a second
//    (leash 0, see WriteLeash) and the leash then eases back, without re-creating the cloth. The real reset (off/on) only happens if the
//    spikes are back 6-12 s after a settle. The log has "Timing: ... took N ms" lines (a cloth update over 60 ms, a reset), the slow-frame lines
//    (now up to 40) say how many garbage collections ran since the last one, and a spike fix counts as "the mod's last cloth work".
//    (2) Pro skaters. There is no log of one yet, so: every piece on the skater is listed once in the log ("Skater piece: 'name' (parent, vertices,
//    bones, Skater_ bone yes/no, shown/hidden): top / pants / hair / left alone / name not known"), a piece with an unknown name is looked at by its
//    shape up to 3 times (3 s apart; it was once, and a skater that was not posed yet at that moment was never looked at again), and the name
//    words hoody, pullover, cardigan, bomber, windbreaker, anorak (tops) and chino, slacks (pants) are known.
//
// 0.9.4 (0.9.3 plus the changes below; from the logs of a 0.9.3 session (LogOutput, Player.log, Proton log) and 2 screenshots; the user: the game
//    crashes after the edit-skater menu and the mod is not off there, some shirts look stiff while the Santa Cruz tee looks right, the right
//    leg of the pants sometimes stops moving):
//    (1) The mod is switched off by SCENE. The edit-skater menu is a scene called "SkateShop" and the loading screen one called "LoadingScene"
//    (both are in the logs). While one of them is loaded, and for 3 s after the last scene change, nothing of the mod is on the skater: cloth,
//    hair and body shapes are taken off at once, none are made (a cloth that was being made is dropped), and the time of day is left alone.
//    Time stopping on a black loading screen after a scene change keeps it off for as long as that lasts. Config Clothing/SwitchOffScenes
//    (default "LoadingScene,SkateShop"; needs Clothing/SwitchOffWhenPaused on). The old rule (time stopped for 2 s) stays. The log of 0.9.3
//    showed cloth being made on the preview skater in the menu, and a shirt's cloth being made at the start of the loading screen.
//    (2) Tees: no wrist hold. The log shows tees (1092 particles) with "closest to a wrist 7-12 cm" and 270-300 held particles plus 300-490 faded
//    ones: the hands hang next to the hem, so the hem sides counted as cuffs and were pinned. The one Santa Cruz make-up that looked right was the
//    one where the nearest particle was 15.7 cm away (nothing held). Light tops without "long" in their name now never get a hold; hoodies keep it.
//    (3) Chino pants: the end of the legs that is the ankle is also told from the pants' own bones (the ones farthest from the hips bone) when
//    the gap between the legs is not clear and the humanoid skeleton says nothing; that was the "could not tell which end is the ankle" case, where
//    the old height measure ran along the wrong axis and one leg stayed pinned. The remake (0.9.3) is no longer used for chinos just because
//    the rest-space check failed (their legs are measured in the cloth's own space anyway; the log showed 4 useless rebuilds in a row), only when
//    the legs could not be measured.
//
// 0.9.3 (0.9.2 plus the change below; from the logs of 0.9.1 and 0.9.2 sessions; the user: after the edit-skater menu the back of hoodies,
//    shirts and long sleeves barely moves):
//    (1) The clothes are made again after the edit-skater menu (0.9.1), and in every one of those three rebuilds the log says "the
//    rest-space measurement looked wrong ... measuring in the current pose instead" for a garment (the first make-up at the start never did).
//    That fallback measures the garment in the wrong frame, so its back, front and hem are in the wrong places: the back barely moves.
//    Now a garment whose shape cannot be measured properly is taken off and made again about 2 s later (up to 4 tries per garment),
//    and the rebuild after the menu waits 1.5 s (was 0.5 s). After the 4th try the old fallback is used, as before.
//
// 0.9.2 (0.9.1 plus the changes below; from the log of a 0.9.1 session and the screenshots; lights, shirts, pants untouched):
//    (1) Female hair is left alone (config Hair/FemaleHairPhysics, default off): hair pieces called fhair..., and any hair when the
//    skater's body piece is called female_..., get no cloth at all, so they look exactly as the game draws them. The cloth made black
//    and silver patches on the female hairs (even on the parts that were pinned to the head), ragged braids and triangles on dreads, and
//    every version since 0.8.8 only changed how it moved, not that. Turned on, female hair gets what 0.9.1 gave it.
//    (2) The skater's body piece was taken for hair: its name is "male_Light Black Hair" (the hair colour is in the name), the word
//    "hair" made it hair, and the whole body (14 000 particles) got hair cloth for a while after a change in the gear editor. Body pieces
//    (male_... / female_...) are never hair now.
//    (3) Spikes on tops (shoulders, armholes): the log shows the gentle fix (forget the motion) again and again within seconds while
//    the user's fix was a new session mark. The third spike fix within a minute is now a full reset of that cloth (switched off and on),
//    which is what a respawn does, and the guard gives up after 24 resets (was 12).
//
// 0.9.1 (0.9.0 plus the changes below; from the log of a 0.9.0 session and the screenshots; lights, shirts, pants untouched):
//    (1) Ponytails (the name says ponytail / braid / plait): the swing bone of 0.9.0 is gone (the game's hair meshes cannot be
//    read, so it never worked). The ponytail is cloth again, but only the tail moves, and it moves as one rope: the whole head of
//    hair is pinned exactly to the head (no leash at all) and the tail's leash grows in a straight line from nothing where the tail
//    starts to the full reach at its end. The tail is found in the hair's own rest space (x across the head, y up, metres), from the
//    lowest point upwards in 2 cm bands, as long as the hair is no wider than 10 cm, and only its middle column moves. It is stiff
//    (bending 0.9) with more damping (0.5). Finding a ponytail by its shape (0.8.8) is gone too: it measured in the cloth's own
//    space, which is not lined up with the head, and called most of the hair "tail". If no tail is found, the lowest 30% of the
//    hair moves instead and the log lists the widths it saw.
//    (2) The mod switches itself off while the game is paused for more than 2 seconds (the edit-skater menu, which was crashing
//    the game): all cloth, hair and body shapes are taken off, and made again half a second after the game runs. Config
//    Clothing/SwitchOffWhenPaused.
//    (3) The log lists once per hair its mesh, its materials (shader, colour) and the other renderers on the same head, to find out
//    why some hair changes colour. Nothing is changed for that yet.
//
// 0.9.0 (0.8.9 plus the changes below; from the log of a 0.8.9 session and the screenshots; lights, shirts, pants untouched):
//    (1) Ponytails: a braided ponytail (or any ponytail whose name says ponytail / braid / plait and whose mesh has a narrow tail)
//    now moves as ONE piece. Cloth moves every vertex on its own, so the strands of a braid drifted apart. The tail gets one extra
//    bone (the vertices below the point where the hair is gathered are skinned to it, blended in over 5 cm) and that bone swings like
//    a stiff pendulum hanging from the head: it lags behind the head's movement, trails back with speed, hangs a little more
//    towards the ground when the head tilts. The top and sides of that hair stay with the head. No cloth is used on it. If the hair
//    mesh cannot be read or has no narrow tail, the 0.8.8 cloth movement is used and the log says why ("Ponytail: ... no swing bone").
//    The "Dreadlock swing" and "Hair motion" sliders scale it.
//    (2) Night, Famoso playground: the picture around the map is two objects, BD_01 and BD_02. BD_01 has a collider, so it was never
//    dimmed. Names with "bd_" are backdrops now, and a very big, tall glowing object (100 m, 60 m tall, no ground) is dimmed even
//    with a collider.
//    (3) Dreadlocks and fast movement (the triangles appear when the skater goes fast): the push on the dreadlocks is held to
//    9 m/s^2, they follow the body a little less (world velocity 0.45, acceleration 0.5), the speed boost of the leash is 2.0 (was
//    2.4) and the longest leash 6.5 cm (was 8). The tear watch runs every 0.4 s, finds tears from 2 cm (was 3) and holds a torn
//    piece for 1.2 s (was 2.5 s, which looked like a freeze). If pieces keep coming apart (three times within 20 s), the body shapes at the
//    neck and upper back are taken off that hair for 20 s and the log says so, to see whether the shapes cause it.
//
// 0.8.9 (0.8.8 plus the changes below; found in the log of a 0.8.7 session):
//    The invisible body shapes (they keep hoodie and shirt hems out of the pants, and dreadlocks and ponytails off the back) were
//    lost for good after the skater was rebuilt (a gear change): "Body collision is unavailable: the skater has no humanoid Animator"
//    was logged once and the mod never tried again, so tops sank into the pants from then on. Now a failed build is tried again
//    every 3 s, with every clothed piece in turn (a piece of an old, hidden skater is skipped), and the skater's humanoid
//    Animator is also looked for in the whole skater, not only above the piece. The female check also works the other way
//    round (back to normal size when the skater changes to male gear).
//
// 0.8.8 (0.8.7 plus the changes below; the lights, the shirt and pants animation and the working slider values are not touched):
//    (1) Dreadlocks: the small triangles are most likely pieces of a dreadlock that come away from the rest (the cloth does not know
//    which particles belong together). Every 0.6 s the mod now looks for neighbouring particles that have been pulled much further
//    apart than they were at rest, puts them back where the model has them and holds them there for 2.5 s; a particle that does it
//    again and again also gets a smaller leash. A cloth with a lost particle (not a number) is reset. Dreadlocks and ponytails
//    also get no friction, no sleeping and no continuous collision (a cloth that falls asleep stops moving).
//    (2) Night, backdrops: a picture or panorama around the map that is not lit by the map's light (an "unlit" shader or a glowing
//    material, 25 m or bigger, no collider) is dimmed at night like the other backdrops.
//    (3) A braided ponytail (the name has "ponytail", "braid" or "plait", or its lowest part is a narrow tail; config Hair/PonytailWords)
//    moves as one piece like the dreadlocks (same wind, same inertia, gravity), and the top and sides of that hair are held almost
//    still. The "Dreadlock swing" slider scales it too.
//    (4) Hair physics is no longer added while the game is paused (the gear editor): a cloth made while time stands still showed
//    wrong shading (half of the hair silver, half black).
//    (5) A skater whose gear says "female" (names that start with f + hair, shirt, pants...) gets bigger hem shapes at the hips and
//    thighs (x1.2), so tops stay out of skinny jeans and tight pants. The log says when it happens.
//
// 0.8.7 (0.8.6 plus the changes below; the lights, the pants animation and the working slider values are not touched):
//    (1) Evening now looks like the Encinitas map: the sun is as high as the one of Encinitas (about 20 degrees, from the map's own
//    direction), a little warm, and the whole picture is a little darker than the map's own. The sky stays close to the map's own.
//    The log line "sun is ..." now also says the sun's colour and height, and the log lists the sky exposure that was changed.
//    (2) Sleeves: the end of a hoodie or long sleeve is held completely still for 16 cm up from the wrist (it was 12 cm) and then
//    fades out over 16 cm more, and a held particle now has a leash of exactly 0.
//    (3) Spikes on tops: a particle may not be much freer than the particles around it (its leash can only grow by 0.8 cm for every
//    cm of distance), and a particle that sticks out again and again is remembered and held closer to the body. The log tells
//    where on the garment such a spot was found (side, height, depth) when it happens.
//    (4) Dreadlocks: stiffer strands (bending 0.6 instead of 0.3, damping 0.45) and less of the head's own acceleration, so the
//    tips no longer kink into small triangles; smaller gravity; a stronger and livelier wind that sweeps the dreadlocks from
//    side to side and up and down while you roll; a longer swing that grows with speed; and a smoother difference between
//    the dreadlocks (it no longer changes from one strand to the next).
//
// 0.8.6 (0.8.5 plus the changes below; the lights, the pants and shirt animation and the working slider values are not touched):
//    (1) Evening: the sky is darker (sky exposure -1.9 instead of -1.2) and the picture a little warmer.
//    (2) "Body spin speed" goes up to 5x (it was 3x). The game's AddSkaterTurnTorque has no limit of its own on this value.
//    (3) The gear editor: while you browse the editor the game makes preview copies of gear (names like 000_skinned_Hair, on another
//    skeleton, up to 27 000 cloth particles each). They no longer get cloth physics: only garments on the skater's own skeleton
//    ("Skater_..." bones) do, and nothing above 20 000 vertices. The spike guard and the safety net also wait while the game is paused
//    (the editor): a paused cloth stands still, and a still cloth looked like spikes, so the guard kept switching it off and on.
//    A "Slow frame" line in the log names the mod's last work when a frame takes more than 0.6 s.
//    (4) Dreadlocks: gravity (they hang down again after a gust and no longer pile up against each other), a smoother and less regular
//    wind (three slow noises, a slow sideways drift, smoothed over about a tenth of a second) and a small difference in how far each
//    dreadlock may swing.
//    (5) Sleeves: a long sleeve that ends up to 14 cm above the wrist is held still at its end like the cuff of a hoodie
//    (it used to need to end within 7 cm), and the held part is a little longer (12 cm instead of 10).
//    (6) The log now lists the values the mod read from the game (what Reverse to Vanilla puts back).
//
// 0.8.5 (0.8.2 plus three small changes; the light code, the cloth, hair and pants code are not touched; 0.8.3 and 0.8.4 were not
// used, so this one is built on 0.8.2):
//    (1) "Flip speed": the game adds at most 9 degrees to the board's flip every step (PlayerData.AdvanceBufferedFlip clamps it),
//    so from about 1.38x on the slider did nothing more. Above 1.38x the limit now grows with the slider (by the square root of
//    slider / 1.38, so 3.00x flips about 1.5 times as fast as the game's own limit). At 1.38x and below, and in Reverse to
//    Vanilla, the game's own method runs, so nothing changes there.
//    (2) Night, backdrops: far scenery is now dimmed too when it (a) uses a shader with "vista" in its name or has "vista" in its
//    own name (30 m and more), or (b) is 1000 m or more wide, 100 m or more tall and has no collider (a far mountain or skyline;
//    ground, water and roads by name are left alone). This is what the mountains of Camp Easy Day (shader shaderVistaMeshes,
//    names SM_BG_...) and the second sky cylinder of AppleWood needed.
//    (3) Night, lamps: the lamp posts of Encinitas (mPosterOneLight_..., mPosterTwoLight_...) are found by name.
//
// 0.8.2 (0.8.1 plus changes to the Time of day menu only; nothing else is touched):
//    (1) Blocky patches under a ceiling: the game's lighting (HDRP) keeps only about 60 lights for each small tile of the screen
//    and drops the rest in blocks. With lamps burning up to 450 m away plus the ceiling and wall lights, a tile that looks from
//    a near ceiling to a far street went over that. Now the lights reach less far (lamps 260 m, building lights 200 m, ceiling
//    lights 80 m at 1.00x of "Night light limit", which scales the reach and the count together), lamps and ceiling lights
//    have a smaller range, ceiling lights are thinner (one per 8 m) and our lights no longer light the fog (it made blocky
//    glows too).
//    (2) The lights are there as soon as Night is chosen: the map is looked through when the menu is opened (before, only
//    when Night was chosen), and at the start of the night a quick sweep shoots rays from about 1800 places at street level
//    within 350 m, so the building lights and ceiling lights of the whole neighbourhood are found at once, not only
//    where the camera has looked. A new sweep starts when you are more than 200 m from the last one.
//
// 0.8.1 (0.8.0 plus changes to the Time of day menu only; nothing else is touched):
//    (1) The glowing square panes are gone. A building now only gets a light: a soft round glow on the wall, like the ones in
//    the "better lights" picture. There are fewer of them (about one in ten places on a wall), they sit at random places, and
//    only on walls of something at least 8 m tall and 8 m wide (a building, not a fence, pole, car or sign).
//    The slider "Lit windows" is now "Building lights".
//    (2) The lights stay on. Before, only the 64 nearest lights burned, within 100 to 110 m, so they went off behind you.
//    Now every light keeps its own light object while it is wanted: lamps burn up to 450 m away, building lights to 350 m,
//    ceiling lights to 130 m, and what the rays find around the camera is remembered (up to 500 building lights and 150
//    ceiling lights; only the farthest ones are forgotten when there are more). A new slider "Night light limit" sets how many
//    lights may burn at once (1.00x = 240; lower it if the game gets slow).
//
// 0.8.0 (0.7.9 plus changes to the Time of day menu only; nothing else is touched):
//    (1) The old "Evening" is now "Afternoon" (same look). The new "Evening" is darker, a sunset that is not too red.
//    (2) Night, windows: the map's buildings are often one big merged mesh, so they cannot be found one by one (the 0.7.9 log
//    found 0 buildings). Now rays are shot from the camera at the walls around it, mostly where it looks; where a flat wall is
//    at least one floor above the ground, a window pane sits on a grid, so the windows come in rows, and some of them glow
//    ("Lit windows"). They appear within a few seconds of switching to Night and follow the camera.
//    (3) Night, ceiling lights: rays are shot upwards around the skater; under a ceiling (garage, tunnel, overhang) a light is
//    placed about every 5 m, so the fixtures that glow also light the floor and walls.
//    (4) Night, lamps and light posts: 5 times as strong as in 0.7.9 (the slider "Night light strength" now goes to 3.00x).
//    (5) Night, backdrops: the 0.7.9 rule dimmed 1064 objects, many of them parts of the map (cars, benches, trash) because of
//    their glow properties. It is replaced by: only an object that is 80 m or more wide, has no collider (a picture has none)
//    and surrounds the camera (the 360 picture) or is a huge thin card, or one named backdrop / background / skyline /
//    panorama. The colour properties of its materials are dimmed, whatever the shader calls them. The log lists the first 25
//    objects of 80 m and more with the shader, whether they surround the camera and whether they have a collider, so a missed
//    backdrop can be named.
//
// 0.7.9 (0.7.8 plus changes to the Time of day menu only; nothing else is touched):
//    (1) Evening is less red and brighter, and is called "Evening" (no more "(golden hour)").
//    (2) Night: the lamps and light posts shine brighter and further (about twice as strong, 32 m range, up to 32 lit at once).
//    (3) Night: windows on buildings. Most maps do not name their windows, so the plugin now looks for buildings (big, tall,
//    solid meshes) and puts glowing window panes at random places on their walls (from the mesh itself when the game lets it
//    be read, otherwise by shooting rays at the building's colliders), with a soft light at the nearest ones. The panes use a
//    copy of one of the map's own materials made black with an emissive colour. "Lit windows" says how many of them glow.
//    (4) Night: backdrops. Flat pictures and domes in the distance are drawn by the game without lighting, so they stayed as
//    bright as in the day. Big self-lit objects (unlit or emissive, thin and wide, or 60 m and more) and objects named
//    backdrop / background / skyline / panorama are dimmed at night through a property block (nothing in the map is changed,
//    and Default puts them back). New slider "Backdrop brightness". Each one found is written to LogOutput.log.
//
// 0.7.8 (0.7.7 plus two additions; the cloth, hair, pants and steeze code are not changed):
//    (1) Presets: "Reset everything to stock" is now "Reverse to Vanilla: ON / OFF". ON puts every slider at 1.00x and
//    switches off everything this plugin adds (clothing, hair and dreadlock physics, straight pop off grinds, the style tweaks,
//    the same-steeze fix and the time of day), so the game plays as it ships; the other menus are locked meanwhile. OFF gives
//    your own settings back exactly as they were. It is not saved: the game always starts with it OFF.
//    (2) New menu "Time of day": Default (the game's own light), Morning, Noon, Evening and Night. Skater XL
//    renders with Unity's HDRP, so this works on the sun (turned, tinted and scaled) and one overlay volume (colour, exposure,
//    the baked ambient light and the sky). Night adds a moon, and puts lights at street lamps, lamps and fixtures that glow
//    (found by name and by emissive material) and at some of the windows; only the ones near the camera are lit at a time, and
//    the map's own lights near you are raised. The three night sliders (Night brightness, Night light strength, Lit windows)
//    can be moved live. Everything is reached by reflection and every step can fail on its own; what was found and what failed
//    is shown in the menu and written to LogOutput.log ("Time of day: ..."). Baked light maps cannot be changed while the
//    game runs, so the overlay dims them as a whole; night may need tuning with the sliders.
//    (3) A line in LogOutput.log for each combination of control type, stance and switch the pop steeze fix has seen.
//
// 0.7.7 (0.7.6 plus four fixes; the cloth, hair and pants animation themselves are not changed):
//    (1) "Foot clearance" (Steeze / Style, Flips and shuvits): while the board flips or spins in the air, a foot that is off
//    the board is kept out of it (above or below the deck, beside it, past its ends), so shuvits, 360 flips and varials do
//    not push the feet through the board. It only works in the air and only moves the foot targets, like the other style
//    tweaks. 1.00x = on, 0 = off, 2.00x = a wider gap.
//    (2) spikes in hoodies, shirts and long sleeves: a "spike guard" looks at every top about every two seconds and compares
//    each cloth particle with the particles around it. A normal garment never has a particle sticking out further than its
//    leash allows; when several do, and it is still so two looks later, the cloth is first told to forget its motion and, if
//    that does not help, switched off and on again once (the same thing the old safety net did when a cloth blew up). The
//    animation is not touched while nothing is wrong. Each fix is written to LogOutput.log.
//    (3) dreadlocks: they used to lean on the end of their leash while the wind was steady and then stay there; the blow-back
//    now breathes with slow noise so the tips keep swinging with speed, and the same spike guard looks after them. A cloth
//    that the safety net switched off (five resets) is now tried again after 20 seconds instead of staying off for good.
//    (4) Steeze in every stance: with the game's own control type the right stick drives the LEFT leg in goofy riding and in
//    switch riding (the other two combinations: the left stick does), but the game gives the leg that "pops" its full steeze
//    by stick only as if the right stick always drove the right leg. So in two of the four combinations (goofy regular and
//    regular switch) the wrong leg got it. This is now corrected, so the four combinations behave the same. Config:
//    [Style] SameSteezeInEveryStance (true).
//
// 0.7.6 (0.7.5 with one default changed, nothing else): the menu key now starts as F9 (it was Insert). If you already have
//    a config file the key in it is kept, so nothing changes for you. A new install opens the menu with F9; to use another
//    key, change ToggleKey in BepInEx/config/local.skaterxl.statsmenu.cfg.
//
// 0.7.5 (0.7.4 plus one slider, nothing else): "Pants motion" in the Animation menu, from 0 (pants held completely still)
//    to 1.00x (how much the pants moved in 0.7.4, which is the most it allows). It scales how far the legs of any pants
//    (chinos, denim, sweatpants, shorts) may move away from the body, so it is a smaller range than "Cloth looseness" and
//    only affects pants. Right-click it to go back to 1.00x; "Save as default" keeps your setting.
//
// 0.7.4 (0.7.0 with two changes, nothing else): (1) the bone ollie is removed completely (menu rows, settings and code).
//    (2) the pants change of 0.7.3 is taken out again: denim, sweatpants, shorts and everything else are measured exactly as in
//    0.7.0. Only the chino pants (the game's "mpants_" garments: Blank, Dickies 874, Dickies Foy, Element Sawyer chinos) are
//    treated differently. Their mesh lies along another axis, and 0.7.0 measured how far down the leg a particle is along the
//    wrong one on most spawns (the log said "measuring in the current pose instead"), which freed up to 80% of the cloth, so
//    the pants were too loose and clipped, and the two legs did not move alike. Now the leg axis of a chino is the longest
//    side of the cloth, the ankle end is the end where the two legs are apart (the skeleton decides if that is unclear), and
//    each leg is measured from its own hem to the waist, so both legs get the same animation in every stance. No more than
//    55% of the cloth may move (the share that looked right in 0.7.0), so they cannot get looser than that. The log line
//    "chino pants measured along the legs" shows the axis, the end, and the particles and free particles of each leg (the two
//    legs should be close). If the legs cannot be told apart, the old measure is used, still limited to 55%.
//
// 0.7.0: (1) shirts: every top that is not a hoodie, jacket, coat or sweater (long sleeves and button shirts included, which
//    have more than 2000 particles) now gets the light-top treatment the tees had, so the back of all of them moves like the
//    "Santa Cruz Screaming Hand Tee" does. Hoodies are unchanged. (2) pants: the legs are found from the hips down to the
//    feet in the garment's own rest space, so chinos whose mesh is turned (legs along another axis) move on both legs in every
//    stance. (3) forearm spikes: the hold at the wrists now fades out over 10 to 30 cm from the hand instead of 8 cm, and tees
//    (whose sleeves end far from the wrist) get no wrist hold at all. (4) new menu "Steeze / Style": Nose foot position and Tail
//    foot position (where the feet stand on the board while pushing, riding and tricking), Trick leg reach (how far the legs
//    stretch while the board flips or spins), and the six game leg settings moved there from Animation settings (the bone ollie
//    that 0.7.0 had was removed in 0.7.3). All of it
//    works by moving the two foot targets right after the game has worked them out (Harmony postfix on PlayerData.PrepIK), so
//    nothing builds up and switching it off restores the stock animation at once. (5) the menu: names and values are laid out so
//    names are no longer cut off, and a name or list row that is still too long is set in a smaller size.
//
// 0.6.10: no animation at the wrists. On long sleeves and hoodies the cloth within 9 cm of either wrist is held exactly
//    where the model puts it (no wind, swing, billowing or push-out), and the hold fades out over the next 8 cm up the
//    forearm, so the cuffs no longer slide into the hands. It is measured from the hand bones, so short sleeves, which end
//    far from the wrist, are not affected. The log has one line per garment: "N particles at the wrists are held still"
//    or "no sleeve reaches the wrists".
//
// 0.6.9: the back of shirts and long sleeves moves in every stance, like it does in goofy, and over the whole back.
//    Everything that decides "where is the back of this shirt" is now worked out in the garment's own rest space
//    (the space of its mesh: front = +Z), through the torso bone it is skinned to and that bone's bind pose, instead of
//    in the pose the skater was in when the cloth was made or from the hips' direction in the world. So the back mask
//    (height, depth, width), the surface directions, the direction of travel and the push on the back all agree with
//    each other whichever foot is forward. The push on the back is taken from that same bone (it came from the hips'
//    front before, which can point the other way in one stance, so the push went into the body). The back mask also
//    reaches further out to the sides on shirts and long sleeves (the hoodie is unchanged). The log shows, per
//    garment, "follows the torso bone '...'" and "Measured in the garment's own pose".
//
// 0.6.8: regular and switch stance now behave like goofy. Two causes are fixed: (1) a shirt's middle was taken from its
//    bounding box in the pose the skater happened to be in when the cloth was made, so one half of the torso counted as a
//    sleeve and moved freely and the other half did not, and which half the wind hit depends on the stance; the middle
//    is now the middle of the central half of the particles, and the log line for each garment shows it ("Middle x").
//    (2) if the skater is mirrored with a negative scale for the other stance, "front" came out as "back" (the push on
//    a shirt's back pointed the wrong way); the sign of the hips' transform now corrects it. Also: the hem push-out margin
//    is 1.2 cm at 1.00x (it was 3.5 cm; your 0.00x setting works too), and a change of direction is picked up in half a
//    second instead of 0.8.
//
// 0.6.7: shirts: the back no longer swells in a one-second loop. The gusts came from two sine waves, so they repeated;
//    they now come from smooth noise that never repeats and runs faster the faster the skater goes. The extra push on a
//    shirt's back keeps changing direction (back, up, across) so the cloth ripples instead of swelling as one block, the
//    leash across the back has a smooth uneven pattern, and shirts fold a little more easily. The once-a-second safety check
//    of all garments now looks at two garments per frame at most (it was one small hitch every second).
//
// 0.6.6: (1) wrists: the new wrist shapes made odd, flared cuffs on hoodies and long sleeves; they are smaller now and end
//    at the wrist, and there is a switch, Wrist collision ON/OFF. (2) shirts and long sleeves (about 1000 particles; the
//    hoodie has 3300) hardly moved: their back may move twice as far and they get an extra push along the back of the
//    torso that grows with speed. (3) pants clipping under the hem of a top: a second bar across the hips, 30% of the way
//    down the thighs, covers the front of the pants between the legs; the hip bar is a little larger. (4) dreadlocks swing
//    more the faster you go (up to 2.1x the leash), react to jumps (a pop pushes them down, they float up in the air and
//    drop on landing) and have their own slider, Dreadlock swing. If the skater is rebuilt the dreadlocks find the head
//    bone again.
//
// 0.6.5: (1) the frame where the clothing and hair "reset" while riding: the leash was re-painted every time the speed
//    or the direction of travel changed a little (every push), which makes Unity snap the cloth. It now only changes
//    after the speed has settled at a new level (standing / rolling / fast), the new leash eases in over a second or two,
//    normals are read once so a re-paint gives the same result, and nothing is written when nothing changed.
//    (2) hem and cuffs: the waist shape is back to full size, a bar across the hips covers the sides of the hips, the
//    thigh shapes are larger and reach half-way down the thigh, there are new shapes at the wrists, and the hem and the
//    cuffs may be pushed out by up to 3.5 cm (was 2.5 cm). (3) dreadlocks: they are blown straight back from the HEAD
//    (found through the head bone), not from the torso or along the line of travel; every dreadlock tip may swing, not only
//    the back half; the head's own movement swings them too; the log lists where the dreadlocks are and which may move.
//
// 0.6.4: (1) the "Cloth back movement" slider is gone. The back of shirts and hoodies now moves as part of the whole
//    garment: the lower back moves almost like the hem and the movement fades out smoothly up to the shoulders (no
//    separate patch, nothing taken from the normals), and the random flutter is a third weaker. (2) dreadlocks: they are
//    blown straight back from the body instead of along the line of travel (the skater rides sideways, so the real wind
//    pushed one side of the dreadlocks into the neck); the shapes on the shoulders are gone, only the upper back and neck
//    remain.
//
// 0.6.3: (1) hair: the slider's maximum (1.00x) is now the amount that was 0.4x before (more made the hair come away
//    from the scalp), and it starts there. The slider is called "Hair motion" so an old saved value is not applied twice.
//    (2) spikes in the middle of the back: the waist and thigh shapes are smaller and sit towards the front, away from
//    the back of the shirt, and the middle of the back may move at most 4.5 cm (was 8 cm). (3) dreadlocks: they may
//    swing on both sides of the head, not only straight behind it; the shapes on the arms are replaced by one across the
//    shoulders; new switch "Dreadlock collision" to test whether the shapes hold a side still.
//
// 0.6.2: (1) spikes in shirts and hoodies: the collision shapes for shirts now cover only the waist and the upper
//    thigh (sleeve cuffs and hands no longer collide with the lower thigh) and use continuous collision when Unity has it.
//    If spikes remain, switch "Hem collision" OFF to find out whether it is the cause. (2) hair: the whole head of hair
//    moves a little (top, sides, back), the tips most; the front stays put. (3) dreadlocks swing more at the back and are
//    kept out of the back, neck and arms by invisible shapes. (4) Hair/BlockWords in the config switches off the physics
//    of a custom hair that wobbles the ears or neck.
//
// 0.6.1: hair now moves only at the tips (0.6.0 let most of the hair move, so it came away from the scalp). Hair that
//    sits on the scalp stays pinned; the lowest part of the hair moves a little, mostly at the back. Dreadlocks stay
//    completely still unless "Dreadlocks move" is switched on (Hair/DreadsMove in the config).
//
// New in 0.6.0:
//  - Hem collision (replaces the whole-body collision of 0.5.0, which did not work well): only the bottom edge of
//    shirts, hoodies and long sleeves (custom clothing included) collides with invisible waist and upper-thigh shapes,
//    so the hem stays out of the skater's waist and the top of the pants. Switch: Hem collision ON/OFF; sliders:
//    Collision shape size, Hem push-out.
//  - Skinny jeans, tight pants and tank tops get no cloth physics (config: Clothing/NoPhysicsWords). Custom clothing is
//    sorted into top / pants by name words (ExtraTopWords / ExtraLegWords) or, failing that, by its shape.
//  - Hair physics (experimental): gentle movement of the hair from speed, jumps and pushes. Longer hair moves more;
//    dreadlocks move only at the back. Switch: Hair physics ON/OFF; slider: Hair movement.
//
// 0.4.2: the middle of the back of hoodies and shirts now moves while riding, and the inside of sleeves is held
// off the torso (fitted long sleeves clipped). New sliders: Cloth back movement, Cloth sleeve clearance, plus a
// "Back panel side" switch in case the model's front and back are the other way round.
//
// 0.4.1: the clothing moves more the faster the skater goes (bigger leash, stronger breeze, more flutter), and
// the side of each garment that faces the wind is held close to the body so it does not push into the skater.
//
// 0.4.0: the clothing physics was reworked. No gravity (no sagging), a short leash with Unity's backstop
// (no sinking into the body), a gentle speed-based breeze, and a safety check that resets a garment whose cloth
// blows up. Still toggled with Clothing physics ON/OFF in the Animation menu.
//
// 0.3.1: "Straight pop off grinds" (Grind settings). Skater XL adds a sideways kick to every ollie
// out of a grind (PlayerData.OnPop(float, Vector3) multiplies up + side * 0.75 by the pop force). This
// plugin patches that one call with Harmony so the pop goes straight up along the rail unless the stick is
// pushed left or right.
//
// All field paths were checked against SkaterXL.Gameplay.dll (public float fields).
// Build with build.sh (needs Mono's `mcs`).

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using BepInEx;
using BepInEx.Configuration;
using SkaterXL.Gameplay;
using UnityEngine;

namespace SkaterXLStatsMenu
{
    // 0.10.0: runs after every other LateUpdate (execution order 32000), so the camera settings are put on the camera last.
    [DefaultExecutionOrder(32000)]
    public class StatsMenuLateHook : MonoBehaviour
    {
        public Action Late;

        private void LateUpdate()
        {
            if (Late != null) Late();
        }
    }

    [BepInPlugin("local.skaterxl.statsmenu", "Skater XL Stats Menu", "0.10.5")]
    public class StatsMenuPlugin : BaseUnityPlugin
    {
        // ---------------------------------------------------------------- data model
        private class Stat
        {
            public string Group;
            public string Label;
            public string Note;                         // small grey text under the slider
            public float Min = 0.25f;
            public float Max = 3f;
            public float Mult = 1f;                     // what the slider edits
            public float Baseline;                      // value the game started with
            public Func<GameplayController, float> Read;
            public Action<GameplayController, float> Write;
            public Func<float, string> Fmt;             // 0.10.0: how the slider shows its value (null = "value   1.00x")

            public void Apply(GameplayController gc)
            {
                if (gc != null && gc.settings != null) Write(gc, Baseline * Mult);
            }
        }

        private enum ItemKind { Slider, Header, Note, Action, Name, Load }

        private class Item
        {
            public ItemKind Kind;
            public Func<string> Text;
            public Stat Stat;
            public Action Click;
            public bool Free;                           // stays usable while Reverse to Vanilla is on
            public int Slot;                            // 0.9.8: Name items: the save slot (1-3) whose name is typed here
        }

        private class Category
        {
            public string Title;
            public readonly List<Item> Items = new List<Item>();
            public List<Stat> Stats = new List<Stat>();
            public Func<string> Footer;                 // 0.9.9: a message that stays at the bottom of the page while the list scrolls
        }

        // ---------------------------------------------------------------- state
        private readonly List<Stat> stats = new List<Stat>();
        private readonly List<Category> categories = new List<Category>();
        private Dictionary<string, float> saved = new Dictionary<string, float>();

        private ConfigEntry<KeyCode> toggleKey;
        private ConfigEntry<string> fontNames;
        private ConfigEntry<string> preferredFont;      // 0.9.8
        private ConfigEntry<bool> embeddedFontCfg;      // 0.9.8
        private ConfigEntry<string> fontStyleCfg;       // 0.9.8
        private ConfigEntry<float> panelWidthCfg;       // 0.9.8
        private ConfigEntry<bool> blockClicksCfg;       // 0.9.8
        private ConfigEntry<bool> pauseKeysCfg;         // 0.9.8

        private GameplayController gc;
        private GameplaySettings lastSettings;
        private float findTimer;

        // gravity needs special handling: the game reads Physics.gravity in many places
        private Stat gravityStat;
        private Stat flipStat;                          // "Flip speed" (the flip patch reads its multiplier)
        private bool gravityCaptured;
        private float gravityBaseY;
        private float settingsGravityBase;

        // ui
        private float PanelW = 640f;                    // 0.9.8: a setting now (Appearance/PanelWidth)
        private const float Pad = 30f;
        private const float RowH = 60f;
        private const int SlotCount = 4;                // 0.9.9: save slots (was 3)
        private const float BtnW = 92f;                 // 0.9.9: width of a Save / Load button
        private const float BtnH = 50f;
        private const float BtnGap = 8f;
        private const float FooterH = 48f;              // 0.9.9: room for the message at the bottom of the Presets page

        private static readonly Color Blue = new Color(0.15f, 0.49f, 1f, 1f);
        private static readonly Color Ink = new Color(0.09f, 0.09f, 0.11f, 1f);
        private static readonly Color Grey = new Color(0.42f, 0.42f, 0.45f, 1f);

        private bool open;
        private float nextToggle;
        private int current = -1;                       // -1 = main list, otherwise index into categories
        private float scroll;
        private bool prevCursorVisible;
        private CursorLockMode prevLockState;
        private string status = "";
        private Rect hitClip = new Rect(-100000f, -100000f, 200000f, 200000f);

        // diagnostics: errors are logged once each through BepInEx (Unity's own log is not written to LogOutput.log)
        private readonly HashSet<string> loggedErrors = new HashSet<string>();
        private int errorCount;
        private bool drawLogged;
        private bool fontTried;

        // clothing physics (experimental, off by default; see "clothing physics" below)
        private ConfigEntry<bool> clothEnabled;
        private readonly Dictionary<SkinnedMeshRenderer, ClothEntry> clothed = new Dictionary<SkinnedMeshRenderer, ClothEntry>();
        private readonly HashSet<SkinnedMeshRenderer> clothPending = new HashSet<SkinnedMeshRenderer>();
        private float clothScanTimer;
        private bool suspended;                         // 0.9.1: the game has been paused for a while (the edit-skater menu): nothing of ours is on the skater
        private float pausedSince = -1f;
        private ConfigEntry<bool> suspendWhenPaused;
        private ConfigEntry<bool> femaleHairPhysics;    // 0.9.2: off = a female skater's hair gets no cloth at all
        private bool femaleSkater;                      // 0.9.2: the skater's body piece is called female_... (looked at with every scan)
        private readonly Dictionary<int, int> remakeTries = new Dictionary<int, int>();     // 0.9.3: per renderer: how often its cloth was made again
        private ConfigEntry<string> offScenes;          // 0.9.4: scenes in which the whole mod stays off (the edit-skater menu, the loading screen)
        private bool sceneOff;                          // 0.9.4: one of those scenes is loaded right now
        private float sceneHoldUntil;                   // 0.9.4: the mod stays off until this (unscaled) time
        private float sceneNextCheck;
        private float sceneChangedAt = -1000f;
        private string sceneKeyMod = "";
        private bool sceneHeldBefore;
        private float clothApplyTimer;
        private bool clothDirty;

        // stock values of the cloth sliders (the sliders are multipliers on these). Kept deliberately gentle:
        // a small leash and no gravity, so the cloth cannot sag or sink into the body.
        private const float ClothLooseBase = 0.02f;    // metres the hem and cuffs may swing away from the body
        private const float ClothBendBase = 0.7f;
        private const float ClothDampBase = 0.3f;
        private const float ClothMotionBase = 0.3f;
        private float clothLoose = ClothLooseBase;
        private float clothBend = ClothBendBase;
        private float clothDamp = ClothDampBase;
        private float clothMotion = ClothMotionBase;
        private float pantsMove = 1f;                   // pants only: how far the legs may move (multiplier, 1.00x = the amount of 0.7.4, the most)
        private float clothWind = 1f;                   // breeze strength (multiplier)
        private float clothFlutter = 1f;                // gust and flutter amount (multiplier)
        private float clothSpeedEffect = 1f;            // how much speed adds to the movement (multiplier)
        private float clothProtect = 1f;                // how firmly the wind-facing side is held off the body (multiplier)
        private float clothSleeveClear = 1f;            // how firmly sleeves are kept off the torso (multiplier)
        private ConfigEntry<bool> clothFlipBack;        // swap which side of the model counts as the back
        private ConfigEntry<bool> clothCollide;         // the hem of tops collides with invisible waist and thigh shapes
        private float collideSize = 1f;                 // size of those shapes (multiplier)
        private float collidePush = 1f;                 // how far a hem may be pushed out of the waist and pants (multiplier)
        private ConfigEntry<bool> hairEnabled;          // hair physics on/off
        private ConfigEntry<bool> dreadsMove;           // dreadlocks get hair physics too (off = they stay completely still)
        // How far the hair moves. The slider's 1.00x (its maximum) is HairScale = the amount that looked right: more than
        // that, the hair came away from the scalp. This field must start at the slider's 1.00x, because the slider only
        // writes it once it has been moved.
        private const float HairScale = 0.4f;
        private float hairMove = HairScale;
        private ConfigEntry<bool> dreadCollide;         // dreadlocks collide with invisible shapes at the upper back and neck
        private ConfigEntry<bool> wristCollide;         // sleeve cuffs collide with an invisible shape at each wrist
        private float dreadSwing = 1f;                  // how far the dreadlocks swing (multiplier)

        // breeze state
        private Vector3 clothVel;                       // eased skater velocity
        private Vector3 clothLastPos;
        private bool clothHavePos;
        private Vector3 clothTravel = Vector3.forward;  // unit direction of travel (kept while nearly stopped)
        // The leash is painted for one of three speed levels (standing, rolling, fast). The level only changes after the
        // speed has stayed past a threshold for a while, and the new leash is then eased in, so it never snaps: re-painting
        // it on every change of speed (every push) is what made the clothing and hair "reset" for a frame.
        private int clothLevel;
        private float clothLevelTimer;
        private float clothPaintSpeed;                  // speed (0..1) the leash is painted for (see clothLevel)
        private Vector3 clothTravelFlat = Vector3.forward;   // horizontal part of the direction of travel
        private static readonly float[] LevelSpeed = { 0f, 0.4f, 0.85f };
        private Vector3 torsoFront = Vector3.forward;   // which way the torso faces (from the hip joints)
        private float clothPrevVelY;                    // for the skater's vertical acceleration (jumps and landings)
        private float clothAccY;
        private float clothPhase;                       // runs faster the faster the skater goes; drives the gusts so they never repeat

        // pop off grinds (the prefix below is static, so everything it reads is static too)
        private const float StickThresholdBase = 0.4f;  // fraction of stick travel that counts as "left" or "right"
        private static StatsMenuPlugin self;
        private static bool sStraight = true;           // pop straight along the rail unless the stick is pushed
        private static bool sFlipSide;                  // swap which way left and right pop
        private static bool sRightStick;                // read the right stick instead of the left one
        private static bool sCoping;                    // also change coping grinds
        private static float sSideAmount = 1f;          // multiplier on the game's own sideways kick
        private static float sStickThreshold = StickThresholdBase;
        private static string sLastPop = "";            // shown in the menu
        private static int sPopsLogged;
        private ConfigEntry<bool> straightPop;
        private ConfigEntry<bool> flipPopSide;
        private ConfigEntry<bool> popCoping;
        private ConfigEntry<string> popStick;
        private bool popPatched;
        private string popPatchError = "";

        // steeze / style (the patch below is static, so everything it reads is static too)
        private const string StyleGroup = "Steeze / Style";
        private const float StyleShiftMax = 0.10f;      // metres a foot moves along the board at the ends of its slider
        private const float LegMax = 0.92f;             // the longest hip-to-foot distance this code ever asks for
        private const float LegComfort = 0.78f;         // a foot that was shifted along the board is kept within this of the hip
        private static bool sStyleOn = true;            // foot position and leg reach tweaks
        private static float sNoseShift;                // metres along the board; + = toward the nose
        private static float sTailShift;                // metres along the board; + = toward the tail
        private static float sReach = 1f;               // leg reach in flip tricks (multiplier)
        private static float sClear = 1f;               // foot clearance from a flipping board (multiplier, 0 = off)
        private static float sClearAmt;                 // 0..1, how hard the board turns in the air (any direction), eased
        private static Vector3 sLeftPush, sRightPush;   // world-space nudge that keeps each foot out of the board (eased)
        private static int sClearSamples;
        private static float sClearClock;
        private static bool sSameSteeze = true;         // the pop leg gets its full steeze in every stance (see PopSteezePostfix)
        private static int sSteezeErrors;
        private static bool sSteezeLogged;
        private static readonly HashSet<string> sSteezeCombos = new HashSet<string>();
        private ConfigEntry<bool> sameSteezeCfg;
        private bool steezePatched;
        private static float sStyleClock;               // real time of the previous call
        private static float sFlipAmt;                  // 0..1, how fast the board is flipping or spinning in the air
        private static float sLeftOffW, sRightOffW;     // 0..1, how far each foot is off the board in the air (eased)
        private static float sLeftShiftW, sRightShiftW; // 0..1, how much of the foot position tweak applies to each foot (eased)
        private static bool sLeftIsNose = true;         // which foot is nearer the nose (kept while the feet are close together)
        private static int sStyleErrors;
        private static int sStyleSamples;
        private static float sSampleClock;
        private ConfigEntry<bool> styleEnabled;
        private bool stylePatched;
        private string stylePatchError = "";

        private static readonly string[] LegWords = { "pants", "shorts", "jeans", "trousers", "joggers", "chino", "slacks" };
        private static readonly string[] TopWords =
        {
            "hoodie", "shirt", "tshirt", "t-shirt", "jacket", "sweater", "sweat", "jersey", "coat", "vest", "longsleeve",
            "polo", "flannel", "henley", "crewneck", "mtee", "ftee", " tee",
            "hoody", "pullover", "cardigan", "bomber", "windbreaker", "anorak"
        };

        // set from the config in Awake (BepInEx/config/local.skaterxl.statsmenu.cfg)
        private string[] noPhysicsWords = new string[0];   // garments with these words in their name get no cloth at all
        private string[] extraTopWords = new string[0];    // extra words that make something count as a top
        private string[] extraLegWords = new string[0];    // extra words that make something count as pants
        private string[] hairBlockWords = new string[0];   // hair with these words in its name gets no hair physics
        private string[] ponyWords = new string[0];        // hair with these words in its name is a ponytail (only the tail moves)
        private ConfigEntry<bool> guessCustom;
        private readonly HashSet<SkinnedMeshRenderer> guessed = new HashSet<SkinnedMeshRenderer>();
        private static readonly string[] SkipWords = { "shoe", "eye", "lash", "wetness" };   // hair is handled separately (kind 3)

        private bool stylesReady;
        private Font uiFont;
        private GUIStyle stTitle, stRow, stLabel, stValue, stHeader, stNote, stX, stField, stBtn;
        private GUIStyle[] labelSteps, rowSteps, titleSteps; // the same style in smaller sizes, for text that is too long to fit (see FitStyle)
        private Texture2D texPaper, texBlue, texTrack, texShadow, texRule, texInk, texField, texBlueDark;

        // 0.9.8: how the menu text looks (set by ApplyFontLook once the font is known), the slot names and the typing / click-through state
        private FontStyle fsMain = FontStyle.BoldAndItalic;
        private FontStyle fsNote = FontStyle.Italic;
        private float fontScale = 1f;
        private int editSlot;                                           // the slot whose name is being typed (0 = none)
        private int caret;                                              // where in that name the caret is
        private int fieldFrame = -10;                                   // the last frame a name box was drawn
        private readonly string[] slotNames = new string[SlotCount + 1];    // 1-4
        private readonly bool[] slotHave = new bool[SlotCount + 1];             // 0.9.9: the slot has a saved file (Load is grey when not)
        private readonly Rect[] slotFieldRect = new Rect[SlotCount + 1];            // where each name field is, in menu coordinates (for clicks outside it)
        private Vector2 listOrigin;                                     // where the scrolling list of a sub menu starts, in menu coordinates
        private bool overPanel;                                         // the mouse is over the menu
        private bool typingNow;                                         // a name field has the keyboard focus
        private bool keyboardOff;                                       // the game's keyboard is paused by this plugin
        private bool rwBroken;
        private object rwKeyboard;
        private System.Reflection.PropertyInfo rwEnabled;
        private bool uiBlocked;                                         // the game's raycasters are switched off by this plugin
        private bool raycasterTried;
        private Type raycasterType;
        private float nextRaycasterScan;
        private int blockLogs;
        private readonly List<Behaviour> blockedRaycasters = new List<Behaviour>();

        private string SavePath
        {
            get { return Path.Combine(Paths.ConfigPath, "skaterxl-statsmenu.cfg"); }
        }

        private string SlotPath(int n)
        {
            return Path.Combine(Paths.ConfigPath, "skaterxl-statsmenu-slot" + n + ".cfg");
        }

        // ---------------------------------------------------------------- stat table
        private Stat Add(string group, string label, float min, float max,
                         Func<GameplayController, float> read, Action<GameplayController, float> write,
                         string note = null)
        {
            var s = new Stat { Group = group, Label = label, Min = min, Max = max, Read = read, Write = write, Note = note };
            stats.Add(s);
            return s;
        }

        private Stat Find(string label)
        {
            foreach (Stat s in stats) if (s.Label == label) return s;
            throw new InvalidOperationException("No stat named " + label);
        }

        private void BuildStats()
        {
            // --- Gameplay
            gravityStat = Add("Gameplay settings", "Gravity", 0.25f, 3f,
                gc =>
                {
                    settingsGravityBase = gc.settings.gravity;
                    if (!gravityCaptured) { gravityBaseY = Physics.gravity.y; gravityCaptured = true; }
                    return gravityBaseY;
                },
                (gc, v) =>
                {
                    Vector3 g = Physics.gravity;
                    Physics.gravity = new Vector3(g.x, v, g.z);
                    if (gravityBaseY != 0f) gc.settings.gravity = settingsGravityBase * (v / gravityBaseY);
                },
                "Higher = you fall faster and feel heavier.");
            Add("Gameplay settings", "Body spin speed", 0.25f, 5f,
                gc => gc.settings.turn.bodySpinSpeed, (gc, v) => gc.settings.turn.bodySpinSpeed = v);
            Add("Gameplay settings", "Pump force", 0.1f, 4f,
                gc => gc.settings.pump.pumpForce, (gc, v) => gc.settings.pump.pumpForce = v,
                "How much speed you get from pumping ramps and banks.");
            Add("Gameplay settings", "Auto-pump force", 0.1f, 4f,
                gc => gc.settings.pump.autoPumpForce, (gc, v) => gc.settings.pump.autoPumpForce = v);
            Add("Gameplay settings", "Push force", 0.25f, 3f,
                gc => gc.settings.push.pushForce, (gc, v) => gc.settings.push.pushForce = v);
            Add("Gameplay settings", "Top push speed", 0.5f, 3f,
                gc => gc.settings.push.topSpeed, (gc, v) => gc.settings.push.topSpeed = v);

            // --- Pop
            Add("Pop settings", "Pop force", 0.25f, 3f,
                gc => gc.settings.air.popForce, (gc, v) => gc.settings.air.popForce = v,
                "The normal pop.");
            Add("Pop settings", "High pop force", 0.25f, 3f,
                gc => gc.settings.air.highPopForce, (gc, v) => gc.settings.air.highPopForce = v,
                "The biggest pop.");
            Add("Pop settings", "Body lift on pop", 0.25f, 3f,
                gc => gc.settings.air.playerPopHeight, (gc, v) => gc.settings.air.playerPopHeight = v);

            // --- Flip
            flipStat = Add("Flip settings", "Flip speed", 0.25f, 3f,
                gc => gc.settings.air.flipSpeed, (gc, v) => gc.settings.air.flipSpeed = v,
                "The game stops making flips faster at about 1.38x. This mod lets them keep getting faster.");
            Add("Flip settings", "Scoop speed", 0.25f, 3f,
                gc => gc.settings.air.scoopSpeed, (gc, v) => gc.settings.air.scoopSpeed = v,
                "How fast the board spins in a scoop.");
            Add("Flip settings", "Shuv-it speed", 0.25f, 3f,
                gc => gc.settings.air.shuvMult, (gc, v) => gc.settings.air.shuvMult = v,
                "How fast the board spins in a shuv-it.");
            Add("Flip settings", "Double shuv-it speed", 0.25f, 3f,
                gc => gc.settings.air.doubleShuvMult, (gc, v) => gc.settings.air.doubleShuvMult = v,
                "How fast the board spins in a double shuv-it.");

            // --- Grind
            Add("Grind settings", "Grind friction (dynamic)", 0.05f, 3f,
                gc => gc.settings.physicsMaterials.boardGrindPhysicsMaterial.DynamicFriction,
                (gc, v) => gc.settings.physicsMaterials.boardGrindPhysicsMaterial.DynamicFriction = v,
                "How much a grind slows you down while you slide. It changes the next time you start a grind.");
            Add("Grind settings", "Grind friction (static)", 0.05f, 3f,
                gc => gc.settings.physicsMaterials.boardGrindPhysicsMaterial.StaticFriction,
                (gc, v) => gc.settings.physicsMaterials.boardGrindPhysicsMaterial.StaticFriction = v,
                "How much the board sticks when a grind starts. It changes the next time you start a grind.");
            Add("Grind settings", "Grind speed damping", 0.0f, 4f,
                gc => gc.settings.grind.grindOrthoVelDamper,
                (gc, v) => gc.settings.grind.grindOrthoVelDamper = v,
                "Stops the board from drifting sideways while you grind.");

            // --- Pop off grinds (not part of the game's settings: these feed the Harmony patch further down)
            Add("Grind pop", "Sideways pop strength", 0.0f, 2f,
                gc => 1f, (gc, v) => sSideAmount = v,
                "1.00x = the game's own sideways kick. It is used when you push the stick left or right (or always, if Straight pop is off).");
            Add("Grind pop", "Stick threshold", 0.25f, 2f,
                gc => StickThresholdBase, (gc, v) => sStickThreshold = Mathf.Clamp(v, 0.05f, 0.95f),
                "How far you push the stick before it counts as left or right. 1.00x = 40% of the way.");

            // --- Trucks (the game restores these onto the joint drive; the joint is also written so it is instant)
            Add("Truck settings", "Front truck tightness", 0.1f, 4f,
                gc => gc.settings.gear.frontTruck.Spring,
                (gc, v) =>
                {
                    gc.settings.gear.frontTruck.Spring = v;
                    SetJoint(gc.boardController != null ? gc.boardController.frontTruckJoint : null, v, null);
                },
                "Higher = a tighter truck that is harder to lean.");
            Add("Truck settings", "Back truck tightness", 0.1f, 4f,
                gc => gc.settings.gear.backTruck.Spring,
                (gc, v) =>
                {
                    gc.settings.gear.backTruck.Spring = v;
                    SetJoint(gc.boardController != null ? gc.boardController.backTruckJoint : null, v, null);
                });
            Add("Truck settings", "Front truck damping", 0.1f, 4f,
                gc => gc.settings.gear.frontTruck.Damper,
                (gc, v) =>
                {
                    gc.settings.gear.frontTruck.Damper = v;
                    SetJoint(gc.boardController != null ? gc.boardController.frontTruckJoint : null, null, v);
                });
            Add("Truck settings", "Back truck damping", 0.1f, 4f,
                gc => gc.settings.gear.backTruck.Damper,
                (gc, v) =>
                {
                    gc.settings.gear.backTruck.Damper = v;
                    SetJoint(gc.boardController != null ? gc.boardController.backTruckJoint : null, null, v);
                });

            // --- Steeze / Style (legs and feet). The first four are this plugin's own (see "steeze / style" below); the other
            // six are the game's own IK/animation scalers and lerp speeds. Short names, so they fit on one line in the menu.
            Add("Steeze / Style", "Nose foot position", 0f, 2f,
                gc => 1f, (gc, v) => sNoseShift = (v - 1f) * StyleShiftMax,
                "Where your front foot stands on the board. 1.00x = the game's own spot. More = closer to the nose. Less = closer to the middle (up to 10 cm).");
            Add("Steeze / Style", "Tail foot position", 0f, 2f,
                gc => 1f, (gc, v) => sTailShift = (v - 1f) * StyleShiftMax,
                "Where your back foot stands on the board. 1.00x = the game's own spot. More = closer to the tail. Less = closer to the middle (up to 10 cm).");
            Add("Steeze / Style", "Trick leg reach", 0.5f, 2f,
                gc => 1f, (gc, v) => sReach = v,
                "How far your legs stretch while the board flips or spins and a foot is off the board. 1.00x = the game's own pose. More = longer, straighter legs. Less = legs pulled up.");
            Add("Steeze / Style", "Foot clearance", 0f, 2f,
                gc => 1f, (gc, v) => sClear = v,
                "Keeps your feet away from the board while it flips or spins in the air. 1.00x = on, 0 = off, more = a bigger gap. It does not change riding or landing.");
            Add("Steeze / Style", "Foot offset", 0.25f, 2.5f,
                gc => gc.settings.ikOffsetScaler, (gc, v) => gc.settings.ikOffsetScaler = v,
                "How far your feet are shifted on the board.");
            Add("Steeze / Style", "Foot offset on pop", 0.0f, 3f,
                gc => gc.settings.ikPopOffsetScaler, (gc, v) => gc.settings.ikPopOffsetScaler = v,
                "How far your feet are shifted when you pop.");
            Add("Steeze / Style", "Leg steeze blend speed", 0.1f, 4f,
                gc => gc.settings.ik_steezeLerpSpeed, (gc, v) => gc.settings.ik_steezeLerpSpeed = v,
                "How fast your legs change into their trick pose.");
            Add("Steeze / Style", "Knee rotation speed", 0.1f, 4f,
                gc => gc.settings.ik_kneeRotationLerpSpeed, (gc, v) => gc.settings.ik_kneeRotationLerpSpeed = v,
                "How fast your knees turn to follow your legs.");
            Add("Steeze / Style", "Leg steeze tweak speed", 0.1f, 4f,
                gc => gc.settings.steezeTweakLerpSpeed, (gc, v) => gc.settings.steezeTweakLerpSpeed = v,
                "How fast your legs react to style changes during a trick.");
            Add("Steeze / Style", "Animation tweak speed", 0.1f, 4f,
                gc => gc.settings.animTweakLerpSpeed, (gc, v) => gc.settings.animTweakLerpSpeed = v,
                "How fast the animation reacts to style changes.");

            // --- Time of day (the three night sliders; the presets themselves are menu rows)
            Add("Time of day", "Night brightness", 0f, 2f,
                gc => 1f, (gc, v) => { nightBright = v; TodSliderMoved(true); },
                "How bright the night is. 1.00x = dark, but you can still see. More = brighter moonlight. Less = darker.");
            Add("Time of day", "Night light strength", 0f, 3f,
                gc => 1f, (gc, v) => { nightLamps = v; TodSliderMoved(false); },
                "How strong the lights are at street lamps, ceilings and glowing things at night. 0 = no extra lights.");
            Add("Time of day", "Building lights", 0f, 4f,
                gc => 1f, (gc, v) => { nightWindows = v; TodSliderMoved(false); },
                "How many lights are put on the walls of buildings at night. 1.00x = about one in ten spots. 0 = none.");
            Add("Time of day", "Night light limit", 0.25f, 3f,
                gc => 1f, (gc, v) => { nightCount = v; TodSliderMoved(false); },
                "How many extra lights can be on at once, and how far away they work. 1.00x = 240 lights, up to 260 m. Lower it if the game gets slow or the light looks blocky. Raise it if lights far away stay dark.");
            Add("Time of day", "Backdrop brightness", 0f, 3f,
                gc => 1f, (gc, v) => { nightBack = v; todDimDirty = true; todLightClock = 0f; },
                "How bright the flat pictures and domes far away are at night. 0 = black. More = brighter.");

            // --- Camera (0.10.0). The middle of every slider (1.00x) is the game's own camera; the maths is in CameraLate.
            Stat camUpStat = Add("Camera", "Camera up / down", 0f, 2f,
                gc => 1f, (gc, v) => camUp = (v - 1f) * CamRange,
                "Left lowers the camera. Right raises it (up to 6 m).");
            camUpStat.Fmt = m => CamMetres(m, "DOWN", "UP");
            Stat camSideStat = Add("Camera", "Camera left / right", 0f, 2f,
                gc => 1f, (gc, v) => camSide = (v - 1f) * CamRange,
                "Left moves the camera left. Right moves it right (up to 6 m).");
            camSideStat.Fmt = m => CamMetres(m, "LEFT", "RIGHT");
            Stat camZoomStat = Add("Camera", "Camera zoom", 0f, 2f,
                gc => 1f, (gc, v) => camZoom = Mathf.Pow(5f, v - 1f),
                "Left zooms out. Right zooms in (from 1/5 to 5 times). The camera does not move closer.");
            camZoomStat.Fmt = m => CamZoomText(m);
            Stat camLightStat = Add("Camera", "Camera light brightness", 0f, 2f,
                gc => 1f, (gc, v) => camLightMult = v,
                "How bright the camera light is. 100 % is normal. It only works when Camera light is ON and the time of day is Night.");
            camLightStat.Fmt = m => m < 0.005f ? "OFF" : (100f * m).ToString("0", CultureInfo.InvariantCulture) + " %";

            // --- Animation (body, clothing, hair)
            Add("Animation settings", "Body lean in turns", 0.0f, 3f,
                gc => gc.settings.bankLean, (gc, v) => gc.settings.bankLean = v);

            // --- Clothing physics: not part of the game's settings, these drive the experimental cloth below
            Add("Animation settings", "Cloth wind", 0.0f, 3f,
                gc => 1f, (gc, v) => clothWind = v,
                "A light breeze that blows against you. It gets stronger the faster you roll. 0 = none.");
            Add("Animation settings", "Cloth flutter", 0.0f, 3f,
                gc => 1f, (gc, v) => clothFlutter = v,
                "Small gusts that make the cloth flutter while you move. 0 = a steady breeze.");
            Add("Animation settings", "Cloth speed effect", 0.0f, 3f,
                gc => 1f, (gc, v) => { clothSpeedEffect = v; MarkClothDirty(); },
                "The faster you go, the more your clothes move. 0 = the same at any speed.");
            Add("Animation settings", "Cloth front protection", 0.0f, 1.15f,
                gc => 1f, (gc, v) => { clothProtect = v; MarkClothDirty(); },
                "Keeps the front of your clothes close to your body, so the wind does not push them into you. 0 = off.");
            Add("Animation settings", "Cloth sleeve clearance", 0.0f, 1.25f,
                gc => 1f, (gc, v) => { clothSleeveClear = v; MarkClothDirty(); },
                "Keeps the sleeves away from your chest. Raise it if long sleeves go through your body. 0 = off.");
            Add("Animation settings", "Collision shape size", 0.5f, 1.5f,
                gc => 1f, (gc, v) => collideSize = v,
                "Size of the invisible shapes that stop clothes and dreadlocks from going through your body. Raise it if something still sinks in. Lower it if it looks pushed out or spiky.");
            Add("Animation settings", "Hem push-out", 0.0f, 2f,
                gc => 1f, (gc, v) => { collidePush = v; MarkClothDirty(); },
                "How far the bottom of a shirt and the cuffs can be pushed away from your waist, pants and wrists (1.2 cm at 1.00x). 0 = none, which works for most clothes.");
            Add("Animation settings", "Hair motion", 0.0f, 1f,
                gc => 1f, (gc, v) => { hairMove = v * HairScale; MarkClothDirty(); },
                "How much your hair moves. The tips move the most, and long hair moves more. 1.00x is the most it can move. 0 = the hair stays still.");
            Add("Animation settings", "Dreadlock swing", 0.0f, 2f,
                gc => 1f, (gc, v) => { dreadSwing = v; MarkClothDirty(); },
                "How much the dreadlocks swing. They swing more when you go faster, and they move when you jump. 0 = still.");
            Add("Animation settings", "Cloth looseness", 0.0f, 4f,
                gc => ClothLooseBase, (gc, v) => { clothLoose = v; MarkClothDirty(); },
                "How far the bottom of your clothes and the cuffs can move away from your body (2 cm at 1.00x). 0 = stiff. Very high can look saggy.");
            Add("Animation settings", "Pants motion", 0.0f, 1f,
                gc => 1f, (gc, v) => { pantsMove = v; MarkClothDirty(); },
                "How much the pants move (pants only, on top of Cloth looseness). 1.00x is the most. Lower it if they wobble too much. 0 = the pants stay still.");
            Add("Animation settings", "Cloth stiffness", 0.0f, 1.4f,
                gc => ClothBendBase, (gc, v) => { clothBend = v; MarkClothDirty(); },
                "How hard the cloth is to fold. Higher = stiffer cloth.");
            Add("Animation settings", "Cloth damping", 0.0f, 3f,
                gc => ClothDampBase, (gc, v) => { clothDamp = v; MarkClothDirty(); },
                "Higher = the cloth settles faster and sways less.");
            Add("Animation settings", "Cloth reaction to movement", 0.0f, 2f,
                gc => ClothMotionBase, (gc, v) => { clothMotion = v; MarkClothDirty(); },
                "How much pushes, turns and landings shake the cloth.");
        }

        // null = leave that value alone
        private static void SetJoint(ConfigurableJoint joint, float? spring, float? damper)
        {
            if (joint == null) return;
            JointDrive d = joint.angularXDrive;
            if (spring.HasValue) d.positionSpring = spring.Value;
            if (damper.HasValue) d.positionDamper = damper.Value;
            joint.angularXDrive = d;
        }

        // ---------------------------------------------------------------- menu structure
        private static Item SliderItem(Stat s) { return new Item { Kind = ItemKind.Slider, Stat = s }; }
        private static Item HeaderItem(string t) { return new Item { Kind = ItemKind.Header, Text = () => t }; }
        private static Item NoteItem(Func<string> t) { return new Item { Kind = ItemKind.Note, Text = t }; }
        private static Item ActionItem(Func<string> t, Action a) { return new Item { Kind = ItemKind.Action, Text = t, Click = a }; }
        private static Item NameItem(int slot) { return new Item { Kind = ItemKind.Name, Slot = slot }; }      // a row: name box + Save + Load
        private static Item LoadItem(Func<string> t, Action a) { return new Item { Kind = ItemKind.Load, Text = t, Click = a }; }   // a row: a label + a Load button

        private void AddResetRow(Category c)
        {
            c.Items.Add(ActionItem(() => "Reset this menu", () =>
            {
                foreach (Stat s in c.Stats) SetMult(s, 1f);
                status = "";
            }));
        }

        // "Pop off grinds" block at the bottom of the Grind settings page
        private void AddGrindPopItems(Category c)
        {
            Stat side = Find("Sideways pop strength");
            Stat thresh = Find("Stick threshold");
            c.Stats.Add(side);
            c.Stats.Add(thresh);

            c.Items.Add(HeaderItem("Pop off grinds"));
            c.Items.Add(NoteItem(() =>
                "The game kicks you sideways when you ollie off a grind. With Straight pop ON, you ollie straight off " +
                "the rail, unless you push the stick left or right."));
            c.Items.Add(ActionItem(() => "Straight pop: " + (straightPop.Value ? "ON" : "OFF"), ToggleStraightPop));
            c.Items.Add(SliderItem(side));
            c.Items.Add(SliderItem(thresh));
            c.Items.Add(ActionItem(() => "Left / right: " + (flipPopSide.Value ? "FLIPPED" : "NORMAL"), ToggleFlipPopSide));
            c.Items.Add(ActionItem(() => "Also on coping: " + (popCoping.Value ? "ON" : "OFF"), ToggleCopingPop));
            c.Items.Add(NoteItem(() =>
                popPatched
                    ? "Using the " + (sRightStick ? "right" : "left") + " stick. Last pop off a grind: " +
                      (sLastPop.Length > 0 ? sLastPop : "none yet.")
                    : "Straight pop is not working in this version of the game."));
        }

        private void ToggleStraightPop()
        {
            straightPop.Value = !straightPop.Value;
            SyncFeatureFlags();
        }

        private void ToggleFlipPopSide()
        {
            flipPopSide.Value = !flipPopSide.Value;
            sFlipSide = flipPopSide.Value;
        }

        private void ToggleCopingPop()
        {
            popCoping.Value = !popCoping.Value;
            sCoping = popCoping.Value;
        }

        private void BuildMenu()
        {
            string[] groups = { "Gameplay settings", "Pop settings", "Flip settings", "Grind settings", "Truck settings" };
            foreach (string g in groups)
            {
                string title = g;
                Category c = new Category { Title = title };
                c.Stats = stats.FindAll(s => s.Group == title);
                foreach (Stat s in c.Stats) c.Items.Add(SliderItem(s));
                if (title == "Grind settings") AddGrindPopItems(c);
                AddResetRow(c);
                categories.Add(c);
            }

            // Steeze / Style: where the feet stand, how far the legs stretch in flip tricks, and the game's own
            // leg settings
            Category style = new Category { Title = StyleGroup };
            style.Stats = stats.FindAll(s => s.Group == StyleGroup);
            style.Items.Add(HeaderItem("Foot position"));
            style.Items.Add(NoteItem(() =>
                "Where your feet stand on the board. 1.00x is the game's own stance. " +
                "The front foot is the one closer to the nose, whichever way you stand."));
            style.Items.Add(ActionItem(() => "Style tweaks: " + (styleEnabled.Value ? "ON" : "OFF"), ToggleStyle));
            style.Items.Add(SliderItem(Find("Nose foot position")));
            style.Items.Add(SliderItem(Find("Tail foot position")));
            style.Items.Add(HeaderItem("Flips and shuvits"));
            style.Items.Add(SliderItem(Find("Trick leg reach")));
            style.Items.Add(SliderItem(Find("Foot clearance")));
            style.Items.Add(HeaderItem("Game leg settings"));
            style.Items.Add(SliderItem(Find("Foot offset")));
            style.Items.Add(SliderItem(Find("Foot offset on pop")));
            style.Items.Add(SliderItem(Find("Leg steeze blend speed")));
            style.Items.Add(SliderItem(Find("Knee rotation speed")));
            style.Items.Add(SliderItem(Find("Leg steeze tweak speed")));
            style.Items.Add(SliderItem(Find("Animation tweak speed")));
            style.Items.Add(NoteItem(() => StyleStatus()));
            AddResetRow(style);
            categories.Add(style);

            // Animation: body, plus the experimental clothing physics
            Category anim = new Category { Title = "Animation settings" };
            anim.Stats = stats.FindAll(s => s.Group == "Animation settings");
            anim.Items.Add(HeaderItem("Body"));
            anim.Items.Add(SliderItem(Find("Body lean in turns")));
            anim.Items.Add(HeaderItem("Clothing physics (experimental)"));
            anim.Items.Add(NoteItem(() =>
                "The game has no cloth of its own, so this mod adds a light cloth effect to hoodies and pants. A gentle breeze " +
                "moves the bottom and the sleeves while you roll, and pushes, tricks and landings shake them a little."));
            anim.Items.Add(ActionItem(() => "Clothing physics: " + (clothEnabled.Value ? "ON" : "OFF"), ToggleCloth));
            anim.Items.Add(SliderItem(Find("Cloth wind")));
            anim.Items.Add(SliderItem(Find("Cloth flutter")));
            anim.Items.Add(SliderItem(Find("Cloth speed effect")));
            anim.Items.Add(SliderItem(Find("Cloth front protection")));
            anim.Items.Add(SliderItem(Find("Cloth sleeve clearance")));
            anim.Items.Add(ActionItem(() => "Back panel side: " + (clothFlipBack.Value ? "FLIPPED" : "NORMAL"), ToggleClothBackSide));
            anim.Items.Add(NoteItem(() => "If the chest moves instead of the back, switch Back panel side."));
            anim.Items.Add(ActionItem(() => "Hem collision: " + (clothCollide.Value ? "ON" : "OFF"), ToggleClothCollide));
            anim.Items.Add(ActionItem(() => "Wrist collision: " + (wristCollide.Value ? "ON" : "OFF"), ToggleWristCollide));
            anim.Items.Add(SliderItem(Find("Collision shape size")));
            anim.Items.Add(SliderItem(Find("Hem push-out")));
            anim.Items.Add(NoteItem(() => BodyCollisionStatus()));
            anim.Items.Add(SliderItem(Find("Cloth looseness")));
            anim.Items.Add(SliderItem(Find("Pants motion")));
            anim.Items.Add(SliderItem(Find("Cloth stiffness")));
            anim.Items.Add(SliderItem(Find("Cloth damping")));
            anim.Items.Add(SliderItem(Find("Cloth reaction to movement")));
            anim.Items.Add(HeaderItem("Hair physics (experimental)"));
            anim.Items.Add(NoteItem(() =>
                "Your hair moves a little with your speed, jumps and pushes. The tips move the most, and long hair moves more. " +
                "It also works when Clothing physics is OFF."));
            anim.Items.Add(ActionItem(() => "Hair physics: " + (hairEnabled.Value ? "ON" : "OFF"), ToggleHair));
            anim.Items.Add(SliderItem(Find("Hair motion")));
            anim.Items.Add(ActionItem(() => "Dreadlocks move: " + (dreadsMove.Value ? "ON" : "OFF"), ToggleDreads));
            anim.Items.Add(SliderItem(Find("Dreadlock swing")));
            anim.Items.Add(ActionItem(() => "Dreadlock collision: " + (dreadCollide.Value ? "ON" : "OFF"), ToggleDreadCollide));
            anim.Items.Add(ActionItem(() => "Save clothes report", ScanMeshes));
            anim.Items.Add(NoteItem(() => status));
            AddResetRow(anim);
            categories.Add(anim);

            // Time of day: the five looks and the three night sliders
            // Camera (0.10.0; the camera light 0.10.1)
            Category camCat = new Category { Title = "Camera" };
            camCat.Stats = stats.FindAll(s => s.Group == "Camera");
            camCat.Items.Add(NoteItem(() =>
                "Moves and zooms the camera, and adds a camera light. The middle of each slider is the game's own camera. Right-click a slider to put it back there."));
            camCat.Items.Add(HeaderItem("Move and zoom"));
            camCat.Items.Add(SliderItem(Find("Camera up / down")));
            camCat.Items.Add(SliderItem(Find("Camera left / right")));
            camCat.Items.Add(SliderItem(Find("Camera zoom")));
            camCat.Items.Add(ActionItem(() => "Keep looking at the skater: " + (camAimCfg.Value ? "ON" : "OFF"), ToggleCamAim));
            camCat.Items.Add(NoteItem(() =>
                "ON: when you move the camera, it turns to keep the skater in view. " +
                "OFF: the camera only slides, so the skater can leave the picture."));
            camCat.Items.Add(HeaderItem("Camera light"));
            camCat.Items.Add(ActionItem(() => "Camera light: " + (camLightCfg.Value ? "ON" : "OFF"), ToggleCamLight));
            camCat.Items.Add(SliderItem(Find("Camera light brightness")));
            camCat.Items.Add(NoteItem(() =>
                camLightCfg.Value && camLightMult > 0.004f && !CamLightNight() ? "The light is off now because it is not night." : ""));
            AddResetRow(camCat);
            categories.Add(camCat);

            Category tdc = new Category { Title = "Time of day" };
            tdc.Stats = stats.FindAll(s => s.Group == "Time of day");
            tdc.Items.Add(NoteItem(() =>
                "Changes the light on the map. Default is the game's own light. Night adds a moon, lights at street lamps and " +
                "under ceilings, and a few lights on building walls. It can look different on each map."));
            tdc.Items.Add(ActionItem(() => "Default (game)" + TodMark(Tod.Default), () => SetTod(Tod.Default)));
            tdc.Items.Add(ActionItem(() => "Morning" + TodMark(Tod.Morning), () => SetTod(Tod.Morning)));
            tdc.Items.Add(ActionItem(() => "Noon" + TodMark(Tod.Noon), () => SetTod(Tod.Noon)));
            tdc.Items.Add(ActionItem(() => "Afternoon" + TodMark(Tod.Afternoon), () => SetTod(Tod.Afternoon)));
            tdc.Items.Add(ActionItem(() => "Evening" + TodMark(Tod.Evening), () => SetTod(Tod.Evening)));
            tdc.Items.Add(ActionItem(() => "Night" + TodMark(Tod.Night), () => SetTod(Tod.Night)));
            tdc.Items.Add(HeaderItem("Night"));
            tdc.Items.Add(SliderItem(Find("Night brightness")));
            tdc.Items.Add(SliderItem(Find("Night light strength")));
            tdc.Items.Add(SliderItem(Find("Building lights")));
            tdc.Items.Add(SliderItem(Find("Night light limit")));
            tdc.Items.Add(SliderItem(Find("Backdrop brightness")));
            tdc.Items.Add(NoteItem(() => TodStatus()));
            tdc.Items.Add(ActionItem(() => "Reset this menu", () =>
            {
                foreach (Stat s in tdc.Stats) SetMult(s, 1f);
                SetTod(Tod.Default);
            }));
            categories.Add(tdc);

            Category pre = new Category { Title = "Presets" };
            pre.Footer = () => status;
            pre.Items.Add(ActionItem(() => "Save as default", SaveDefault));
            pre.Items.Add(NoteItem(() => "Your default settings load by themselves every time the game starts."));
            pre.Items.Add(LoadItem(() => "Recommended settings", LoadRecommended));
            pre.Items.Add(NoteItem(() => "The mod maker's own settings. Press Load, then Save as default to keep them."));
            pre.Items.Add(ActionItem(() => "Reverse to Vanilla: " + (vanilla ? "ON" : "OFF"), ToggleVanilla));
            pre.Items.Add(NoteItem(() =>
                "ON: every slider goes back to 1.00x and everything this mod adds is switched off, so the game plays like normal. " +
                "The other menus are locked. OFF: your settings come back. This is not saved, so the game always starts with it OFF."));
            pre.Items.Add(HeaderItem("Save your presets"));
            for (int n = 1; n <= SlotCount; n++) pre.Items.Add(NameItem(n));
            foreach (Item it in pre.Items) it.Free = true;
            categories.Add(pre);

            // while Reverse to Vanilla is on, every other menu says so at the top (and its sliders and rows are locked)
            foreach (Category c in categories)
            {
                if (c == pre) continue;
                c.Items.Insert(0, NoteItem(() => vanilla
                    ? "REVERSE TO VANILLA IS ON: this menu is locked. Turn it off in Presets."
                    : ""));
            }
        }

        // ---------------------------------------------------------------- lifecycle
        private void Awake()
        {
            toggleKey = Config.Bind("General", "ToggleKey", KeyCode.F9, "Key that opens and closes the stats menu.");
            fontNames = Config.Bind("Appearance", "FontNames",
                "Oswald, Bebas Neue, League Gothic, Anton, Barlow Condensed, Roboto Condensed, Fira Sans Condensed, " +
                "Archivo Narrow, Liberation Sans Narrow, Arial Narrow, DejaVu Sans Condensed, Impact",
                "Installed font families to try, in order; the first one found is used, otherwise the default font. " +
                "skaterxl-statsmenu-fonts.txt in the config folder lists the names the game can see.");
            embeddedFontCfg = Config.Bind("Appearance", "UseBuiltInFont", true,
                "Draw the menu with the Bebas Neue letters that are built into the mod (nothing has to be installed). " +
                "Turn it off to use a font installed on the computer instead (PreferredFont, FontNames).");
            preferredFont = Config.Bind("Appearance", "PreferredFont", "Bebas Neue",
                "Only when UseBuiltInFont is off: the installed font to use, tried before FontNames. Empty = use FontNames only.");
            fontStyleCfg = Config.Bind("Appearance", "FontStyle", "auto",
                "Only when UseBuiltInFont is off: auto, normal, bold, italic or bolditalic. auto = bold italic.");
            panelWidthCfg = Config.Bind("Appearance", "PanelWidth", 640f,
                "Width of the menu, in pixels on a 1080-high screen (it scales with the screen). 360 to 900. The default, 640, is as wide as the game's own menu.");
            blockClicksCfg = Config.Bind("Appearance", "BlockClicksBehind", true,
                "While the mouse is over this menu, the game's own menu behind it cannot be clicked (the game's Unity UI raycasters " +
                "are switched off for that time and back on when the mouse leaves).");
            pauseKeysCfg = Config.Bind("Typing", "PauseGameKeys", true,
                "While you type in a name field (Presets > Slots), the game's keyboard input is paused so the keys you type do not reach the game.");
            PanelW = Mathf.Clamp(panelWidthCfg.Value, 360f, 900f);

            clothEnabled = Config.Bind("Clothing", "Enabled", true,
                "Experimental cloth physics on the skater's hoodie and pants. Toggle it from the Animation menu.");
            suspendWhenPaused = Config.Bind("Clothing", "SwitchOffWhenPaused", true,
                "Take all hair, clothing and body shapes off the skater while the game is paused for more than 2 seconds (the edit-skater menu, " +
                "or the pause menu), and put them back when the game runs again. The editor changes the skater's gear, and it crashed the game " +
                "with the physics on. Turn it off if the hair and clothes take too long to come back after a pause. " +
                "(0.9.4: also needed for Clothing/SwitchOffScenes.)");
            offScenes = Config.Bind("Clothing", "SwitchOffScenes", "LoadingScene,SkateShop",
                "Scenes (names, comma separated) in which the whole mod stays off: the edit-skater menu and the loading screen. While one of them is " +
                "loaded, and for 3 seconds after any scene change, nothing is attached to the skater, nothing is made and the time of day is left " +
                "alone; the game then goes into the menu and back as if the mod was not installed. Needs Clothing/SwitchOffWhenPaused on. " +
                "Empty = no scene switches the mod off.");
            clothFlipBack = Config.Bind("Clothing", "FlipBackSide", false,
                "Swap which side of the clothing counts as the back. Turn this on if the chest moves instead of the back.");
            clothCollide = Config.Bind("Clothing", "HemCollision", true,
                "The bottom edge of shirts, hoodies and long sleeves (custom clothing included) collides with invisible " +
                "shapes at the waist, hips, upper thighs and wrists, so it does not sink into the skater, the pants or the wrists. " +
                "Toggle it from the Animation menu.");
            ConfigEntry<string> noPhys = Config.Bind("Clothing", "NoPhysicsWords", "skinny,tight,slim,legging,jegging,tank,camisole,bralette",
                "Comma-separated words. Clothing whose name (or its parent's name) contains one of them gets no cloth physics at all: " +
                "skinny jeans, tight pants, tank tops. Add more words for other items; the 'Save clothes report' button lists the names.");
            ConfigEntry<string> extraTops = Config.Bind("Clothing", "ExtraTopWords", "",
                "Comma-separated words. Custom clothing whose name contains one of them is treated as a top (shirt, hoodie).");
            ConfigEntry<string> extraLegs = Config.Bind("Clothing", "ExtraLegWords", "",
                "Comma-separated words. Custom clothing whose name contains one of them is treated as pants.");
            guessCustom = Config.Bind("Clothing", "GuessCustomClothing", true,
                "For custom clothing with an unfamiliar name, guess whether it is a top or pants from its shape on the skeleton.");
            wristCollide = Config.Bind("Clothing", "WristCollision", true,
                "Sleeve cuffs collide with a small invisible shape at each wrist, so they do not sink into the wrist. " +
                "Turn it off if the cuffs of hoodies and long sleeves look odd. Toggle it from the Animation menu.");
            noPhysicsWords = ParseWords(noPhys.Value);
            extraTopWords = ParseWords(extraTops.Value);
            extraLegWords = ParseWords(extraLegs.Value);

            hairEnabled = Config.Bind("Hair", "Enabled", true,
                "Gentle hair physics: only the tips of the hair move, with the skater's speed, jumps and pushes. " +
                "Longer hair moves more. Toggle it from the Animation menu.");
            dreadsMove = Config.Bind("Hair", "DreadsMove", true,
                "Off: dreadlocks stay completely still. On: the dreadlocks swing on both sides of the head and at the back, " +
                "kept out of the upper back and neck by invisible shapes. Toggle it from the Animation menu.");
            dreadCollide = Config.Bind("Hair", "DreadCollision", true,
                "Dreadlocks collide with invisible shapes at the upper back and neck, so they do not sink into the " +
                "skater. Turn it off if the dreadlocks look stuck on one side. Toggle it from the Animation menu.");
            ConfigEntry<string> hairBlock = Config.Bind("Hair", "BlockWords", "",
                "Comma-separated words. Hair whose name contains one of them gets no hair physics. Use it for custom hair " +
                "that makes the ears or neck wobble (its mesh includes them, so the physics cannot tell them from hair). " +
                "The game's log (BepInEx/LogOutput.log) lists every hair as 'Hair: <name>'.");
            hairBlockWords = ParseWords(hairBlock.Value);
            ConfigEntry<string> ponyCfg = Config.Bind("Hair", "PonytailWords", "ponytail,pony tail,pony_tail,braid,plait",
                "Comma-separated words. Hair whose name contains one of them is a ponytail or braid: only the tail moves, like one rope, " +
                "and the rest of the hair (top, sides, back) stays completely still. The log says 'Hair: <name>: ponytail: ...' for it.");
            ponyWords = ParseWords(ponyCfg.Value);
            femaleHairPhysics = Config.Bind("Hair", "FemaleHairPhysics", false,
                "Off (the default): hair pieces called fhair..., and any hair on a skater whose body piece is called female_..., get no physics at all, " +
                "so they look exactly as the game draws them. The physics made dark and silver patches and ragged strands on some female hair. " +
                "On: female hair moves like other hair (a braid or ponytail as one rope, see PonytailWords), with those problems.");

            straightPop = Config.Bind("GrindPop", "StraightPop", true,
                "Ollie out of a grind goes straight along the rail unless the stick is pushed left or right. " +
                "Toggle it from the Grind settings menu.");
            flipPopSide = Config.Bind("GrindPop", "FlipLeftRight", false,
                "Swap which side the pop goes when the stick is pushed left or right.");
            popCoping = Config.Bind("GrindPop", "AlsoOnCoping", true,
                "Also remove the sideways kick when popping off coping. Turn it off if you want the game's own kick there: on a ramp " +
                "the game uses that kick to clear the lip.");
            popStick = Config.Bind("GrindPop", "Stick", "Left",
                "Which stick's left/right push steers the pop off a grind: Left or Right.");
            sStraight = straightPop.Value;
            sFlipSide = flipPopSide.Value;
            sCoping = popCoping.Value;
            sRightStick = string.Equals((popStick.Value ?? "").Trim(), "Right", StringComparison.OrdinalIgnoreCase);

            styleEnabled = Config.Bind("Style", "Enabled", true,
                "Foot position and leg reach tweaks (Steeze / Style menu). With every slider at 1.00x nothing changes. " +
                "Toggle it from the Steeze / Style menu.");
            sStyleOn = styleEnabled.Value;
            sameSteezeCfg = Config.Bind("Style", "SameSteezeInEveryStance", true,
                "The leg that pops gets its full steeze (leg stretch in tricks) in goofy and switch riding too, the same as in " +
                "regular riding. Turn it off to get the game's own behaviour back.");
            sSameSteeze = sameSteezeCfg.Value;
            camAimCfg = Config.Bind("Camera", "KeepLookingAtSkater", true,
                "When the camera is moved up or to the side (Camera menu), it turns to keep the skater in the picture. Off: it only slides. Toggle it from the Camera menu.");
            camLightCfg = Config.Bind("Camera", "Light", false,
                "A light on the camera that shines the way the camera looks (lights the skater from behind). Toggle it from the Camera menu.");
            self = this;

            BuildStats();
            BuildMenu();
            saved = ReadFile(SavePath);
            if (saved == null)
            {
                saved = ShippedDefaults();
                Logger.LogInfo("No skaterxl-statsmenu.cfg yet: the built-in default settings are used (" + saved.Count + " sliders).");
            }
            LoadSlotNames();
            RefreshSlotFlags();
            StartCameraHook();
            InstallPopPatch();
            InstallStylePatch();
            InstallSteezePatch();
            InstallFlipPatch();
            Logger.LogInfo("Skater XL Stats Menu loaded. Press " + toggleKey.Value + " in game.");
        }

        // ---------------------------------------------------------------- straight pop off grinds
        // Kept in its own method so that a missing 0Harmony.dll is caught by the try/catch here instead of breaking Awake.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void InstallPopPatch()
        {
            try
            {
                System.Reflection.MethodInfo target = typeof(PlayerData).GetMethod("OnPop",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic,
                    null, new Type[] { typeof(float), typeof(Vector3) }, null);
                if (target == null)
                {
                    popPatchError = "PlayerData.OnPop(float, Vector3) was not found in this version of the game.";
                    Logger.LogWarning("Straight pop: " + popPatchError);
                    return;
                }
                System.Reflection.MethodInfo prefix = typeof(StatsMenuPlugin).GetMethod("GrindPopPrefix",
                    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                var harmony = new HarmonyLib.Harmony("local.skaterxl.statsmenu");
                // the 6-argument overload (prefix, postfix, transpiler, finalizer, IL manipulator); the 5-argument one is obsolete
                harmony.Patch(target, new HarmonyLib.HarmonyMethod(prefix), null, null, null, null);
                popPatched = true;
                Logger.LogInfo("Straight pop: patched PlayerData.OnPop(float, Vector3).");
            }
            catch (Exception e)
            {
                popPatchError = e.GetType().Name + ": " + e.Message;
                Logger.LogWarning("Straight pop: could not patch the game. " + e);
            }
        }

        // Runs just before the game applies the pop force when you ollie out of a grind.
        // __1 is the game's sideways direction (the rail's right vector, a unit vector); the game then adds
        // __1 * 0.75 to "up" and multiplies the sum by the pop force. Replacing __1 changes only that sideways part.
        private static void GrindPopPrefix(PlayerData __instance, ref Vector3 __1)
        {
            try
            {
                Vector3 gameSide = __1;

                if (!sCoping && __instance.grind.CopingDetected)
                {
                    sLastPop = "on coping, the game's own pop.";
                    return;
                }

                // the stick's left/right push, using the biggest of the last three readings so that a stick that is
                // already springing back to centre as the pop fires still counts
                ControllerData.Stick st = sRightStick ? __instance.controllerInput.RightStick : __instance.controllerInput.LeftStick;
                float x = st.value.x;
                if (Mathf.Abs(st.prev.x) > Mathf.Abs(x)) x = st.prev.x;
                if (Mathf.Abs(st.prev2.x) > Mathf.Abs(x)) x = st.prev2.x;

                string result;
                if (!sStraight)
                {
                    if (Mathf.Abs(sSideAmount - 1f) > 0.001f) __1 = gameSide * sSideAmount;
                    result = "game's own side kick x" + sSideAmount.ToString("0.00", CultureInfo.InvariantCulture);
                }
                else if (Mathf.Abs(x) < sStickThreshold)
                {
                    __1 = Vector3.zero;
                    result = "straight (stick " + x.ToString("0.00", CultureInfo.InvariantCulture) + ")";
                }
                else
                {
                    // push left/right = left/right of the way the skater is travelling along the rail
                    Vector3 along = __instance.grind.Direction;
                    along.y = 0f;
                    if (along.sqrMagnitude < 0.0001f)
                    {
                        __1 = gameSide * sSideAmount;
                        result = "stick " + x.ToString("0.00", CultureInfo.InvariantCulture) + ", rail direction unknown, game's side";
                    }
                    else
                    {
                        along.Normalize();
                        Vector3 travelRight = Vector3.Cross(Vector3.up, along);
                        float sign = x > 0f ? 1f : -1f;
                        if (sFlipSide) sign = -sign;
                        __1 = travelRight * (sign * sSideAmount);
                        result = (sign > 0f ? "right" : "left") + " (stick " + x.ToString("0.00", CultureInfo.InvariantCulture) + ")";
                    }
                }

                sLastPop = PopShown(result);
                if (self != null && sPopsLogged < 10)
                {
                    sPopsLogged++;
                    self.Logger.LogInfo("Pop off grind: " + result);
                }
            }
            catch (Exception e)
            {
                // never break the game's pop: fall back to its own behaviour
                if (self != null && sPopsLogged < 10)
                {
                    sPopsLogged++;
                    self.Logger.LogWarning("Straight pop error: " + e);
                }
            }
        }

        // ---------------------------------------------------------------- steeze / style
        // Skater XL works out where each foot should go in PlayerData.PrepIK() (the animation's foot, the trick pose, the
        // offsets, and a limit of 0.7 m from the hip), then IKController.ApplyData() hands ik.leftFoot and ik.rightFoot to
        // the leg IK. PrepIK builds both from scratch on every call, so a postfix that moves them here never adds up from
        // one frame to the next, and switching it off puts everything back at once. Everything below only moves the
        // two foot targets: a foot whose IK weight is 0 (the one pushing on the ground) is left to the animation.
        private void ToggleStyle()
        {
            styleEnabled.Value = !styleEnabled.Value;
            SyncFeatureFlags();
        }

        // 0.10.4: the last pop off a grind in plain words (the log keeps the detailed text)
        private static string PopShown(string r)
        {
            if (r.StartsWith("straight")) return "straight.";
            if (r.StartsWith("right")) return "kicked to the right.";
            if (r.StartsWith("left")) return "kicked to the left.";
            return "the game's own sideways kick.";
        }

        private string StyleStatus()
        {
            if (!stylePatched) return "Style tweaks are not working in this version of the game.";
            if (sStyleErrors >= 10) return "Style tweaks turned themselves off after some errors. Details are in LogOutput.log.";
            return "Style tweaks are working." + (steezePatched && sSameSteeze ? " The same steeze is used in both stances." : "");
        }

        // Kept in its own method so that a missing 0Harmony.dll is caught by the try/catch here instead of breaking Awake.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void InstallStylePatch()
        {
            try
            {
                System.Reflection.MethodInfo target = typeof(PlayerData).GetMethod("PrepIK",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic,
                    null, Type.EmptyTypes, null);
                if (target == null)
                {
                    stylePatchError = "PlayerData.PrepIK() was not found in this version of the game.";
                    Logger.LogWarning("Style: " + stylePatchError);
                    return;
                }
                System.Reflection.MethodInfo postfix = typeof(StatsMenuPlugin).GetMethod("PrepIKPostfix",
                    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                var harmony = new HarmonyLib.Harmony("local.skaterxl.statsmenu.style");
                harmony.Patch(target, null, new HarmonyLib.HarmonyMethod(postfix), null, null, null);
                stylePatched = true;
                Logger.LogInfo("Style: patched PlayerData.PrepIK().");
            }
            catch (Exception e)
            {
                stylePatchError = e.GetType().Name + ": " + e.Message;
                Logger.LogWarning("Style: could not patch the game. " + e);
            }
        }

        // ---- faster flips than the game allows
        // PlayerData.AdvanceBufferedFlip() adds Clamp(flipSpeed * 24 * dt, -9, 9) degrees to the board's flip every step, and the
        // slider "Flip speed" multiplies flipSpeed. So from about 1.38x on, the clamp decides and a higher slider flips no faster.
        // Above that point the clamp grows with the slider (by the square root of slider / 1.38); at 1.38x and below, and in
        // Reverse to Vanilla, the game's own method runs.
        private const float FlipLimitStart = 1.38f;

        // Kept in its own method so that a missing 0Harmony.dll is caught by the try/catch here instead of breaking Awake.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void InstallFlipPatch()
        {
            try
            {
                System.Reflection.MethodInfo target = typeof(PlayerData).GetMethod("AdvanceBufferedFlip",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic,
                    null, Type.EmptyTypes, null);
                if (target == null)
                {
                    Logger.LogWarning("Flip speed: PlayerData.AdvanceBufferedFlip() was not found in this version of the game.");
                    return;
                }
                System.Reflection.MethodInfo prefix = typeof(StatsMenuPlugin).GetMethod("FlipStepPrefix",
                    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                var harmony = new HarmonyLib.Harmony("local.skaterxl.statsmenu.flip");
                harmony.Patch(target, new HarmonyLib.HarmonyMethod(prefix), null, null, null, null);
                Logger.LogInfo("Flip speed: patched PlayerData.AdvanceBufferedFlip().");
            }
            catch (Exception e)
            {
                Logger.LogWarning("Flip speed: could not patch the game. " + e);
            }
        }

        // Returns false (the game's method is skipped) only when the slider is above 1.38x; then it does what the game does,
        // with a bigger clamp. Any problem at all and the game's own method runs.
        private static bool FlipStepPrefix(PlayerData __instance)
        {
            try
            {
                StatsMenuPlugin p = self;
                if (p == null || p.vanilla || p.flipStat == null || p.flipStat.Baseline < 0.0001f) return true;
                float m = p.flipStat.Mult;
                if (m <= FlipLimitStart) return true;
                float cap = 9f * Mathf.Sqrt(m / FlipLimitStart);
                float step = __instance.air.FlipSpeed * 24f * __instance.deltaTime;
                if (float.IsNaN(step) || float.IsInfinity(step)) return true;
                step = Mathf.Clamp(step, -cap, cap);
                __instance.air.BufferedFlip = __instance.air.BufferedFlip + step;
                return false;
            }
            catch (Exception) { return true; }
        }

        // ---- the same steeze in every stance
        // PlayerData.SetSteezeIKWeights hands each leg its steeze from a stick: in the game's control type 2 the LEFT leg follows the
        // RIGHT stick when (goofy XOR switch), otherwise the left leg follows the left stick. GameplayState_Pop.SetPopSteezeWeight then
        // lifts the limit of the leg of the stick that popped, but always as if the right stick drove the right leg. Where the sticks
        // are swapped, that lifted the limit of the leg that is NOT driven by the pop stick, so the popping leg kept a small steeze.
        // The postfix moves the limit to the leg that stick really drives; nothing else is touched.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void InstallSteezePatch()
        {
            try
            {
                System.Reflection.MethodInfo target = typeof(GameplayState_Pop).GetMethod("SetPopSteezeWeight",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic, null, Type.EmptyTypes, null);
                if (target == null)
                {
                    Logger.LogWarning("Steeze: GameplayState_Pop.SetPopSteezeWeight() was not found in this version of the game.");
                    return;
                }
                System.Reflection.MethodInfo pre = typeof(StatsMenuPlugin).GetMethod("PopSteezePrefix",
                    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                System.Reflection.MethodInfo post = typeof(StatsMenuPlugin).GetMethod("PopSteezePostfix",
                    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                var harmony = new HarmonyLib.Harmony("local.skaterxl.statsmenu.steeze");
                harmony.Patch(target, new HarmonyLib.HarmonyMethod(pre), new HarmonyLib.HarmonyMethod(post), null, null, null);
                steezePatched = true;
                Logger.LogInfo("Steeze: patched GameplayState_Pop.SetPopSteezeWeight().");
            }
            catch (Exception e)
            {
                Logger.LogWarning("Steeze: could not patch the game. " + e);
            }
        }

        private static System.Reflection.PropertyInfo sStanceProp, sControlProp;
        private static bool sStanceLooked;

        // true when the game swaps the sticks of the two legs (control type 2, goofy XOR switch)
        private static bool SticksSwapped(PlayerData p, out int control, out int stance)
        {
            control = -1;
            stance = -1;
            if (!sStanceLooked)
            {
                sStanceLooked = true;
                System.Reflection.BindingFlags f = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
                sStanceProp = typeof(PlayerData).GetProperty("stance", f);
                sControlProp = typeof(PlayerData).GetProperty("controlType", f);
            }
            if (sStanceProp == null || sControlProp == null) return false;
            control = Convert.ToInt32(sControlProp.GetValue(p, null));
            stance = Convert.ToInt32(sStanceProp.GetValue(p, null));
            return control == 2 && ((stance > 0) ^ p.IsSwitch);
        }

        private static void PopSteezePrefix(GameplayState_Pop __instance, ref Vector2 __state)
        {
            __state = new Vector2(-1f, -1f);
            if (!sSameSteeze || sSteezeErrors >= 5) return;
            try
            {
                PlayerData p = __instance.player;
                if (p == null) return;
                __state = new Vector2(p.ik.LeftSteezeMax, p.ik.RightSteezeMax);
            }
            catch (Exception e)
            {
                sSteezeErrors++;
                if (self != null && sSteezeErrors <= 3) self.Logger.LogWarning("Steeze error: " + e);
            }
        }

        private static void PopSteezePostfix(GameplayState_Pop __instance, Vector2 __state)
        {
            if (__state.x < 0f || !sSameSteeze || sSteezeErrors >= 5) return;
            try
            {
                PlayerData p = __instance.player;
                if (p == null) return;
                int control, stance;
                bool swapped = SticksSwapped(p, out control, out stance);
                string combo = control + "/" + stance + "/" + p.IsSwitch;
                if (sSteezeCombos.Add(combo) && self != null)
                    self.Logger.LogInfo("Steeze: pop with control type " + control + ", stance " + stance + ", switch " + p.IsSwitch +
                                        " -> the sticks are " + (swapped ? "swapped" : "not swapped") + " here.");
                if (!swapped) return;
                // the game has just set the limit of the right leg (right stick popped) or of the left leg (left stick popped) to 1;
                // with the sticks swapped the right stick drives the left leg and the left stick drives the right leg
                if (p.controllerInput.IsRightStickPopFoot)
                {
                    p.ik.RightSteezeMax = __state.y;
                    p.ik.LeftSteezeMax = 1f;
                }
                else
                {
                    p.ik.LeftSteezeMax = __state.x;
                    p.ik.RightSteezeMax = 1f;
                }
                if (!sSteezeLogged && self != null)
                {
                    sSteezeLogged = true;
                    self.Logger.LogInfo("Steeze: sticks are swapped here (control type " + control + ", stance " + stance +
                                        ", switch " + p.IsSwitch + "), so the pop leg's steeze limit now goes to the leg that stick drives.");
                }
            }
            catch (Exception e)
            {
                sSteezeErrors++;
                if (self != null && sSteezeErrors <= 3) self.Logger.LogWarning("Steeze error: " + e);
            }
        }

        // How far (in the world) a foot target has to move to be outside the board: 'c' above or below the deck, a little past its
        // sides and ends. Zero when it is already outside. The board's own axes are used, so it works upside down and on its side.
        private static Vector3 ClearancePush(Vector3 foot, Vector3 bpos, Vector3 right, Vector3 up, Vector3 fwd, float c)
        {
            Vector3 r = foot - bpos;
            float lx = Vector3.Dot(r, right);
            float ly = Vector3.Dot(r, up);
            float lz = Vector3.Dot(r, fwd);
            float ex = 0.17f - Mathf.Abs(lx);
            float ez = 0.52f - Mathf.Abs(lz);
            float ey = c - Mathf.Abs(ly);
            if (ex <= 0f || ez <= 0f || ey <= 0f) return Vector3.zero;
            // the side of the deck the foot is on; right in the middle of it, the side that points upward in the world
            float side = Mathf.Abs(ly) > 0.03f ? Mathf.Sign(ly) : (Vector3.Dot(up, Vector3.up) >= 0f ? 1f : -1f);
            // the shortest way out; the faces above and below are favoured a little, so a foot over a board stays over it
            if (ey * 0.8f <= ex && ey * 0.8f <= ez) return up * (side * ey);
            if (ex <= ez) return right * ((lx < 0f ? -1f : 1f) * ex);
            return fwd * ((lz < 0f ? -1f : 1f) * ez);
        }

        private static Vector3 EasePush(Vector3 cur, Vector3 want, float dt)
        {
            float rate = want.sqrMagnitude > cur.sqrMagnitude ? 8f : 3f;        // out of the way fast, back slowly
            return Vector3.MoveTowards(cur, want, dt * rate);
        }

        private static void PrepIKPostfix(PlayerData __instance)
        {
            if (sStyleErrors >= 10) return;         // something is wrong: leave the game alone from now on
            try
            {
                StyleStep(__instance);
            }
            catch (Exception e)
            {
                sStyleErrors++;
                if (self != null && sStyleErrors <= 3) self.Logger.LogWarning("Style error: " + e);
            }
        }

        private static bool Finite(Vector3 v)
        {
            return !(float.IsNaN(v.x) || float.IsNaN(v.y) || float.IsNaN(v.z) ||
                     float.IsInfinity(v.x) || float.IsInfinity(v.y) || float.IsInfinity(v.z));
        }

        // 0 = a foot (relative to the board's centre) is over the deck, 1 = clearly off it: above it, beside it or past an end.
        private static float FootLift(Vector3 r, Vector3 right, Vector3 up, Vector3 fwd)
        {
            float lx = Mathf.Abs(Vector3.Dot(r, right));
            float ly = Vector3.Dot(r, up);
            float lz = Mathf.Abs(Vector3.Dot(r, fwd));
            float a = (ly - 0.20f) / 0.12f;         // above the deck (an ankle on the deck is about 12 cm up)
            float b = (lx - 0.16f) / 0.10f;         // beside the deck
            float c = (lz - 0.50f) / 0.12f;         // beyond the nose or the tail
            return Mathf.Clamp01(Mathf.Max(a, Mathf.Max(b, c)));
        }

        // Moves a foot by delta, but never further from its hip than before (or LegComfort, if that is more).
        private static Vector3 ShiftFoot(Vector3 hip, Vector3 foot, Vector3 delta)
        {
            Vector3 p = foot + delta;
            float limit = Mathf.Max((foot - hip).magnitude, LegComfort);
            Vector3 v = p - hip;
            float len = v.magnitude;
            if (len > limit && len > 0.0001f) p = hip + v * (limit / len);
            return p;
        }

        // Lengthens (or shortens) the hip-to-foot distance by the Trick leg reach slider, 'amount' (0..1) of the way.
        private static Vector3 ReachFoot(Vector3 hip, Vector3 foot, float amount)
        {
            if (amount < 0.001f) return foot;
            Vector3 v = foot - hip;
            float len = v.magnitude;
            if (len < 0.05f) return foot;
            float want = len * (1f + (sReach - 1f) * amount);
            want = Mathf.Min(want, Mathf.Max(LegMax, len));
            return hip + v * (want / len);
        }

        private static bool sRideLogged;

        private static void StyleStep(PlayerData d)
        {
            if (!sStyleOn) return;

            // real time since the previous call (this runs once or a few times a frame, so the eased values below advance by
            // the time that really passed)
            float now = Time.realtimeSinceStartup;
            float dt = Mathf.Clamp(now - sStyleClock, 0f, 0.1f);
            sStyleClock = now;

            Quaternion boardRot = d.board.boardRigidbody.rotation;
            if (Quaternion.Dot(boardRot, boardRot) < 0.5f) return;      // no board data yet
            Vector3 bpos = d.board.boardRigidbody.position;
            Vector3 fwd = d.board.boardRigidbody.forward;               // toward the nose
            Vector3 up = d.board.boardRigidbody.up;
            Vector3 right = d.board.boardRigidbody.right;
            Vector3 lf0 = d.ik.leftFoot.position;
            Vector3 rf0 = d.ik.rightFoot.position;
            Vector3 lh = d.ik.leftHip.position;
            Vector3 rh = d.ik.rightHip.position;
            if (!Finite(bpos) || !Finite(fwd) || !Finite(up) || !Finite(right) ||
                !Finite(lf0) || !Finite(rf0) || !Finite(lh) || !Finite(rh)) return;

            PlayerStateEnum st = d.currentState;
            bool air = st == PlayerStateEnum.Pop || st == PlayerStateEnum.InAir || st == PlayerStateEnum.Release;
            bool standing = st != PlayerStateEnum.NONE && st != PlayerStateEnum.Bailed &&
                            st != PlayerStateEnum.Footplant && st != PlayerStateEnum.Tutorial;
            bool lOn = d.skater.LeftFootOnBoard;
            bool rOn = d.skater.RightFootOnBoard;

            // how hard the board is flipping or spinning about its own length (kickflip, heelflip) or its own height (shuvit);
            // a turn of the board in the air about its pitch axis does not count
            Vector3 spinLocal = Quaternion.Inverse(boardRot) * d.board.boardRigidbody.angularVelocity;
            float spin = Mathf.Max(Mathf.Abs(spinLocal.y), Mathf.Abs(spinLocal.z));
            if (float.IsNaN(spin) || float.IsInfinity(spin)) spin = 0f;
            float flipTarget = air ? Mathf.Clamp01((spin - 2f) / 6f) : 0f;      // under 2 rad/s: no trick, 8 rad/s and up: full
            sFlipAmt = Mathf.MoveTowards(sFlipAmt, flipTarget, dt * (flipTarget > sFlipAmt ? 12f : 4f));

            // how hard the board turns about ANY axis (a vertical flip turns about its width): what the foot clearance follows
            float spinAny = d.board.boardRigidbody.angularVelocity.magnitude;
            if (float.IsNaN(spinAny) || float.IsInfinity(spinAny)) spinAny = 0f;
            float clearTarget = air ? Mathf.Clamp01((spinAny - 2.5f) / 3.5f) : 0f;      // a plain ollie's pitch is under 2.5 rad/s
            sClearAmt = Mathf.MoveTowards(sClearAmt, clearTarget, dt * (clearTarget > sClearAmt ? 12f : 3f));

            // which foot is which: the one nearer the nose is the front foot. Only updated while both are on the board and
            // well apart, so the answer does not flip in the middle of a trick.
            float along = Vector3.Dot(lf0 - rf0, fwd);
            if (lOn && rOn && Mathf.Abs(along) > 0.2f) sLeftIsNose = along > 0f;

            float liftL = FootLift(lf0 - bpos, right, up, fwd);
            float liftR = FootLift(rf0 - bpos, right, up, fwd);
            float step = dt * 8f;
            // off the board in the air (what the leg reach follows) and "stands on the board" (what the foot position follows).
            // The height above the deck is only looked at in the air, so a wrong guess about it cannot weaken the riding stance.
            sLeftOffW = Mathf.MoveTowards(sLeftOffW, air ? (lOn ? liftL : 1f) : 0f, step);
            sRightOffW = Mathf.MoveTowards(sRightOffW, air ? (rOn ? liftR : 1f) : 0f, step);
            sLeftShiftW = Mathf.MoveTowards(sLeftShiftW, standing && lOn ? 1f - (air ? liftL : 0f) : 0f, step);
            sRightShiftW = Mathf.MoveTowards(sRightShiftW, standing && rOn ? 1f - (air ? liftR : 0f) : 0f, step);

            Vector3 lf = lf0;
            Vector3 rf = rf0;

            if (sStyleOn)
            {
                // 1. foot position along the board (pushing, riding, and the rest of the tricks)
                if (Mathf.Abs(sNoseShift) > 0.0005f || Mathf.Abs(sTailShift) > 0.0005f)
                {
                    float noseAmt = sNoseShift;             // + = toward the nose
                    float tailAmt = -sTailShift;            // + = toward the tail, which is the other way along the board
                    float la = (sLeftIsNose ? noseAmt : tailAmt) * sLeftShiftW;
                    float ra = (sLeftIsNose ? tailAmt : noseAmt) * sRightShiftW;
                    if (Mathf.Abs(la) > 0.0001f) lf = ShiftFoot(lh, lf, fwd * la);
                    if (Mathf.Abs(ra) > 0.0001f) rf = ShiftFoot(rh, rf, fwd * ra);
                }

                // 2. leg reach: a foot that is off the board in the air stretches (or tucks), most while the board flips or
                // spins; other tricks get less of it
                if (Mathf.Abs(sReach - 1f) > 0.001f)
                {
                    float reachW = 0.45f + 0.55f * sFlipAmt;
                    lf = ReachFoot(lh, lf, sLeftOffW * reachW);
                    rf = ReachFoot(rh, rf, sRightOffW * reachW);
                }
            }

            // 3. foot clearance: while the board turns in the air, a foot target inside the board's volume is moved out of it
            // (eased, so it never jumps). Feet resting on the deck are already clear, so riding and landing are not touched.
            if (sStyleOn)
            {
                Vector3 wantL = Vector3.zero;
                Vector3 wantR = Vector3.zero;
                if (sClear > 0.001f && sClearAmt > 0.01f)
                {
                    float gap = 0.12f * Mathf.Min(sClear, 1.8f);
                    wantL = ClearancePush(lf, bpos, right, up, fwd, gap) * sClearAmt;
                    wantR = ClearancePush(rf, bpos, right, up, fwd, gap) * sClearAmt;
                }
                sLeftPush = EasePush(sLeftPush, wantL, dt);
                sRightPush = EasePush(sRightPush, wantR, dt);
                if (sLeftPush.sqrMagnitude > 0.000001f && Finite(sLeftPush)) lf = ShiftFoot(lh, lf, sLeftPush);
                if (sRightPush.sqrMagnitude > 0.000001f && Finite(sRightPush)) rf = ShiftFoot(rh, rf, sRightPush);
                if (self != null && sClearSamples < 6 && now - sClearClock > 0.5f &&
                    (sLeftPush.magnitude > 0.03f || sRightPush.magnitude > 0.03f))
                {
                    sClearClock = now;
                    sClearSamples++;
                    self.Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                        "Foot clearance sample (board turning {0:0.0} rad/s): left foot moved {1:0.0} cm, right foot moved {2:0.0} cm out of the board.",
                        spinAny, sLeftPush.magnitude * 100f, sRightPush.magnitude * 100f));
                }
            }

            if ((lf - lf0).sqrMagnitude > 0f) d.ik.leftFoot.position = lf;
            if ((rf - rf0).sqrMagnitude > 0f) d.ik.rightFoot.position = rf;

            // a few samples of the geometry in the log, so the thresholds above can be checked against a real ride
            if (self != null)
            {
                if (!sRideLogged && st == PlayerStateEnum.Riding && lOn && rOn)
                {
                    sRideLogged = true;
                    self.Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                        "Style sample (riding): foot height over the board centre left {0:0.00} right {1:0.00} m, along the board left {2:0.00} right {3:0.00} m, " +
                        "hip to foot left {4:0.00} right {5:0.00} m, nose foot {6}.",
                        Vector3.Dot(lf0 - bpos, up), Vector3.Dot(rf0 - bpos, up), Vector3.Dot(lf0 - bpos, fwd), Vector3.Dot(rf0 - bpos, fwd),
                        (lf0 - lh).magnitude, (rf0 - rh).magnitude, sLeftIsNose ? "left" : "right"));
                }
                if (air && sFlipAmt > 0.5f && sStyleSamples < 8 && now - sSampleClock > 0.4f)
                {
                    sSampleClock = now;
                    sStyleSamples++;
                    self.Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                        "Style sample (flip {0:0.00}, spin {1:0.0} rad/s): left foot height {2:0.00} m, off-board {3:0.00}, on board {4}, hip to foot {5:0.00} m; " +
                        "right foot height {6:0.00} m, off-board {7:0.00}, on board {8}, hip to foot {9:0.00} m.",
                        sFlipAmt, spin, Vector3.Dot(lf0 - bpos, up), sLeftOffW, lOn, (lf0 - lh).magnitude,
                        Vector3.Dot(rf0 - bpos, up), sRightOffW, rOn, (rf0 - rh).magnitude));
                }
            }
        }

        private void Update()
        {
            try { UpdateSceneHold(); }
            catch (Exception ex) { LogOnce("Switching off by scene", ex); }

            if (gc == null)
            {
                if (ModHeld) return;                    // 0.9.4: a scene is changing: nothing of the mod looks at the game now
                findTimer -= Time.unscaledDeltaTime;
                if (findTimer > 0f) return;
                findTimer = 1f;
                var found = UnityEngine.Object.FindObjectOfType<GameplayController>();
                if (found != null && found.settings != null) Attach(found);
                return;
            }

            // a frame that took a long time: say what the mod was doing last (a map load does this too)
            float frameTime = Time.unscaledDeltaTime;
            if (frameTime > 0.6f && slowLogs < 40)
            {
                slowLogs++;
                string gcInfo = "";
                try
                {
                    int g0 = GC.CollectionCount(0);
                    gcInfo = " Garbage collections since the last slow frame: " + (g0 - lastGcCount) + "; memory in use by scripts " + (GC.GetTotalMemory(false) / 1048576L) + " MB.";
                    lastGcCount = g0;
                }
                catch (Exception ex) { LogOnce("Counting garbage collections", ex); }
                Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                    "Slow frame: {0:0.0} s for one frame (a map load does this too). The mod's last cloth work was {1:0.0} s earlier: {2}.{3}",
                    frameTime, Time.unscaledTime - lastWorkAt, lastWork.Length > 0 ? lastWork : "nothing", gcInfo));
            }

            // the game swapped its settings asset (e.g. new level) -> capture fresh baselines
            if (gc.settings != lastSettings) Attach(gc);

            // keep gravity pinned in case something else rewrites Physics.gravity
            if (gravityStat != null && Mathf.Abs(gravityStat.Mult - 1f) > 0.001f) gravityStat.Apply(gc);

            StartTiming();
            UpdateCloth();
            LogTiming("the cloth update");

            StartTiming();
            try { UpdateTimeOfDay(); }
            catch (Exception ex) { LogOnce("Time of day update", ex); }
            LogTiming("the time of day update");
        }

        private void Attach(GameplayController c)
        {
            bool sameSettings = lastSettings != null && c.settings == lastSettings;
            gc = c;
            if (!sameSettings)
            {
                lastSettings = c.settings;
                foreach (Stat s in stats)
                {
                    s.Baseline = s.Read(c);
                    float m;
                    s.Mult = !vanilla && saved.TryGetValue(s.Label, out m) ? Mathf.Clamp(m, s.Min, s.Max) : 1f;
                }
                try
                {
                    StringBuilder sbBase = new StringBuilder();
                    foreach (Stat s in stats)
                        sbBase.Append(s.Label).Append(' ').Append(s.Baseline.ToString("0.###", CultureInfo.InvariantCulture)).Append("; ");
                    Logger.LogInfo("Values read from the game (Reverse to Vanilla puts these back): " + sbBase.ToString().TrimEnd(new char[] { ' ', ';' }) + ".");
                }
                catch (Exception ex) { LogOnce("Listing the game's values", ex); }
            }
            foreach (Stat s in stats)
                if (Mathf.Abs(s.Mult - 1f) > 0.0001f) s.Apply(gc);
            Logger.LogInfo("Attached to skater settings.");
        }

        // ---------------------------------------------------------------- Reverse to Vanilla
        // ON: every slider is put at 1.00x (the user's values are kept aside) and everything this plugin adds is switched off:
        // clothing, hair and dreadlock physics, straight pop, the style tweaks, the same-steeze fix and the time of day. The other
        // menus are locked meanwhile. OFF: the sliders get their values back and the switches work again. Nothing of this is
        // saved, and the config switches themselves are never changed, so the game always starts with it OFF.
        private bool vanilla;
        private readonly Dictionary<string, float> vanillaStash = new Dictionary<string, float>();

        private bool ClothOn { get { return clothEnabled.Value && !vanilla; } }
        private bool HairOn { get { return hairEnabled.Value && !vanilla; } }
        private bool DreadsOn { get { return dreadsMove.Value && !vanilla; } }

        // the three switches that live in static fields (the Harmony patches read them)
        private void SyncFeatureFlags()
        {
            sStraight = straightPop.Value && !vanilla;
            sStyleOn = styleEnabled.Value && !vanilla;
            sSameSteeze = sameSteezeCfg.Value && !vanilla;
        }

        private void ToggleVanilla()
        {
            if (!vanilla)
            {
                vanillaStash.Clear();
                foreach (Stat s in stats) vanillaStash[s.Label] = s.Mult;
                vanilla = true;
                SyncFeatureFlags();
                foreach (Stat s in stats)
                {
                    s.Mult = 1f;
                    s.Apply(gc);
                }
                status = "Reverse to Vanilla is ON. The game plays like normal.";
            }
            else
            {
                vanilla = false;
                SyncFeatureFlags();
                foreach (Stat s in stats)
                {
                    float m;
                    s.Mult = vanillaStash.TryGetValue(s.Label, out m) ? m : 1f;
                    s.Apply(gc);
                }
                status = "Reverse to Vanilla is OFF: your settings are back.";
            }
            clothScanTimer = 0f;                        // UpdateCloth adds or drops the cloth by itself
            clothDirty = true;
            todCheck = 0f;
            Logger.LogInfo(status);
        }

        // ---------------------------------------------------------------- time of day
        // Skater XL renders with Unity's HDRP, where the sky, the exposure and the ambient light are Volume overrides and the sun's
        // strength is a physical value (lux) on its HDAdditionalLightData. None of that is in the references this plugin is built
        // against, so all of it goes through reflection, and each step is allowed to fail on its own: whatever cannot be found is
        // skipped and named in the menu and in LogOutput.log.
        //
        //   * the sun (the map's strongest directional light) is turned to a new height, tinted and scaled;
        //   * one global overlay Volume (higher priority than the map's own) tints the picture, shifts the exposure, turns the
        //     baked ambient light and reflections up or down, and (at night) darkens the sky;
        //   * at night a moon is added, the sun is put under the horizon, and lights are placed at lamps (map lights, emissive
        //     fixtures, objects named like lamps) and a share of the windows. Only the nearest ones are on at any time.
        // Default puts everything back as it was. Baked lightmaps cannot be changed at run time; the overlay dims them as a whole.
        private enum Tod { Default, Morning, Noon, Afternoon, Evening, Night }

        private Tod tod = Tod.Default;                  // what the menu asked for
        private Tod todApplied = Tod.Default;           // what is on the map now
        private bool todRefresh;                        // re-apply (slider moved, scene changed)
        private float todRefreshAt;
        private float todCheck;
        private string todSceneKey = "";
        private string todStatus = "";
        private float nightBright = 1f;                 // sliders (multipliers)
        private float nightLamps = 1f;
        private float nightWindows = 1f;
        private float nightCount = 1f;

        private bool todTried;
        private bool todHdrp;                           // the volume system and the HD light data were found
        private Type tVolume, tProfile, tColorAdj, tIndirect, tExposure, tFog, tHDLight, tLightUnit, tGoExt, tLightShape;
        private readonly List<Type> tSkies = new List<Type>();
        private System.Reflection.MethodInfo mAddHDLight;

        private Light todSun;
        private bool todSunHeld;                        // the sun's own values were captured
        private Quaternion todSunRot;
        private Color todSunCol;
        private float todSunLux = 100000f;
        private GameObject todOverlayGO;
        private object todProfileObj;
        private GameObject todMoonGO;
        private Light todMoon;

        private class TodSpot
        {
            public Vector3 Pos;                         // where the light goes
            public Vector3 Nrm;                         // outward direction of the wall (windows placed by this plugin)
            public Color Col;
            public bool Window;
            public bool Ceiling;                        // a light under a ceiling
            public bool Probed;                         // found by the rays around the camera (and forgotten again when far away)
            public long Key;                            // its grid cell
            public float Hash;                          // 0..1, fixed: a building light burns while this is below the "Building lights" share
            public int Tone;                            // 0 warm, 1 yellow, 2 cool
            public Light L;                             // its own light while it burns (kept, so it stays on)
            public float Cd;                            // the strength that light was last set to
            public bool Lit;                            // chosen to burn in the last refresh
        }

        // a big self-lit object that is dimmed at night (one entry per material slot, or one per sprite)
        private class TodDim
        {
            public Renderer R;
            public bool Sprite;
            public int Index;
            public string[] Props;
            public Color[] Orig;
            public string[] FProps;
            public float[] FOrig;
            public Color SpriteOrig;
            public bool On;
        }

        private class TodOldLight
        {
            public Light L;
            public Component HD;
            public bool Enabled;
            public float Lux;
            public object Unit;
            public bool Boosted;
        }

        private readonly List<TodSpot> todSpots = new List<TodSpot>();
        private readonly List<TodOldLight> todOld = new List<TodOldLight>();
        private readonly List<Light> todPool = new List<Light>();
        private bool todScanning;
        private bool todScanned;
        private int todNLamp, todNEmissive, todNWindow;
        private float todLightClock;
        private int todLit;
        private bool todNightOn;                        // the night lights are on (kept across a re-apply)
        private int todGen;                             // counts map changes, so a scan of the old map can tell it is out of date
        private float nightBack = 1f;                   // slider: backdrop brightness (multiplier)
        private bool todDimDirty;
        private readonly List<TodDim> todDims = new List<TodDim>();
        private readonly Dictionary<long, bool> todCells = new Dictionary<long, bool>();
        private readonly System.Random todRnd = new System.Random(4242);
        private readonly List<Light> todFree = new List<Light>();     // pooled lights that no spot is using
        private int todSweepLeft;                                     // places left to look from in the sweep at the start of the night
        private Vector3 todSweepCenter = new Vector3(1000000f, 1000000f, 1000000f);
        private float todSweepY;
        private int todNDim, todKeptLogged, todPRays, todPWin, todPCeil;

        private static readonly string[] BackdropWords =
        {
            "backdrop", "background", "skyline", "panorama", "backplate", "back_plate", "cyclorama", "horizon", "skybox", "skydome", "sky_dome", "bd_"
        };
        private static readonly string[] NotBuildingWords =
        {
            "trees", "tree_", "_tree", "tree ", " tree", "foliage", "bush", "leaf", "leaves", "fence", "railing", "bridge", "ground",
            "floor", "terrain", "grass", "water", "stairs", "crane", "vehicle", "truck", "bus_", "ramp", "bowl", "scaffold",
            "billboard", "cloud", "mountain", "cliff", "asphalt", "sidewalk", "curb", "skater", "player"
        };

        private static readonly string[] WindowWords = { "window", "windw", "glasspane", "glass_pane" };
        private static readonly string[] NotWindowWords = { "windshield", "windscreen", "car", "vehicle", "truck", "taxi", "bus_" };
        private static readonly string[] LampWords =
        {
            "streetlamp", "street_lamp", "street lamp", "streetlight", "street_light", "street light", "lamp", "lantern",
            "lightpost", "light_post", "light post", "lightpole", "light_pole", "light pole", "bulb", "neon", "sconce",
            "floodlight", "flood_light", "spotlight", "luminaire", "fluoresc", "ceilinglight", "ceiling_light", "ceiling light",
            "light_fixture", "lightfixture", "light_tube", "lighttube",
            "posteronelight", "postertwolight"                      // the lamp posts of Encinitas
        };
        private static readonly string[] VistaNotWords =
        {
            "terrain", "ground", "ocean", "water", "river", "lake", "road", "street", "floor", "grass", "sand", "highway", "asphalt"
        };
        private static readonly string[] NotLampWords = { "lightmap", "skylight", "highlight", "daylight", "sunlight", "probe", "trigger", "volume", "lamb" };

        private static bool HasAny(string s, string[] words)
        {
            for (int i = 0; i < words.Length; i++)
                if (s.Contains(words[i])) return true;
            return false;
        }

        private static Type FindType(string fullName)
        {
            foreach (System.Reflection.Assembly a in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    Type t = a.GetType(fullName, false);
                    if (t != null) return t;
                }
                catch (Exception) { }
            }
            return null;
        }

        // an HDRP type, by its short name (the namespace was renamed between HDRP versions)
        private static Type FindHd(string shortName)
        {
            Type t = FindType("UnityEngine.Rendering.HighDefinition." + shortName);
            if (t == null) t = FindType("UnityEngine.Rendering.HDPipeline." + shortName);
            if (t == null) t = FindType("UnityEngine.Experimental.Rendering.HDPipeline." + shortName);
            return t;
        }

        private const System.Reflection.BindingFlags AnyInstance =
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;

        private static System.Reflection.PropertyInfo FindProp(Type t, string name)
        {
            for (Type c = t; c != null; c = c.BaseType)
            {
                System.Reflection.PropertyInfo p = c.GetProperty(name, AnyInstance | System.Reflection.BindingFlags.DeclaredOnly);
                if (p != null) return p;
            }
            return null;
        }

        private static System.Reflection.FieldInfo FindField(Type t, string name)
        {
            for (Type c = t; c != null; c = c.BaseType)
            {
                System.Reflection.FieldInfo f = c.GetField(name, AnyInstance | System.Reflection.BindingFlags.DeclaredOnly);
                if (f != null) return f;
            }
            return null;
        }

        // reads a field or property by name
        private static object GetM(object o, string name)
        {
            if (o == null) return null;
            Type t = o.GetType();
            System.Reflection.PropertyInfo p = FindProp(t, name);
            if (p != null && p.CanRead) return p.GetValue(o, null);
            System.Reflection.FieldInfo f = FindField(t, name);
            return f != null ? f.GetValue(o) : null;
        }

        // writes a field or property by name; false when there is none (or the value does not fit)
        private static bool SetM(object o, string name, object v)
        {
            if (o == null) return false;
            Type t = o.GetType();
            System.Reflection.PropertyInfo p = FindProp(t, name);
            if (p != null && p.CanWrite)
            {
                p.SetValue(o, ConvertFor(p.PropertyType, v), null);
                return true;
            }
            System.Reflection.FieldInfo f = FindField(t, name);
            if (f != null)
            {
                f.SetValue(o, ConvertFor(f.FieldType, v));
                return true;
            }
            return false;
        }

        private static object ConvertFor(Type target, object v)
        {
            if (v == null || target.IsInstanceOfType(v)) return v;
            if (target.IsEnum) return v is string ? Enum.Parse(target, (string)v) : Enum.ToObject(target, v);
            return Convert.ChangeType(v, target, CultureInfo.InvariantCulture);
        }

        // Volume component parameter: component.<field> is a VolumeParameter with .value and .overrideState
        private static bool SetParam(object comp, string field, object v)
        {
            if (comp == null) return false;
            object p = GetM(comp, field);
            if (p == null) return false;
            if (!SetM(p, "value", v)) return false;
            SetM(p, "overrideState", true);
            return true;
        }

        // sets the first of several possible parameter names that exists (the names differ a little between HDRP versions)
        private static bool SetParamAny(object comp, string[] fields, object v)
        {
            foreach (string f in fields)
                if (SetParam(comp, f, v)) return true;
            return false;
        }

        private void TodInit()
        {
            if (todTried) return;
            todTried = true;
            tVolume = FindType("UnityEngine.Rendering.Volume");
            tProfile = FindType("UnityEngine.Rendering.VolumeProfile");
            tColorAdj = FindHd("ColorAdjustments");
            tIndirect = FindHd("IndirectLightingController");
            tExposure = FindHd("Exposure");
            tFog = FindHd("Fog");
            tHDLight = FindHd("HDAdditionalLightData");
            tLightUnit = FindHd("LightUnit");
            tGoExt = FindHd("GameObjectExtension");
            tLightShape = FindHd("HDLightTypeAndShape");
            string[] skyNames = { "HDRISky", "PhysicallyBasedSky", "ProceduralSky", "GradientSky" };
            foreach (string s in skyNames)
            {
                Type t = FindHd(s);
                if (t != null) tSkies.Add(t);
            }
            if (tGoExt != null)
            {
                foreach (System.Reflection.MethodInfo m in tGoExt.GetMethods())
                    if (m.Name == "AddHDLight" && m.GetParameters().Length == 2) { mAddHDLight = m; break; }
            }
            todHdrp = tVolume != null && tProfile != null && tHDLight != null;
            Logger.LogInfo("Time of day: " + (todHdrp ? "HDRP found" : "HDRP NOT found (the sun is still moved)") +
                           " [volume " + (tVolume != null) + ", profile " + (tProfile != null) + ", HD light " + (tHDLight != null) +
                           ", color adjustments " + (tColorAdj != null) + ", indirect lighting " + (tIndirect != null) +
                           ", exposure " + (tExposure != null) + ", sky types " + tSkies.Count + ", AddHDLight " + (mAddHDLight != null) + "].");
        }

        private float TodLux(Light l)
        {
            try
            {
                if (tHDLight != null)
                {
                    Component hd = l.GetComponent(tHDLight);
                    object v = hd != null ? GetM(hd, "intensity") : null;
                    if (v is float) return (float)v;
                }
            }
            catch (Exception) { }
            return l.intensity;
        }

        private void TodSetLux(Light l, float v)
        {
            try
            {
                if (tHDLight != null)
                {
                    Component hd = l.GetComponent(tHDLight);
                    if (hd != null && SetM(hd, "intensity", v)) return;
                }
            }
            catch (Exception) { }
            l.intensity = v;
        }

        private static Color Tint(Color a, Color b)
        {
            return new Color(a.r * b.r, a.g * b.g, a.b * b.b, 1f);
        }

        // the map's strongest directional light
        private Light TodFindSun()
        {
            Light best = null;
            float bestLux = -1f;
            foreach (Light l in UnityEngine.Object.FindObjectsOfType<Light>())
            {
                if (l == null || l.type != LightType.Directional) continue;
                if (todMoonGO != null && l.gameObject == todMoonGO) continue;
                float lux = TodLux(l);
                if (l.enabled && lux > bestLux) { bestLux = lux; best = l; }
            }
            if (best == null) best = RenderSettings.sun;
            return best;
        }

        private void TodHoldSun()
        {
            if (todSun == null || todSunHeld) return;
            todSunHeld = true;
            todSunRot = todSun.transform.rotation;
            todSunCol = todSun.color;
            todSunLux = Mathf.Max(1f, TodLux(todSun));
            Vector3 sunFwd = todSunRot * Vector3.forward;
            Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                "Time of day: sun is '{0}', {1:0} lux, pointing {2}, {3:0} degrees above the horizon, colour ({4:0.00}, {5:0.00}, {6:0.00}).",
                todSun.name, todSunLux, sunFwd.ToString("F2"), Mathf.Asin(Mathf.Clamp(-sunFwd.y, -1f, 1f)) * Mathf.Rad2Deg,
                todSunCol.r, todSunCol.g, todSunCol.b));
        }

        private void TodRestoreSun()
        {
            if (todSun == null || !todSunHeld) return;
            todSun.transform.rotation = todSunRot;
            todSun.color = todSunCol;
            TodSetLux(todSun, todSunLux);
        }

        // elevation above the horizon in degrees (negative = under it), the azimuth turned by azOff degrees from the map's own sun
        private static Quaternion TodDirection(Quaternion original, float elevDeg, float azOffDeg)
        {
            Vector3 f0 = original * Vector3.forward;
            Vector2 h = new Vector2(f0.x, f0.z);
            if (h.sqrMagnitude < 0.0001f) h = new Vector2(0f, 1f);
            h.Normalize();
            float a = azOffDeg * Mathf.Deg2Rad;
            float hx = h.x * Mathf.Cos(a) - h.y * Mathf.Sin(a);
            float hz = h.x * Mathf.Sin(a) + h.y * Mathf.Cos(a);
            float e = elevDeg * Mathf.Deg2Rad;
            Vector3 fwd = new Vector3(hx * Mathf.Cos(e), -Mathf.Sin(e), hz * Mathf.Cos(e));
            return Quaternion.LookRotation(fwd, Vector3.up);
        }

        private Light TodNewLight(string name, bool directional)
        {
            GameObject go = null;
            Light l = null;
            if (mAddHDLight != null && tLightShape != null)
            {
                try
                {
                    go = new GameObject(name);
                    object shape = Enum.Parse(tLightShape, directional ? "Directional" : "Point");
                    mAddHDLight.Invoke(null, new object[] { go, shape });
                    l = go.GetComponent<Light>();
                }
                catch (Exception ex)
                {
                    LogOnce("Time of day AddHDLight", ex);
                    if (go != null) UnityEngine.Object.Destroy(go);
                    go = null;
                    l = null;
                }
            }
            if (l == null)
            {
                go = new GameObject(name);
                l = go.AddComponent<Light>();
                l.type = directional ? LightType.Directional : LightType.Point;
                if (tHDLight != null && go.GetComponent(tHDLight) == null) go.AddComponent(tHDLight);
            }
            l.shadows = LightShadows.None;
            return l;
        }

        private void TodSetUnit(Light l, string unit)
        {
            try
            {
                Component hd = tHDLight != null ? l.GetComponent(tHDLight) : null;
                if (hd != null && tLightUnit != null) SetM(hd, "lightUnit", Enum.Parse(tLightUnit, unit));
            }
            catch (Exception ex) { LogOnce("Time of day light unit", ex); }
        }

        // ---- the overlay volume
        private void TodDestroyOverlay()
        {
            if (todOverlayGO != null)
            {
                todOverlayGO.SetActive(false);              // Destroy only takes effect at the end of the frame; this hides it from the searches below
                UnityEngine.Object.Destroy(todOverlayGO);
            }
            todOverlayGO = null;
            if (todProfileObj is UnityEngine.Object) UnityEngine.Object.Destroy((UnityEngine.Object)todProfileObj);
            todProfileObj = null;
        }

        private object TodAddComponent(object profile, Type t)
        {
            if (t == null || profile == null) return null;
            System.Reflection.MethodInfo add = profile.GetType().GetMethod("Add", new Type[] { typeof(Type), typeof(bool) });
            return add != null ? add.Invoke(profile, new object[] { t, false }) : null;
        }

        // The value a sky parameter has in the map's own volumes (the highest priority one that sets it), or null.
        private object TodBaseParam(Type compType, string field)
        {
            if (tVolume == null || compType == null) return null;
            object best = null;
            float bestPrio = float.NegativeInfinity;
            foreach (UnityEngine.Object vo in UnityEngine.Object.FindObjectsOfType(tVolume))
            {
                Component vc = vo as Component;
                if (vc == null || vc.gameObject == todOverlayGO) continue;
                object prof = GetM(vc, "sharedProfile");
                System.Collections.IEnumerable comps = prof != null ? GetM(prof, "components") as System.Collections.IEnumerable : null;
                if (comps == null) continue;
                foreach (object c in comps)
                {
                    if (c == null || c.GetType() != compType) continue;
                    object p = GetM(c, field);
                    object ov = p != null ? GetM(p, "overrideState") : null;
                    if (!(ov is bool) || !(bool)ov) continue;
                    object prio = GetM(vc, "priority");
                    float pr = prio is float ? (float)prio : 0f;
                    if (pr >= bestPrio) { bestPrio = pr; best = GetM(p, "value"); }
                }
            }
            return best;
        }

        private int TodVolumeLayer()
        {
            if (tVolume == null) return 0;
            foreach (UnityEngine.Object vo in UnityEngine.Object.FindObjectsOfType(tVolume))
            {
                Component vc = vo as Component;
                if (vc != null && vc.gameObject != todOverlayGO) return vc.gameObject.layer;
            }
            return 0;
        }

        // ---- the presets
        private float NightPostEv() { return 3f * nightBright - 1f; }          // +2 EV at 1.00x

        private void ApplyTod(Tod mode)
        {
            TodInit();
            string log = "";

            // sun
            if (todSun == null) { todSun = TodFindSun(); todSunHeld = false; }
            if (todSun != null) TodHoldSun();

            TodDestroyOverlay();
            TodRestoreSun();
            if (!(mode == Tod.Night && todNightOn)) TodRestoreLights();      // a slider moved at night: the lights stay on meanwhile
            if (todMoonGO != null) todMoonGO.SetActive(false);
            todNightOn = false;
            if (mode != Tod.Night) TodRestoreDims();
            if (mode == Tod.Default)
            {
                todStatus = "Time of day: the game's own light.";
                Logger.LogInfo("Time of day: default (everything put back).");
                return;
            }
            if (todSun == null) log += " No sun (directional light) was found, so only the overlay is used.";

            // values per preset
            float elev, az, sunMult, sat, post, indirect, reflect, skyDelta;
            Color sunTint, filter;
            switch (mode)
            {
                case Tod.Morning:
                    elev = 14f; az = 0f; sunMult = 0.55f; sunTint = new Color(1f, 0.78f, 0.58f); filter = new Color(1f, 0.93f, 0.85f);
                    sat = 0f; post = 0.3f; indirect = 0.9f; reflect = 0.9f; skyDelta = -0.5f;
                    break;
                case Tod.Noon:
                    elev = 68f; az = 0f; sunMult = 1f; sunTint = new Color(1f, 0.98f, 0.94f); filter = Color.white;
                    sat = 5f; post = 0f; indirect = 1f; reflect = 1f; skyDelta = 0f;
                    break;
                case Tod.Afternoon:
                    elev = 12f; az = 160f; sunMult = 0.85f; sunTint = new Color(1f, 0.76f, 0.52f); filter = new Color(1f, 0.94f, 0.86f);
                    sat = 2f; post = 0.9f; indirect = 0.9f; reflect = 0.9f; skyDelta = -0.3f;
                    break;
                case Tod.Evening:
                    // 0.8.7: the look of the Encinitas map (its sun is about 20 degrees high, from the map's own direction), a little darker
                    elev = 20f; az = 0f; sunMult = 0.75f; sunTint = new Color(1f, 0.9f, 0.78f); filter = new Color(0.98f, 0.93f, 0.9f);
                    sat = 4f; post = 0f; indirect = 0.8f; reflect = 0.85f; skyDelta = -0.7f;
                    break;
                default:
                    elev = -25f; az = 0f; sunMult = 0.0005f; sunTint = Color.white; filter = new Color(0.62f, 0.72f, 1f);
                    sat = -30f; post = NightPostEv(); indirect = 0.04f; reflect = 0.12f; skyDelta = -11f;
                    break;
            }
            bool night = mode == Tod.Night;

            // sun
            if (todSun != null)
            {
                todSun.transform.rotation = TodDirection(todSunRot, elev, az);
                todSun.color = Tint(todSunCol, sunTint);
                TodSetLux(todSun, todSunLux * sunMult);
            }

            // moon
            if (night && todSun != null)
            {
                try
                {
                    if (todMoon == null)
                    {
                        todMoon = TodNewLight("StatsMenu moon", true);
                        todMoonGO = todMoon.gameObject;
                    }
                    todMoonGO.SetActive(true);
                    todMoon.transform.rotation = TodDirection(todSunRot, 40f, 100f);
                    todMoon.color = new Color(0.55f, 0.68f, 1f);
                    TodSetUnit(todMoon, "Lux");
                    TodSetLux(todMoon, Mathf.Clamp(todSunLux, 1000f, 200000f) * 0.006f);
                    todMoon.shadows = todSun.shadows;
                    log += " Moon added.";
                }
                catch (Exception ex) { LogOnce("Time of day moon", ex); log += " The moon could not be added."; }
            }

            // overlay volume
            if (todHdrp)
            {
                try
                {
                    GameObject go = new GameObject("StatsMenu time of day");
                    go.layer = TodVolumeLayer();
                    Component vol = go.AddComponent(tVolume);
                    SetM(vol, "isGlobal", true);
                    SetM(vol, "priority", 1000f);
                    SetM(vol, "weight", 1f);
                    object prof = UnityEngine.ScriptableObject.CreateInstance(tProfile);
                    todOverlayGO = go;
                    todProfileObj = prof;

                    int nSet = 0;
                    object ca = TodAddComponent(prof, tColorAdj);
                    if (ca != null)
                    {
                        if (SetParam(ca, "colorFilter", filter)) nSet++;
                        if (SetParam(ca, "saturation", sat)) nSet++;
                        if (Mathf.Abs(post) > 0.001f && SetParam(ca, "postExposure", post)) nSet++;
                    }
                    else log += " Color adjustments not available.";

                    object il = TodAddComponent(prof, tIndirect);
                    if (il != null && Mathf.Abs(indirect - 1f) + Mathf.Abs(reflect - 1f) > 0.001f)
                    {
                        if (SetParamAny(il, new string[] { "indirectDiffuseIntensity", "diffuseIntensity" }, indirect)) nSet++;
                        if (SetParamAny(il, new string[] { "indirectSpecularIntensity", "reflectionIntensity", "specularIntensity" }, reflect)) nSet++;
                    }

                    if (night)
                    {
                        // a fixed exposure that matches the map's sun, so the night is not brightened back up by the automatic one
                        object expo = TodAddComponent(prof, tExposure);
                        if (expo != null)
                        {
                            bool okMode = SetParam(expo, "mode", "Fixed");
                            bool okEv = SetParam(expo, "fixedExposure", Mathf.Log(Mathf.Clamp(todSunLux, 1000f, 200000f) / 2.5f, 2f) - 1f);
                            if (okMode && okEv) nSet++;
                            else log += " Exposure could not be fixed.";
                        }

                        // fog that follows the sky colour would stay bright, so it is darkened as well
                        object fog = TodAddComponent(prof, tFog);
                        if (fog != null)
                        {
                            bool okTint = SetParam(fog, "tint", new Color(0.08f, 0.1f, 0.18f, 1f));
                            bool okColor = SetParam(fog, "color", new Color(0.02f, 0.03f, 0.06f, 1f));
                            if (okTint || okColor) nSet++;
                        }
                    }

                    int skies = 0;
                    string skyNote = "";
                    foreach (Type st in tSkies)
                    {
                        object baseEv = TodBaseParam(st, "exposure");
                        if (!night && !(baseEv is float)) continue;               // without the map's own value only the night can be set
                        object sc = TodAddComponent(prof, st);
                        float value = (baseEv is float ? (float)baseEv : 0f) + skyDelta;
                        if (sc != null && Mathf.Abs(skyDelta) > 0.001f && SetParam(sc, "exposure", value))
                        {
                            skies++;
                            nSet++;
                            skyNote += (skyNote.Length > 0 ? ", " : "") + st.Name + " " +
                                       (baseEv is float ? ((float)baseEv).ToString("0.00", CultureInfo.InvariantCulture) : "?") + " -> " +
                                       value.ToString("0.00", CultureInfo.InvariantCulture);
                        }
                    }
                    log += " Overlay: " + nSet + " settings (" + skies + " sky).";
                    if (skyNote.Length > 0) log += " Sky exposure: " + skyNote + ".";
                    SetM(vol, "sharedProfile", prof);
                }
                catch (Exception ex)
                {
                    LogOnce("Time of day overlay", ex);
                    log += " The overlay failed (see the log).";
                }
            }
            else log += " The game's volume system was not found, so the sky and exposure are not changed.";

            todStatus = "Time of day: " + mode + "." + log;
            Logger.LogInfo(todStatus);
            if (night)
            {
                todNightOn = true;
                todLightClock = 0f;
                todDimDirty = false;
                try { TodApplyDims(); }
                catch (Exception ex) { LogOnce("Time of day night extras", ex); }
                if (!todScanned && !todScanning) StartCoroutine(TodScan());
            }
        }

        // a night slider moved: the overlay is rebuilt a moment after the last movement; lights are only re-placed
        private void TodSliderMoved(bool overlay)
        {
            if (todApplied != Tod.Night) return;
            if (overlay) { todRefresh = true; todRefreshAt = Time.unscaledTime + 0.3f; }
            else todLightClock = 0f;
        }

        private void SetTod(Tod t)
        {
            tod = t;
            todRefresh = true;
            todRefreshAt = 0f;
            status = "";
        }

        private string TodMark(Tod t) { return tod == t ? "  (ON)" : ""; }

        private bool TodSceneChanged()
        {
            string key = UnityEngine.SceneManagement.SceneManager.sceneCount + ":" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            bool sunGone = todSunHeld && todSun == null;
            if (key == todSceneKey && !sunGone) return false;
            bool first = todSceneKey.Length == 0;
            todSceneKey = key;
            if (first) return false;
            // a different map: nothing from the old one is valid
            todGen++;
            todSun = null;
            todSunHeld = false;
            todScanned = false;
            todScanning = false;
            TodClearSpots();
            todOld.Clear();
            foreach (Light pl in todPool)
                if (pl != null) UnityEngine.Object.Destroy(pl.gameObject);
            todPool.Clear();
            todFree.Clear();
            TodDestroyOverlay();
            if (todMoonGO != null) UnityEngine.Object.Destroy(todMoonGO);
            todMoon = null;
            todMoonGO = null;
            todNightOn = false;
            return true;
        }

        private void UpdateTimeOfDay()
        {
            float now = Time.unscaledTime;
            Tod want = vanilla ? Tod.Default : tod;
            if (now >= todCheck)
            {
                todCheck = now + 1f;
                try
                {
                    if (TodSceneChanged() && want != Tod.Default) { todRefresh = true; todRefreshAt = 0f; }
                }
                catch (Exception ex) { LogOnce("Time of day scene check", ex); }
            }
            // 0.9.4: in the edit-skater menu and on the loading screen the time of day is not touched (the scene bookkeeping above still runs,
            // so the old map's overlay is dropped when the scene changes and the chosen time is put on the new map when the mod is back)
            if (ModHeld) return;
            // look through the map as soon as the menu is open, so that Night has its lights the moment it is chosen
            if (open && !vanilla && !todScanned && !todScanning && todSceneKey.Length > 0)
            {
                try
                {
                    TodInit();
                    StartCoroutine(TodScan());
                }
                catch (Exception ex) { LogOnce("Time of day prescan", ex); }
            }
            if (want == Tod.Default && todApplied == Tod.Default && !todRefresh) return;
            if (todApplied != want || (todRefresh && now >= todRefreshAt))
            {
                todRefresh = false;
                todApplied = want;
                try { ApplyTod(want); }
                catch (Exception ex)
                {
                    LogOnce("Time of day", ex);
                    todStatus = "Time of day failed: " + ex.Message;
                }
            }
            if (todApplied == Tod.Night && todScanned)
            {
                try { TodSweepTick(); }
                catch (Exception ex)
                {
                    LogOnce("Time of day sweep", ex);
                    todSweepLeft = 0;
                }
            }
            if (todApplied == Tod.Night && now >= todLightClock)
            {
                todLightClock = now + 0.5f;
                if (todDimDirty)
                {
                    todDimDirty = false;
                    try { TodApplyDims(); }
                    catch (Exception ex) { LogOnce("Time of day dim", ex); }
                }
                try { TodProbeStep(); }
                catch (Exception ex) { LogOnce("Time of day probes", ex); }
                try { TodRefreshLights(); }
                catch (Exception ex) { LogOnce("Time of day lights", ex); }
            }
        }

        // ---- night lights
        private void TodConsider(Renderer r, Dictionary<long, bool> taken)
        {
            GameObject go = r.gameObject;
            if (!go.activeInHierarchy) return;
            string root = r.transform.root.name.ToLowerInvariant();
            if (root.Contains("skater") || root.Contains("player") || root.Contains("camera")) return;
            string n = go.name.ToLowerInvariant();
            Bounds b = r.bounds;
            Vector3 sz = b.size;
            float big = Mathf.Max(sz.x, Mathf.Max(sz.y, sz.z));
            if (big < 0.05f) return;
            if (big >= 8f || HasAny(n, BackdropWords) || HasAny(root, BackdropWords)) TodConsiderLarge(r, n, root, b);
            if (big > 40f) return;

            bool window = big < 6f && big > 0.25f && HasAny(n, WindowWords) && !HasAny(n, NotWindowWords);
            bool lamp = big < 14f && HasAny(n, LampWords) && !HasAny(n, NotLampWords);
            bool emissive = false;
            Color ec = Color.white;
            if (!window && big < 5f)
            {
                Material[] ms = r.sharedMaterials;
                for (int k = 0; k < ms.Length; k++)
                {
                    Material m = ms[k];
                    if (m == null) continue;
                    if (m.HasProperty("_EmissiveColor"))
                    {
                        Color c = m.GetColor("_EmissiveColor");
                        float mx = c.maxColorComponent;
                        if (mx > 0.05f) { emissive = true; ec = new Color(Mathf.Clamp01(c.r / mx), Mathf.Clamp01(c.g / mx), Mathf.Clamp01(c.b / mx), 1f); break; }
                    }
                    string mn = m.name.ToLowerInvariant();
                    if (!HasAny(n, NotWindowWords) && big > 0.25f && HasAny(mn, WindowWords)) { window = true; break; }
                }
            }
            if (!window && !lamp && !emissive) return;

            Vector3 pos = b.center;
            if (!window && sz.y > 2.5f) pos = new Vector3(b.center.x, b.max.y - Mathf.Min(0.3f, sz.y * 0.1f), b.center.z);
            long key = ((long)Mathf.FloorToInt(pos.x / 1.5f) * 73856093L) ^ ((long)Mathf.FloorToInt(pos.y / 1.5f) * 19349663L) ^
                       ((long)Mathf.FloorToInt(pos.z / 1.5f) * 83492791L) ^ (window ? 1L : 0L);
            if (taken.ContainsKey(key)) return;
            taken[key] = true;

            TodSpot s = new TodSpot();
            s.Pos = pos;
            s.Window = window;
            if (window)
            {
                int h = (Mathf.FloorToInt(pos.x * 3.7f) * 31 + Mathf.FloorToInt(pos.y * 5.3f) * 17 + Mathf.FloorToInt(pos.z * 2.9f)) & 0x7fffffff;
                s.Tone = (h % 5 == 0) ? 2 : (h % 3 == 0 ? 1 : 0);
                s.Col = TodToneColor(s.Tone);
                s.Hash = ((h / 7) % 1000) / 1000f;
                s.Pos = pos;
                todNWindow++;
            }
            else if (emissive)
            {
                s.Col = Color.Lerp(new Color(1f, 0.83f, 0.58f), ec, 0.7f);
                todNEmissive++;
            }
            else
            {
                s.Col = new Color(1f, 0.83f, 0.58f);
                todNLamp++;
            }
            todSpots.Add(s);
        }

        private static Color TodToneColor(int tone)
        {
            if (tone == 2) return new Color(0.72f, 0.84f, 1f);
            if (tone == 1) return new Color(1f, 0.9f, 0.7f);
            return new Color(1f, 0.8f, 0.5f);
        }

        // Big things: the picture or dome around the map, dimmed at night. The map's own merged meshes are left alone.
        private void TodConsiderLarge(Renderer r, string n, string root, Bounds b)
        {
            Vector3 sz = b.size;
            float hmax = Mathf.Max(sz.x, sz.z);
            float hmin = Mathf.Min(sz.x, sz.z);
            bool nameBack = HasAny(n, BackdropWords) || HasAny(root, BackdropWords);
            bool sprite = r.GetType().Name == "SpriteRenderer";
            bool bigSprite = sprite && Mathf.Max(hmax, sz.y) >= 8f;
            bool vistaName = hmax >= 30f && n.Contains("vista");
            if (hmax < 25f && !nameBack && !bigSprite && !vistaName) return;

            Material[] ms = r.sharedMaterials;
            // 0.8.8: a picture or panorama that the map's light does not touch (an "unlit" shader, or a glowing material) stays as
            // bright at night as at noon. When it is 25 m or bigger and has no collider it is dimmed like the other backdrops.
            bool photo = false;
            if (!sprite)
                for (int pk = 0; pk < ms.Length && !photo; pk++)
                {
                    Material pm = ms[pk];
                    if (pm == null || pm.shader == null) continue;
                    string psn = pm.shader.name.ToLowerInvariant();
                    if (psn.Contains("unlit") && !psn.Contains("cutout") && !psn.Contains("soft edge")) photo = true;
                    else if (hmax >= 40f && pm.HasProperty("_EmissiveColor") && pm.GetColor("_EmissiveColor").maxColorComponent > 0.05f) photo = true;
                }
            if (hmax < 80f && !nameBack && !bigSprite && !vistaName && !photo) return;
            Camera cam = TodCamera();
            bool encloses = cam != null && hmax >= 80f && sz.y >= 20f && sz.y >= 0.1f * hmax && b.Contains(cam.transform.position);
            bool bigCard = hmax >= 80f && hmin < 3f && sz.y >= 20f;
            bool ground = HasAny(n, NotBuildingWords);
            // a picture has no collider; a big object with one is part of the map (its ground, its merged buildings) and stays as it is
            bool solid = false;
            Collider[] cols = r.GetComponents<Collider>();
            for (int c = 0; c < cols.Length && !solid; c++)
                if (cols[c] != null && cols[c].enabled && !cols[c].isTrigger) solid = true;
            // far scenery the rules above miss (the map's mountains or skyline): a "vista" shader or name, or a piece 1000 m wide
            // and 100 m tall with no collider (ground, water and roads by name are left alone)
            bool vista = false;
            if (!solid)
            {
                vista = vistaName;
                for (int k = 0; k < ms.Length && !vista; k++)
                    if (ms[k] != null && ms[k].shader != null && ms[k].shader.name.ToLowerInvariant().Contains("vista")) vista = true;
                if (!vista && hmax >= 1000f && sz.y >= 100f && !HasAny(n, VistaNotWords)) vista = true;
            }
            bool dim = nameBack || bigSprite || vista || (photo && !solid && !ground) || (photo && hmax >= 100f && sz.y >= 60f && !ground) || ((encloses || bigCard) && !ground && !solid);
            if (todKeptLogged < 40 && (hmax >= 80f || photo))
            {
                todKeptLogged++;
                Logger.LogInfo("Time of day: big object '" + r.gameObject.name + "' (" + sz.ToString("F0") + " m, shader " +
                               (ms.Length > 0 && ms[0] != null ? ms[0].shader.name : "?") + ", around the camera: " + encloses +
                               ", has a collider: " + solid + ", unlit or glowing: " + photo + ", dimmed at night: " + dim + ").");
            }
            if (dim) TodAddDim(r, ms, sprite);
        }

        // colour properties that are really numbers (HDRP keeps its UV masks and tiling in "colours"); dimming them breaks the textures
        private static bool TodDimmableColor(string name)
        {
            string low = name.ToLowerInvariant();
            return !(low.Contains("mask") || low.Contains("uv") || low.Contains("tiling") || low.Contains("offset") || low.Contains("constant") ||
                     low.Contains("scale") || low.Contains("profile") || low.EndsWith("_st"));
        }

        // Dims every colour property of the materials (the shader may call them anything); a shader with no colour property
        // gets its "intensity" / "brightness" numbers dimmed instead.
        private void TodAddDim(Renderer r, Material[] ms, bool sprite)
        {
            int slots = 0;
            if (sprite)
            {
                TodDim sd = new TodDim();
                sd.R = r;
                sd.Sprite = true;
                object c = GetM(r, "color");
                sd.SpriteOrig = c is Color ? (Color)c : Color.white;
                todDims.Add(sd);
                slots = 1;
            }
            else
            {
                for (int k = 0; k < ms.Length; k++)
                {
                    Material m = ms[k];
                    if (m == null || m.shader == null) continue;
                    Shader sh = m.shader;
                    var cprops = new List<string>();
                    var ccols = new List<Color>();
                    var fprops = new List<string>();
                    var fvals = new List<float>();
                    int cnt = sh.GetPropertyCount();
                    for (int q = 0; q < cnt && cprops.Count < 16; q++)
                    {
                        string pn = sh.GetPropertyName(q);
                        UnityEngine.Rendering.ShaderPropertyType pt = sh.GetPropertyType(q);
                        if (pt == UnityEngine.Rendering.ShaderPropertyType.Color)
                        {
                            if (!TodDimmableColor(pn)) continue;
                            cprops.Add(pn);
                            ccols.Add(m.GetColor(pn));
                        }
                        else if (pt == UnityEngine.Rendering.ShaderPropertyType.Float || pt == UnityEngine.Rendering.ShaderPropertyType.Range)
                        {
                            string low = pn.ToLowerInvariant();
                            if (low.Contains("intensity") || low.Contains("brightness"))
                            {
                                fprops.Add(pn);
                                fvals.Add(m.GetFloat(pn));
                            }
                        }
                    }
                    if (cprops.Count == 0 && fprops.Count == 0) continue;
                    TodDim d = new TodDim();
                    d.R = r;
                    d.Index = k;
                    if (cprops.Count > 0)
                    {
                        d.Props = cprops.ToArray();
                        d.Orig = ccols.ToArray();
                    }
                    else
                    {
                        d.FProps = fprops.ToArray();
                        d.FOrig = fvals.ToArray();
                    }
                    todDims.Add(d);
                    slots++;
                }
            }
            todNDim++;
            if (todNDim <= 12)
                Logger.LogInfo("Time of day: backdrop '" + r.gameObject.name + "' (" + r.bounds.size.ToString("F0") + " m, " +
                               (sprite ? "sprite" : "shader " + (ms.Length > 0 && ms[0] != null ? ms[0].shader.name : "?")) + ", " +
                               slots + " material slot(s) found to dim) is dimmed at night.");
        }

        // how much the backdrops are multiplied: the night's exposure is brighter than the day's by 1 + the brightness EV, so
        // the same picture would be that much brighter; 0.06 is about what a moonlit surface shows
        private float TodDimFactor()
        {
            return Mathf.Clamp(0.06f * nightBack / Mathf.Pow(2f, 1f + NightPostEv()), 0f, 1f);
        }

        private void TodApplyDims()
        {
            float f = TodDimFactor();
            foreach (TodDim d in todDims)
            {
                if (d.R == null) continue;
                try
                {
                    if (d.Sprite)
                    {
                        Color so = d.SpriteOrig;
                        SetM(d.R, "color", new Color(so.r * f, so.g * f, so.b * f, so.a));
                    }
                    else
                    {
                        MaterialPropertyBlock mpb = new MaterialPropertyBlock();
                        d.R.GetPropertyBlock(mpb, d.Index);
                        if (d.Props != null)
                        {
                            for (int i = 0; i < d.Props.Length; i++)
                            {
                                Color o = d.Orig[i];
                                mpb.SetColor(d.Props[i], new Color(o.r * f, o.g * f, o.b * f, o.a));
                            }
                        }
                        if (d.FProps != null)
                        {
                            for (int i = 0; i < d.FProps.Length; i++)
                                mpb.SetFloat(d.FProps[i], d.FOrig[i] * f);
                        }
                        d.R.SetPropertyBlock(mpb, d.Index);
                    }
                    d.On = true;
                }
                catch (Exception ex) { LogOnce("Time of day dim", ex); }
            }
        }

        private void TodRestoreDims()
        {
            foreach (TodDim d in todDims)
            {
                if (!d.On || d.R == null) continue;
                try
                {
                    if (d.Sprite) SetM(d.R, "color", d.SpriteOrig);
                    else d.R.SetPropertyBlock(null, d.Index);
                }
                catch (Exception) { }
                d.On = false;
            }
        }

        // ---- lights
        private float TodSunRef() { return Mathf.Clamp(todSunLux, 1000f, 200000f); }

        // ---- building lights and ceiling lights, found by shooting rays around the camera
        private static long TodCellKey(int a, int b, int c, int d)
        {
            return ((long)a * 73856093L) ^ ((long)b * 19349663L) ^ ((long)c * 83492791L) ^ ((long)d * 2654435761L);
        }

        private static float TodNoise(float a, float b, float c)
        {
            return Mathf.Repeat(Mathf.Sin(a * 12.9898f + b * 78.233f + c * 37.719f) * 43758.5453f, 1f);
        }

        // A light on a building. The wall that was hit is cut into places (6 m wide, one floor high); a place gets a light only
        // by chance (the "Building lights" share), at a random spot inside it, so the lights are not in neat rows. The wall must be
        // flat around that spot (poles, trees and cars are left out), at least a floor above the ground, and be part of
        // something at least 8 m tall and 8 m wide (a building, not a fence or a sign).
        private bool TodWindowAt(RaycastHit hit, float share)
        {
            Vector3 n = hit.normal;
            if (Mathf.Abs(n.y) > 0.2f || hit.rigidbody != null) return false;
            Vector3 nh = new Vector3(n.x, 0f, n.z);
            if (nh.sqrMagnitude < 0.01f) return false;
            nh.Normalize();
            string rn = hit.collider.transform.root.name.ToLowerInvariant();
            if (rn.Contains("skater") || rn.Contains("player") || rn.Contains("camera")) return false;

            Vector3 t = new Vector3(-nh.z, 0f, nh.x);                   // along the wall
            Vector3 p = hit.point;
            float u = Vector3.Dot(p, t);
            int cu = Mathf.FloorToInt(u / 6f);
            int cy = Mathf.FloorToInt(p.y / 3.6f);
            int dn = Mathf.RoundToInt(Vector3.Dot(p, nh) / 1.5f);
            int dr = Mathf.RoundToInt(Mathf.Atan2(nh.z, nh.x) * 6f);
            float hash = TodNoise(cu, cy, dn * 3f + dr);
            if (hash >= share) return false;                            // the cheap test first: most places get no light
            long key = TodCellKey(cu, cy, dn, dr);
            if (todCells.ContainsKey(key)) return false;
            todCells[key] = false;                                      // decided; stays false unless a light is made

            Bounds cb = hit.collider.bounds;
            if (Mathf.Max(cb.size.x, cb.size.z) < 8f) return false;

            float ju = (TodNoise(cu * 3.1f, cy * 1.3f, dr) - 0.5f) * 2.6f;
            float jy = (TodNoise(cy * 2.9f, cu * 1.7f, dn) - 0.5f) * 1.2f;
            Vector3 cen = p + t * ((cu + 0.5f) * 6f - u + ju);
            cen.y = (cy + 0.5f) * 3.6f + jy;
            float[] du = { 0f, -0.8f, 0.8f, 0f, 0f };
            float[] dv = { 0f, 0f, 0f, -1.0f, 1.0f };
            Vector3 centerHit = cen;
            for (int q = 0; q < 5; q++)
            {
                Vector3 o = cen + nh * 1.0f + t * du[q] + Vector3.up * dv[q];
                RaycastHit h2;
                if (!Physics.Raycast(o, -nh, out h2, 1.8f, ~0, QueryTriggerInteraction.Ignore)) return false;
                if (Mathf.Abs(h2.distance - 1.0f) > 0.4f || Vector3.Dot(h2.normal, nh) < 0.85f) return false;
                if (q == 0) centerHit = h2.point;
            }

            RaycastHit gh;
            if (!Physics.Raycast(cen + nh * 0.7f + Vector3.up * 0.3f, Vector3.down, out gh, 250f, ~0, QueryTriggerInteraction.Ignore)) return false;
            if (cen.y - gh.point.y < 3.0f) return false;
            if (cb.max.y - gh.point.y < 8f) return false;

            TodSpot s = new TodSpot();
            s.Window = true;
            s.Probed = true;
            s.Key = key;
            s.Nrm = nh;
            s.Pos = centerHit + nh * 0.06f;                             // the light itself is put 0.8 m out from the wall
            s.Hash = hash;
            float tn = TodNoise(cu * 1.7f, cy * 2.3f, dr + 5f);
            s.Tone = tn < 0.15f ? 2 : (tn < 0.45f ? 1 : 0);
            s.Col = TodToneColor(s.Tone);
            todSpots.Add(s);
            todCells[key] = true;
            return true;
        }

        // Forgets the probed spots that are farthest from the camera, so that only `keep` of that kind are left.
        private void TodTrim(bool windows, int keep, Vector3 cp)
        {
            var idx = new List<int>();
            var dd = new List<float>();
            for (int i = 0; i < todSpots.Count; i++)
            {
                TodSpot s = todSpots[i];
                if (!s.Probed || s.Window != windows) continue;
                idx.Add(i);
                dd.Add((s.Pos - cp).sqrMagnitude);
            }
            if (idx.Count <= keep) return;
            var order = new List<int>();
            for (int k = 0; k < idx.Count; k++) order.Add(k);
            order.Sort((a, b) => dd[b].CompareTo(dd[a]));              // farthest first
            var drop = new List<int>();
            for (int k = 0; k < idx.Count - keep; k++) drop.Add(idx[order[k]]);
            drop.Sort();
            for (int k = drop.Count - 1; k >= 0; k--)
            {
                TodSpot gone = todSpots[drop[k]];
                if (gone.L != null) TodFreeLight(gone);
                todCells.Remove(gone.Key);
                todSpots.RemoveAt(drop[k]);
            }
        }

        // Rays from one place at the walls around it; a wall that fits (see TodWindowAt) gets a light. From the camera two thirds of
        // the rays go where it looks; from a place at street level (the sweep) they go up at 6 to 55 degrees.
        private int TodWallRays(Vector3 origin, float share, int rays, float maxDist, bool street, float biasAz, bool biased, int maxMade)
        {
            int made = 0;
            for (int k = 0; k < rays && made < maxMade; k++)
            {
                float az = biased && todRnd.NextDouble() < 0.65 ? biasAz + ((float)todRnd.NextDouble() - 0.5f) * 2.4f : (float)todRnd.NextDouble() * 6.2831853f;
                float r01 = (float)todRnd.NextDouble();
                float pitch = (street ? 6f + 49f * r01 : 2f + 48f * r01 * r01) * Mathf.Deg2Rad;
                Vector3 dir = new Vector3(Mathf.Cos(az) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Sin(az) * Mathf.Cos(pitch));
                todPRays++;
                RaycastHit hit;
                if (!Physics.Raycast(origin, dir, out hit, maxDist, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (TodWindowAt(hit, share))
                {
                    made++;
                    todPWin++;
                }
            }
            return made;
        }

        // A light under the ceiling above a floor point (one per 8 m and storey), if there is a ceiling.
        private bool TodCeilingAt(Vector3 floorPoint)
        {
            RaycastHit ch;
            if (!Physics.Raycast(floorPoint + Vector3.up * 1.0f, Vector3.up, out ch, 14f, ~0, QueryTriggerInteraction.Ignore)) return false;   // open sky
            if (ch.normal.y > -0.6f || ch.distance < 1.8f || ch.rigidbody != null) return false;
            int cx = Mathf.FloorToInt(ch.point.x / 8f);
            int cz = Mathf.FloorToInt(ch.point.z / 8f);
            int cl = Mathf.FloorToInt(ch.point.y / 2.5f);
            long key = TodCellKey(cx, cz, cl, 99);
            if (todCells.ContainsKey(key)) return false;
            todCells[key] = true;
            TodSpot c = new TodSpot();
            c.Ceiling = true;
            c.Probed = true;
            c.Key = key;
            c.Pos = ch.point + ch.normal * 0.5f;
            c.Hash = TodNoise(cx, cz, cl);
            c.Col = c.Hash < 0.7f ? new Color(0.86f, 0.93f, 1f) : new Color(1f, 0.88f, 0.7f);
            todSpots.Add(c);
            todPCeil++;
            return true;
        }

        // Called twice a second at night: shoots rays for new building lights and ceiling lights around the camera. What was found
        // stays (the lights keep burning); only when there are too many, the ones farthest from the camera are forgotten.
        private void TodProbeStep()
        {
            if (!todScanned) return;
            Camera cam = TodCamera();
            if (cam == null) return;
            Vector3 cp = cam.transform.position;
            float share = Mathf.Clamp(0.1f * nightWindows, 0f, 0.5f);

            int winCount = 0, ceilCount = 0;
            foreach (TodSpot s in todSpots)
            {
                if (!s.Probed) continue;
                if (s.Window) winCount++; else ceilCount++;
            }
            if (winCount >= 900) TodTrim(true, 800, cp);
            if (ceilCount >= 300) TodTrim(false, 260, cp);
            if (todCells.Count > 40000)
            {
                todCells.Clear();
                foreach (TodSpot s in todSpots)
                    if (s.Probed) todCells[s.Key] = true;
            }

            if (share > 0.001f)
            {
                Vector3 fwd = cam.transform.forward;
                TodWallRays(cp, share, 240, 150f, false, Mathf.Atan2(fwd.z, fwd.x), true, 30);
            }

            // ceilings: a floor point near the camera, then a ray up from it
            int cmade = 0;
            for (int k = 0; k < 24 && cmade < 4; k++)
            {
                float a = (float)todRnd.NextDouble() * 6.2831853f;
                float rad = 3f + (float)todRnd.NextDouble() * 27f;
                Vector3 o = cp + new Vector3(Mathf.Cos(a) * rad, 0f, Mathf.Sin(a) * rad);
                RaycastHit fh;
                if (!Physics.Raycast(o + Vector3.up * 1.5f, Vector3.down, out fh, 8f, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (fh.normal.y < 0.5f) continue;
                if (TodCeilingAt(fh.point)) cmade++;
            }
        }

        // ---- the sweep at the start of the night: from about 1800 places around the camera (up to 350 m), a ray goes down to find the
        // street, then up for a ceiling and out for walls, so the lights of the whole neighbourhood are found at once
        private void TodStartSweep()
        {
            Camera cam = TodCamera();
            if (cam == null) return;
            todSweepCenter = cam.transform.position;
            todSweepY = cam.transform.position.y;
            todSweepLeft = 1800;
        }

        private void TodSweepTick()
        {
            if (todSweepLeft > 0)
            {
                TodSweepStep();
                return;
            }
            Camera cam = TodCamera();
            if (cam != null && (cam.transform.position - todSweepCenter).sqrMagnitude > 200f * 200f) TodStartSweep();
        }

        private void TodSweepStep()
        {
            float share = Mathf.Clamp(0.1f * nightWindows, 0f, 0.5f);
            System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
            while (todSweepLeft > 0 && sw.ElapsedMilliseconds < 4)
            {
                todSweepLeft--;
                float a = (float)todRnd.NextDouble() * 6.2831853f;
                float rad = 350f * Mathf.Sqrt((float)todRnd.NextDouble());
                Vector3 top = new Vector3(todSweepCenter.x + Mathf.Cos(a) * rad, todSweepY + 450f, todSweepCenter.z + Mathf.Sin(a) * rad);
                RaycastHit[] hits = Physics.RaycastAll(top, Vector3.down, 480f, ~0, QueryTriggerInteraction.Ignore);
                bool havePoint = false;
                Vector3 low = Vector3.zero;
                for (int i = 0; i < hits.Length; i++)
                {
                    RaycastHit h = hits[i];
                    if (h.normal.y < 0.7f || h.rigidbody != null) continue;
                    if (h.point.y < todSweepY - 12f || h.point.y > todSweepY + 6f) continue;
                    TodCeilingAt(h.point);
                    if (!havePoint || h.point.y < low.y)
                    {
                        low = h.point;
                        havePoint = true;
                    }
                }
                if (havePoint && share > 0.001f) TodWallRays(low + Vector3.up * 1.6f, share, 10, 90f, true, 0f, false, 6);
            }
            if (todSweepLeft <= 0)
            {
                todLightClock = 0f;
                Logger.LogInfo("Time of day: first look around done (" + todPRays + " rays): " + todPWin + " building lights and " + todPCeil +
                               " ceiling lights found.");
            }
        }

        private void TodNoVolumetric(Light l)
        {
            try
            {
                Component hd = tHDLight != null ? l.GetComponent(tHDLight) : null;
                if (hd == null) return;
                if (!SetM(hd, "affectsVolumetric", false)) SetM(hd, "affectVolumetric", false);
            }
            catch (Exception ex) { LogOnce("Time of day volumetric", ex); }
        }

        // a light of the pool for a spot (a spot keeps it until it is no longer wanted)
        private void TodGiveLight(TodSpot s)
        {
            Light l = null;
            while (l == null && todFree.Count > 0)
            {
                l = todFree[todFree.Count - 1];
                todFree.RemoveAt(todFree.Count - 1);
            }
            if (l == null)
            {
                l = TodNewLight("StatsMenu light", false);
                TodSetUnit(l, "Candela");
                TodNoVolumetric(l);
                todPool.Add(l);
            }
            if (!l.gameObject.activeSelf) l.gameObject.SetActive(true);
            l.transform.position = s.Nrm.sqrMagnitude > 0.1f ? s.Pos + s.Nrm * 0.8f : s.Pos;
            l.color = s.Col;
            l.range = s.Window ? 12f : (s.Ceiling ? 16f : 26f);
            s.L = l;
            s.Cd = -1f;
        }

        private void TodFreeLight(TodSpot s)
        {
            if (s.L != null)
            {
                s.L.gameObject.SetActive(false);
                todFree.Add(s.L);
            }
            s.L = null;
        }

        // everything made for one map (before a new scan, and when the map changes)
        private void TodClearSpots()
        {
            TodRestoreDims();
            todDims.Clear();
            foreach (TodSpot s in todSpots)
                if (s.L != null) TodFreeLight(s);
            todSpots.Clear();
            todCells.Clear();
            todNLamp = 0;
            todNEmissive = 0;
            todNWindow = 0;
            todNDim = 0;
            todKeptLogged = 0;
            todPRays = 0;
            todPWin = 0;
            todPCeil = 0;
            todSweepLeft = 0;
            todSweepCenter = new Vector3(1000000f, 1000000f, 1000000f);
        }

        private IEnumerator TodScan()
        {
            int gen = todGen;
            todScanning = true;
            todScanned = false;
            TodClearSpots();
            Renderer[] all = UnityEngine.Object.FindObjectsOfType<Renderer>();
            var taken = new Dictionary<long, bool>();
            int count = 0;
            System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < all.Length; i++)
            {
                Renderer r = all[i];
                bool isMesh = r is MeshRenderer;
                if (r != null && r.enabled && (isMesh || r.GetType().Name == "SpriteRenderer"))
                {
                    try
                    {
                        TodConsider(r, taken);
                    }
                    catch (Exception ex) { LogOnce("Time of day scan", ex); }
                }
                if ((++count & 15) == 0 && sw.ElapsedMilliseconds >= 8)
                {
                    yield return null;
                    if (gen != todGen) yield break;             // the map changed meanwhile; a new scan starts for the new one
                    sw.Reset();
                    sw.Start();
                }
            }
            // the map's own lights, so they can be raised too and are not doubled
            todOld.Clear();
            foreach (Light l in UnityEngine.Object.FindObjectsOfType<Light>())
            {
                if (l == null || l.type == LightType.Directional) continue;
                if (todMoonGO != null && l.gameObject == todMoonGO) continue;
                if (todPool.Contains(l)) continue;
                string root = l.transform.root.name.ToLowerInvariant();
                if (root.Contains("skater") || root.Contains("player") || root.Contains("camera")) continue;
                TodOldLight o = new TodOldLight();
                o.L = l;
                o.Enabled = l.enabled;
                try
                {
                    o.HD = tHDLight != null ? l.GetComponent(tHDLight) : null;
                    o.Lux = TodLux(l);
                    o.Unit = o.HD != null ? GetM(o.HD, "lightUnit") : null;
                }
                catch (Exception) { }
                todOld.Add(o);
            }
            todScanning = false;
            todScanned = true;
            Logger.LogInfo("Time of day: scene '" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + "', scanned " + all.Length + " renderers: " + todNLamp + " lamps by name, " + todNEmissive +
                           " emissive fixtures, " + todNWindow + " windows by name, " + todNDim + " backdrops, and " + todOld.Count +
                           " lights of the map itself. Lights on building walls and under ceilings are found around the camera while it is night.");
            todLightClock = 0f;
            if (todApplied == Tod.Night)
            {
                try
                {
                    TodApplyDims();
                }
                catch (Exception ex) { LogOnce("Time of day finish", ex); }
            }
        }

        private void TodRestoreLights()
        {
            foreach (TodOldLight o in todOld)
            {
                if (o.L == null) continue;
                try
                {
                    o.L.enabled = o.Enabled;
                    if (o.Boosted)
                    {
                        if (o.HD != null && o.Unit != null) SetM(o.HD, "lightUnit", o.Unit);
                        TodSetLux(o.L, o.Lux);
                        o.Boosted = false;
                    }
                }
                catch (Exception) { }
            }
            foreach (TodSpot s in todSpots)
            {
                s.L = null;
                s.Cd = 0f;
                s.Lit = false;
            }
            todFree.Clear();
            foreach (Light l in todPool)
            {
                if (l == null) continue;
                l.gameObject.SetActive(false);
                todFree.Add(l);
            }
            todLit = 0;
        }

        private Camera TodCamera()
        {
            Camera c = Camera.main;
            if (c != null) return c;
            Camera[] cs = Camera.allCameras;
            return cs.Length > 0 ? cs[0] : null;
        }

        private void TodRefreshLights()
        {
            if (!todScanned) return;
            Camera cam = TodCamera();
            if (cam == null) return;
            Vector3 cp = cam.transform.position;

            // candela of a lamp (5 times the 0.7.9 value): a lot more than "mid exposure" four metres away, whatever the brightness
            // slider says; window lights and ceiling lights are scaled from the same unit
            float unitCd = TodSunRef() * 4f / Mathf.Pow(2f, NightPostEv());
            float lampCd = unitCd * 5f * nightLamps;
            if (nightLamps < 0.001f) lampCd = 0f;

            // 1. the map's own lights: the nearest ones are raised to lamp strength, the rest keep their own value
            int boosted = 0;
            todOld.Sort((a, b) =>
            {
                float da = a.L != null ? (a.L.transform.position - cp).sqrMagnitude : float.MaxValue;
                float db = b.L != null ? (b.L.transform.position - cp).sqrMagnitude : float.MaxValue;
                return da.CompareTo(db);
            });
            for (int i = 0; i < todOld.Count; i++)
            {
                TodOldLight o = todOld[i];
                if (o.L == null) continue;
                // only lights that were already on: a light the map keeps switched off is switched off for a reason
                bool want = lampCd > 0f && o.Enabled && o.HD != null && boosted < 24 && (o.L.transform.position - cp).sqrMagnitude < 90f * 90f &&
                            (o.L.type == LightType.Point || o.L.type == LightType.Spot);
                if (want)
                {
                    if (o.HD != null && tLightUnit != null) SetM(o.HD, "lightUnit", Enum.Parse(tLightUnit, "Candela"));
                    TodSetLux(o.L, lampCd * 0.6f);
                    o.Boosted = true;
                    boosted++;
                }
                else if (o.Boosted)
                {
                    if (o.HD != null && o.Unit != null) SetM(o.HD, "lightUnit", o.Unit);
                    TodSetLux(o.L, o.Lux);
                    o.L.enabled = o.Enabled;
                    o.Boosted = false;
                }
            }

            // 2. lights of our own at lamps, under ceilings and on buildings. A light that is wanted keeps its own Light object, so
            // it stays on wherever the skater goes; only when more are wanted than the limit, the farthest ones are off.
            int limit = Mathf.Max(8, Mathf.RoundToInt(240f * nightCount));
            int maxCeil = Mathf.Max(8, limit / 8), maxWin = Mathf.Max(12, (limit * 2) / 5);
            float reach = Mathf.Max(0.25f, nightCount);                  // the slider scales how far the lights burn as well
            float rLamp = 260f * reach, rCeil = 80f * reach, rWin = 200f * reach;
            float winShare = Mathf.Clamp(0.1f * nightWindows, 0f, 0.5f);
            float winCd = unitCd * 0.15f;
            var chosen = new List<TodSpot>();
            var dists = new List<float>();
            for (int i = 0; i < todSpots.Count; i++)
            {
                TodSpot s = todSpots[i];
                s.Lit = false;
                float d = (s.Pos - cp).sqrMagnitude;
                if (s.Window) { if (s.Hash >= winShare || d > rWin * rWin) continue; }
                else if (lampCd <= 0f || d > (s.Ceiling ? rCeil * rCeil : rLamp * rLamp)) continue;
                chosen.Add(s);
                dists.Add(d);
            }
            // nearest first
            var order = new List<int>();
            for (int i = 0; i < chosen.Count; i++) order.Add(i);
            order.Sort((a, b) => dists[a].CompareTo(dists[b]));

            int used = 0, windows = 0, ceils = 0;
            for (int k = 0; k < order.Count && used < limit; k++)
            {
                TodSpot s = chosen[order[k]];
                if (s.Window) { if (windows >= maxWin) continue; }
                else if (s.Ceiling) { if (ceils >= maxCeil) continue; }
                // no second light where one of the map's own is already shining
                bool covered = false;
                if (!s.Window && !s.Ceiling)
                {
                    for (int i = 0; i < todOld.Count && !covered; i++)
                        if (todOld[i].Boosted && todOld[i].L != null && (todOld[i].L.transform.position - s.Pos).sqrMagnitude < 2.25f) covered = true;
                }
                if (covered) continue;
                s.Lit = true;
                used++;
                if (s.Window) windows++; else if (s.Ceiling) ceils++;
            }

            // lights that are no longer wanted go back to the pool; the others get (or keep) their own light
            for (int i = 0; i < todSpots.Count; i++)
            {
                TodSpot s = todSpots[i];
                if (!s.Lit)
                {
                    if (s.L != null) TodFreeLight(s);
                    continue;
                }
                if (s.L == null) TodGiveLight(s);
                float cd = s.Window ? winCd : (s.Ceiling ? lampCd * 0.5f : lampCd);
                if (Mathf.Abs(s.Cd - cd) > 0.001f * cd)
                {
                    TodSetLux(s.L, cd);
                    s.Cd = cd;
                }
            }
            todLit = used + boosted;
        }

        private string TodStatus()
        {
            if (vanilla) return "Reverse to Vanilla is ON, so the game's own light is used.";
            if (todStatus.StartsWith("Time of day failed")) return "The time of day did not work. Details are in LogOutput.log.";
            if (todApplied == Tod.Night)
                return "Lights on now: " + todLit + (todScanning ? " (still looking around the map)" : "") + ".";
            return "";
        }

        // ---------------------------------------------------------------- persistence / presets
        // 0.9.8: what a fresh install starts with (the author's own settings). A saved default file (Presets > Save as default) replaces all of it.
        private static Dictionary<string, float> ShippedDefaults()
        {
            string[] lines =
            {
                "Gravity=1.54", "Body spin speed=5", "Pump force=1.34", "Auto-pump force=1.14", "Push force=1.09", "Top push speed=1.47",
                "Pop force=0.95", "High pop force=0.97", "Body lift on pop=1", "Flip speed=1.6", "Scoop speed=1.22",
                "Shuv-it speed=1.18", "Double shuv-it speed=1.08", "Grind friction (dynamic)=1.36", "Grind friction (static)=1",
                "Grind speed damping=1.86", "Sideways pop strength=0", "Stick threshold=2", "Front truck tightness=0.92",
                "Back truck tightness=0.92", "Front truck damping=1", "Back truck damping=1", "Nose foot position=1", "Tail foot position=1",
                "Trick leg reach=1.4", "Foot clearance=1", "Foot offset=1", "Foot offset on pop=1", "Leg steeze blend speed=1.74",
                "Knee rotation speed=1", "Leg steeze tweak speed=1.77", "Animation tweak speed=1.77", "Night brightness=1.4",
                "Night light strength=3", "Building lights=4", "Night light limit=0.93", "Backdrop brightness=1", "Body lean in turns=0.96",
                "Cloth wind=3", "Cloth flutter=3", "Cloth speed effect=3", "Cloth front protection=1.15", "Cloth sleeve clearance=1",
                "Collision shape size=1", "Hem push-out=1", "Hair motion=0.6", "Dreadlock swing=2", "Cloth looseness=1.72",
                "Pants motion=0.06", "Cloth stiffness=0", "Cloth damping=0", "Cloth reaction to movement=0"
            };
            var d = new Dictionary<string, float>();
            foreach (string line in lines)
            {
                int eq = line.LastIndexOf('=');
                float v;
                if (eq > 0 && float.TryParse(line.Substring(eq + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out v))
                    d[line.Substring(0, eq)] = v;
            }
            return d;
        }

        private Dictionary<string, float> ReadFile(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                var d = new Dictionary<string, float>();
                foreach (string line in File.ReadAllLines(path))
                {
                    int eq = line.LastIndexOf('=');
                    if (eq <= 0) continue;
                    float v;
                    if (float.TryParse(line.Substring(eq + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out v))
                        d[line.Substring(0, eq).Trim()] = v;
                }
                return d;
            }
            catch (Exception e)
            {
                Logger.LogWarning("Could not read " + path + ": " + e.Message);
                return null;
            }
        }

        private bool WriteFile(string path)
        {
            try
            {
                var sb = new StringBuilder();
                foreach (Stat s in stats)
                    sb.AppendLine(s.Label + "=" + s.Mult.ToString("0.####", CultureInfo.InvariantCulture));
                File.WriteAllText(path, sb.ToString());
                return true;
            }
            catch (Exception e)
            {
                status = "Could not save: " + e.Message;
                return false;
            }
        }

        private const string VanillaFirst = "Turn off Reverse to Vanilla first.";

        private void SaveDefault()
        {
            if (vanilla) { status = VanillaFirst; return; }
            if (!WriteFile(SavePath)) return;
            foreach (Stat s in stats) saved[s.Label] = s.Mult;
            status = "Saved as your default.";
        }

        // ---- 0.9.8: names of the save slots
        private string SlotNamesPath
        {
            get { return Path.Combine(Paths.ConfigPath, "skaterxl-statsmenu-slotnames.cfg"); }
        }

        private string SlotLabel(int n)
        {
            string s = n >= 1 && n <= SlotCount ? slotNames[n] : null;
            if (s == null || s.Trim().Length == 0) return "Slot " + n;
            return s.Trim();
        }

        private static string CleanSlotName(string s)
        {
            if (s == null) return "";
            s = s.Replace("\r", " ").Replace("\n", " ");
            return s.Length > 24 ? s.Substring(0, 24) : s;
        }

        private void LoadSlotNames()
        {
            try
            {
                if (!File.Exists(SlotNamesPath)) return;
                foreach (string line in File.ReadAllLines(SlotNamesPath))
                {
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    int n;
                    if (!int.TryParse(line.Substring(0, eq).Trim(), out n) || n < 1 || n > SlotCount) continue;
                    slotNames[n] = CleanSlotName(line.Substring(eq + 1));
                }
            }
            catch (Exception e)
            {
                Logger.LogWarning("Could not read the slot names: " + e.Message);
            }
        }

        private void SaveSlotNames()
        {
            try
            {
                var sb = new StringBuilder();
                for (int n = 1; n <= SlotCount; n++)
                    sb.AppendLine(n + "=" + (slotNames[n] ?? ""));
                File.WriteAllText(SlotNamesPath, sb.ToString());
            }
            catch (Exception e)
            {
                status = "Could not save the slot names: " + e.Message;
            }
        }

        private void SaveSlot(int n)
        {
            if (vanilla) { status = VanillaFirst; return; }
            if (WriteFile(SlotPath(n))) { slotHave[n] = true; status = "Saved to " + SlotLabel(n) + "."; }
        }

        private void LoadSlot(int n)
        {
            if (vanilla) { status = VanillaFirst; return; }
            Dictionary<string, float> d = ReadFile(SlotPath(n));
            if (d == null) { status = SlotLabel(n) + " is empty."; return; }
            foreach (Stat s in stats)
            {
                float m;
                s.Mult = d.TryGetValue(s.Label, out m) ? Mathf.Clamp(m, s.Min, s.Max) : 1f;
                s.Apply(gc);
            }
            status = "Loaded " + SlotLabel(n) + ".";
        }

        // 0.9.9: Presets > Recommended settings > Load: every slider goes to the value in ShippedDefaults (what a fresh install starts with).
        // Only the sliders change (the same as a slot does); "Save as default" keeps them.
        private void LoadRecommended()
        {
            if (vanilla) { status = VanillaFirst; return; }
            Dictionary<string, float> d = ShippedDefaults();
            foreach (Stat s in stats)
            {
                float m;
                s.Mult = d.TryGetValue(s.Label, out m) ? Mathf.Clamp(m, s.Min, s.Max) : 1f;
                s.Apply(gc);
            }
            status = "Recommended settings loaded. Press Save as default to keep them.";
        }

        // 0.9.9: which slots have a file (looked up now and then, not on every frame)
        private void RefreshSlotFlags()
        {
            for (int n = 1; n <= SlotCount; n++)
            {
                try { slotHave[n] = File.Exists(SlotPath(n)); }
                catch (Exception) { slotHave[n] = false; }
            }
        }

        private void SetMult(Stat s, float m)
        {
            s.Mult = m;
            s.Apply(gc);
        }

        // Writes a report of every skinned mesh in the scene (what clothing physics would have to work with).
        private void ScanMeshes()
        {
            try
            {
                var all = UnityEngine.Object.FindObjectsOfType<SkinnedMeshRenderer>();
                var sb = new StringBuilder();
                sb.AppendLine("SkinnedMeshRenderers in scene: " + all.Length);
                sb.AppendLine("path | verts | readable | bounds | materials | hasCloth | activeInHierarchy");
                foreach (SkinnedMeshRenderer r in all)
                {
                    Mesh m = r.sharedMesh;
                    sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                        "{0} | {1} | {2} | {3} | {4} | {5} | {6}",
                        PathOf(r.transform),
                        m != null ? m.vertexCount : 0,
                        m != null && m.isReadable,
                        m != null ? m.bounds.size.ToString("F2") : "n/a",
                        r.sharedMaterials.Length,
                        r.GetComponent("Cloth") != null,
                        r.gameObject.activeInHierarchy));
                }
                string path = Path.Combine(Paths.ConfigPath, "skaterxl-clothing-scan.txt");
                File.WriteAllText(path, sb.ToString());
                status = "Report saved: BepInEx/config/skaterxl-clothing-scan.txt";
                Logger.LogInfo(status);
            }
            catch (Exception e)
            {
                status = "The report did not work: " + e.Message;
            }
        }

        private static string PathOf(Transform t)
        {
            var sb = new StringBuilder(t.name);
            while (t.parent != null)
            {
                t = t.parent;
                sb.Insert(0, t.name + "/");
            }
            return sb.ToString();
        }

        // ---------------------------------------------------------------- clothing physics (experimental)
        // Adds Unity's Cloth to the skater's garments. Every cloth particle gets a "max distance" from where the
        // animated mesh wants it: 0 pins it to the body ("the vertex is not simulated but set to the skinned mesh
        // vertex position", per Unity's docs), a larger value lets it swing that far. The top of each garment stays
        // pinned; the hem and the cuffs are free.
        // What the mod last did to the cloth, and how often a slow frame was logged (see "Slow frame" in Update).
        private string lastWork = "";
        private float lastWorkAt;
        private int slowLogs;
        private int lastGcCount;                        // 0.9.5: garbage collections at the last slow frame
        private readonly System.Diagnostics.Stopwatch stepTimer = new System.Diagnostics.Stopwatch();
        private int timingLogs;
        private readonly HashSet<int> pieceLogged = new HashSet<int>();         // 0.9.5: renderers already listed in the log ("Skater piece")
        private int pieceLogs;
        private readonly Dictionary<int, int> guessTries = new Dictionary<int, int>();     // 0.9.5: how often a piece of unknown name was looked at by its shape

        private void NoteWork(string what)
        {
            lastWork = what;
            lastWorkAt = Time.unscaledTime;
        }

        // 0.9.5: how long a step of the update took (only steps over 60 ms are written to the log, 60 lines at most)
        private void StartTiming()
        {
            stepTimer.Reset();
            stepTimer.Start();
        }

        private void LogTiming(string what)
        {
            stepTimer.Stop();
            long ms = stepTimer.ElapsedMilliseconds;
            if (ms < 60 || timingLogs >= 60) return;
            timingLogs++;
            Logger.LogInfo("Timing: " + what + " took " + ms + " ms" +
                           (lastWork.Length > 0 && Time.unscaledTime - lastWorkAt < 2f ? " (the mod's last cloth work, " + lastWork + ", was just now)" : "") + ".");
        }

        // 0.9.5: lists every skinned piece the scan sees, once, with what the mod decided about it by its name. For the pro skaters (their gear
        // names are not known), custom gear and anything that does not move: the log then says what is on the skater.
        private void LogPiece(SkinnedMeshRenderer r, string meshName, string parentName, int kind)
        {
            if (r == null || pieceLogs >= 120 || !pieceLogged.Add(r.GetInstanceID())) return;
            pieceLogs++;
            try
            {
                Mesh m = r.sharedMesh;
                Transform[] b = r.bones;
                Logger.LogInfo("Skater piece: '" + meshName + "' (parent '" + parentName + "', " + (m != null ? m.vertexCount : 0) + " vertices, " +
                               (b != null ? b.Length : 0) + " bones, Skater_ bone " + (HasSkaterBone(r) ? "yes" : "no") + ", " +
                               (r.enabled && r.gameObject.activeInHierarchy ? "shown" : "hidden") + "): " +
                               (kind == 3 ? "hair" : kind == 2 ? "pants" : kind == 1 ? "top" : kind == 0 ? "left alone (body, shoes, eyes...)" : "name not known, looked at by its shape") + ".");
            }
            catch (Exception ex)
            {
                LogOnce("Listing a skater piece", ex);
            }
        }

        // The gear editor makes preview copies of gear (names like 000_skinned_Hair, on another skeleton, up to 27 000 cloth
        // particles each). Cloth on them froze the game for seconds and was still alive when the editor closed. Skater XL's own
        // gear is skinned to a skeleton whose bones are called Skater_...; once any mesh in the scene has such a bone, only
        // meshes with one get cloth. If no mesh has one (another skeleton), nothing is left out because of its bones.
        private const int MaxClothVerts = 20000;
        private bool skaterRigSeen;
        private readonly HashSet<SkinnedMeshRenderer> leftOut = new HashSet<SkinnedMeshRenderer>();

        private static bool HasSkaterBone(SkinnedMeshRenderer r)
        {
            if (r == null) return false;
            Transform[] b = r.bones;
            if (b == null) return false;
            for (int i = 0; i < b.Length; i++)
                if (b[i] != null && b[i].name.StartsWith("Skater_", StringComparison.Ordinal)) return true;
            return false;
        }

        private bool KeepForCloth(SkinnedMeshRenderer r, bool rigKnown)
        {
            string why = null;
            try
            {
                Mesh m = r.sharedMesh;
                if (m != null && m.vertexCount > MaxClothVerts)
                    why = "its mesh has " + m.vertexCount + " vertices, too many for cloth";
                else if (rigKnown && !HasSkaterBone(r))
                    why = "it is not on the skater's skeleton (a preview in the gear editor)";
            }
            catch (Exception ex)
            {
                LogOnce("Checking a garment", ex);
                return true;
            }
            if (why == null) return true;
            if (leftOut.Add(r)) Logger.LogInfo("Cloth: left out '" + r.gameObject.name + "': " + why + ".");
            return false;
        }

        private class ClothEntry
        {
            public Cloth Sim;
            public bool Legs;
            public bool Hair;                           // hair uses its own settings and leash (see PaintHair)
            public bool Dreads;                         // dreadlocks: only the tail at the back moves
            public float Reach;                         // hair only: metres the longest strands may move (longer hair = more)
            public float[] Depth;                       // per particle: -1..1 front to back of the garment/hair (+1 = the +Z side)
            public string Name;
            public float[] Weights;                     // 0..1 per particle: how free it is (see ComputeClothWeights)
            public float[] SideN;                       // per particle: -1..1 across the garment (0 = middle, +-1 = cuffs)
            public float[] Height;                      // per particle: 0 at the hem .. 1 at the collar
            public SkinnedMeshRenderer Rend;
            public bool OrigOffscreen;                  // updateWhenOffscreen before we touched it
            public int Resets;                          // how often the safety check had to reset this garment
            public int CollGen;                         // which set of body shapes this cloth collides with (0 = none)
            public float[] Applied;                     // the leash last written to the cloth (see WriteLeash)
            public float[] Target;                      // scratch: the leash wanted right now
            public Vector3[] Normals;                   // surface normals, read once so every re-paint gives the same result
            public Vector3 PaintDir;                    // direction of travel (horizontal, in the garment's own space) the leash was painted for
            public float DirTimer;                      // how long the direction has been different from PaintDir
            public bool DirDirty;                       // the leash should be re-painted, eased in
            public Transform DriveBone;                 // hair: the bone it is skinned to (the head) ...
            public Matrix4x4 DriveBind;                 // ... and that bone's bind pose (mesh space -> bone space)
            public bool DriveTried;
            public Vector3 HeadLocal;                   // dreads: the head's position in the hair's own space, and its motion
            public Vector3 HeadVel;
            public Vector3 HeadAcc;
            public bool HeadHave;
            public Vector3 WindSm;                      // dreads: the wind on them, smoothed (see UpdateClothWind)
            public bool WindHave;
            public int DiagLogged;                      // dreads: how many state lines have been logged
            public float DiagTime;
            public bool Light;                          // a shirt or long sleeve (about 1000 particles), as opposed to a hoodie (3300)
            public float DriveRetry;                    // hair: when to look for the head bone again if it has gone
            public bool DriveLogged;                    // the "no head bone" message has been logged once
            public float NextWatch;                     // when the safety check next looks at this garment
            public Matrix4x4 Unpose;                    // tops: cloth space (as posed now) -> the garment's own rest space (see BuildUnpose)
            public bool HaveUnpose;
            public float[] Cuff;                        // tops: 0..1 per particle, 1 = right at a wrist and held still (see BuildCuffs); null = no sleeve reaches a wrist
            public int[] Nb;                            // spike guard: the particles nearest to each particle, SpikeNb per particle (-1 = none)
            public float[] NbBase;                      // spike guard: how far each particle sat from the middle of them at rest
            public int NbN;                             // spike guard: particle count the lists were made for
            public float[] NbDist;                      // spike guard: the distance to each of those neighbours, in metres
            public float[] Heat;                        // tops: per particle, how often it stuck out of its surroundings (see LearnSpikes)
            public int HeatLogs;
            public bool Pony;                           // hair: a braided ponytail: only the tail moves, as one piece (see ComputeClothWeights)
            public bool Swing { get { return Dreads || Pony; } }        // dreadlocks and ponytails swing as a whole
            public float[] ShardUntil;                  // swinging hair: per particle, held at the model's position until this time (see WatchSwing)
            public int ShardLogs;
            public int SwingResets;
            public bool FemaleHair;                     // 0.9.2: female hair (the physics for it is off unless Hair/FemaleHairPhysics is on)
            public bool Remake;                         // 0.9.3: the garment's shape could not be measured: take its cloth off and make it again (see UpdateCloth)
            public float SoftWindow;                    // spike guard: when the current minute of gentle fixes began
            public int SoftCount;                       // spike guard: gentle fixes in that minute
            public bool SnapLeash;                      // the next paint may drop a leash to 0 at once
            public float SettleUntil;                   // 0.9.5: until then every particle is held at the model's position (the spike fix that does not re-create the cloth)
            public float LastSettle;                    // 0.9.5: when the last settle began
            public int SpikeResets;                     // 0.9.5: how often the cloth was re-created (off/on) by the spike guard; after 2 only settles are done
            public bool NbSkip;                         // hair too big for the neighbour lists
            public float ShapesOffUntil;                // swinging hair: the body shapes are taken off until this time (see NoteSwingTrouble)
            public float TroubleAt;
            public int Trouble;
            public float NextSpikeCheck;
            public int SpikeStreak;                     // looks in a row that found spikes
            public bool SoftTried;                      // the gentle fix (forget the motion) has been tried for the current spikes
            public float NextHeal;
            public int Heals;                           // how often the spike guard switched this cloth off and on again
            public float OffUntil;                      // the safety net switched this cloth off; it is tried again after this time
            public int Revives;
        }

        // ---------------------------------------------------------------- hem collision for tops
        // The bottom edge of shirts, hoodies and long sleeves used to sink into the skater's waist and the top of the
        // pants. Unity's Cloth only collides with the colliders listed on it, so the plugin builds invisible capsules
        // that follow the skater's skeleton (the waist, a bar across the hips, the two upper thighs and the two wrists,
        // sized to include the pants and the cuffs) and gives them to every top, custom clothing included. Pants and hair
        // do not use them.
        // The capsules sit on an unused physics layer that collides with nothing, so they can never touch the game's
        // own physics; only the cloth sees them.
        private enum ProxyKind { Belly, Pelvis, Crotch, Thigh, Wrist, Chest, Neck }

        private class BodyProxy
        {
            public Transform A;                         // the capsule runs between two points on the line from bone A to bone B
            public Transform B;
            public Transform A2;                        // optional: both ends slide this far (Drop, 0..1) from A towards A2 and from B towards B2
            public Transform B2;
            public float Drop;
            public CapsuleCollider Col;
            public ProxyKind Kind;
            public bool ForHair;                        // false = for shirts and hoodies, true = for dreadlocks
            public float Start;                         // it starts this far (0..1) along that line ...
            public float Frac = 1f;                     // ... and ends this far along it (may go past 1)
        }

        private readonly List<BodyProxy> proxies = new List<BodyProxy>();
        private GameObject proxyRoot;
        private Transform proxyHips;
        private Transform proxyNeck;
        private Transform proxyLegL;                    // the two hip joints: their line tells which way the body faces
        private Transform proxyLegR;
        private int proxyGen;                           // changes whenever the set of shapes changes
        private bool proxyFailed;
        private float proxyRetryAt;                     // 0.8.9: a failed build of the body shapes is tried again after this time
        private int proxyWarned;
        private string proxyStatus = "";

        // radii include a little for the thickness of the pants the shirt hangs over. The shapes for dreadlocks are
        // deliberately on the small side (about the skin of the back and neck): dreadlocks rest against the back, so a
        // shape that reached into them would shove them away the moment it appeared.
        private static float ProxyRadius(ProxyKind k, float torsoLen, float segLen)
        {
            switch (k)
            {
                // 0.6.3 made the waist and thigh shapes smaller and the hem of hoodies sank into the pants again, so the
                // waist is back to its full size, and a bar across the hip joints covers the sides of the hips, which the
                // waist shape (it only runs up the spine) never reached
                case ProxyKind.Belly: return 0.19f * torsoLen;
                case ProxyKind.Pelvis: return 0.20f * torsoLen;      // about 11.5 cm either side of the hip joints
                case ProxyKind.Crotch: return 0.18f * torsoLen;      // the bar below it: the front of the pants between the thighs
                case ProxyKind.Chest: return 0.16f * torsoLen;
                case ProxyKind.Neck: return 0.085f * torsoLen;
                case ProxyKind.Wrist: return 0.115f * segLen;        // forearm length 26 cm -> 3 cm: the wrist and a snug cuff (0.6.5: 3.6 cm, too big)
                default: return 0.24f * segLen;                 // thigh
            }
        }

        private static int FindFreeLayer()
        {
            for (int l = 31; l >= 8; l--)
                if (string.IsNullOrEmpty(LayerMask.LayerToName(l))) return l;
            return -1;
        }

        private void AddProxy(Transform a, Transform b, ProxyKind kind, bool forHair, float start, float frac)
        {
            if (a == null || b == null || a == b) return;
            GameObject go = new GameObject("StatsMenu body shape " + a.name);
            go.transform.SetParent(proxyRoot.transform, false);
            go.layer = proxyLayerValue;
            CapsuleCollider cc = go.AddComponent<CapsuleCollider>();
            cc.direction = 1;                           // along Y; the transform is turned to lie along the bone
            cc.radius = 0.05f;
            cc.height = 0.2f;
            proxies.Add(new BodyProxy { A = a, B = b, Col = cc, Kind = kind, ForHair = forHair, Start = start, Frac = frac });
        }

        // a bar across the hips whose two ends sit some way down the thighs (a fraction of the way from each hip joint to
        // its knee): the part of the pants between the legs, under the hem of a shirt
        private void AddBar(Transform a, Transform b, Transform a2, Transform b2, float drop, ProxyKind kind)
        {
            int before = proxies.Count;
            AddProxy(a, b, kind, false, 0f, 1f);
            if (proxies.Count == before || a2 == null || b2 == null) return;
            BodyProxy p = proxies[proxies.Count - 1];
            p.A2 = a2;
            p.B2 = b2;
            p.Drop = drop;
        }

        private int proxyLayerValue = -1;
        private Animator proxyAnim;
        private bool proxyFemale;                       // 0.8.8: the skater's gear says female: bigger shapes at the hips and thighs

        // 0.8.8: female gear is named like the male gear with an f in front of the kind (fhair..., fshirt..., fpants...), the male
        // gear with an m. When any piece of the skater's gear is called like that, or something says "female", the shapes at the
        // hips and thighs are made bigger, so a top does not sink into skinny jeans or tight pants (wider hips and fuller thighs).
        private static readonly string[] FemaleGearKinds =
        {
            "hair", "shirt", "tee", "hoodie", "pants", "jeans", "shorts", "top", "tank", "longsleeve", "jacket", "sweat", "skirt", "dress",
            "shoe", "body", "head", "bra"
        };

        private static string FemaleReason(Animator anim)
        {
            if (anim == null) return "";
            string nm = anim.gameObject.name.ToLowerInvariant();
            if (nm.Contains("female")) return "'" + anim.gameObject.name + "'";
            if (anim.avatar != null && anim.avatar.name.ToLowerInvariant().Contains("female")) return "avatar '" + anim.avatar.name + "'";
            SkinnedMeshRenderer[] all = anim.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] == null) continue;
                string a = all[i].gameObject.name.ToLowerInvariant();
                string b = all[i].transform.parent != null ? all[i].transform.parent.name.ToLowerInvariant() : "";
                if (a.Contains("female")) return "'" + all[i].gameObject.name + "'";
                if (b.Contains("female")) return "'" + all[i].transform.parent.name + "'";
                for (int k = 0; k < FemaleGearKinds.Length; k++)
                {
                    string pre = "f" + FemaleGearKinds[k];
                    if (a.StartsWith(pre)) return "'" + all[i].gameObject.name + "'";
                    if (b.StartsWith(pre)) return "'" + all[i].transform.parent.name + "'";
                }
            }
            return "";
        }

        private float FemaleScale(ProxyKind k)
        {
            if (!proxyFemale) return 1f;
            switch (k)
            {
                case ProxyKind.Belly: return 1.1f;
                case ProxyKind.Pelvis: return 1.2f;
                case ProxyKind.Crotch: return 1.2f;
                case ProxyKind.Thigh: return 1.25f;
                default: return 1f;
            }
        }

        private float femaleCheckAt;

        private void CheckFemale()
        {
            if (proxyAnim == null || Time.unscaledTime < femaleCheckAt) return;
            femaleCheckAt = Time.unscaledTime + 3f;
            try
            {
                string why = FemaleReason(proxyAnim);
                bool isFemale = why.Length > 0;
                if (isFemale != proxyFemale)
                {
                    proxyFemale = isFemale;
                    if (isFemale)
                        Logger.LogInfo("Collision shapes: the skater looks female (" + why + "): the hip and thigh shapes are made bigger (x1.2), so tops stay out of skinny jeans and tight pants.");
                    else
                        Logger.LogInfo("Collision shapes: the skater's gear does not look female any more: the hip and thigh shapes are back to normal size.");
                }
            }
            catch (Exception ex)
            {
                LogOnce("Female check", ex);
            }
        }

        // the humanoid Animator of the skater that wears this piece: the nearest one above it, or any in the whole skater
        private static Animator FindHumanAnimator(SkinnedMeshRenderer from)
        {
            Animator a = from.GetComponentInParent<Animator>();
            if (a != null && a.isHuman) return a;
            Animator[] all = from.transform.root.GetComponentsInChildren<Animator>(true);
            for (int i = 0; i < all.Length; i++)
                if (all[i] != null && all[i].isHuman && all[i].GetBoneTransform(HumanBodyBones.Hips) != null) return all[i];
            return null;
        }

        // the same warning again and again (a retry every 3 s) would fill the log: the first few only
        private void ProxyWarn(string text)
        {
            proxyWarned++;
            if (proxyWarned <= 4) Logger.LogWarning("Body collision: " + text + (proxyWarned == 4 ? " (further warnings of this kind are not logged; it is tried again every 3 s)" : ""));
        }

        private void BuildBodyProxies(SkinnedMeshRenderer from)
        {
            proxyFailed = true;                         // cleared again only if everything below works
            proxyRetryAt = Time.unscaledTime + 3f;      // 0.8.9: and tried again 3 s later (the skater may not be ready yet)
            Animator anim = FindHumanAnimator(from);
            if (anim == null)
            {
                proxyStatus = "Body collision is unavailable: the skater has no humanoid Animator.";
                ProxyWarn(proxyStatus);
                return;
            }

            Transform hips = anim.GetBoneTransform(HumanBodyBones.Hips);
            Transform neck = anim.GetBoneTransform(HumanBodyBones.Neck);
            if (neck == null) neck = anim.GetBoneTransform(HumanBodyBones.Head);
            if (hips == null || neck == null)
            {
                proxyStatus = "Body collision is unavailable: could not find the skater's hips and neck.";
                ProxyWarn(proxyStatus);
                return;
            }

            int layer = FindFreeLayer();
            if (layer < 0)
            {
                proxyStatus = "Body collision is unavailable: no unused physics layer.";
                ProxyWarn(proxyStatus);
                return;
            }
            for (int k = 0; k < 32; k++) Physics.IgnoreLayerCollision(layer, k, true);

            proxies.Clear();
            proxyRoot = new GameObject("StatsMenu body shapes");
            proxyLayerValue = layer;
            proxyRoot.layer = layer;
            proxyHips = hips;
            proxyNeck = neck;
            proxyLegL = anim.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            proxyLegR = anim.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            proxyAnim = anim;
            proxyFemale = false;
            femaleCheckAt = 0f;
            CheckFemale();

            // for shirts and hoodies: the waist (hips -> spine), a bar across the two hip joints (the hem of a hoodie sits
            // about there), the upper half of each thigh (the lower thigh is left out on purpose: the hands hang there) and
            // the wrists, so cuffs stay out of the wrist. The wrist shape runs from 55% of the way down the forearm to the
            // wrist, so it does not reach the elbow or the sleeve above it.
            Transform spine = anim.GetBoneTransform(HumanBodyBones.Spine);
            if (spine == null) spine = anim.GetBoneTransform(HumanBodyBones.Chest);
            Transform kneeL = anim.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
            Transform kneeR = anim.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            AddProxy(hips, spine, ProxyKind.Belly, false, 0f, 1f);
            AddProxy(proxyLegL, proxyLegR, ProxyKind.Pelvis, false, 0f, 1f);
            // 0.6.6: a second bar 30% of the way down the thighs, under the first. The two thigh shapes only meet at the
            // middle of the body, where they are thin, so the front of the pants between the legs (the fly, the top of the
            // pockets) had nothing to keep the hem of a shirt out of it.
            AddBar(proxyLegL, proxyLegR, kneeL, kneeR, 0.3f, ProxyKind.Crotch);
            AddProxy(proxyLegL, kneeL, ProxyKind.Thigh, false, 0f, 0.5f);
            AddProxy(proxyLegR, kneeR, ProxyKind.Thigh, false, 0f, 0.5f);
            if (wristCollide.Value)
            {
                // from 55% of the way down the forearm to the wrist: not past it, so the shape never reaches into the cuff's end
                AddProxy(anim.GetBoneTransform(HumanBodyBones.LeftLowerArm), anim.GetBoneTransform(HumanBodyBones.LeftHand),
                         ProxyKind.Wrist, false, 0.55f, 1f);
                AddProxy(anim.GetBoneTransform(HumanBodyBones.RightLowerArm), anim.GetBoneTransform(HumanBodyBones.RightHand),
                         ProxyKind.Wrist, false, 0.55f, 1f);
            }
            int hemShapes = proxies.Count;

            // for dreadlocks: the upper back and the neck, which look the same from either side. There is nothing on the
            // shoulders or arms: with the torso turned away from the head, one shoulder sits right behind it, and
            // dreadlocks resting against that shape stayed put.
            Transform chest = anim.GetBoneTransform(HumanBodyBones.Chest);
            if (chest == null) chest = spine;
            AddProxy(chest, neck, ProxyKind.Chest, true, 0f, 1f);
            AddProxy(neck, anim.GetBoneTransform(HumanBodyBones.Head), ProxyKind.Neck, true, 0f, 1f);

            if (proxies.Count == 0)
            {
                proxyStatus = "Body collision is unavailable: no body shapes could be built.";
                ProxyWarn(proxyStatus);
                Destroy(proxyRoot);
                proxyRoot = null;
                return;
            }

            proxyGen++;
            proxyFailed = false;
            proxyWarned = 0;
            UpdateBodyProxies();
            Logger.LogInfo("Collision shapes: " + hemShapes + " for shirts (waist, hips, upper thighs, wrists) and " + (proxies.Count - hemShapes) +
                           " for dreadlocks (upper back, neck), built on physics layer " + layer +
                           " (it collides with nothing in the game).");
        }

        // Moves every capsule to lie along its bone pair. Runs in LateUpdate, after the animation has posed the skeleton.
        private void UpdateBodyProxies()
        {
            if (proxyRoot == null) return;
            float torsoLen = 0.55f;
            if (proxyNeck != null && proxyHips != null)
                torsoLen = Mathf.Clamp((proxyNeck.position - proxyHips.position).magnitude, 0.2f, 1.2f);

            // which way the torso faces: across (right hip - left hip) and up (hips -> neck) give the front.
            // Used to move the waist and thigh shapes a little towards the front, away from the back of the shirt.
            Vector3 front = Vector3.forward;
            if (proxyLegL != null && proxyLegR != null && proxyNeck != null && proxyHips != null)
            {
                Vector3 f = Vector3.Cross(proxyLegR.position - proxyLegL.position, proxyNeck.position - proxyHips.position);
                if (f.sqrMagnitude > 0.0001f) front = f.normalized;
            }
            // A skater mirrored with a negative scale (some games do that to switch stance) swaps the left and right hip
            // joints on screen, which turns "front" into "back". The sign of the hips' transform tells.
            if (proxyHips != null && proxyHips.localToWorldMatrix.determinant < 0f) front = -front;
            torsoFront = front;

            foreach (BodyProxy p in proxies)
            {
                if (p.A == null || p.B == null || p.Col == null) continue;
                Vector3 a = p.A.position;
                Vector3 bEnd = p.B.position;
                if (p.A2 != null && p.B2 != null)
                {
                    a += (p.A2.position - a) * p.Drop;
                    bEnd += (p.B2.position - bEnd) * p.Drop;
                }
                Vector3 whole = bEnd - a;                           // the whole bone; the capsule may only cover part of it
                float wholeLen = whole.magnitude;
                if (wholeLen < 0.02f) continue;
                Vector3 a0 = a + whole * p.Start;
                Vector3 b = a + whole * p.Frac;
                Vector3 d = b - a0;
                float len = d.magnitude;
                if (len < 0.01f) continue;

                float r = ProxyRadius(p.Kind, torsoLen, wholeLen) * collideSize * FemaleScale(p.Kind);
                // the rounded ends overlap the next shape a little; the bar across the hips reaches its full width
                float h = Mathf.Max(2f * r, len + ((p.Kind == ProxyKind.Pelvis || p.Kind == ProxyKind.Crotch) ? 2f * r : r));
                float forward = p.Kind == ProxyKind.Belly ? 0.01f * torsoLen
                              : p.Kind == ProxyKind.Thigh ? 0.02f * torsoLen : 0f;
                Transform t = p.Col.transform;
                t.position = (a0 + b) * 0.5f + front * forward;
                t.rotation = Quaternion.FromToRotation(Vector3.up, d / len);
                if (Mathf.Abs(p.Col.radius - r) > 0.0005f) p.Col.radius = r;
                if (Mathf.Abs(p.Col.height - h) > 0.0005f) p.Col.height = h;
            }
        }

        private void LateUpdate()
        {
            if (proxyRoot == null) return;
            try
            {
                UpdateBodyProxies();
            }
            catch (Exception ex)
            {
                LogOnce("Body collision", ex);
            }
        }

        // tops get the shapes for shirts, dreadlocks get the shapes for dreadlocks
        private void ApplyBodyColliders(ClothEntry e, bool on)
        {
            if (e.Sim == null) return;
            if (!on)
            {
                e.Sim.capsuleColliders = new CapsuleCollider[0];
                SetContinuousCollision(e.Sim, false);
                return;
            }
            var list = new List<CapsuleCollider>();
            foreach (BodyProxy p in proxies)
                if (p.Col != null && p.ForHair == e.Hair) list.Add(p.Col);
            e.Sim.capsuleColliders = list.ToArray();
            SetContinuousCollision(e.Sim, !e.Swing);    // fewer particles shoved through (or out of) a fast-moving shape; 0.8.8: not for swinging hair, where it throws particles about
        }

        // Unity's "continuous collision" switch for cloth. Looked up by name so that a Unity version without it
        // simply skips it instead of failing to build or to load.
        private static System.Reflection.PropertyInfo continuousProp;
        private static bool continuousLooked;

        private void SetContinuousCollision(Cloth c, bool on)
        {
            try
            {
                if (!continuousLooked)
                {
                    continuousLooked = true;
                    continuousProp = typeof(Cloth).GetProperty("enableContinuousCollision");
                    if (continuousProp != null && continuousProp.PropertyType != typeof(bool)) continuousProp = null;
                    if (continuousProp == null) Logger.LogInfo("Cloth: this Unity version has no continuous collision switch; skipping it.");
                }
                if (continuousProp != null) continuousProp.SetValue(c, on, null);
            }
            catch (Exception ex)
            {
                LogOnce("Continuous collision", ex);
            }
        }

        private void DestroyBodyProxies()
        {
            foreach (ClothEntry e in clothed.Values)
            {
                if (e.Sim != null) ApplyBodyColliders(e, false);
                e.CollGen = 0;
            }
            if (proxyRoot != null) Destroy(proxyRoot);
            proxyRoot = null;
            proxies.Clear();
            proxyGen++;
            clothDirty = true;                          // re-paint without the push-out margin
        }

        // Builds the body shapes once clothing exists, hands them to each garment, and tears them down when switched off.
        private void UpdateBodyCollision()
        {
            bool anyTop = false;
            bool anyDreads = false;
            foreach (ClothEntry t in clothed.Values)
            {
                if (t.Hair) { if (t.Swing && dreadCollide.Value) anyDreads = true; }
                else if (!t.Legs) anyTop = true;
            }
            bool want = (clothCollide.Value && anyTop) || anyDreads;
            if (!want)
            {
                if (proxyRoot != null) DestroyBodyProxies();
                proxyFailed = false;                    // switching it off and on again tries again
                return;
            }

            if (proxyRoot == null && proxies.Count > 0)
            {
                proxies.Clear();                        // the scene reloaded and took the shapes with it
                proxyGen++;
            }
            if (proxyRoot != null && proxies.Count > 0)
            {
                // the skater was replaced (respawn, outfit rebuilt): every bone the shapes followed is gone
                bool anyBone = false;
                foreach (BodyProxy p in proxies)
                    if (p.A != null && p.B != null) { anyBone = true; break; }
                if (!anyBone) DestroyBodyProxies();
            }
            if (proxyRoot == null && proxyFailed && Time.unscaledTime >= proxyRetryAt) proxyFailed = false;     // 0.8.9: try again
            if (proxyRoot == null && !proxyFailed)
            {
                foreach (ClothEntry e in clothed.Values)
                {
                    if (e.Rend == null || e.Legs || !e.Rend.gameObject.activeInHierarchy) continue;
                    if (e.Hair ? !(e.Swing && dreadCollide.Value) : !clothCollide.Value) continue;     // build for whatever needs shapes
                    BuildBodyProxies(e.Rend);
                    if (proxyRoot != null) break;                       // 0.8.9: a piece that fails (an old skater's) is skipped
                }
            }

            // only tops (when Hem collision is on) and dreadlocks get shapes; pants and other hair never do
            foreach (ClothEntry e in clothed.Values)
            {
                bool needs = e.Hair ? (e.Swing && dreadCollide.Value && Time.unscaledTime >= e.ShapesOffUntil) : (!e.Legs && clothCollide.Value);
                int wantGen = (proxyRoot != null && needs) ? proxyGen : 0;
                if (e.CollGen == wantGen || e.Sim == null) continue;
                ApplyBodyColliders(e, wantGen != 0);
                e.CollGen = wantGen;
                clothDirty = true;
            }
            CheckFemale();
        }

        private string BodyCollisionStatus()
        {
            if (!clothCollide.Value) return "Hem collision is off.";
            if (proxyFailed) return "Hem collision is not working yet. Details are in LogOutput.log.";
            if (proxyRoot != null) return "Hem collision is working.";
            return "Hem collision starts when a shirt or hoodie has clothing physics.";
        }

        private void ToggleWristCollide()
        {
            wristCollide.Value = !wristCollide.Value;
            if (proxyRoot != null) DestroyBodyProxies();        // UpdateBodyCollision builds the shapes again, with or without the wrists
            proxyFailed = false;
            MarkClothDirty();
            status = wristCollide.Value ? "Wrist collision on." : "Wrist collision off.";
        }

        private void ToggleClothCollide()
        {
            clothCollide.Value = !clothCollide.Value;
            if (!clothCollide.Value && proxyRoot != null) DestroyBodyProxies();
            MarkClothDirty();
        }

        private void ToggleDreadCollide()
        {
            dreadCollide.Value = !dreadCollide.Value;
            if (!dreadCollide.Value && proxyRoot != null) DestroyBodyProxies();     // UpdateBodyCollision builds it again if shirts still need it
            MarkClothDirty();
            status = dreadCollide.Value ? "Dreadlock collision on." : "Dreadlock collision off.";
        }

        // 0 = leave alone, 1 = top (hoodie, shirt...), 2 = legs (pants, shorts...), 3 = hair,
        // -1 = the name says nothing, so the shape is looked at (see GuessKindFromShape).
        // The name of the mesh and the name of its parent are both checked: shoes are called "scan01_1_R" under
        // "mshoes...", and hair comes as a mesh plus a child.
        private int ClothKind(string objectName, string parentName)
        {
            // 0.9.2: the skater's body piece ("male_Light Black Hair", "female_...") has the hair colour in its name: it is not hair
            if (objectName.StartsWith("male_", StringComparison.OrdinalIgnoreCase) || objectName.StartsWith("female_", StringComparison.OrdinalIgnoreCase)) return 0;
            string n = (objectName + " " + parentName).ToLowerInvariant();
            foreach (string w in SkipWords)
                if (n.Contains(w)) return 0;
            if (n.Contains("hair"))
            {
                foreach (string w in hairBlockWords)                // custom hair that wobbles the ears or neck
                    if (n.Contains(w)) return 0;
                return (n.Contains("dread") && !DreadsOn) ? 0 : 3;  // dreadlocks stay still unless switched on
            }
            foreach (string w in noPhysicsWords)                    // skinny jeans, tight pants, tank tops...
                if (n.Contains(w)) return 0;
            foreach (string w in LegWords)
                if (n.Contains(w)) return 2;
            foreach (string w in extraLegWords)
                if (n.Contains(w)) return 2;
            foreach (string w in TopWords)
                if (n.Contains(w)) return 1;
            foreach (string w in extraTopWords)
                if (n.Contains(w)) return 1;
            return -1;
        }

        private static string[] ParseWords(string text)
        {
            var list = new List<string>();
            if (!string.IsNullOrEmpty(text))
            {
                // the char[] overload on purpose: Split(char) does not exist in the game's older Mono runtime
                foreach (string raw in text.Split(new char[] { ',' }))
                {
                    string w = raw.Trim().ToLowerInvariant();
                    if (w.Length > 0) list.Add(w);
                }
            }
            return list.ToArray();
        }

        // Custom clothing whose name says nothing: work out what it is from where it sits on the skeleton.
        // Top = reaches up to the chest, down to about the waist, not to the knees. Legs = starts at the waist and
        // reaches past the knee, not up to the chest. Anything else (the body, shoes, hats, gloves, bags) is left alone.
        private int GuessKindFromShape(SkinnedMeshRenderer r)
        {
            Animator anim = r.GetComponentInParent<Animator>();
            if (anim == null || !anim.isHuman) return 0;
            Transform hips = anim.GetBoneTransform(HumanBodyBones.Hips);
            Transform neck = anim.GetBoneTransform(HumanBodyBones.Neck);
            Transform knee = anim.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
            if (hips == null || neck == null || knee == null) return 0;

            float hipY = hips.position.y;
            float kneeY = knee.position.y;
            float torso = neck.position.y - hipY;
            if (torso < 0.2f) return 0;

            Bounds b = r.bounds;
            if (b.max.y > hipY + 0.6f * torso && b.min.y > kneeY && b.min.y < hipY + 0.25f * torso) return 1;
            if (b.max.y < hipY + 0.5f * torso && b.max.y > hipY - 0.1f && b.min.y < kneeY + 0.1f) return 2;
            return 0;
        }

        private static readonly string[] GuessSkipWords =
        {
            "backpack", "satchel", "glove", "belt", "watch", "chain", "necklace", "glass", "hat", "cap", "beanie",
            "helmet", "mask", "sock", "scarf", "bracelet", "headband", "bandana", "body", "male_", "female_"
        };

        private bool KindWanted(ClothEntry e)
        {
            if (e.Hair) return HairOn && (!e.Dreads || DreadsOn) && (femaleHairPhysics.Value || !e.FemaleHair);
            return ClothOn;
        }

        // 0.9.2: the skater's body piece is called female_... (the game's own bodies are male_... and female_...); only an enabled
        // one on the skater's skeleton counts, so a preview in the gear editor does not
        private static bool IsFemaleBody(SkinnedMeshRenderer r, bool rigKnown)
        {
            if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) return false;
            bool named = r.gameObject.name.StartsWith("female", StringComparison.OrdinalIgnoreCase) ||
                         (r.transform.parent != null && r.transform.parent.name.StartsWith("female", StringComparison.OrdinalIgnoreCase));
            if (!named) return false;
            return !rigKnown || HasSkaterBone(r);
        }

        // female hair gear is called like the male gear with an f instead of the m: fhairbraidedponytail_..., and its extra layers
        // (hair_short_plait_AlphaBlend) hang under it
        private static bool IsFemaleHairPiece(string objectName, string parentName)
        {
            return objectName.StartsWith("fhair", StringComparison.OrdinalIgnoreCase) || parentName.StartsWith("fhair", StringComparison.OrdinalIgnoreCase);
        }

        // drops the cloth of anything that has been switched off (clothing off but hair on, and the other way round)
        private void RemoveUnwantedCloth()
        {
            List<SkinnedMeshRenderer> drop = null;
            foreach (KeyValuePair<SkinnedMeshRenderer, ClothEntry> kv in clothed)
            {
                if (KindWanted(kv.Value)) continue;
                if (drop == null) drop = new List<SkinnedMeshRenderer>();
                drop.Add(kv.Key);
            }
            if (drop == null) return;
            foreach (SkinnedMeshRenderer r in drop)
            {
                ClothEntry e = clothed[r];
                if (e.Sim != null) Destroy(e.Sim);
                if (e.Rend != null) e.Rend.updateWhenOffscreen = e.OrigOffscreen;
                clothed.Remove(r);
            }
        }

        // smoothstep from 'from' (0) to 'to' (1); 'to' may be smaller than 'from'
        private static float Smooth(float from, float to, float x)
        {
            float t = Mathf.Clamp01((x - from) / (to - from));
            return t * t * (3f - 2f * t);
        }

        private void MarkClothDirty()
        {
            clothDirty = true;
        }

        private void ToggleCloth()
        {
            clothEnabled.Value = !clothEnabled.Value;
            if (clothEnabled.Value)
            {
                clothScanTimer = 0f;
                status = "Clothing physics on (experimental).";
            }
            else
            {
                // UpdateCloth drops the clothing's cloth and keeps the hair's if hair physics is still on
                status = "Clothing physics off.";
            }
            Logger.LogInfo(status);
        }

        private void ToggleHair()
        {
            hairEnabled.Value = !hairEnabled.Value;
            if (hairEnabled.Value) clothScanTimer = 0f;
            status = hairEnabled.Value ? "Hair physics on (experimental)." : "Hair physics off.";
            Logger.LogInfo(status);
        }

        private void ToggleDreads()
        {
            dreadsMove.Value = !dreadsMove.Value;
            if (dreadsMove.Value) clothScanTimer = 0f;       // UpdateCloth adds the cloth (or drops it again) by itself
            status = dreadsMove.Value ? "Dreadlocks move." : "Dreadlocks stay still.";
            Logger.LogInfo(status);
        }

        private void ToggleClothBackSide()
        {
            clothFlipBack.Value = !clothFlipBack.Value;
            MarkClothDirty();
        }

        // 0.9.4: the edit-skater menu ("SkateShop") and the loading screen ("LoadingScene") are scenes of their own. While one of them
        // is loaded, and for 3 s after the last scene change, the mod stays off: its cloth, hair and body shapes are taken off, nothing is
        // made and the time of day is left alone, so the game goes into the menu, changes the gear and comes back with nothing of ours on
        // it. A black loading screen after a scene change (time stands still) keeps the mod off for as long as it lasts.
        private bool ModHeld
        {
            get { return suspendWhenPaused != null && suspendWhenPaused.Value && (sceneOff || Time.unscaledTime < sceneHoldUntil); }
        }

        private void UpdateSceneHold()
        {
            float now = Time.unscaledTime;
            if (now < sceneNextCheck) return;
            sceneNextCheck = now + 0.2f;
            string found = "";
            string active = "";
            int count = 0;
            string list = offScenes != null ? offScenes.Value : "";
            count = UnityEngine.SceneManagement.SceneManager.sceneCount;
            active = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            if (!string.IsNullOrEmpty(list))
            {
                string[] words = list.Split(new char[] { ',' });
                for (int i = 0; i < count && found.Length == 0; i++)
                {
                    UnityEngine.SceneManagement.Scene s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
                    if (!s.IsValid()) continue;
                    string nm = s.name;
                    for (int k = 0; k < words.Length; k++)
                    {
                        string w = words[k].Trim();
                        if (w.Length > 0 && string.Equals(nm, w, StringComparison.OrdinalIgnoreCase))
                        {
                            found = nm;
                            break;
                        }
                    }
                }
            }
            string key = active + ":" + found;                     // the active scene changes at every map load; extra scenes that stream in do not count
            if (sceneKeyMod.Length == 0) sceneKeyMod = key;
            else if (key != sceneKeyMod)
            {
                sceneKeyMod = key;
                sceneChangedAt = now;
                sceneHoldUntil = Mathf.Max(sceneHoldUntil, now + 3f);
            }
            sceneOff = found.Length > 0;
            if (sceneOff) sceneHoldUntil = Mathf.Max(sceneHoldUntil, now + 3f);
            // the black loading screen after a scene change: time stands still until the map is ready
            if (Time.timeScale < 0.01f && now - sceneChangedAt < 60f) sceneHoldUntil = Mathf.Max(sceneHoldUntil, now + 1f);
            bool held = ModHeld;
            if (held && !sceneHeldBefore)
            {
                int had = clothed.Count;
                if (had > 0 || clothPending.Count > 0 || proxyRoot != null) RemoveCloth();
                suspended = true;
                Logger.LogInfo("The mod is switched off for a moment (" + (found.Length > 0 ? "the scene '" + found + "' is loaded: the edit-skater menu or a loading screen" : "a scene is changing, now '" + active + "'") +
                               "): hair, clothing and body shapes are taken off and nothing is made until the game is back (" + had + " pieces taken off).");
            }
            else if (!held && sceneHeldBefore)
            {
                Logger.LogInfo("The scene has settled ('" + active + "', " + count + " scene(s) loaded): the mod may work again.");
            }
            sceneHeldBefore = held;
        }

        private void RemoveCloth()
        {
            if (proxyRoot != null) DestroyBodyProxies();
            foreach (ClothEntry e in clothed.Values)
            {
                if (e.Sim != null) Destroy(e.Sim);
                if (e.Rend != null) e.Rend.updateWhenOffscreen = e.OrigOffscreen;
            }
            clothed.Clear();
            clothPending.Clear();
            clothHavePos = false;
        }

        private void UpdateCloth()
        {
            try
            {
                // 0.9.1: the edit-skater menu (and any long pause) stops time. Everything of ours is taken off the skater while that
                // lasts and made again when the game runs, so the editor changes the gear with nothing of the mod attached to it.
                // 0.9.4: the same while a scene change is going on or the menu's scene is loaded (see UpdateSceneHold).
                bool pausedLong = false;
                if (!suspendWhenPaused.Value) pausedSince = -1f;
                else if (Time.timeScale < 0.01f)
                {
                    if (pausedSince < 0f) pausedSince = Time.unscaledTime;
                    pausedLong = Time.unscaledTime - pausedSince >= 2f;
                }
                else pausedSince = -1f;
                if (pausedLong || ModHeld)
                {
                    if (!suspended)
                    {
                        suspended = true;
                        int had = clothed.Count;
                        RemoveCloth();
                        Logger.LogInfo("The game is paused (the edit-skater menu?): hair, clothing and body shapes are switched off until it runs again (" + had + " pieces taken off).");
                    }
                    return;
                }
                if (suspended)
                {
                    suspended = false;
                    clothScanTimer = 1.5f;
                    Logger.LogInfo("The game runs again: hair and clothing physics are put back.");
                }

                if (!ClothOn && !HairOn)
                {
                    if (clothed.Count > 0 || clothPending.Count > 0) RemoveCloth();
                    return;
                }
                RemoveUnwantedCloth();                  // e.g. clothing switched off while hair physics stays on

                // forget garments that were destroyed (outfit change, level reload)
                List<SkinnedMeshRenderer> dead = null;
                foreach (KeyValuePair<SkinnedMeshRenderer, ClothEntry> kv in clothed)
                {
                    if (kv.Key == null || kv.Value.Sim == null)
                    {
                        if (dead == null) dead = new List<SkinnedMeshRenderer>();
                        dead.Add(kv.Key);
                    }
                }
                if (dead != null)
                    foreach (SkinnedMeshRenderer d in dead) clothed.Remove(d);

                // look for garments that don't have cloth yet
                clothScanTimer -= Time.unscaledDeltaTime;
                if (clothScanTimer <= 0f && Time.timeScale < 0.01f)
                {
                    // 0.8.8: the game is paused (the gear editor): no new cloth now. A cloth made while time stands still never
                    // gets its first step, and its hair showed wrong shading (half of it silver, half black). It is made when the game runs.
                    clothScanTimer = 1f;
                }
                else if (clothScanTimer <= 0f)
                {
                    clothScanTimer = 3f;                // searching the whole scene is a small hitch, so not too often
                    SkinnedMeshRenderer[] meshes = UnityEngine.Object.FindObjectsOfType<SkinnedMeshRenderer>();
                    bool rigKnown = skaterRigSeen;
                    for (int fi = 0; fi < meshes.Length && !rigKnown; fi++)
                        if (HasSkaterBone(meshes[fi])) rigKnown = true;
                    skaterRigSeen = rigKnown;
                    leftOut.RemoveWhere(x => x == null);
                    bool femaleNow = false;
                    for (int fm = 0; fm < meshes.Length && !femaleNow; fm++)
                        if (IsFemaleBody(meshes[fm], rigKnown)) femaleNow = true;
                    if (femaleNow != femaleSkater)
                    {
                        femaleSkater = femaleNow;
                        Logger.LogInfo(femaleSkater
                            ? "The skater's body is female: " + (femaleHairPhysics.Value ? "hair physics is on for female hair (Hair/FemaleHairPhysics)." : "her hair gets no physics (Hair/FemaleHairPhysics is off), so it looks as the game draws it.")
                            : "The skater's body is not female (or not found).");
                    }
                    foreach (SkinnedMeshRenderer r in meshes)
                    {
                        if (clothed.ContainsKey(r) || clothPending.Contains(r)) continue;
                        string meshName = r.gameObject.name;
                        string parentName = r.transform.parent != null ? r.transform.parent.name : "";
                        int kind = ClothKind(meshName, parentName);
                        LogPiece(r, meshName, parentName, kind);
                        if (kind < 0)
                        {
                            // custom clothing with an unfamiliar name: look at its shape (0.9.5: up to 3 times, a skater that is not posed yet says nothing)
                            if (!guessCustom.Value || !ClothOn || guessed.Contains(r)) continue;
                            guessed.Add(r);
                            string low = (meshName + " " + parentName).ToLowerInvariant();
                            bool skipIt = false;
                            foreach (string w in GuessSkipWords)
                                if (low.Contains(w)) { skipIt = true; break; }
                            kind = skipIt ? 0 : GuessKindFromShape(r);
                            if (kind == 0 && !skipIt)
                            {
                                int gt;
                                int gid = r.GetInstanceID();
                                guessTries.TryGetValue(gid, out gt);
                                gt++;
                                guessTries[gid] = gt;
                                if (gt < 3) guessed.Remove(r);          // look again at the next scan
                                else Logger.LogInfo("Cloth: '" + meshName + "' looks like neither a top nor pants by its shape (looked at " + gt + " times); it is left alone. Add a word from its name to ExtraTopWords / ExtraLegWords in the config to make it move.");
                            }
                            if (kind != 0)
                                Logger.LogInfo("Cloth: guessed that '" + meshName + "' is " + (kind == 1 ? "a top" : "pants") +
                                               " from its shape. Add a word from its name to ExtraTopWords / ExtraLegWords in the config to make that permanent.");
                        }
                        if (kind <= 0) continue;
                        if (kind == 3 ? !HairOn : !ClothOn) continue;
                        if (!KeepForCloth(r, rigKnown)) continue;
                        // 0.9.2: female hair gets no cloth unless Hair/FemaleHairPhysics is on
                        if (kind == 3 && !femaleHairPhysics.Value && (femaleSkater || IsFemaleHairPiece(meshName, parentName)))
                        {
                            if (leftOut.Add(r)) Logger.LogInfo("Hair: left out '" + meshName + "': it is a female skater's hair (Hair/FemaleHairPhysics is off).");
                            continue;
                        }
                        NoteWork("starting cloth for " + meshName);
                        clothPending.Add(r);
                        StartCoroutine(SetupCloth(r, kind));
                    }
                }

                UpdateBodyCollision();

                // Re-painting the pins is not free and Unity can show it as a hitch, so it happens at most a few times a
                // second: at once for a slider change (clothDirty, every garment), and in small steps for a garment whose
                // leash is easing towards a new speed level or travel direction (DirDirty).
                clothApplyTimer -= Time.unscaledDeltaTime;
                if (clothApplyTimer <= 0f)
                {
                    bool all = clothDirty;
                    bool any = all;
                    if (!any)
                        foreach (ClothEntry e in clothed.Values)
                            if (e.DirDirty) { any = true; break; }
                    if (any)
                    {
                        clothDirty = false;
                        clothApplyTimer = 0.25f;
                        foreach (ClothEntry e in clothed.Values)
                        {
                            if (!all && !e.DirDirty) continue;
                            bool ease = !all;
                            e.DirDirty = false;
                            ApplyClothSettings(e, ease);        // sets DirDirty again while it is still easing
                        }
                    }
                }

                // 0.9.3: a garment whose shape could not be measured (see ComputeClothWeights) is taken off and made again a little later
                List<SkinnedMeshRenderer> remake = null;
                foreach (KeyValuePair<SkinnedMeshRenderer, ClothEntry> kv in clothed)
                {
                    if (!kv.Value.Remake) continue;
                    if (remake == null) remake = new List<SkinnedMeshRenderer>();
                    remake.Add(kv.Key);
                }
                if (remake != null)
                {
                    foreach (SkinnedMeshRenderer rr in remake)
                    {
                        ClothEntry re = clothed[rr];
                        if (re.Sim != null) Destroy(re.Sim);
                        if (re.Rend != null) re.Rend.updateWhenOffscreen = re.OrigOffscreen;
                        clothed.Remove(rr);
                    }
                    clothScanTimer = Mathf.Max(clothScanTimer, 2f);
                }

                // Safety net: a garment whose cloth has blown up (NaN or huge bounds) is reset. Each garment is looked at once a
                // second, and never more than two in one frame: checking all of them in the same frame (about thirty garments
                // are kept) was a small hitch once a second.
                int watchBudget = Time.timeScale > 0.01f ? 2 : 0;       // not while the game is paused (the gear editor): the cloth stands still then
                foreach (ClothEntry e in clothed.Values)
                {
                    if (watchBudget <= 0) break;
                    if (Time.unscaledTime < e.NextWatch) continue;
                    e.NextWatch = Time.unscaledTime + (e.Dreads ? 0.4f : (e.Swing ? 0.6f : 1f));
                    WatchCloth(e);
                    CheckSpikes(e);
                    WatchSwing(e);
                    watchBudget--;
                    if (watchBudget <= 0) break;
                }

                UpdateClothWind();
            }
            catch (Exception ex)
            {
                LogOnce("Cloth update", ex);
            }
        }

        private void ClearAllClothMotion()
        {
            foreach (ClothEntry e in clothed.Values)
                if (e.Sim != null) e.Sim.ClearTransformMotion();
        }

        // The "wind": a soft push against the direction the skater is travelling, a little stronger at speed, with
        // slow gusts and a touch of random flutter. It is only an acceleration on the cloth, and the cloth is on a
        // short leash, so it can only move the hem and sleeves a few centimetres.
        private void UpdateClothWind()
        {
            if (clothed.Count == 0) return;

            Vector3 vel = Vector3.zero;
            if (gc != null && gc.playerData != null)
            {
                vel = gc.playerData.skater.skaterRigidbody.velocity;
                Vector3 pos = gc.playerData.skater.skaterRigidbody.position;

                // respawn or reset (the skater jumped a long way in one frame): throw away the cloth's motion history
                if (clothHavePos && (pos - clothLastPos).sqrMagnitude > 9f) ClearAllClothMotion();
                clothLastPos = pos;
                clothHavePos = true;

                // the skater's up-and-down acceleration (a pop, free fall, a landing), smoothed over a tenth of a second or so
                // because the physics moves the skater in steps; the dreadlocks swing against it
                float dtv = Time.deltaTime;
                if (dtv > 0.0001f)
                {
                    float dv = vel.y - clothPrevVelY;
                    float raw = Mathf.Abs(dv) > 15f ? 0f : dv / dtv;       // a respawn is not an acceleration
                    clothAccY = Mathf.Lerp(clothAccY, raw, 1f - Mathf.Exp(-12f * dtv));
                }
                clothPrevVelY = vel.y;
            }

            // ease the velocity so the breeze never snaps
            clothVel = Vector3.Lerp(clothVel, vel, 1f - Mathf.Exp(-4f * Time.deltaTime));
            float speed = clothVel.magnitude;
            float speed01 = Mathf.Clamp01(speed / 8f);
            if (speed > 0.5f) clothTravel = clothVel / speed;
            Vector3 flatTravel = new Vector3(clothTravel.x, 0f, clothTravel.z);
            if (flatTravel.sqrMagnitude > 0.01f) clothTravelFlat = flatTravel.normalized;

            // The per-particle leash grows with speed and depends on which way each part of the cloth faces. It is NOT
            // re-done on every change of speed or direction (that made the cloth snap for a frame, on every push): the
            // speed only counts as a new level (standing / rolling / fast) after it has stayed past a threshold for
            // over a second, and the garment's travel direction only after it has changed by 40 degrees and stayed
            // there for most of a second. The new leash is then eased in over a second or two (ApplyClothSettings).
            int wantLevel = clothLevel;
            if (clothLevel == 0) { if (speed01 > 0.22f) wantLevel = 1; }
            else if (clothLevel == 1) { if (speed01 > 0.70f) wantLevel = 2; else if (speed01 < 0.08f) wantLevel = 0; }
            else { if (speed01 < 0.40f) wantLevel = 1; }
            if (wantLevel != clothLevel)
            {
                clothLevelTimer += Time.deltaTime;
                if (clothLevelTimer > 1.2f)
                {
                    clothLevel = wantLevel;
                    clothLevelTimer = 0f;
                    clothPaintSpeed = LevelSpeed[clothLevel];
                    foreach (ClothEntry e in clothed.Values) e.DirDirty = true;
                }
            }
            else
            {
                clothLevelTimer = 0f;
            }

            if (speed01 > 0.25f)
            {
                foreach (ClothEntry e in clothed.Values)
                {
                    if (e.Hair || e.Rend == null) continue;     // only garments are painted by direction
                    Vector3 loc;
                    if (e.HaveUnpose && e.DriveBone != null)
                    {
                        // in the garment's rest space, the same space its weights and normals are in (see BuildUnpose)
                        loc = (e.DriveBone.localToWorldMatrix * e.DriveBind).inverse.MultiplyVector(clothTravelFlat);
                        if (loc.sqrMagnitude > 0.000001f) loc.Normalize();
                    }
                    else
                    {
                        loc = e.Rend.transform.InverseTransformDirection(clothTravelFlat);
                    }
                    if (e.PaintDir.sqrMagnitude < 0.01f || Vector3.Angle(loc, e.PaintDir) > 40f)
                    {
                        e.DirTimer += Time.deltaTime;
                        if (e.DirTimer > 0.5f)
                        {
                            e.PaintDir = loc;
                            e.DirTimer = 0f;
                            e.DirDirty = true;
                        }
                    }
                    else
                    {
                        e.DirTimer = 0f;
                    }
                }
            }

            // faster = a stronger breeze, bigger gusts and more flutter
            float speedUp = 1f + clothSpeedEffect * speed01;
            // The gusts used to be two sine waves, which repeat every second or so: on a shirt that read as the back swelling
            // in a one-second loop. They now come from smooth noise that never repeats, and the noise runs faster the faster
            // the skater goes (clothPhase), so a fast ride flutters quickly and a slow one drifts.
            float dtp = Time.deltaTime;
            if (dtp > 0f && dtp < 0.25f) clothPhase += dtp * (0.5f + 1.3f * speed01);
            float gustSize = 0.25f + 0.4f * clothSpeedEffect * speed01;
            float swing = (Mathf.PerlinNoise(clothPhase * 1.2f + 3.3f, 5.7f) - 0.5f) * 4.4f +
                          (Mathf.PerlinNoise(clothPhase * 2.9f + 12.1f, 8.3f) - 0.5f) * 2.0f;     // about -1.4..1.4, about as lively as the sines were
            float gust = Mathf.Max(0f, 1f + clothFlutter * gustSize * swing);
            Vector3 wind = -clothVel * (0.25f * clothWind * speedUp * gust);
            if (wind.sqrMagnitude > 25f) wind = wind.normalized * 5f;      // never more than 5 m/s^2

            float jitter = 0.4f * clothFlutter * speed01 * speedUp;     // was 0.6: random per-particle pushes show up as pimples on flat cloth
            Vector3 random = new Vector3(jitter, jitter * 0.5f, jitter);

            // Shirts and long sleeves: an extra, wandering push for the back, growing with speed. The real wind runs along the
            // line of travel, which is sideways to the torso, so on a tight shirt it only slides the cloth across the body.
            // This one is a breeze that never stops pressing on the back (about a quarter to full strength) but keeps
            // changing direction a little: up, down and across, each on its own slow noise. A steady push made the whole
            // back swell at once; one that wanders makes it ripple. The flutter slider scales the wandering.
            // (The hoodie keeps the plain wind.)
            // 0.6.9: which way "the back" is now comes from each garment's own torso bone (the same space its back mask was
            // measured in), not from the skater's hips: the hips' front flipped with the stance, so in one stance the push
            // went into the back of the body instead of away from it and the shirt did not move at all. The three noise
            // values are worked out once; every shirt turns them into a world push with its own back direction.
            float tBack = 0.25f + 0.75f * Mathf.Clamp01((Mathf.PerlinNoise(clothPhase * 0.8f + 21.7f, 17.3f) - 0.25f) * 2f);
            float tUp = Mathf.Clamp((Mathf.PerlinNoise(clothPhase * 1.5f + 9.4f, 41.7f) - 0.5f) * 3f, -1f, 1f);
            float tAcross = Mathf.Clamp((Mathf.PerlinNoise(clothPhase * 1.1f + 27.8f, 63.9f) - 0.5f) * 3f, -1f, 1f);
            float tWander = 0.9f * Mathf.Min(1.5f, clothFlutter);
            float tScale = 1.6f * clothWind * speed01;

            foreach (ClothEntry e in clothed.Values)
            {
                if (e.Sim == null || !e.Sim.enabled) continue;
                if (e.Hair)
                {
                    // hair catches the wind a little more; no random jitter, so the two layers of the same hair stay together
                    Vector3 hairWind = wind * 1.2f;
                    if (e.Swing && e.Rend != null)
                    {
                        // Dreadlocks are blown straight back from the HEAD, whichever way the head is turned: the skater
                        // rides sideways and looks along the line of travel, so neither the real wind nor the torso's back
                        // is "behind the head", and one side of the dreadlocks was pushed against the neck while the other
                        // was blown away (only one side moved). The head's own direction comes from the bone the hair is
                        // skinned to (HairBack). The up-and-down part of the wind (jumps, landings) is kept.
                        Vector3 backDir;
                        bool haveBack = HairBack(e, out backDir);
                        if (!haveBack)
                        {
                            float frontSign = clothFlipBack.Value ? -1f : 1f;
                            backDir = -frontSign * e.Rend.transform.forward;
                        }
                        backDir.y = 0f;
                        if (backDir.sqrMagnitude > 0.0001f)
                        {
                            backDir.Normalize();
                            // 0.8.7: one and a half times the wind that the clothes get (up to 4 instead of 3 m/s^2)
                            float flat = Mathf.Min(4f, 1.5f * new Vector2(wind.x, wind.z).magnitude);
                            // The blow-back breathes between about a third and one and a third of itself, on slow noise that runs
                            // faster the faster you go. A steady push only leans the tips against the end of their leash and they
                            // stay there; this way they keep swinging, and still swing more the faster you ride.
                            // 0.8.6: three slow noises at different speeds instead of one (one regular breath read as a loop), a slow
                            // sideways drift, and the result is smoothed over about a tenth of a second so it never jumps
                            float n1 = Mathf.PerlinNoise(clothPhase * 0.9f + 44.1f, 12.9f);
                            float n2 = Mathf.PerlinNoise(clothPhase * 2.3f + 71.3f, 33.7f);
                            float n3 = Mathf.PerlinNoise(clothPhase * 0.8f + 5.9f, 58.2f);
                            float n4 = Mathf.PerlinNoise(clothPhase * 1.3f + 91.7f, 7.1f);
                            float breathe = 0.35f + 0.65f * n1 + 0.35f * n2;        // 0.35 to 1.35, about 0.85 on average, as before
                            Vector3 acrossHead = Vector3.Cross(Vector3.up, backDir);
                            // 0.8.7: a tip that leans against the end of its leash only moves when the direction of the push changes,
                            // so the push now sweeps from side to side (about 35 degrees each way) and up and down a little, like the
                            // wandering push the shirts get, instead of one steady push that parked them
                            Vector3 goal = (backDir * (flat * breathe) + acrossHead * ((n3 - 0.5f) * 2f * flat) + Vector3.up * ((n4 - 0.5f) * 1.4f * flat) + new Vector3(0f, wind.y, 0f)) * 1.2f;
                            float kw = 1f - Mathf.Exp(-7f * Time.deltaTime);
                            e.WindSm = e.WindHave ? Vector3.Lerp(e.WindSm, goal, kw) : goal;
                            e.WindHave = true;
                            hairWind = e.WindSm;
                        }

                        // plus a swing from the head's own movement (leaning, ducking, turning), which the cloth does not
                        // see because the hair's transform does not move with the head; it pushes every dreadlock the
                        // same way, whichever side of the head it hangs on
                        hairWind += HeadSway(e) * 0.7f;                     // 0.8.7: 0.7 of it: it used to be as strong as the wind and turned it around

                        // Gravity for the dreadlocks: they swing against the skater's up-and-down acceleration. A pop pushes
                        // them down, free fall in the air lets them float up, a landing slams them down. Small bumps in the
                        // road (under 1.5 m/s^2) are ignored. The wind above already drags them down on the way up and
                        // lifts them on the way down; this is the sharper part at the pop, the apex and the landing.
                        float accMag = Mathf.Max(0f, Mathf.Abs(clothAccY) - 1.5f);
                        hairWind.y += Mathf.Clamp(-Mathf.Sign(clothAccY) * accMag * 0.5f, -6f, 6f);

                        // 0.8.6: gravity. Nothing used to pull the dreadlocks back down, so after a few minutes they lay against each
                        // other where the last gust had left them. 0.8.7: a quarter of Physics.gravity (it was half, which pressed them
                        // against the back and drowned the wind): standing still they hang, in free fall they float up a little.
                        hairWind.y -= Mathf.Clamp(0.25f * Mathf.Abs(Physics.gravity.y), 1f, 4f);

                        // 0.9.0: a hard move (a flip, a bail, a landing) must not throw the strands about: the push is held to 9 m/s^2
                        if (hairWind.sqrMagnitude > 81f) hairWind = hairWind.normalized * 9f;

                        if (e.DiagLogged < 4 && speed01 > 0.35f && Time.time - e.DiagTime > 4f)
                        {
                            e.DiagLogged++;
                            e.DiagTime = Time.time;
                            Vector3 tf = new Vector3(torsoFront.x, 0f, torsoFront.z);
                            Vector3 hf = -backDir;
                            Vector3 hw = new Vector3(hairWind.x, 0f, hairWind.z);
                            Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                                "Dreads: {0}: speed {1:0.0} m/s; the head faces {2:0} degrees away from the torso's front; the push on the dreadlocks is {3:0} degrees off the head's back (bone: {4}, {5}).",
                                e.Name, speed, (proxyRoot != null && tf.sqrMagnitude > 0.01f) ? Vector3.Angle(hf, tf) : -1f,
                                hw.sqrMagnitude > 0.0001f ? Vector3.Angle(hw, -hf) : -1f,
                                e.DriveBone != null ? e.DriveBone.name : "none", haveBack ? "head direction used" : "fallback direction"));
                        }
                    }
                    e.Sim.externalAcceleration = hairWind;
                    e.Sim.randomAcceleration = Vector3.zero;
                    continue;
                }
                Vector3 push = wind;
                if (e.Light && tScale > 0.0001f)
                {
                    // this shirt's back, in the world: -Z of its own rest space carried by its torso bone
                    Vector3 bk;
                    bool haveBk = HairBack(e, out bk);
                    if (!haveBk && proxyRoot != null) { bk = -torsoFront; haveBk = true; }
                    bk.y = 0f;
                    if (haveBk && bk.sqrMagnitude > 0.01f)
                    {
                        bk.Normalize();
                        Vector3 across = Vector3.Cross(Vector3.up, bk);
                        push += (bk * tBack + Vector3.up * (tWander * tUp) + across * (tWander * tAcross)) * tScale;
                    }
                }
                e.Sim.externalAcceleration = push;
                e.Sim.randomAcceleration = random;
            }
        }

        // Shirts, long sleeves, button-up shirts and tees are "light" tops (they get the lively back animation); hoodies,
        // jackets and other thick tops are not. It used to be decided by the number of particles (under 2000), which
        // counted the long sleeves (about 2400) and the button-up shirts (about 2500) as hoodies, so only tees moved. The
        // name decides now; a custom top with a name that says nothing is light if it has fewer than 3000 particles.
        private static readonly string[] HeavyTopWords =
        {
            "hoodie", "hoody", "jacket", "coat", "sweater", "sweatshirt", "crewneck", "fleece", "parka", "puffer",
            "pullover", "cardigan", "bomber", "windbreaker", "anorak"
        };

        private static bool IsLightTop(ClothEntry e, int particles)
        {
            if (e.Legs || e.Hair) return false;
            string nm = e.Name != null ? e.Name.ToLowerInvariant() : "";
            for (int i = 0; i < HeavyTopWords.Length; i++)
                if (nm.Contains(HeavyTopWords[i])) return false;
            return particles < 3000;
        }

        // Finds, once, the bone a hair mesh is skinned to (the skater's head) and that bone's bind pose. With them a direction
        // in the hair's own space (back = -Z) can be turned into a world direction that follows the head wherever it turns.
        private void FindDriveBone(ClothEntry e)
        {
            e.DriveTried = true;
            try
            {
                SkinnedMeshRenderer r = e.Rend;
                if (r == null || r.sharedMesh == null) return;
                Transform[] bones = r.bones;
                Matrix4x4[] bind = r.sharedMesh.bindposes;
                if (bones == null || bind == null || bones.Length == 0 || bind.Length != bones.Length)
                {
                    if (!e.DriveLogged) Logger.LogInfo("Hair: " + e.Name + ": no bone data to follow the head with; using the model's own direction.");
                    e.DriveLogged = true;
                    return;
                }

                // hair follows the head; a shirt, long sleeve or hoodie follows the chest (or the spine, or the hips): the
                // bone that carries the middle of the garment, whichever way the skater stands
                string tag = e.Hair ? "Hair: " : "Cloth: ";
                int best = -1;
                Animator anim = r.GetComponentInParent<Animator>();
                if (e.Hair)
                {
                    Transform head = (anim != null && anim.isHuman) ? anim.GetBoneTransform(HumanBodyBones.Head) : null;
                    if (head != null)
                        for (int i = 0; i < bones.Length; i++)
                            if (bones[i] == head) { best = i; break; }
                    if (best < 0)
                        for (int i = 0; i < bones.Length; i++)
                            if (bones[i] != null && bones[i].name.ToLowerInvariant().Contains("head")) { best = i; break; }
                }
                else
                {
                    HumanBodyBones[] want = e.Legs
                        ? new HumanBodyBones[] { HumanBodyBones.Hips, HumanBodyBones.Spine }
                        : new HumanBodyBones[] { HumanBodyBones.Chest, HumanBodyBones.UpperChest, HumanBodyBones.Spine, HumanBodyBones.Hips };
                    if (anim != null && anim.isHuman)
                        for (int k = 0; k < want.Length && best < 0; k++)
                        {
                            Transform t = anim.GetBoneTransform(want[k]);
                            if (t == null) continue;
                            for (int i = 0; i < bones.Length; i++)
                                if (bones[i] == t) { best = i; break; }
                        }
                    if (best < 0)
                    {
                        string[] words = e.Legs ? new string[] { "hips", "pelvis", "spine" } : new string[] { "chest", "spine", "hips", "pelvis" };
                        for (int k = 0; k < words.Length && best < 0; k++)
                            for (int i = 0; i < bones.Length; i++)
                                if (bones[i] != null && bones[i].name.ToLowerInvariant().Contains(words[k])) { best = i; break; }
                    }
                }
                if (best < 0)
                {
                    if (!e.DriveLogged) Logger.LogInfo(tag + e.Name + ": no " + (e.Hair ? "head" : "torso") + " bone among its " + bones.Length + " bones; using the model's own direction.");
                    e.DriveLogged = true;
                    return;
                }
                e.DriveBone = bones[best];
                e.DriveBind = bind[best];
                Logger.LogInfo(tag + e.Name + ": follows the " + (e.Hair ? "head" : "torso") + " bone '" + bones[best].name + "' (" + bones.Length + " bones).");
            }
            catch (Exception ex)
            {
                LogOnce("Finding the hair's bone", ex);
            }
        }

        // The world direction of the back of the head, for hair: -Z of the hair mesh carried by the head bone.
        private bool HairBack(ClothEntry e, out Vector3 back)
        {
            back = Vector3.back;
            // the skater was rebuilt (respawn, new outfit) and the head bone it followed is gone: look again, once a second
            if (e.DriveBone == null && (!e.DriveTried || Time.time > e.DriveRetry))
            {
                e.DriveRetry = Time.time + 1f;
                FindDriveBone(e);
            }
            if (e.DriveBone == null) return false;
            float frontSign = clothFlipBack.Value ? -1f : 1f;
            Matrix4x4 m = e.DriveBone.localToWorldMatrix * e.DriveBind;
            Vector3 d = m.MultiplyVector(new Vector3(0f, 0f, -frontSign));
            if (d.sqrMagnitude < 0.000001f) return false;
            back = d.normalized;
            return true;
        }

        // The skater's pose when a garment's cloth is made is not always the same: one arm is forward and the other back, the
        // torso is turned, and which arm that is depends on the stance (goofy or regular). The cloth's own positions and
        // normals carry that pose, so the garment's front, back and sides came out differently from stance to stance,
        // and the back of a shirt that was measured in one stance was not at the back in the other. This turns cloth-space
        // positions into the garment's own rest space (the space of the model's mesh: front = +Z, left/right = X, up = Y),
        // using the torso bone the garment is skinned to and that bone's bind pose. It does not depend on the pose, on
        // the stance or on the model being mirrored. Returns false (and leaves 'e.HaveUnpose' off) if anything looks off.
        private bool BuildUnpose(ClothEntry e)
        {
            e.HaveUnpose = false;
            if (e.Hair || e.Rend == null) return false;
            if (e.DriveBone == null && (!e.DriveTried || Time.time > e.DriveRetry))
            {
                e.DriveRetry = Time.time + 1f;
                FindDriveBone(e);
            }
            if (e.DriveBone == null) return false;
            Matrix4x4 m = e.DriveBone.localToWorldMatrix * e.DriveBind;      // the garment's rest space -> world
            if (Mathf.Abs(m.determinant) < 1e-9f) return false;
            e.Unpose = m.inverse * e.Rend.transform.localToWorldMatrix;      // cloth space -> the garment's rest space
            e.HaveUnpose = true;
            return true;
        }

        // Pants: u holds the garment's points in its own rest space. Most pants are modelled standing, but some (the chinos)
        // lie along another axis, so "which end is the ankle" cannot be read from Y. It comes from the skater instead:
        // in the hips bone's frame (which is the garment's rest space, see BuildUnpose) the feet are in the direction of the
        // ankles. The axis with the longest part of that direction is the leg axis, its sign says which end is the ankle,
        // and the points are rewritten so that Y runs from the ankles (low) to the waist (high), whichever way the model was
        // built and whichever foot is forward. Without this, one leg of such pants was counted as the "hem" and the other as
        // the "waist", and which leg that was depended on the pose the skater was in when the cloth was made.
        private bool StandLegsUp(ClothEntry e, Vector3[] u)
        {
            if (e.Rend == null || e.DriveBone == null) return false;
            Animator anim = e.Rend.GetComponentInParent<Animator>();
            if (anim == null || !anim.isHuman) return false;
            Transform fl = anim.GetBoneTransform(HumanBodyBones.LeftFoot);
            Transform fr = anim.GetBoneTransform(HumanBodyBones.RightFoot);
            if (fl == null) fl = anim.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
            if (fr == null) fr = anim.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            if (fl == null || fr == null) return false;

            Matrix4x4 inv = (e.DriveBone.localToWorldMatrix * e.DriveBind).inverse;
            Vector3 feet = inv.MultiplyPoint3x4((fl.position + fr.position) * 0.5f);
            Vector3 hips = inv.MultiplyPoint3x4(e.DriveBone.position);
            Vector3 down = feet - hips;                                   // towards the ankles, in the garment's rest space

            int axis = 0;
            float best = Mathf.Abs(down.x);
            if (Mathf.Abs(down.y) > best) { axis = 1; best = Mathf.Abs(down.y); }
            if (Mathf.Abs(down.z) > best) { axis = 2; best = Mathf.Abs(down.z); }
            float rest = down.magnitude;
            // the legs must clearly run along one axis (a bent knee tilts the direction, but never by this much)
            if (float.IsNaN(rest) || rest < 0.2f || best < 0.7f * rest) return false;
            float sign = down[axis] > 0f ? 1f : -1f;                      // +1: the ankles are at the high end of the axis

            for (int i = 0; i < u.Length; i++)
            {
                Vector3 p = u[i];
                u[i] = new Vector3(p[(axis + 1) % 3], -sign * p[axis], p[(axis + 2) % 3]);
            }
            Logger.LogInfo("Cloth: " + e.Name + ": the legs run along the model's " + (axis == 0 ? "X" : axis == 1 ? "Y" : "Z") +
                           " axis (" + (sign > 0f ? "ankles at the high end" : "ankles at the low end") + "); turned upright for the leg weights.");
            return true;
        }

        // Chino pants are the game's "mpants_" garments (11 bones). The denim ("mpantsdenim_"), sweat ("mpantssweat_") and shorts
        // ("mshorts...") are modelled differently and are not touched.
        private static bool IsChinoPants(ClothEntry e)
        {
            return e.Legs && !e.Hair && e.Name != null && e.Name.StartsWith("mpants_", StringComparison.OrdinalIgnoreCase);
        }

        // The widest empty space across axis b among the particles near one end of the garment (within 'frac' of its length
        // along axis a): where the two legs are apart. The outer tenth of the particles at each side is ignored, so a stray
        // particle does not count as a gap. 'split' is the middle of the gap.
        private static float LegGap(Vector3[] c, int b, float tLo, float tHi, int a, bool highEnd, float frac, out float split)
        {
            split = 0f;
            float span = (tHi - tLo) * frac;
            float[] s = new float[c.Length];
            int m = 0;
            for (int i = 0; i < c.Length; i++)
            {
                float t = c[i][a];
                if (highEnd ? (t >= tHi - span) : (t <= tLo + span)) s[m++] = c[i][b];
            }
            if (m < 40) return 0f;
            Array.Sort(s, 0, m);
            int first = m / 10;
            int last = m - m / 10 - 1;
            float best = 0f;
            for (int i = first; i < last; i++)
            {
                float g = s[i + 1] - s[i];
                if (g > best)
                {
                    best = g;
                    split = (s[i] + s[i + 1]) * 0.5f;
                }
            }
            return best;
        }

        // +1 if the skater's ankles are at the high end of axis a of the cloth's own space, -1 if at the low end, 0 if that
        // cannot be told (no skeleton, or the feet are level with the hips along that axis). Only used when the garment's own
        // shape does not say which end is which (legs touching).
        private int AnkleEndFromSkeleton(ClothEntry e, int a)
        {
            if (e.Rend == null) return 0;
            Animator anim = e.Rend.GetComponentInParent<Animator>();
            if (anim == null || !anim.isHuman) return 0;
            Transform fl = anim.GetBoneTransform(HumanBodyBones.LeftFoot);
            Transform fr = anim.GetBoneTransform(HumanBodyBones.RightFoot);
            Transform hp = anim.GetBoneTransform(HumanBodyBones.Hips);
            if (fl == null || fr == null || hp == null) return 0;
            Transform rt = e.Rend.transform;
            Vector3 feet = rt.InverseTransformPoint((fl.position + fr.position) * 0.5f);
            Vector3 hips = rt.InverseTransformPoint(hp.position);
            float d = feet[a] - hips[a];
            if (float.IsNaN(d) || float.IsInfinity(d) || Mathf.Abs(d) < 0.15f) return 0;
            return d > 0f ? 1 : -1;
        }

        // 0.9.4: +1 if the ankles are at the high end of axis a of the cloth's own space, -1 if at the low end, 0 if that cannot be told.
        // Uses the garment's own bones, not the humanoid skeleton: the feet are the bones farthest from the hips bone, and the ankle end of
        // the pants is the end whose outer 15% of particles (in the world) is nearer to them than the other end's. Works in any pose, with
        // the legs together, and on a skater whose Animator is not a humanoid.
        private int AnkleEndByBones(ClothEntry e, Vector3[] c, int a, float lo, float hi)
        {
            if (e.Rend == null || e.DriveBone == null || c == null || c.Length < 100) return 0;
            Transform[] bones = e.Rend.bones;
            if (bones == null || bones.Length < 3) return 0;
            Vector3 root = e.DriveBone.position;
            float far = 0f;
            for (int i = 0; i < bones.Length; i++)
                if (bones[i] != null) far = Mathf.Max(far, (bones[i].position - root).magnitude);
            if (float.IsNaN(far) || far < 0.3f) return 0;
            Vector3 feet = Vector3.zero;
            int nf = 0;
            for (int i = 0; i < bones.Length; i++)
            {
                if (bones[i] == null) continue;
                if ((bones[i].position - root).magnitude >= far * 0.8f)
                {
                    feet += bones[i].position;
                    nf++;
                }
            }
            if (nf == 0) return 0;
            feet /= nf;
            Matrix4x4 l2w = e.Rend.transform.localToWorldMatrix;
            float span = (hi - lo) * 0.15f;
            Vector3 sumLo = Vector3.zero;
            Vector3 sumHi = Vector3.zero;
            int nLo = 0;
            int nHi = 0;
            for (int i = 0; i < c.Length; i++)
            {
                float t = c[i][a];
                if (t <= lo + span) { sumLo += l2w.MultiplyPoint3x4(c[i]); nLo++; }
                else if (t >= hi - span) { sumHi += l2w.MultiplyPoint3x4(c[i]); nHi++; }
            }
            if (nLo < 10 || nHi < 10) return 0;
            float dLo = (sumLo / nLo - feet).magnitude;
            float dHi = (sumHi / nHi - feet).magnitude;
            if (float.IsNaN(dLo) || float.IsNaN(dHi) || Mathf.Abs(dLo - dHi) < 0.2f) return 0;
            return dHi < dLo ? 1 : -1;
        }

        // Chino pants: how far up its leg each particle is (h: 0 at the hem, 1 at the waist), measured on the cloth's own
        // positions, and which leg it belongs to (0 or 1).
        //  - the legs run along the longest side of the cloth (for these garments that is not the model's "up", which is why
        //    the rest-space measure of 0.7.0 went wrong on most spawns);
        //  - the ankle end is the end where the two legs are apart: the widest empty space across the cloth among the particles
        //    near the hem. Near the waist the cloth is one piece. If that is not clear (legs touching), the skeleton decides;
        //  - the two legs are split at that gap, and each leg is measured from its own hem up to the waist, so a leg that is
        //    bent more than the other (a crouch, a stance) still gets exactly the same treatment.
        // Returns false (the old height measure is used) if anything looks wrong. 'info' says what was decided.
        private bool ChinoLegHeights(ClothEntry e, Vector3[] c, out float[] h, out int[] side, out string info)
        {
            h = null;
            side = null;
            info = "";
            int n = c.Length;
            if (n < 200) { info = "too few particles"; return false; }
            Vector3 lo = c[0];
            Vector3 hi = c[0];
            for (int i = 0; i < n; i++)
            {
                Vector3 p = c[i];
                if (float.IsNaN(p.x) || float.IsNaN(p.y) || float.IsNaN(p.z) ||
                    float.IsInfinity(p.x) || float.IsInfinity(p.y) || float.IsInfinity(p.z)) { info = "a position is not a number"; return false; }
                lo = Vector3.Min(lo, p);
                hi = Vector3.Max(hi, p);
            }
            Vector3 ext = hi - lo;
            int a = 0;
            if (ext.y > ext[a]) a = 1;
            if (ext.z > ext[a]) a = 2;
            float len = ext[a];
            if (len < 0.5f || len > 1.6f)
            {
                info = string.Format(CultureInfo.InvariantCulture, "the longest side is {0:0.00} m, not the length of a pair of pants", len);
                return false;
            }

            // for each end: the widest gap across either of the other two axes
            float[] gap = new float[2];
            float[] split = new float[2];
            int[] across = new int[2];
            for (int end = 0; end < 2; end++)
            {
                gap[end] = -1f;
                for (int k = 1; k <= 2; k++)
                {
                    int b = (a + k) % 3;
                    float sp;
                    float g = LegGap(c, b, lo[a], hi[a], a, end == 1, 0.35f, out sp);
                    if (g > gap[end]) { gap[end] = g; split[end] = sp; across[end] = b; }
                }
            }
            float big = Mathf.Max(gap[0], gap[1]);
            float small = Mathf.Min(gap[0], gap[1]);
            int skel = AnkleEndFromSkeleton(e, a);
            bool gapClear = big >= 0.03f && big >= 2f * small;
            int boneEnd = 0;
            if (!gapClear && skel == 0) boneEnd = AnkleEndByBones(e, c, a, lo[a], hi[a]);       // 0.9.4
            bool ankleHigh;
            string how;
            if (gapClear) { ankleHigh = gap[1] > gap[0]; how = "from the gap between the legs"; }
            else if (skel != 0) { ankleHigh = skel > 0; how = "from the skeleton (legs close together)"; }
            else if (boneEnd != 0) { ankleHigh = boneEnd > 0; how = "from the pants' own bones (legs close together)"; }
            else { info = "could not tell which end is the ankle"; return false; }

            int end2 = ankleHigh ? 1 : 0;
            int lat = across[end2];
            bool perLeg = gap[end2] >= 0.02f;
            side = new int[n];
            float[] d = new float[n];                                   // distance from the ankle end
            for (int i = 0; i < n; i++) d[i] = ankleHigh ? hi[a] - c[i][a] : c[i][a] - lo[a];
            int c0 = 0, c1 = 0;
            float m0 = float.MaxValue, m1 = float.MaxValue;
            if (perLeg)
            {
                for (int i = 0; i < n; i++)
                {
                    int sd = c[i][lat] > split[end2] ? 1 : 0;
                    side[i] = sd;
                    if (sd == 0) { c0++; if (d[i] < m0) m0 = d[i]; }
                    else { c1++; if (d[i] < m1) m1 = d[i]; }
                }
                if (c0 < n / 6 || c1 < n / 6 || len - m0 < 0.3f || len - m1 < 0.3f) perLeg = false;
            }
            h = new float[n];
            if (perLeg)
            {
                for (int i = 0; i < n; i++)
                {
                    float m = side[i] == 0 ? m0 : m1;
                    h[i] = Mathf.Clamp01((d[i] - m) / (len - m));
                }
            }
            else
            {
                // legs too close to be told apart: one measure along the whole garment (side by position across, for the log)
                float mid = (lo[lat] + hi[lat]) * 0.5f;
                c0 = 0; c1 = 0;
                for (int i = 0; i < n; i++)
                {
                    h[i] = Mathf.Clamp01(d[i] / len);
                    side[i] = c[i][lat] > mid ? 1 : 0;
                    if (side[i] == 0) c0++; else c1++;
                }
            }
            info = string.Format(CultureInfo.InvariantCulture,
                "axis {0}, ankles at the {1} end {2}; {3}; gaps {4:0.00} / {5:0.00} m; the skeleton says {6}",
                a == 0 ? "X" : a == 1 ? "Y" : "Z", ankleHigh ? "high" : "low", how,
                perLeg ? "each leg measured from its own hem" : "one measure for both legs", gap[0], gap[1],
                skel > 0 ? "high end" : skel < 0 ? "low end" : "nothing");
            return true;
        }

        // How far up the leg (0 = hem, 1 = waist) the cloth may move: 0.55 as in 0.7.0, but never so far that more than 'maxFree'
        // of all particles are free. A measure that went wrong (most of the cloth at the low end of the range) can then not
        // loosen the whole garment, which is what made the chinos too loose and made them clip.
        private static float LegFreeLimit(float[] h, float th, float maxFree)
        {
            float[] sorted = (float[])h.Clone();
            Array.Sort(sorted);
            int idx = Mathf.Clamp((int)(maxFree * (sorted.Length - 1)), 0, sorted.Length - 1);
            return Mathf.Max(0.15f, Mathf.Min(th, sorted[idx]));
        }

        // Where a sleeve ends at the wrist (long sleeves, hoodies) the cloth is held exactly where the model puts it: no
        // wind, no swing, no billowing, no push-out. The cuff used to move with the rest of the sleeve and slid into the
        // hand. How far a sleeve reaches is not guessed from the garment's size: every particle's distance to the two hand
        // bones (the wrists) is measured, in the world, when the cloth is made. Within 10 cm of a wrist a particle is held
        // completely (0.8.6: 12 cm, 0.8.7: 16 cm, and a sleeve that ends up to 14 cm above the wrist counts its end as the wrist), and the
        // hold fades out slowly over the next 16 cm up the forearm (0.6.10 faded it over 8 cm, which
        // left a ring of free cloth right next to held cloth and made spikes on the forearms). A short-sleeved shirt has
        // no particle near a wrist, so nothing is held on it (the log says so).
        private void BuildCuffs(ClothEntry e, Vector3[] posed)
        {
            e.Cuff = null;
            try
            {
                if (e.Rend == null || posed == null || posed.Length == 0) return;
                Animator anim = e.Rend.GetComponentInParent<Animator>();
                if (anim == null || !anim.isHuman) return;
                Transform hl = anim.GetBoneTransform(HumanBodyBones.LeftHand);
                Transform hr = anim.GetBoneTransform(HumanBodyBones.RightHand);
                if (hl == null && hr == null) return;
                Matrix4x4 l2w = e.Rend.transform.localToWorldMatrix;
                Vector3 wl = hl != null ? hl.position : Vector3.zero;
                Vector3 wr = hr != null ? hr.position : Vector3.zero;
                float[] cuff = new float[posed.Length];
                float[] dist = new float[posed.Length];
                int held = 0;
                int any = 0;
                float nearest = float.MaxValue;
                for (int i = 0; i < posed.Length; i++)
                {
                    Vector3 w = l2w.MultiplyPoint3x4(posed[i]);
                    float d = float.MaxValue;
                    if (hl != null) d = Mathf.Min(d, (w - wl).magnitude);
                    if (hr != null) d = Mathf.Min(d, (w - wr).magnitude);
                    dist[i] = d;
                    if (d < nearest) nearest = d;
                }
                // a long sleeve that ends a little above the wrist: its end is taken as the wrist
                float shift = Mathf.Max(0f, nearest - 0.02f);
                for (int i = 0; i < posed.Length; i++)
                {
                    float c = Smooth(0.32f, 0.16f, Mathf.Max(0f, dist[i] - shift));   // 0 from 32 cm away (about the elbow), 1 inside 16 cm
                    cuff[i] = c;
                    if (c > 0f) any++;
                    if (c > 0.99f) held++;
                }
                // only a sleeve that reaches a wrist (its end within 14 cm of one) is held; the sleeve of a tee ends 20 cm or more
                // above it, and holding that would pin the end of the sleeve
                if (nearest > 0.14f) any = 0;
                if (any > 0) e.Cuff = cuff;
                if (any > 0)
                    Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                        "Cloth: {0}: {1} particles at the wrists are held still ({2} more fade out up the sleeve; closest to a wrist {3:0.0} cm).",
                        e.Name, held, any - held, nearest * 100f));
                else
                    Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                        "Cloth: {0}: no sleeve reaches the wrists (closest particle {1:0.0} cm away), so nothing is held.",
                        e.Name, nearest * 100f));
            }
            catch (Exception ex)
            {
                LogOnce("Holding the wrists still", ex);
            }
        }

        // 0.9.4: a tee has no cuffs. The log showed tees (1092 particles) with "closest to a wrist 7-12 cm": the hands hang next to the
        // hem, so the sides of the hem counted as cuffs, 270-300 particles were pinned and 300-490 more faded, and the shirt looked stiff.
        // The one Santa Cruz make-up where the nearest particle was 15.7 cm away (nothing held) is the one that moved the way it should.
        // Light tops (under 3000 particles, no hoodie/jacket word) get no hold, unless "long" is in the name (a long sleeve).
        private static bool NoCuffs(ClothEntry e)
        {
            if (e == null || !e.Light || e.Legs || e.Hair) return false;
            string nm = e.Name != null ? e.Name.ToLowerInvariant() : "";
            return !nm.Contains("long");
        }

        // How the head moves relative to the hair's own transform (leaning, ducking, turning), as an acceleration that
        // pushes the dreadlocks the other way. The cloth already feels the hair's transform moving; this is the rest.
        private Vector3 HeadSway(ClothEntry e)
        {
            if (e.Rend == null || e.DriveBone == null) return Vector3.zero;
            Transform rt = e.Rend.transform;
            float dt = Time.deltaTime;
            if (dt > 0.0001f)
            {
                Vector3 p = Quaternion.Inverse(rt.rotation) * (e.DriveBone.position - rt.position);
                if (e.HeadHave)
                {
                    Vector3 v = (p - e.HeadLocal) / dt;
                    if (v.sqrMagnitude > 25f) v = Vector3.zero;                 // a jump (respawn), not movement
                    Vector3 vs = Vector3.Lerp(e.HeadVel, v, 1f - Mathf.Exp(-10f * dt));
                    Vector3 a = (vs - e.HeadVel) / dt;
                    e.HeadAcc = Vector3.Lerp(e.HeadAcc, a, 1f - Mathf.Exp(-6f * dt));
                    e.HeadVel = vs;
                }
                e.HeadLocal = p;
                e.HeadHave = true;
            }
            Vector3 sway = (rt.rotation * (-e.HeadAcc)) * 0.5f;
            if (sway.sqrMagnitude > 9f) sway = sway.normalized * 3f;           // never more than 3 m/s^2
            return sway;
        }

        private void WatchCloth(ClothEntry e)
        {
            if (e.Sim == null || e.Rend == null) return;
            if (!e.Sim.enabled)
            {
                // switched off by this safety net (five resets): try it again after a while, a few times, instead of for good
                if (e.OffUntil > 0f && Time.unscaledTime > e.OffUntil && e.Revives < 6)
                {
                    e.Revives++;
                    e.OffUntil = 0f;
                    e.Resets = 3;                           // two more blow-ups and it is switched off again
                    e.Sim.enabled = true;
                    e.Sim.ClearTransformMotion();
                    Logger.LogInfo("Cloth: " + e.Name + " was switched off by the safety net; trying it again (" + e.Revives + ").");
                }
                return;
            }
            Vector3 s = e.Rend.bounds.size;
            bool bad = float.IsNaN(s.x) || float.IsNaN(s.y) || float.IsNaN(s.z) ||
                       float.IsInfinity(s.x) || float.IsInfinity(s.y) || float.IsInfinity(s.z) ||
                       s.magnitude > 8f;
            if (!bad) return;

            e.Resets++;
            Logger.LogWarning("Cloth: " + e.Name + " went out of range (bounds " + s + "); reset " + e.Resets + ".");
            e.Sim.enabled = false;
            if (e.Resets >= 5)
            {
                Logger.LogWarning("Cloth: " + e.Name + " keeps going out of range; its cloth is switched off for now.");
                e.OffUntil = Time.unscaledTime + 20f;
                return;
            }
            e.Sim.enabled = true;
            e.Sim.ClearTransformMotion();
        }

        // ---- spike guard
        // Every particle is compared with the particles around it. A garment may stretch, fold and billow, but only as far as the
        // leash allows, so a particle that sticks out of its surroundings by much more than that is a spike. The "surroundings" are
        // the nearest few particles of the garment, found once while it was at rest and only those that face the same way (so a
        // sleeve beside the torso is not mistaken for a neighbour). How far a particle may be from the middle of its neighbours:
        // its own leash, half theirs, a margin, and never less than 6.5 cm.
        private const int SpikeNb = 6;

        private void BuildSpikeNeighbours(ClothEntry e, Vector3[] v, Vector3[] nrm)
        {
            int n = v.Length;
            e.Nb = null;
            e.NbDist = null;
            e.NbBase = null;
            e.NbN = 0;
            bool haveN = nrm != null && nrm.Length == n;
            const float cell = 0.04f;
            var grid = new Dictionary<long, List<int>>();
            int[] cx = new int[n];
            int[] cy = new int[n];
            int[] cz = new int[n];
            for (int i = 0; i < n; i++)
            {
                if (!Finite(v[i])) return;
                cx[i] = Mathf.Clamp(Mathf.FloorToInt(v[i].x / cell), -500, 500) + 512;
                cy[i] = Mathf.Clamp(Mathf.FloorToInt(v[i].y / cell), -500, 500) + 512;
                cz[i] = Mathf.Clamp(Mathf.FloorToInt(v[i].z / cell), -500, 500) + 512;
                long key = ((long)cx[i] * 1024L + cy[i]) * 1024L + cz[i];
                List<int> bucket;
                if (!grid.TryGetValue(key, out bucket)) { bucket = new List<int>(); grid[key] = bucket; }
                bucket.Add(i);
            }

            int[] nb = new int[n * SpikeNb];
            float[] nbd = new float[n * SpikeNb];
            float[] bd = new float[SpikeNb];
            float[] baseMag = new float[n];
            for (int i = 0; i < n; i++)
            {
                int found = 0;
                for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                for (int dz = -1; dz <= 1; dz++)
                {
                    List<int> bucket;
                    long key = (((long)(cx[i] + dx)) * 1024L + (cy[i] + dy)) * 1024L + (cz[i] + dz);
                    if (!grid.TryGetValue(key, out bucket)) continue;
                    for (int b = 0; b < bucket.Count; b++)
                    {
                        int j = bucket[b];
                        if (j == i) continue;
                        if (haveN && Vector3.Dot(nrm[i], nrm[j]) < 0.5f) continue;      // faces another way: not a neighbour
                        float dist = (v[j] - v[i]).sqrMagnitude;
                        if (dist > 0.0036f) continue;                                  // beyond 6 cm
                        // keep the SpikeNb nearest, sorted
                        int pos = found < SpikeNb ? found : SpikeNb - 1;
                        if (found >= SpikeNb && dist >= bd[SpikeNb - 1]) continue;
                        while (pos > 0 && bd[pos - 1] > dist)
                        {
                            bd[pos] = bd[pos - 1];
                            nb[i * SpikeNb + pos] = nb[i * SpikeNb + pos - 1];
                            pos--;
                        }
                        bd[pos] = dist;
                        nb[i * SpikeNb + pos] = j;
                        if (found < SpikeNb) found++;
                    }
                }
                for (int t = found; t < SpikeNb; t++) nb[i * SpikeNb + t] = -1;
                for (int t = 0; t < found; t++) nbd[i * SpikeNb + t] = Mathf.Sqrt(bd[t]);
                if (found >= 2)
                {
                    Vector3 sum = Vector3.zero;
                    for (int t = 0; t < found; t++) sum += v[nb[i * SpikeNb + t]];
                    baseMag[i] = (v[i] - sum / found).magnitude;
                }
            }
            e.Nb = nb;
            e.NbDist = nbd;
            e.NbBase = baseMag;
            e.NbN = n;
        }

        // 0.8.7: a particle may not be much freer than the particles around it: its leash can only be larger than a neighbour's by
        // LeashSlope metres for every metre between them. A smooth leash (the sleeves, the hem, the back) is never touched by this,
        // but a free particle with pinned ones all round it, which is where spikes came from, is held down to a small leash, and
        // the leash then grows smoothly away from the pinned cloth. Three passes, so it reaches a few particles deep.
        private const float LeashSlope = 0.8f;

        private void LimitLeashSteps(ClothEntry e, int n)
        {
            if (e.Hair || e.Legs || e.Nb == null || e.NbDist == null || e.NbN != n || e.Nb.Length != n * SpikeNb) return;
            float[] t = e.Target;
            if (t == null || t.Length != n) return;
            for (int pass = 0; pass < 3; pass++)
            {
                for (int i = 0; i < n; i++)
                {
                    int b = i * SpikeNb;
                    float cap = t[i];
                    for (int k = 0; k < SpikeNb; k++)
                    {
                        int j = e.Nb[b + k];
                        if (j < 0) break;
                        float lim = t[j] + LeashSlope * e.NbDist[b + k];
                        if (lim < cap) cap = lim;
                    }
                    t[i] = cap;
                }
            }
        }

        // 0.8.7: a particle that sticks out of its surroundings again and again (the same one, not a different ripple each time) is
        // remembered, and its leash is made smaller (see PaintPins). Every look (1.5 s) that finds a particle further out than its
        // leash and its neighbours' leash explain adds one to its "heat"; three looks make it chronic, and from then on it never
        // cools down. A look that finds very many particles out (a blow-up, which the guard below deals with) counts for nothing,
        // and no more than a tenth of a garment can be held this way. The memory is kept by garment name and size, so a garment
        // that is made again (a new map, a respawn) starts with it.
        private static readonly Dictionary<string, float[]> heatMemory = new Dictionary<string, float[]>();

        private void EnsureHeat(ClothEntry e, int n)
        {
            if (e.Heat != null && e.Heat.Length == n) return;
            string key = e.Name + "#" + n;
            float[] mem;
            if (heatMemory.TryGetValue(key, out mem) && mem != null && mem.Length == n)
            {
                e.Heat = mem;
                e.DirDirty = true;
            }
            else
            {
                e.Heat = new float[n];
                heatMemory[key] = e.Heat;
            }
        }

        // 0.8.8: dreadlocks and ponytails, every 0.6 s. (1) A particle that has gone to "not a number" or far away makes the whole cloth
        // stop and show stray triangles: the cloth is reset. (2) Two neighbouring particles that are further apart than they were at
        // rest plus both leashes (3 cm over: the cloth let a piece of a dreadlock come away from the rest, the small triangles)
        // are put back where the model has them and held there for 2.5 s. A particle that does this again and again also gets a smaller
        // leash for good (heat, as for shirts). If a whole eighth of the cloth is torn, the cloth is reset instead.
        private void WatchSwing(ClothEntry e)
        {
            if (!e.Swing || e.Sim == null || e.Rend == null || !e.Sim.enabled || !e.Rend.gameObject.activeInHierarchy) return;
            try
            {
                Vector3[] v = e.Sim.vertices;
                int n = v != null ? v.Length : 0;
                if (n < 50) return;
                float now = Time.unscaledTime;
                int lost = 0;
                for (int i = 0; i < n; i++)
                    if (!Finite(v[i]) || v[i].sqrMagnitude > 400f) lost++;
                if (lost > 0)
                {
                    NoteSwingTrouble(e, now);
                    if (e.SwingResets < 8)
                    {
                        e.SwingResets++;
                        e.Sim.enabled = false;
                        e.Sim.enabled = true;
                        e.Sim.ClearTransformMotion();
                        e.DirDirty = true;
                        Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                            "Cloth: {0}: {1} particles were lost (not a number, or far away); the cloth was reset ({2}).", e.Name, lost, e.SwingResets));
                    }
                    return;
                }
                if (e.Nb == null || e.NbDist == null || e.NbN != n || e.Nb.Length != n * SpikeNb) return;
                if (e.Applied == null || e.Applied.Length != n) return;
                if (e.ShardUntil == null || e.ShardUntil.Length != n) e.ShardUntil = new float[n];
                EnsureHeat(e, n);
                float[] su = e.ShardUntil;
                float[] leash = e.Applied;
                int expired = 0;
                for (int i = 0; i < n; i++)
                    if (su[i] > 0f && su[i] <= now) { su[i] = 0f; expired++; }
                int pairs = 0;
                float worst = 0f;
                for (int i = 0; i < n; i++)
                {
                    int b = i * SpikeNb;
                    for (int t = 0; t < SpikeNb; t++)
                    {
                        int j = e.Nb[b + t];
                        if (j < 0) break;
                        float rest = e.NbDist[b + t];
                        if (rest > 0.03f) continue;
                        float s = (v[i] - v[j]).magnitude - rest - leash[i] - leash[j];        // more than the leashes allow
                        if (s <= 0.02f) continue;
                        if (s > worst) worst = s;
                        pairs++;
                        su[i] = now + 1.2f;
                        su[j] = now + 1.2f;
                    }
                }
                if (pairs > 0) NoteSwingTrouble(e, now);
                if (pairs > n / 8)
                {
                    if (e.SwingResets < 8)
                    {
                        e.SwingResets++;
                        for (int i = 0; i < n; i++) su[i] = 0f;
                        e.Sim.enabled = false;
                        e.Sim.enabled = true;
                        e.Sim.ClearTransformMotion();
                        e.DirDirty = true;
                        Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                            "Cloth: {0}: {1} torn pairs of particles (the worst {2:0.0} cm too far apart); the cloth was reset ({3}).",
                            e.Name, pairs, worst * 100f, e.SwingResets));
                    }
                    return;
                }
                float[] hp = e.Heat;
                for (int i = 0; i < n; i++)
                {
                    float h = hp[i];
                    if (su[i] > now + 1.1f) h = Mathf.Min(8f, h + 1f);              // pulled apart just now
                    else if (h > 0f && h < 3f) h *= 0.985f;
                    hp[i] = h;
                }
                if (pairs > 0)
                {
                    e.SnapLeash = true;
                    e.DirDirty = true;
                    if (e.ShardLogs < 10)
                    {
                        e.ShardLogs++;
                        Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                            "Cloth: {0}: {1} pairs of particles were pulled apart (the worst {2:0.0} cm more than they should be); they were put back and held for 1.2 s.",
                            e.Name, pairs, worst * 100f));
                    }
                }
                else if (expired > 0)
                {
                    e.DirDirty = true;
                }
            }
            catch (Exception ex)
            {
                LogOnce("Swinging hair watch", ex);
            }
        }

        // 0.9.0: pieces of swinging hair that keep coming apart (three times within 20 s): the body shapes at the neck and upper back
        // are taken off this hair for 20 s. If the pieces stop coming apart, the shapes were the cause (the log says when it happens).
        private void NoteSwingTrouble(ClothEntry e, float now)
        {
            if (now - e.TroubleAt > 20f) e.Trouble = 0;
            e.TroubleAt = now;
            e.Trouble++;
            if (e.Trouble >= 3 && e.CollGen != 0 && now >= e.ShapesOffUntil)
            {
                e.ShapesOffUntil = now + 20f;
                e.Trouble = 0;
                Logger.LogInfo("Cloth: " + e.Name + ": pieces keep coming apart; its body shapes (neck, upper back) are taken off for 20 s to see whether they are the cause.");
            }
        }

        private void LearnSpikes(ClothEntry e, Vector3[] v)
        {
            int n = v.Length;
            if (e.Hair || e.Legs || e.Nb == null || e.NbBase == null || e.NbN != n || e.Nb.Length != n * SpikeNb) return;
            if (e.Applied == null || e.Applied.Length != n) return;
            if (e.SideN == null || e.Height == null || e.Depth == null || e.SideN.Length != n || e.Height.Length != n || e.Depth.Length != n) return;
            if (e.Heat == null || e.Heat.Length != n)
            {
                string key = e.Name + "#" + n;
                float[] mem;
                if (heatMemory.TryGetValue(key, out mem) && mem != null && mem.Length == n)
                {
                    e.Heat = mem;
                    e.DirDirty = true;                                  // it may hold chronic spots already
                }
                else
                {
                    e.Heat = new float[n];
                    heatMemory[key] = e.Heat;
                }
            }
            float[] leash = e.Applied;
            bool[] flag = new bool[n];
            int flagged = 0;
            int hot = 0;
            for (int i = 0; i < n; i++)
            {
                if (e.Heat[i] >= 3f) hot++;
                if (leash[i] < 0.004f) continue;                        // a pinned particle cannot spike (its neighbours may billow)
                int b = i * SpikeNb;
                Vector3 sum = Vector3.zero;
                float lsum = 0f;
                int m = 0;
                for (int t = 0; t < SpikeNb; t++)
                {
                    int j = e.Nb[b + t];
                    if (j < 0) break;
                    sum += v[j];
                    lsum += leash[j];
                    m++;
                }
                if (m < 2) continue;
                float over = (v[i] - sum / m).magnitude - e.NbBase[i];
                if (over > leash[i] + 0.5f * lsum / m + 0.025f) { flag[i] = true; flagged++; }
            }
            bool chaos = flagged > Mathf.Max(8, n / 12);
            int maxHot = n / 10;
            int crossed = 0;
            bool bumped = false;
            Vector3 at = Vector3.zero;
            for (int i = 0; i < n; i++)
            {
                float h = e.Heat[i];
                float before = h;
                if (flag[i] && !chaos && (hot < maxHot || h >= 3f))
                {
                    h = Mathf.Min(8f, h + 1f);
                    if (h >= 3f) bumped = true;                         // a chronic spot got worse: its leash is painted again
                }
                else if (h < 3f) h *= 0.97f;
                if (before < 3f && h >= 3f)
                {
                    crossed++;
                    hot++;
                    at += new Vector3(e.SideN[i], e.Height[i], e.Depth[i]);
                }
                e.Heat[i] = h;
            }
            if (bumped) e.DirDirty = true;
            if (crossed > 0)
            {
                if (e.HeatLogs < 6)
                {
                    e.HeatLogs++;
                    at /= crossed;
                    Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                        "Cloth: {0}: {1} particles stick out again and again and are held closer to the body ({2} in all). They are around side {3:0.00} (-1..1 across the garment, in its own space), height {4:0.00} (0 hem .. 1 collar), depth {5:0.00} (+1 = the back).",
                        e.Name, crossed, hot, at.x, at.y, at.z));
                }
            }
        }

        // Counts the particles that stick out, and how far the worst one does beyond what its leash allows.
        private int CountSpikes(ClothEntry e, Vector3[] v, out float worst)
        {
            worst = 0f;
            int n = v.Length;
            int spikes = 0;
            float[] leash = e.Applied != null && e.Applied.Length == n ? e.Applied : null;
            for (int i = 0; i < n; i++)
            {
                int b = i * SpikeNb;
                Vector3 sum = Vector3.zero;
                float lsum = 0f;
                int m = 0;
                for (int t = 0; t < SpikeNb; t++)
                {
                    int j = e.Nb[b + t];
                    if (j < 0) break;
                    sum += v[j];
                    if (leash != null) lsum += leash[j];
                    m++;
                }
                if (m < 2) continue;
                float over = (v[i] - sum / m).magnitude - e.NbBase[i];
                float allowed = (leash != null ? leash[i] + 0.5f * lsum / m : 0.04f) + 0.04f;
                if (allowed < 0.065f) allowed = 0.065f;
                float beyond = over - allowed;
                if (beyond > worst) worst = beyond;
                if (beyond > 0f) spikes++;
            }
            return spikes;
        }

        private void CheckSpikes(ClothEntry e)
        {
            if (e.Legs || e.Sim == null || e.Rend == null || !e.Sim.enabled) return;
            if (e.Hair && !e.Swing) return;                                 // pants and short hair are left alone
            if (e.NbSkip) return;
            if (e.Heals >= 24 || !e.Rend.gameObject.activeInHierarchy) return;
            float now = Time.unscaledTime;
            if (now < e.NextSpikeCheck) return;
            e.NextSpikeCheck = now + 1.5f;
            try
            {
                Vector3[] v = e.Sim.vertices;
                if (v == null || v.Length < 50) return;
                if (e.Hair && v.Length > 12000)
                {
                    e.NbSkip = true;                                        // a big head of hair: the neighbour lists would take too long
                    return;
                }
                if (e.Nb == null || e.NbN != v.Length)
                {
                    BuildSpikeNeighbours(e, v, e.Sim.normals);
                    e.DirDirty = true;                                      // the leash is painted again, now with the step limit (LimitLeashSteps)
                    return;
                }
                float worst;
                int spikes = CountSpikes(e, v, out worst);
                if (!e.Swing) LearnSpikes(e, v);                            // 0.8.8: swinging hair has its own watch (WatchSwing)
                int need = Mathf.Max(4, v.Length / 400);                    // a handful of particles; a few more for a big hoodie
                if (spikes < need)
                {
                    e.SpikeStreak = 0;
                    e.SoftTried = false;
                    return;
                }
                e.SpikeStreak++;
                if (e.SpikeStreak < 2 || now < e.NextHeal) return;          // still there two looks later: not a single bad frame
                // 0.9.2: the gentle fix (forget the motion) was logged again and again within seconds while the spikes stayed until the user set
                // a new session mark. The third one within a minute is a full reset instead, like the second step below.
                if (now - e.SoftWindow > 60f)
                {
                    e.SoftWindow = now;
                    e.SoftCount = 0;
                }
                e.SoftCount++;
                if (!e.SoftTried && e.SoftCount < 3)
                {
                    e.SoftTried = true;
                    e.SpikeStreak = 0;
                    e.NextHeal = now + 3f;
                    e.Sim.ClearTransformMotion();
                    Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                        "Cloth: {0} has {1} spiking particles of {2} (the worst {3:0.0} cm beyond its leash); its motion was cleared.",
                        e.Name, spikes, v.Length, worst * 100f));
                    return;
                }
                e.SoftTried = false;
                e.SoftCount = 0;
                e.SpikeStreak = 0;
                e.Heals++;
                if (now - e.LastSettle > 12f || e.SpikeResets >= 2)
                {
                    // 0.9.5: the cloth is not re-created (switching it off and on froze the game for a second or two each time, under Proton):
                    // every particle is held at the model's position for half a second, then the leash eases back (see WriteLeash)
                    e.LastSettle = now;
                    e.SettleUntil = now + 0.4f;
                    e.NextHeal = now + 6f;
                    e.DirDirty = true;
                    clothApplyTimer = 0f;
                    e.Sim.ClearTransformMotion();
                    NoteWork("spike fix (settle) for " + e.Name);
                    Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                        "Cloth: {0} still had {1} spiking particles of {2} (the worst {3:0.0} cm beyond its leash); all its particles are held at the model's position for half a second (the cloth is not re-created) ({4}).",
                        e.Name, spikes, v.Length, worst * 100f, e.Heals));
                    return;
                }
                // the spikes are back 6-12 s after a settle: the cloth is re-created (a freeze of a second or two, which is why it is the last step,
                // and why it is done twice at most for one piece; after that only settles)
                e.SpikeResets++;
                e.NextHeal = now + 20f;
                System.Diagnostics.Stopwatch resetTimer = System.Diagnostics.Stopwatch.StartNew();
                e.Sim.enabled = false;
                e.Sim.enabled = true;
                e.Sim.ClearTransformMotion();
                resetTimer.Stop();
                NoteWork("spike reset for " + e.Name);
                Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                    "Cloth: {0} still had {1} spiking particles of {2} (the worst {3:0.0} cm beyond its leash) after a settle; its cloth was reset ({4}); that took {5} ms.",
                    e.Name, spikes, v.Length, worst * 100f, e.Heals, resetTimer.ElapsedMilliseconds));
            }
            catch (Exception ex)
            {
                LogOnce("Spike guard", ex);
            }
        }

        private int CountParticles(Cloth sim)
        {
            try
            {
                Vector3[] v = sim.vertices;
                return v != null ? v.Length : 0;
            }
            catch (Exception ex)
            {
                LogOnce("Reading cloth particles", ex);
                return 0;
            }
        }

        private IEnumerator SetupCloth(SkinnedMeshRenderer r, int kind)
        {
            Cloth sim = null;
            try
            {
                sim = r.gameObject.GetComponent<Cloth>();
                if (sim == null) sim = r.gameObject.AddComponent<Cloth>();
            }
            catch (Exception ex)
            {
                LogOnce("Adding cloth", ex);
            }
            if (sim == null)
            {
                clothPending.Remove(r);
                yield break;
            }

            string fullName = r.gameObject.name + " " + (r.transform.parent != null ? r.transform.parent.name : "");
            var entry = new ClothEntry
            {
                Sim = sim,
                Legs = kind == 2,
                Hair = kind == 3,
                Dreads = kind == 3 && fullName.ToLowerInvariant().Contains("dread"),
                Pony = kind == 3 && !fullName.ToLowerInvariant().Contains("dread") && HasPonyWord(fullName.ToLowerInvariant()),
                FemaleHair = kind == 3 && (femaleSkater || IsFemaleHairPiece(r.gameObject.name, r.transform.parent != null ? r.transform.parent.name : "")),
                Name = r.gameObject.name,
                Rend = r,
                OrigOffscreen = r.updateWhenOffscreen
            };
            clothed[r] = entry;
            // cloth changes the mesh's bounds; if they ever lag behind, the garment would be culled and vanish
            r.updateWhenOffscreen = true;

            // Unity builds the cloth particles a moment after the component is added: wait for them
            int waited = 0;
            while (sim != null && waited < 30 && CountParticles(sim) == 0)
            {
                waited++;
                yield return null;
            }

            clothPending.Remove(r);
            if (sim == null)
            {
                clothed.Remove(r);
                yield break;
            }
            if (suspended || ModHeld)
            {
                // 0.9.4: the mod was switched off while this cloth was being made
                try
                {
                    Destroy(sim);
                    if (r != null) r.updateWhenOffscreen = entry.OrigOffscreen;
                }
                catch (Exception ex)
                {
                    LogOnce("Dropping a cloth made while switched off", ex);
                }
                clothed.Remove(r);
                yield break;
            }
            FinishCloth(r, entry, waited);
        }

        private void FinishCloth(SkinnedMeshRenderer r, ClothEntry entry, int waited)
        {
            try
            {
                Cloth sim = entry.Sim;
                int n = CountParticles(sim);
                if (n == 0)
                {
                    Logger.LogWarning("Cloth: " + entry.Name + " produced no cloth particles after " + waited +
                                      " frames; removing it.");
                    Destroy(sim);
                    clothed.Remove(r);
                    return;
                }
                entry.Light = IsLightTop(entry, n);                          // known before the first paint (the bending below depends on it)
                if (entry.Hair && n > 12000) entry.NbSkip = true;           // a big head of hair: no neighbour lists (they would take too long)
                if (!entry.Legs && !entry.NbSkip && (!entry.Hair || entry.Swing))
                {
                    try { BuildSpikeNeighbours(entry, sim.vertices, sim.normals); }
                    catch (Exception ex) { LogOnce("Spike guard set-up", ex); }
                }
                ApplyClothSettings(entry, false);
                sim.ClearTransformMotion();
                NoteWork("cloth set up for " + entry.Name + " (" + n + " particles)");
                Logger.LogInfo("Cloth: " + entry.Name + " is live (" + n + " particles, ready after " + waited +
                               " frame(s), bounds " + r.bounds.size.ToString("F2") + ").");
            }
            catch (Exception ex)
            {
                LogOnce("Finishing cloth", ex);
            }
        }

        // ease = true: the leash moves towards its new values a few millimetres at a time (automatic changes while riding);
        // false: it is written as it is (first set-up and slider changes).
        private void ApplyClothSettings(ClothEntry e, bool ease)
        {
            Cloth c = e.Sim;
            if (c == null) return;
            try
            {
                // each property is only written when it differs: Unity treats every write as a change of the cloth's setup
                if (c.useGravity) c.useGravity = false;                 // gravity is what made the cloth sag; the breeze replaces it
                if (Mathf.Abs(c.stretchingStiffness - 1f) > 0.0001f) c.stretchingStiffness = 1f;
                float bend, damp, velScale, accScale;
                if (e.Hair)
                {
                    // hair follows the head closely and reacts fully to its acceleration (jumps, pushes), but stays soft
                    // 0.8.7: dreadlocks are stiffer (bending 0.6, damping 0.45) and take 0.7 of the head's acceleration: loose strands
                    // that were pushed hard kinked at the tip into small triangles
                    bend = e.Pony ? 0.9f : (e.Swing ? 0.6f : 0.3f); damp = e.Pony ? 0.5f : (e.Swing ? 0.45f : 0.35f);
                    velScale = e.Swing ? 0.45f : 0.6f; accScale = e.Swing ? 0.5f : 1f;       // 0.9.1: a ponytail is a stiff rope (bending 0.9, damping 0.5)
                }
                else
                {
                    bend = Mathf.Clamp01(clothBend) * (e.Light ? 0.7f : 1f);      // a shirt folds and ripples more easily than a hoodie
                    damp = Mathf.Clamp01(clothDamp);
                    velScale = Mathf.Clamp01(clothMotion);
                    accScale = Mathf.Clamp01(clothMotion * 2f);
                }
                if (Mathf.Abs(c.bendingStiffness - bend) > 0.0001f) c.bendingStiffness = bend;
                if (Mathf.Abs(c.damping - damp) > 0.0001f) c.damping = damp;
                if (Mathf.Abs(c.worldVelocityScale - velScale) > 0.0001f) c.worldVelocityScale = velScale;
                if (Mathf.Abs(c.worldAccelerationScale - accScale) > 0.0001f) c.worldAccelerationScale = accScale;
                if (e.Swing)
                {
                    // 0.8.8: no friction on the shapes at the back and neck (it made the dreadlocks stick to them), and no sleeping (a
                    // cloth that falls asleep stops moving)
                    if (c.friction > 0.001f) c.friction = 0f;
                    if (c.sleepThreshold > 0.0001f) c.sleepThreshold = 0.0001f;
                }
                bool swingBefore = e.Swing;
                PaintPins(e, ease);
                // a ponytail found by its shape (PaintPins measures it the first time) gets the swinging hair settings at once
                if (e.Swing != swingBefore) ApplyClothSettings(e, ease);
            }
            catch (Exception ex)
            {
                LogOnce("Applying cloth settings", ex);
            }
        }

        // Writes the leash in e.Target to the cloth. With ease, no particle's leash changes by more than 8 mm per call, so a
        // change of speed level or direction slides in instead of snapping particles back in one frame. Nothing is written
        // at all when the leash would change by less than half a millimetre.
        private void WriteLeash(ClothEntry e, ClothSkinningCoefficient[] co, bool ease)
        {
            int n = co.Length;
            float[] tgt = e.Target;
            bool first = e.Applied == null || e.Applied.Length != n;
            float step = 0.012f;
            bool snap = e.SnapLeash;                                    // 0.8.8: particles held at the model's position drop to 0 at once
            e.SnapLeash = false;
            bool settle = e.SettleUntil > Time.unscaledTime;            // 0.9.5: a spike fix: every particle is held at the model's position for a moment
            float biggest = 0f;
            bool more = false;
            for (int i = 0; i < n; i++)
            {
                float cur = first ? co[i].maxDistance : e.Applied[i];
                float next = settle ? 0f : tgt[i];
                if (ease && !first && !settle)
                {
                    float d = next - cur;
                    if (d > step) { next = cur + step; more = true; }
                    else if (d < -step && !(snap && next < 0.001f)) { next = cur - step; more = true; }
                }
                float change = Mathf.Abs(next - cur);
                if (change > biggest) biggest = change;
                co[i].maxDistance = next;
                // 0 = the cloth may not go behind the garment's own surface (Unity's backstop), so it cannot sink into the body
                co[i].collisionSphereDistance = 0f;
            }
            if (first || biggest > 0.0005f)
            {
                e.Sim.coefficients = co;
                if (e.Applied == null || e.Applied.Length != n) e.Applied = new float[n];
                for (int i = 0; i < n; i++) e.Applied[i] = co[i].maxDistance;
            }
            if (more || settle) e.DirDirty = true;                      // keep easing at the next apply (while settling: until the leash comes back)
        }

        // ---- ponytails (0.9.1)
        // A ponytail or braid (the name says so, config Hair/PonytailWords) is one stiff rope hanging from the head. The whole head of
        // hair is pinned exactly to the head (no leash at all); only the tail may move, with a leash that grows in a straight line from
        // nothing where the tail starts to the full reach at its end, and only along its middle column. The tail is found in the hair's
        // own rest space (the space of the model, in metres: x across the head, y up; see BuildUnpose): from the lowest point upwards in
        // 2 cm bands, as long as the hair is no wider than 10 cm. (0.8.8 and 0.9.0 measured in the cloth's own space, which is not
        // lined up with the head, and called most of the hair "tail".)
        private bool HasPonyWord(string lowName)
        {
            for (int i = 0; i < ponyWords.Length; i++)
                if (lowName.Contains(ponyWords[i])) return true;
            return false;
        }

        // Returns the weight of every particle (0 = pinned, 1 = the end of the tail), or null (and says why in info) if the hair
        // could not be measured. info also holds the widths that were seen, for the log.
        private float[] PonyTailWeights(ClothEntry e, Vector3[] v, out string info)
        {
            info = "";
            if (e.DriveBone == null && (!e.DriveTried || Time.time > e.DriveRetry))
            {
                e.DriveRetry = Time.time + 1f;
                FindDriveBone(e);
            }
            if (e.DriveBone == null || e.Rend == null)
            {
                info = "there is no head bone to measure from.";
                return null;
            }
            Matrix4x4 m = e.DriveBone.localToWorldMatrix * e.DriveBind;
            if (Mathf.Abs(m.determinant) < 1e-9f)
            {
                info = "the head bone's matrix is odd.";
                return null;
            }
            Matrix4x4 unp = m.inverse * e.Rend.transform.localToWorldMatrix;
            int n = v.Length;
            float[] ux = new float[n];
            float[] uy = new float[n];
            float minY = float.MaxValue;
            float maxY = float.MinValue;
            for (int i = 0; i < n; i++)
            {
                Vector3 p = unp.MultiplyPoint3x4(v[i]);
                if (!Finite(p))
                {
                    info = "a particle's position is not a number.";
                    return null;
                }
                ux[i] = p.x;
                uy[i] = p.y;
                minY = Mathf.Min(minY, p.y);
                maxY = Mathf.Max(maxY, p.y);
            }
            float height = maxY - minY;
            if (height < 0.08f || height > 1.5f)
            {
                info = string.Format(CultureInfo.InvariantCulture, "the hair is {0:0.00} m from top to bottom in the model's space, which is odd.", height);
                return null;
            }

            // the width of the hair across the head (3rd to 97th percentile) in bands of 2 cm, from the lowest point up
            const float band = 0.02f;
            int nb = Mathf.Min(40, (int)(height / band) + 1);
            List<float>[] cols = new List<float>[nb];
            for (int i = 0; i < n; i++)
            {
                int b = (int)((uy[i] - minY) / band);
                if (b < 0 || b >= nb) continue;
                if (cols[b] == null) cols[b] = new List<float>();
                cols[b].Add(ux[i]);
            }
            int top = 0;                        // how many bands from the bottom are narrow
            bool closed = false;                // a wide band was found above them
            StringBuilder prof = new StringBuilder();
            for (int b = 0; b < nb; b++)
            {
                float w = 0f;
                List<float> l = cols[b];
                if (l != null && l.Count >= 12)
                {
                    l.Sort();
                    w = l[(int)(0.97f * (l.Count - 1))] - l[(int)(0.03f * (l.Count - 1))];
                }
                if (b < 24 && (b & 1) == 0)
                    prof.Append(b * 2).Append(" cm: ").Append((w * 100f).ToString("0", CultureInfo.InvariantCulture)).Append(", ");
                if (closed) continue;
                if (w > 0.10f) closed = true;
                else top = b + 1;
            }
            bool found = closed && top >= 3 && top * band <= 0.6f;
            float tailTop = found ? minY + top * band : minY + 0.3f * height;

            // the middle of the tail across the head
            List<float> low = new List<float>();
            for (int i = 0; i < n; i++)
                if (uy[i] < tailTop) low.Add(ux[i]);
            if (low.Count < 20)
            {
                info = "only " + low.Count + " particles are in the tail.";
                return null;
            }
            low.Sort();
            float xMid = low[low.Count / 2];

            float[] wt = new float[n];
            float len = Mathf.Max(0.03f, tailTop - minY);
            int moving = 0;
            for (int i = 0; i < n; i++)
            {
                if (uy[i] >= tailTop) continue;
                float t = Mathf.Clamp01((tailTop - uy[i]) / len);                                 // 0 where the tail starts, 1 at its end
                float across = 1f - Smooth(0.06f, 0.10f, Mathf.Abs(ux[i] - xMid));              // 1 in the middle column, 0 beside it
                wt[i] = t * across;
                if (wt[i] > 0.02f) moving++;
            }
            info = string.Format(CultureInfo.InvariantCulture,
                "{0} {1:0} cm of the hair is the tail ({2} of {3} particles may move; the rest is held still). Width across the head, by height above the lowest point: {4}",
                found ? "the tail was found:" : "no narrow tail was found, so the lowest 30% is used:", len * 100f, moving, n, prof.ToString().TrimEnd(' ', ','));
            return wt;
        }

        // What a hair renderer is made of, once, for the log: its mesh, its materials and the other renderers on the same head.
        private readonly HashSet<string> hairInfoLogged = new HashSet<string>();

        private void HairRendererInfo(ClothEntry e)
        {
            try
            {
                SkinnedMeshRenderer r = e.Rend;
                if (r == null || !hairInfoLogged.Add(e.Name + "#" + r.GetInstanceID())) return;
                Mesh me = r.sharedMesh;
                StringBuilder sb = new StringBuilder();
                Material[] ms = r.sharedMaterials;
                for (int i = 0; ms != null && i < ms.Length && i < 4; i++)
                {
                    Material mt = ms[i];
                    if (mt == null)
                    {
                        sb.Append("[no material] ");
                        continue;
                    }
                    sb.Append('[').Append(mt.name).Append(", shader ").Append(mt.shader != null ? mt.shader.name : "none").Append(", queue ").Append(mt.renderQueue);
                    if (mt.HasProperty("_BaseColor"))
                    {
                        Color bc = mt.GetColor("_BaseColor");
                        sb.Append(string.Format(CultureInfo.InvariantCulture, ", base colour {0:0.00} {1:0.00} {2:0.00} {3:0.00}", bc.r, bc.g, bc.b, bc.a));
                    }
                    if (mt.HasProperty("_Color"))
                    {
                        Color cc = mt.GetColor("_Color");
                        sb.Append(string.Format(CultureInfo.InvariantCulture, ", colour {0:0.00} {1:0.00} {2:0.00} {3:0.00}", cc.r, cc.g, cc.b, cc.a));
                    }
                    sb.Append("] ");
                }
                Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                    "Hair: {0}: renderer {1}, mesh '{2}' (id {3}, {4} vertices, {5} sub-meshes, readable {6}), shadows {7}, layer {8}, materials: {9}",
                    e.Name, r.enabled ? "on" : "off", me != null ? me.name : "none", me != null ? me.GetInstanceID() : 0,
                    me != null ? me.vertexCount : 0, me != null ? me.subMeshCount : 0, me != null && me.isReadable,
                    r.shadowCastingMode, r.gameObject.layer, sb.ToString().TrimEnd()));
                Transform par = r.transform.parent;
                if (par != null)
                {
                    SkinnedMeshRenderer[] sib = par.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                    StringBuilder sl = new StringBuilder();
                    for (int i = 0; i < sib.Length && i < 8; i++)
                    {
                        if (sib[i] == null || sib[i] == r) continue;
                        Mesh sm = sib[i].sharedMesh;
                        sl.Append('[').Append(sib[i].gameObject.name).Append(sib[i].enabled && sib[i].gameObject.activeInHierarchy ? ", shown" : ", hidden")
                          .Append(", mesh id ").Append(sm != null ? sm.GetInstanceID() : 0).Append("] ");
                    }
                    Logger.LogInfo("Hair: " + e.Name + ": other renderers under '" + par.name + "': " + (sl.Length > 0 ? sl.ToString().TrimEnd() : "none"));
                }
            }
            catch (Exception ex)
            {
                LogOnce("Hair renderer info", ex);
            }
        }

        // 0.9.3/0.9.4: take this garment's cloth off and make it again in about 2 s (4 times at most per renderer).
        private void ScheduleRemake(ClothEntry e)
        {
            int rid = e.Rend != null ? e.Rend.GetInstanceID() : 0;
            int tried;
            remakeTries.TryGetValue(rid, out tried);
            if (rid != 0 && tried < 4)
            {
                remakeTries[rid] = tried + 1;
                e.Remake = true;
                Logger.LogInfo("Cloth: " + e.Name + ": it is taken off and made again in about 2 s (try " + (tried + 1) + " of 4).");
            }
        }

        // Works out, once per garment, how free each particle is (0 = pinned to the body, 1 = fully free).
        // Done on the garment at rest, so the result does not depend on where the cloth happens to be later.
        private void ComputeClothWeights(ClothEntry e, Vector3[] v)
        {
            Vector3[] posed = v;                // the cloth's positions as they are now (v itself may be replaced below)

            // tops: measure the garment in its own rest space rather than in the pose the skater happens to be in (see BuildUnpose)
            bool unposed = false;
            if (!e.Hair && v.Length >= 50 && BuildUnpose(e))
            {
                Vector3[] u = new Vector3[v.Length];
                float rawLo = float.MaxValue, rawHi = float.MinValue, newLo = float.MaxValue, newHi = float.MinValue;
                bool ok = true;
                for (int i = 0; i < v.Length && ok; i++)
                {
                    Vector3 p = e.Unpose.MultiplyPoint3x4(v[i]);
                    if (float.IsNaN(p.x) || float.IsNaN(p.y) || float.IsNaN(p.z) ||
                        float.IsInfinity(p.x) || float.IsInfinity(p.y) || float.IsInfinity(p.z)) { ok = false; break; }
                    u[i] = p;
                    rawLo = Mathf.Min(rawLo, v[i].y); rawHi = Mathf.Max(rawHi, v[i].y);
                }
                // pants: some of them (the chinos) are modelled lying along another axis, so the model's own "up" is found from the
                // skater's feet and hips, and the garment is turned so that +Y runs from the ankles to the waist
                if (ok && e.Legs) ok = StandLegsUp(e, u);
                for (int i = 0; i < u.Length && ok; i++)
                {
                    newLo = Mathf.Min(newLo, u[i].y); newHi = Mathf.Max(newHi, u[i].y);
                }
                float rawH = rawHi - rawLo, newH = newHi - newLo;
                bool plausible = e.Legs
                    ? (newH > 0.45f && newH < 1.6f)                                       // a pair of pants is about a metre long
                    : (rawH > 0.05f && newH > 0.05f && newH / rawH > 0.6f && newH / rawH < 1.6f);
                if (ok && plausible)
                {
                    v = u;
                    unposed = true;
                }
                else
                {
                    e.HaveUnpose = false;
                    Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                        "Cloth: {0}: the rest-space measurement looked wrong (height {1:0.00} against {2:0.00}); measuring in the current pose instead.",
                        e.Name, newH, rawH));
                    // 0.9.3: that fallback puts the back, front and hem in the wrong places. Try again in a moment instead (4 times at most).
                    // 0.9.4: not for chino pants: their legs are measured on the cloth's own positions anyway (see below), and the log showed
                    // four rebuilds in a row for nothing. They are made again only if their legs cannot be measured.
                    if (!IsChinoPants(e)) ScheduleRemake(e);
                }
            }

            Vector3 min = v[0];
            Vector3 max = v[0];
            for (int i = 1; i < v.Length; i++)
            {
                min = Vector3.Min(min, v[i]);
                max = Vector3.Max(max, v[i]);
            }
            float xc = (min.x + max.x) * 0.5f;
            float halfW = Mathf.Max(0.001f, (max.x - min.x) * 0.5f);
            if (!e.Hair && !e.Legs && v.Length >= 50)
            {
                // The garment is measured in whatever pose the skater was in when its cloth was made, and the sleeves
                // (one arm forward, the other out) pull the middle of its bounding box sideways: one half of the torso was
                // then counted as a sleeve and moved freely, the other half was not, so the shirt behaved differently
                // depending on which side the wind came from (goofy against regular and switch). The middle is now the
                // middle of the central half of the particles, which is the torso whatever the arms do, and the width is
                // measured from there.
                float[] xs = new float[v.Length];
                for (int i = 0; i < v.Length; i++) xs[i] = v[i].x;
                Array.Sort(xs);
                float mid = (xs[v.Length / 4] + xs[(v.Length * 3) / 4]) * 0.5f;
                xc = mid;
                halfW = Mathf.Max(0.05f, Mathf.Max(Mathf.Abs(min.x - mid), Mathf.Abs(max.x - mid)));
            }
            float height = Mathf.Max(0.001f, max.y - min.y);

            float zc = (min.z + max.z) * 0.5f;
            float halfD = Mathf.Max(0.001f, (max.z - min.z) * 0.5f);

            // 0.9.1: a ponytail (found by its name only): the tail is measured in the hair's rest space (see PonyTailWeights)
            float[] ponyW = null;
            string ponyInfo = "";
            if (e.Hair && e.Pony && v.Length >= 200)
            {
                try
                {
                    ponyW = PonyTailWeights(e, v, out ponyInfo);
                }
                catch (Exception ex)
                {
                    ponyW = null;
                    ponyInfo = "an error: " + ex.Message;
                    LogOnce("Measuring the ponytail", ex);
                }
            }

            // hair only: how long the hair is (0 = short, about the size of a head; 1 = 57 cm or longer)
            float longness = Mathf.Clamp01((height - 0.22f) / 0.35f);
            // the free tip is the lowest 18% (short hair) to 40% (long hair); dreadlocks swing along more of their length,
            // and a ponytail whose tail could not be measured along its lowest 30%
            float tipFrac = e.Dreads ? 0.55f : (e.Pony ? 0.30f : Mathf.Lerp(0.18f, 0.40f, longness));

            e.Light = IsLightTop(e, v.Length);
            float[] legH = null;                // chino pants only: how far up the leg each particle is (see ChinoLegHeights)
            int[] legSide = null;
            float legTh = 0.55f;                // pants: the legs are free from the hem up to this height
            string legInfo = "";
            bool chino = IsChinoPants(e);
            if (chino)
            {
                try
                {
                    if (!ChinoLegHeights(e, posed, out legH, out legSide, out legInfo)) { legH = null; legSide = null; }
                }
                catch (Exception ex)
                {
                    legH = null;
                    legSide = null;
                    legInfo = "an error: " + ex.Message;
                    LogOnce("Measuring the chino legs", ex);
                }
                if (legH == null) ScheduleRemake(e);                // 0.9.4: legs not measurable in this pose: try again in a moment
                float[] hh = legH;
                if (hh == null)
                {
                    hh = new float[v.Length];
                    for (int i = 0; i < v.Length; i++) hh[i] = (v[i].y - min.y) / height;
                }
                legTh = LegFreeLimit(hh, 0.55f, 0.55f);
            }
            e.Weights = new float[v.Length];
            e.SideN = new float[v.Length];
            e.Height = new float[v.Length];
            e.Depth = new float[v.Length];
            int free = 0;
            for (int i = 0; i < v.Length; i++)
            {
                float h = (v[i].y - min.y) / height;            // 0 at the hem, 1 at the top
                if (legH != null) h = legH[i];                  // chino pants: along their own legs, the same for both
                e.SideN[i] = (v[i].x - xc) / halfW;
                e.Height[i] = h;
                e.Depth[i] = (v[i].z - zc) / halfD;
                float loose;
                if (e.Hair)
                {
                    // only the very bottom of the hair (its tips) may move, and the higher up, the less: the part that
                    // sits on the scalp stays pinned to it. Long hair gets a longer free tip than short hair.
                    // The back/side split is applied later in PaintHair, because it depends on which way the model faces.
                    loose = Smooth(tipFrac, 0f, h);
                    if (ponyW != null) loose = ponyW[i];            // 0.9.1: a ponytail: the measured tail, nothing else moves
                }
                else if (e.Legs)
                {
                    // waist, hips and upper thighs stay pinned; the legs loosen towards the ankle
                    loose = Smooth(legTh, 0f, h);
                }
                else
                {
                    // bottom third (hem) and the outer half of the arms (sleeves, cuffs) are free
                    float side = Mathf.Abs(v[i].x - xc) / halfW;    // 0 in the middle, 1 at the cuffs
                    loose = Mathf.Max(Smooth(0.30f, 0f, h), Smooth(0.5f, 1f, side));
                }
                e.Weights[i] = loose;
                if (loose > 0f) free++;
            }

            if (e.Hair)
            {
                // longer hair moves more: about 1 cm at the tips of short hair (under ~22 cm tall) up to 4 cm for hair 57 cm
                // or longer; the rest of the hair (top, sides, back) moves a fraction of that (see PaintHair)
                e.Reach = Mathf.Lerp(0.010f, 0.04f, longness);
                if (e.Dreads) e.Reach *= 3f;
                if (e.Pony) e.Reach = 0.10f;                    // 0.9.1: 4 cm at the end of the tail at rest, up to 6.5 cm when fast
                Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                    "Hair: {0}: {1} particles, {2} tip particles, {3:0.00} m tall (y {4:0.00}..{5:0.00}, z {6:0.00}..{7:0.00}), {8}, tip reach {9:0.0} cm.",
                    e.Name, v.Length, free, height, min.y, max.y, min.z, max.z,
                    e.Dreads ? "dreads (back and sides)" : (e.Pony ? "ponytail (the tail moves)" : "regular hair"), e.Reach * 100f));
                if (e.Pony)
                    Logger.LogInfo("Hair: " + e.Name + ": ponytail: " + (ponyW != null ? ponyInfo
                        : "the tail could not be measured, " + ponyInfo + " The lowest 30% of the hair moves instead; the rest is held still."));
                HairRendererInfo(e);
                if (e.Dreads)
                {
                    // Where the dreadlocks are, in the hair's own space (x = across the head, z = front to back, 0 = the
                    // middle of the head): how many particles are in each cell and how many of them may move. If one
                    // side of the head is still while the other moves, this shows whether it was ever allowed to move.
                    float frontSign = clothFlipBack.Value ? -1f : 1f;
                    float[] xe = { -0.10f, -0.05f, 0f, 0.05f, 0.10f, 0.15f };      // cell edges across the head
                    float[] ze = { -0.05f, 0f, 0.05f };                            // and front to back
                    int[,] all = new int[ze.Length + 1, xe.Length + 1];
                    int[,] mov = new int[ze.Length + 1, xe.Length + 1];
                    int movable = 0;
                    for (int i = 0; i < v.Length; i++)
                    {
                        int cx = 0; while (cx < xe.Length && v[i].x >= xe[cx]) cx++;
                        int cz = 0; while (cz < ze.Length && v[i].z >= ze[cz]) cz++;
                        all[cz, cx]++;
                        if (e.Weights[i] * DreadGate(-e.Depth[i] * frontSign) >= 0.1f) { mov[cz, cx]++; movable++; }
                    }
                    Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                        "Hair: {0}: {1} dreadlock particles may move (x {2:0.00}..{3:0.00}). Particles that may move / all, by x (-10 -5 0 +5 +10 +15 cm) and z (back to front), +Z is the front:",
                        e.Name, movable, min.x, max.x));
                    for (int cz = 0; cz < ze.Length + 1; cz++)
                    {
                        StringBuilder row = new StringBuilder();
                        for (int cx = 0; cx < xe.Length + 1; cx++) row.Append(mov[cz, cx]).Append('/').Append(all[cz, cx]).Append("  ");
                        string zl = cz == 0 ? "z < -5 cm" : cz == ze.Length ? "z > +5 cm" : (cz == 1 ? "z -5..0  " : "z 0..+5  ");
                        Logger.LogInfo("Hair:   " + zl + ":  " + row.ToString().TrimEnd());
                    }
                }
                return;
            }

            if (!e.Legs)
            {
                if (NoCuffs(e))
                {
                    e.Cuff = null;
                    Logger.LogInfo("Cloth: " + e.Name + ": a tee has no cuffs, so no sleeve or hem is held at the wrists.");
                }
                else BuildCuffs(e, posed);
            }
            if (chino)
            {
                if (legH != null && legSide != null && legSide.Length == v.Length)
                {
                    int pl = 0, pr = 0, fl = 0, fr = 0;
                    for (int i = 0; i < legSide.Length; i++)
                    {
                        if (legSide[i] == 0) { pl++; if (e.Weights[i] > 0f) fl++; }
                        else { pr++; if (e.Weights[i] > 0f) fr++; }
                    }
                    Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                        "Cloth: {0}: chino pants measured along the legs ({1}): left leg {2} particles ({3} free), right leg {4} particles ({5} free); free up to {6:0.00} of the leg.",
                        e.Name, legInfo, pl, fl, pr, fr, legTh));
                }
                else
                {
                    Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                        "Cloth: {0}: chino pants: the legs could not be measured ({1}); the old height measure is used, free up to {2:0.00} of the height so they cannot get too loose.",
                        e.Name, legInfo, legTh));
                }
            }
            Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                "Cloth: {0}: {1} particles, {2} free. Extent x {3:0.00}..{4:0.00}, y {5:0.00}..{6:0.00}, z {7:0.00}..{8:0.00}. Middle x {9:0.00}, half width {10:0.00}.{11}",
                e.Name, v.Length, free, min.x, max.x, min.y, max.y, min.z, max.z, xc, halfW,
                unposed ? " Measured in the garment's own pose (the stance does not matter)." : ""));
        }

        // Hair: a small, even leash over the whole hair, and a bigger one at the tips.
        //  - top, sides and back: a few millimetres (about half of the tip's reach, less towards the front), so the
        //    whole head of hair moves a little but never comes away from the scalp;
        //  - the tips (the lowest part of the hair) move the most, mostly at the back, and hardly at the front, so the
        //    fringe stays on the forehead;
        //  - dreadlocks: only the tips at the back and sides move (more than other hair), blown straight back from the
        //    body (see UpdateClothWind), and kept out of the upper back and neck by the collision shapes.
        // How far depends on the hair's length (e.Reach), on the Hair movement slider and, a little, on the skater's speed.
        // Which dreadlocks may swing, by how far back they hang (+1 = at the back of the head, 0 = at the ears, -1 = in
        // front). It reaches round to the sides of the head, so dreadlocks on both sides move, not only those straight
        // behind the head (a head that is turned a little in the model's rest pose puts one side further back).
        // 0.6.5: wide open. Every dreadlock tip may swing except the ones right at the front (the hairline); the earlier,
        // narrower gate (the back half only) could leave a whole side of the head still if the model's axes or the pose
        // put the dreadlocks of one side outside it.
        private static float DreadGate(float back)
        {
            return Smooth(-1f, -0.35f, back);
        }

        // The hair leash goes to e.Target (the caller writes it, see WriteLeash).
        private void PaintHair(ClothEntry e, int n)
        {
            // the leash grows with speed: at most 1.5x for other hair, and for dreadlocks 3x when fast (about 2x rolling; 0.8.7:
            // it was 2.1x and 1.5x), so they swing visibly more the faster you go. "Dreadlock swing" scales them on top of that.
            float boost = 1f + (e.Swing ? 2.0f : 0.6f) * clothSpeedEffect * clothPaintSpeed;
            if (e.Swing) boost *= dreadSwing;
            float frontSign = clothFlipBack.Value ? -1f : 1f;
            bool haveDepth = e.Depth != null && e.Depth.Length == n;
            bool haveSide = haveDepth && e.SideN != null && e.SideN.Length == n;
            float share = (e.Dreads || e.Pony) ? 0f : 0.5f;                         // how much of the tip's reach the rest of the hair gets (0.9.1: none for a ponytail)
            // 0.8.8: swinging hair: spots that came apart before are held closer (heat), and pieces that came away are held at the model's position for a while
            float[] heatH = (e.Swing && e.Heat != null && e.Heat.Length == n) ? e.Heat : null;
            float[] shard = (e.ShardUntil != null && e.ShardUntil.Length == n) ? e.ShardUntil : null;
            float nowS = Time.unscaledTime;
            for (int i = 0; i < n; i++)
            {
                float tip = e.Weights[i];                                           // 1 at the very tip, 0 above the tip zone
                float w = share + (1f - share) * tip;
                if (haveDepth && !e.Pony)
                {
                    float back = -e.Depth[i] * frontSign;                           // +1 at the very back, -1 at the front
                    w *= e.Dreads ? DreadGate(back) : Mathf.Lerp(0.3f, 1f, Smooth(-0.6f, 0.6f, back));
                }
                // 0.8.6: dreadlocks: some may swing a little less and some a little more than others, so they do not all end up in
                // the same place. 0.8.7: the difference now changes slowly across the head (it changed from one strand to the next,
                // and strands that were tugged different distances kinked into small triangles)
                float vary = (e.Dreads && haveSide)
                    ? 0.85f + 0.3f * Mathf.PerlinNoise(e.SideN[i] * 3f + 20.3f, e.Depth[i] * 2f + 31.7f)
                    : 1f;
                float tgt = Mathf.Min(e.Swing ? 0.065f : 0.08f, w * vary * e.Reach * hairMove * boost);       // never more than 8 cm (6.5 for swinging hair)
                if (heatH != null) tgt *= 1f - 0.85f * Smooth(2f, 6f, heatH[i]);
                if (shard != null && shard[i] > nowS) tgt = 0f;
                e.Target[i] = tgt;
            }
        }

        // Decides, per particle, how far it may move away from the body. Three things set that distance:
        //  - the garment region (collar and chest pinned, hem and cuffs free) and the Cloth looseness slider,
        //  - the skater's speed: the faster, the bigger the allowed movement,
        //  - which way the surface faces: the side facing the wind (the way you are travelling) is held close to the
        //    body so the breeze cannot push it into you, while the side facing away is allowed to billow.
        private void PaintPins(ClothEntry e, bool ease)
        {
            Cloth c = e.Sim;
            ClothSkinningCoefficient[] co = c.coefficients;
            int n = co != null ? co.Length : 0;
            if (n == 0) return;
            if (e.Target == null || e.Target.Length != n) e.Target = new float[n];

            if (e.Weights == null || e.Weights.Length != n)
            {
                Vector3[] v = c.vertices;
                if (v == null || v.Length != n)
                {
                    Logger.LogWarning("Cloth: " + e.Name + ": particle and constraint counts do not match (" +
                                      (v != null ? v.Length : -1) + " vs " + n + "); leaving the cloth pinned.");
                    e.Weights = new float[n];
                }
                else
                {
                    ComputeClothWeights(e, v);
                }
            }

            if (e.Hair)
            {
                PaintHair(e, n);
                WriteLeash(e, co, ease);
                return;
            }

            float speed01 = clothPaintSpeed;
            // which way each particle faces: read once, so that every re-paint gives the same result (the normals of a
            // cloth that is moving differ a little from one moment to the next, and so did the leash)
            if (e.Normals == null || e.Normals.Length != n)
            {
                Vector3[] fresh = c.normals;
                if (fresh != null && fresh.Length == n)
                {
                    if (e.HaveUnpose)
                    {
                        // into the garment's own rest space, like the positions the weights were measured in, so "faces the
                        // front / the chest / the torso" means the same thing in every stance (see BuildUnpose)
                        for (int i = 0; i < n; i++)
                        {
                            Vector3 rn = e.Unpose.MultiplyVector(fresh[i]);
                            fresh[i] = rn.sqrMagnitude > 0.000001f ? rn.normalized : Vector3.zero;
                        }
                    }
                    e.Normals = fresh;
                }
            }
            Vector3[] nrm = e.Normals;
            Vector3 travelLocal = Vector3.zero;                                       // no direction known yet = no wind-side holding
            if (speed01 > 0.02f && e.PaintDir.sqrMagnitude > 0.01f) travelLocal = e.PaintDir;
            bool haveTravel = travelLocal.sqrMagnitude > 0.01f;

            float boost = 1f + 1.5f * clothSpeedEffect * speed01;                     // up to 2.5x the leash at full speed
            float moving = Mathf.Clamp01(speed01 * 4f);                               // 0 at rest, 1 from about 2 m/s
            float protect = Mathf.Clamp01(0.85f * clothProtect) * moving;
            float billow = 0.4f * clothSpeedEffect * speed01;
            float sleeveHold = Mathf.Clamp01(0.8f * clothSleeveClear);
            // the back of a top: the lower back moves almost like the hem and the movement fades out smoothly up the back
            // to nothing at the shoulders, so the whole garment moves as one. It is worked out from where each particle
            // sits on the garment at rest (height and depth), not from its normal, and it has no edges: a separate patch
            // in the middle of the back, with pinned cloth all round, is what spiked.
            // 0.6.6: shirts and long sleeves (light, about 1000 particles) moved hardly at all next to hoodies, so their back
            // may move twice as much (the hoodie keeps its 0.4 and 3 cm), and they also get a push along the back of the
            // torso (see UpdateClothWind), which gives the lower back something to billow against
            float backMove = (e.Light ? 0.65f : 0.4f) * moving;
            float backCap = e.Light ? 0.04f : 0.03f;
            float frontSign = clothFlipBack.Value ? -1f : 1f;                         // the model's front is +Z unless flipped
            bool backOn = backMove > 0f && !e.Legs && e.Depth != null && e.Depth.Length == n &&
                          e.Height != null && e.SideN != null;
            // with hem collision on, the bottom edge of a top (and the cuffs, which hang just as low) may be pushed up to
            // 1.2 cm out of the waist, the pants and the wrists. It was 2.5 cm, then 3.5 cm; the shapes themselves do most of the
            // work, and a big margin made the hem and cuffs flare. (The slider can still raise or remove it.)
            float floor = (e.CollGen != 0 && e.Height != null && !e.Legs) ? 0.012f * collidePush : 0f;
            float[] heat = (e.Heat != null && e.Heat.Length == n) ? e.Heat : null;

            for (int i = 0; i < n; i++)
            {
                float w = e.Weights[i];
                float scale = boost;
                if (nrm != null && nrm[i].sqrMagnitude > 0.25f)
                {
                    Vector3 nn = nrm[i];
                    if (haveTravel)
                    {
                        float d = Vector3.Dot(nn, travelLocal);                      // +1 = faces straight into the wind
                        if (d > 0f) scale *= 1f - protect * Mathf.Min(1f, d * 1.5f);
                        else scale *= 1f + billow * Mathf.Min(1f, -d);
                    }

                    if (!e.Legs && e.SideN != null)
                    {
                        float side = e.SideN[i];

                        // sleeves: the side that faces the torso is held off it (this is where fitted long sleeves clipped)
                        float sleeve = Smooth(0.5f, 1f, Mathf.Abs(side));
                        float inner = side > 0f ? -nn.x : nn.x;                       // + = faces the torso
                        if (inner > 0f) scale *= 1f - sleeveHold * sleeve * Mathf.Min(1f, inner * 1.5f);

                        float nz = nn.z * frontSign;                                  // + = faces the front of the body
                        // the chest side is held close while moving
                        if (nz > 0f) scale *= 1f - 0.6f * moving * Mathf.Min(1f, nz * 1.5f);
                    }
                }
                float leash = w * clothLoose * scale;
                if (e.Legs) leash *= pantsMove;                                           // the Pants motion slider
                if (floor > 0f) leash = Mathf.Max(leash, floor * Smooth(0.35f, 0.15f, e.Height[i]));

                if (backOn)
                {
                    float bz = -e.Depth[i] * frontSign;                                    // +1 at the very back, -1 at the front
                    // 1 over the torso, 0 on the sleeves. Shirts and long sleeves: the mask reaches further out, so the whole
                    // back moves, right to the sides (the hoodie keeps its narrower one)
                    float torso = e.Light ? Smooth(0.82f, 0.55f, Mathf.Abs(e.SideN[i])) : Smooth(0.65f, 0.4f, Mathf.Abs(e.SideN[i]));
                    float g = Smooth(0.9f, 0.15f, e.Height[i]) * Smooth(0.15f, 0.5f, bz) * torso;
                    // a shirt's back does not move as one block: a smooth pattern across it (a bit more here, a bit less
                    // there, no sharp edges) lets the wandering wind (see UpdateClothWind) raise ripples
                    float wave = e.Light ? 0.55f + 0.9f * Mathf.PerlinNoise(e.SideN[i] * 2.2f + 5.3f, e.Height[i] * 3.4f + 9.7f) : 1f;
                    if (g > 0f) leash = Mathf.Max(leash, Mathf.Min(backCap, backMove * g * wave * clothLoose * boost));
                }

                // the cuffs: held exactly where the model puts them, whatever else asked for (wind, push-out, back) - see BuildCuffs
                // (0.8.7: from 0.9 up the hold is complete, a leash of exactly 0)
                if (e.Cuff != null && e.Cuff.Length == n) leash *= 1f - Mathf.Clamp01(e.Cuff[i] * 1.12f);
                // a spot that has stuck out again and again is held closer to the body (see LearnSpikes)
                if (heat != null) leash *= 1f - 0.85f * Smooth(2f, 6f, heat[i]);

                e.Target[i] = Mathf.Min(0.08f, leash);                                      // never more than 8 cm
            }
            LimitLeashSteps(e, n);
            WriteLeash(e, co, ease);
        }

        private void LogOnce(string where, Exception e)
        {
            string key = where + ":" + e.GetType().Name + ":" + e.Message;
            if (loggedErrors.Add(key)) Logger.LogError(where + " failed: " + e);
        }

        // ---------------------------------------------------------------- styles / font
        // letters and digits only, lower case: "Bebas Neue", "BebasNeue-Regular" and "bebas_neue" all become something that starts with "bebasneue"
        private static string FontKey(string s)
        {
            var sb = new StringBuilder();
            foreach (char c in s) if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
            return sb.ToString();
        }

        private static string FindInstalled(string[] installed, string want, bool looseMatch)
        {
            string key = FontKey(want);
            if (key.Length == 0) return null;
            foreach (string have in installed)
                if (FontKey(have) == key) return have;
            foreach (string have in installed)
                if (FontKey(have).StartsWith(key, StringComparison.Ordinal)) return have;
            if (looseMatch && key.Length >= 5)
                foreach (string have in installed)
                    if (FontKey(have).IndexOf(key, StringComparison.Ordinal) >= 0) return have;
            return null;
        }

        // Only used when Appearance/UseBuiltInFont is off (or the built-in font could not be made): a font installed on the computer.
        private Font PickFont()
        {
            string pref = preferredFont.Value.Trim();
            bool haveList = !string.IsNullOrEmpty(fontNames.Value.Trim());
            if (pref.Length == 0 && !haveList)
            {
                Logger.LogInfo("PreferredFont and FontNames are empty; using the default menu font.");
                return null;
            }
            Logger.LogInfo("Looking for a menu font...");
            string[] installed = new string[0];
            try
            {
                installed = Font.GetOSInstalledFontNames();
                try { File.WriteAllLines(Path.Combine(Paths.ConfigPath, "skaterxl-statsmenu-fonts.txt"), installed); }
                catch (Exception) { }
            }
            catch (Exception e)
            {
                Logger.LogWarning("Font lookup failed: " + e.Message);
            }

            try
            {
                if (pref.Length > 0)
                {
                    string hit = FindInstalled(installed, pref, true);
                    if (hit != null)
                    {
                        Logger.LogInfo("Menu font: " + hit + " (installed; PreferredFont).");
                        return Font.CreateDynamicFontFromOSFont(hit, 40);
                    }
                    Logger.LogInfo("Menu font: '" + pref + "' is not among the " + installed.Length + " fonts the game can see.");
                }

                // the char[] overload on purpose: Split(char) does not exist in the game's older Mono runtime
                foreach (string raw in fontNames.Value.Split(new char[] { ',' }))
                {
                    string want = raw.Trim();
                    if (want.Length == 0) continue;
                    string hit = FindInstalled(installed, want, false);
                    if (hit != null)
                    {
                        Logger.LogInfo("Menu font: " + hit + " (installed; FontNames).");
                        return Font.CreateDynamicFontFromOSFont(hit, 40);
                    }
                }
                Logger.LogInfo("None of the preferred menu fonts is installed; using the default font.");
            }
            catch (Exception e)
            {
                Logger.LogWarning("Font lookup failed: " + e.Message);
            }
            return null;
        }

        // 0.9.8: the text style and size that go with the font (the built-in Bebas Neue is drawn by Txt and only takes the size from the styles)
        private void ApplyFontLook()
        {
            if (bfOn)
            {
                fsMain = FontStyle.Normal;
                fsNote = FontStyle.Normal;
                fontScale = 1.12f;
                Logger.LogInfo("Menu look: the built-in Bebas Neue, size x1.12.");
                return;
            }
            string v = fontStyleCfg.Value.Trim().ToLowerInvariant();
            if (v == "normal") fsMain = FontStyle.Normal;
            else if (v == "bold") fsMain = FontStyle.Bold;
            else if (v == "italic") fsMain = FontStyle.Italic;
            else if (v == "bolditalic") fsMain = FontStyle.BoldAndItalic;
            else fsMain = FontStyle.BoldAndItalic;
            fsNote = (fsMain == FontStyle.Italic || fsMain == FontStyle.BoldAndItalic) ? FontStyle.Italic : FontStyle.Normal;
            fontScale = 1f;
            Logger.LogInfo("Menu look: style " + fsMain + (uiFont != null ? "" : " (the game's default font)") + ".");
        }

        private static Texture2D MakeTex(Color c)
        {
            var t = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            t.SetPixel(0, 0, c);
            t.Apply();
            t.hideFlags = HideFlags.HideAndDontSave;
            return t;
        }

        private GUIStyle MakeStyle(int size, FontStyle fs, Color c, TextAnchor anchor, bool wrap)
        {
            var st = new GUIStyle();
            st.font = uiFont;
            st.fontSize = Mathf.RoundToInt(size * fontScale);
            st.fontStyle = fs == FontStyle.BoldAndItalic ? fsMain : (fs == FontStyle.Italic ? fsNote : fs);
            st.alignment = anchor;
            st.wordWrap = wrap;
            st.clipping = TextClipping.Clip;
            st.normal.textColor = c;
            st.hover.textColor = c;
            st.active.textColor = c;
            st.focused.textColor = c;
            return st;
        }

        private void EnsureStyles()
        {
            if (stylesReady) return;

            // the font lookup is optional: if it fails for any reason, carry on with the default font
            if (!fontTried)
            {
                fontTried = true;
                if (embeddedFontCfg.Value)
                {
                    try { bfOn = BuildBitmapFont(); }
                    catch (Exception ex) { LogOnce("Built-in font", ex); bfOn = false; }
                }
                if (!bfOn)
                {
                    try { uiFont = PickFont(); }
                    catch (Exception ex) { LogOnce("Font lookup", ex); uiFont = null; }
                }
                ApplyFontLook();
            }

            if (texPaper == null) texPaper = MakeTex(new Color(0.96f, 0.95f, 0.93f, 0.97f));
            if (texBlue == null) texBlue = MakeTex(Blue);
            if (texTrack == null) texTrack = MakeTex(new Color(0.78f, 0.78f, 0.80f, 1f));
            if (texShadow == null) texShadow = MakeTex(new Color(0f, 0f, 0f, 0.22f));
            if (texRule == null) texRule = MakeTex(new Color(0.09f, 0.09f, 0.11f, 0.20f));
            if (texInk == null) texInk = MakeTex(Ink);
            if (texField == null) texField = MakeTex(new Color(1f, 1f, 1f, 0.92f));
            if (texBlueDark == null) texBlueDark = MakeTex(new Color(0.08f, 0.33f, 0.80f, 1f));      // 0.9.10: a button under the mouse (the X when pressed)

            stTitle = MakeStyle(38, FontStyle.BoldAndItalic, Ink, TextAnchor.MiddleLeft, false);
            stRow = MakeStyle(32, FontStyle.BoldAndItalic, Ink, TextAnchor.MiddleLeft, false);
            stLabel = MakeStyle(24, FontStyle.BoldAndItalic, Ink, TextAnchor.MiddleLeft, false);
            stValue = MakeStyle(22, FontStyle.BoldAndItalic, Blue, TextAnchor.MiddleRight, false);
            stHeader = MakeStyle(20, FontStyle.BoldAndItalic, Grey, TextAnchor.MiddleLeft, false);
            stNote = MakeStyle(20, FontStyle.Italic, Grey, TextAnchor.UpperLeft, true);
            // 0.7.0: smaller copies for long names; the largest one that fits is used (slider names and list rows were cut off)
            labelSteps = new GUIStyle[]
            {
                stLabel,
                MakeStyle(21, FontStyle.BoldAndItalic, Ink, TextAnchor.MiddleLeft, false),
                MakeStyle(18, FontStyle.BoldAndItalic, Ink, TextAnchor.MiddleLeft, false),
                MakeStyle(16, FontStyle.BoldAndItalic, Ink, TextAnchor.MiddleLeft, false)
            };
            rowSteps = new GUIStyle[]
            {
                stRow,
                MakeStyle(28, FontStyle.BoldAndItalic, Ink, TextAnchor.MiddleLeft, false),
                MakeStyle(24, FontStyle.BoldAndItalic, Ink, TextAnchor.MiddleLeft, false),
                MakeStyle(20, FontStyle.BoldAndItalic, Ink, TextAnchor.MiddleLeft, false)
            };
            titleSteps = new GUIStyle[]
            {
                stTitle,
                MakeStyle(32, FontStyle.BoldAndItalic, Ink, TextAnchor.MiddleLeft, false),
                MakeStyle(27, FontStyle.BoldAndItalic, Ink, TextAnchor.MiddleLeft, false),
                MakeStyle(23, FontStyle.BoldAndItalic, Ink, TextAnchor.MiddleLeft, false)
            };
            stX = MakeStyle(46, FontStyle.BoldAndItalic, Blue, TextAnchor.MiddleCenter, false);
            stX.hover.textColor = new Color(0.45f, 0.70f, 1f, 1f);
            stX.active.textColor = new Color(0.08f, 0.33f, 0.80f, 1f);
            stField = MakeStyle(24, FontStyle.BoldAndItalic, Ink, TextAnchor.MiddleLeft, false);
            stBtn = MakeStyle(26, FontStyle.BoldAndItalic, Color.white, TextAnchor.MiddleCenter, false);

            stylesReady = true;
            Logger.LogInfo("Menu styles ready.");
        }

        // ---------------------------------------------------------------- 0.9.8: the built-in font (Bebas Neue)
        // Bebas Neue v2.000 (2018) by Ryoichi Tsunekawa, Dharma Type. Copyright 2019 The Bebas Neue Project Authors
        // (https://github.com/dharmatype/Bebas-Neue). Licensed under the SIL Open Font License, Version 1.1 (http://scripts.sil.org/OFL); the
        // licence text is in the README that comes with this mod. The letters are a bitmap
        // atlas (alpha only, 56 px per em, PackBits-compressed, base64) made from the font file by scripts/make_bebas_atlas.py, so nothing has
        // to be installed on the computer. Every letter is drawn as a textured rectangle (see Txt). The font has capitals only, so lower case is
        // drawn as capitals. Glyph table: code,x,y,width,height,left,top,advance (pixels in the atlas; the advance in 1/1000 em).
        private const int BfEm = 56;
        private const int BfW = 512;
        private const int BfH = 248;
        private const string BfGlyphData = "32,0,0,0,0,0,0,160;33,217,202,12,40,0,40,210;34,195,202,19,40,0,40,336;35,57,159,23,40,0,40,412;36,236,63,23,46,0,42,400;37,428,63,33,41,0,40,589;38,464,63,24,41,0,40,417;39,232,202,11,40,0,40,188;40,262,63,16,45,0,42,276;41,281,63,16,45,0,42,276;42,408,115,24,40,0,40,422;43,274,202,23,30,0,30,400;44,436,202,11,13,0,6,188;45,418,202,15,23,0,23,270;46,470,202,11,6,0,6,188;47,395,159,22,40,0,40,389;48,3,115,23,41,0,40,400;49,83,159,23,40,0,40,400;50,109,159,23,40,0,40,400;51,29,115,23,41,0,40,400;52,135,159,23,40,0,40,400;53,55,115,23,41,0,40,400;54,81,115,23,41,0,40,400;55,161,159,23,40,0,40,400;56,107,115,23,41,0,40,400;57,133,115,23,41,0,40,400;58,352,202,11,28,0,28,188;59,260,202,11,35,0,28,188;60,300,202,23,30,0,30,400;61,366,202,23,27,0,27,400;62,326,202,23,30,0,30,400;63,53,202,21,40,0,40,363;64,194,63,39,46,0,42,696;65,187,159,23,40,0,40,401;66,213,159,23,40,0,40,404;67,211,115,22,41,0,40,383;68,239,159,23,40,0,40,406;69,77,202,21,40,0,40,363;70,149,202,20,40,0,40,344;71,236,115,22,41,0,40,391;72,435,115,24,40,0,40,420;73,246,202,11,40,0,40,192;74,285,115,15,41,0,40,265;75,462,115,24,40,0,40,414;76,172,202,20,40,0,40,344;77,374,115,31,40,0,40,538;78,3,159,24,40,0,40,427;79,159,115,23,41,0,40,400;80,420,159,22,40,0,40,386;81,376,63,23,44,0,40,400;82,265,159,23,40,0,40,403;83,261,115,21,41,0,40,372;84,101,202,21,40,0,40,364;85,185,115,23,41,0,40,402;86,445,159,22,40,0,40,382;87,339,115,32,40,0,40,557;88,291,159,23,40,0,40,406;89,470,159,22,40,0,40,394;90,125,202,21,40,0,40,362;91,300,63,16,45,0,42,276;92,3,202,22,40,0,40,389;93,319,63,16,45,0,42,276;94,317,159,23,40,0,40,400;95,450,202,17,6,0,0,300;96,242,3,28,49,0,49,500;123,338,63,16,45,0,42,276;124,3,3,28,57,0,45,500;125,357,63,16,45,0,42,276;126,392,202,23,24,0,24,400;192,300,3,23,49,0,49,401;193,326,3,23,49,0,49,401;194,352,3,23,49,0,49,401;195,378,3,23,49,0,49,401;196,126,63,23,48,0,48,401;197,34,3,23,52,0,52,401;198,303,115,33,40,0,40,580;199,456,3,22,49,0,40,383;200,3,63,21,49,0,49,363;201,27,63,21,49,0,49,363;202,51,63,21,49,0,49,363;203,152,63,21,48,0,48,363;204,94,63,13,49,-2,49,192;205,110,63,13,49,0,49,192;206,75,63,16,49,-3,49,192;207,176,63,15,48,-2,48,192;208,30,159,24,40,0,40,423;209,273,3,24,49,0,49,427;210,60,3,23,50,0,49,400;211,86,3,23,50,0,49,400;212,112,3,23,50,0,49,400;213,138,3,23,50,0,49,400;214,404,3,23,49,0,48,400;216,402,63,23,43,0,41,400;217,164,3,23,50,0,49,402;218,190,3,23,50,0,49,402;219,216,3,23,50,0,49,402;220,430,3,23,49,0,48,402;221,481,3,22,49,0,49,394;222,28,202,22,40,0,40,386;223,343,159,23,40,0,40,407;176,369,159,23,40,0,40,400";
        private const string BfKernData = "34,65,-53;34,74,-73;34,84,10;34,86,10;34,87,10;34,89,10;34,192,-53;34,193,-53;34,194,-53;34,195,-53;34,196,-53;34,197,-53;34,198,-93;34,221,10;38,84,-10;38,89,-13;38,221,-13;39,65,-53;39,74,-73;39,84,10;39,86,10;39,87,10;39,89,10;39,192,-53;39,193,-53;39,194,-53;39,195,-53;39,196,-53;39,197,-53;39,198,-93;39,221,10;40,65,10;40,74,10;40,84,15;40,86,10;40,87,10;40,89,10;40,192,10;40,193,10;40,194,10;40,195,10;40,196,10;40,197,10;40,198,10;40,221,10;42,65,-45;42,74,-60;42,84,10;42,88,-20;42,89,-10;42,192,-45;42,193,-45;42,194,-45;42,195,-45;42,196,-45;42,197,-45;42,198,-85;42,221,-10;44,65,10;44,84,-73;44,86,-53;44,87,-25;44,89,-93;44,90,10;44,192,10;44,193,10;44,194,10;44,195,10;44,196,10;44,197,10;44,198,10;44,221,-93;45,65,-20;45,74,-63;45,84,-73;45,86,-20;45,87,-8;45,88,-35;45,89,-50;45,90,-15;45,192,-20;45,193,-20;45,194,-20;45,195,-20;45,196,-20;45,197,-20;45,198,-45;45,221,-50;46,65,10;46,84,-73;46,86,-53;46,87,-25;46,89,-93;46,90,10;46,192,10;46,193,10;46,194,10;46,195,10;46,196,10;46,197,10;46,198,10;46,221,-93;47,47,-140;47,65,-25;47,74,-45;47,84,10;47,86,10;47,87,10;47,192,-25;47,193,-25;47,194,-25;47,195,-25;47,196,-25;47,197,-25;47,198,-55;58,65,10;58,84,-35;58,86,-25;58,89,-40;58,90,10;58,192,10;58,193,10;58,194,10;58,195,10;58,196,10;58,197,10;58,198,10;58,221,-40;59,65,10;59,84,-35;59,86,-25;59,89,-40;59,90,10;59,192,10;59,193,10;59,194,10;59,195,10;59,196,10;59,197,10;59,198,10;59,221,-40;64,65,-15;64,74,-10;64,88,-20;64,89,-15;64,192,-15;64,193,-15;64,194,-15;64,195,-15;64,196,-15;64,197,-15;64,198,-40;64,221,-15;65,34,-53;65,39,-53;65,41,10;65,42,-45;65,44,10;65,45,-20;65,46,10;65,47,10;65,58,10;65,59,10;65,63,-30;65,84,-46;65,86,-28;65,87,-14;65,89,-46;65,93,10;65,125,10;65,221,-46;66,89,-16;66,221,-16;67,89,-9;67,221,-9;68,88,-16;68,89,-18;68,198,-10;68,221,-18;69,41,10;69,93,10;69,125,10;70,34,10;70,39,10;70,41,15;70,42,10;70,44,-73;70,46,-73;70,47,-30;70,65,-32;70,74,-51;70,84,10;70,93,15;70,125,15;70,192,-32;70,193,-32;70,194,-32;70,195,-32;70,196,-32;70,197,-32;70,198,-70;71,88,-13;71,89,-15;71,221,-15;74,47,-10;74,198,-14;75,42,-20;75,45,-35;75,63,-10;75,64,-8;75,67,-16;75,71,-16;75,79,-16;75,81,-16;75,199,-16;75,210,-16;75,211,-16;75,212,-16;75,213,-16;75,214,-16;75,216,-16;76,34,-73;76,38,10;76,39,-73;76,41,15;76,42,-100;76,44,10;76,45,-73;76,46,10;76,47,10;76,58,10;76,59,10;76,63,-45;76,74,10;76,84,-78;76,86,-46;76,87,-17;76,89,-88;76,93,15;76,125,15;76,221,-88;79,88,-16;79,89,-18;79,198,-10;79,221,-18;80,42,10;80,44,-93;80,46,-93;80,47,-65;80,63,10;80,65,-35;80,74,-57;80,88,-12;80,192,-35;80,193,-35;80,194,-35;80,195,-35;80,196,-35;80,197,-35;80,198,-72;81,88,-16;81,89,-18;81,198,-10;81,221,-18;82,47,10;82,89,-16;82,221,-16;84,34,10;84,39,10;84,41,15;84,42,10;84,44,-73;84,45,-73;84,46,-73;84,47,-45;84,58,-35;84,59,-35;84,64,-25;84,65,-46;84,74,-51;84,84,10;84,93,15;84,125,15;84,192,-46;84,193,-46;84,194,-46;84,195,-46;84,196,-46;84,197,-46;84,198,-73;85,47,-10;85,198,-15;86,34,10;86,39,10;86,41,10;86,44,-53;86,45,-20;86,46,-53;86,47,-25;86,58,-15;86,59,-15;86,64,-10;86,65,-28;86,74,-48;86,93,10;86,125,10;86,192,-28;86,193,-28;86,194,-28;86,195,-28;86,196,-28;86,197,-28;86,198,-54;87,34,10;87,39,10;87,41,10;87,44,-25;87,45,-8;87,46,-25;87,65,-14;87,74,-21;87,93,10;87,125,10;87,192,-14;87,193,-14;87,194,-14;87,195,-14;87,196,-14;87,197,-14;87,198,-34;88,42,-20;88,45,-35;88,47,10;88,63,-10;88,64,-8;88,67,-16;88,71,-16;88,79,-16;88,81,-16;88,199,-16;88,210,-16;88,211,-16;88,212,-16;88,213,-16;88,214,-16;88,216,-16;89,34,10;89,38,-20;89,39,10;89,41,10;89,42,-10;89,44,-93;89,45,-50;89,46,-93;89,47,-55;89,58,-40;89,59,-40;89,63,-10;89,64,-40;89,65,-46;89,67,-18;89,71,-18;89,74,-58;89,79,-18;89,81,-18;89,83,-16;89,93,10;89,125,10;89,192,-46;89,193,-46;89,194,-46;89,195,-46;89,196,-46;89,197,-46;89,198,-78;89,199,-18;89,210,-18;89,211,-18;89,212,-18;89,213,-18;89,214,-18;89,216,-18;90,44,10;90,45,-15;90,46,10;90,58,10;90,59,10;91,65,10;91,74,10;91,84,15;91,86,10;91,87,10;91,89,10;91,192,10;91,193,10;91,194,10;91,195,10;91,196,10;91,197,10;91,198,10;91,221,10;123,65,10;123,74,10;123,84,15;123,86,10;123,87,10;123,89,10;123,192,10;123,193,10;123,194,10;123,195,10;123,196,10;123,197,10;123,198,10;123,221,10;192,34,-53;192,39,-53;192,41,10;192,42,-45;192,44,10;192,45,-20;192,46,10;192,47,10;192,58,10;192,59,10;192,63,-30;192,84,-46;192,86,-28;192,87,-14;192,89,-46;192,93,10;192,125,10;192,221,-46;193,34,-53;193,39,-53;193,41,10;193,42,-45;193,44,10;193,45,-20;193,46,10;193,47,10;193,58,10;193,59,10;193,63,-30;193,84,-46;193,86,-28;193,87,-14;193,89,-46;193,93,10;193,125,10;193,221,-46;194,34,-53;194,39,-53;194,41,10;194,42,-45;194,44,10;194,45,-20;194,46,10;194,47,10;194,58,10;194,59,10;194,63,-30;194,84,-46;194,86,-28;194,87,-14;194,89,-46;194,93,10;194,125,10;194,221,-46;195,34,-53;195,39,-53;195,41,10;195,42,-45;195,44,10;195,45,-20;195,46,10;195,47,10;195,58,10;195,59,10;195,63,-30;195,84,-46;195,86,-28;195,87,-14;195,89,-46;195,93,10;195,125,10;195,221,-46;196,34,-53;196,39,-53;196,41,10;196,42,-45;196,44,10;196,45,-20;196,46,10;196,47,10;196,58,10;196,59,10;196,63,-30;196,84,-46;196,86,-28;196,87,-14;196,89,-46;196,93,10;196,125,10;196,221,-46;197,34,-53;197,39,-53;197,41,10;197,42,-45;197,44,10;197,45,-20;197,46,10;197,47,10;197,58,10;197,59,10;197,63,-30;197,84,-46;197,86,-28;197,87,-14;197,89,-46;197,93,10;197,125,10;197,221,-46;198,41,10;198,93,10;198,125,10;199,89,-9;199,221,-9;200,41,10;200,93,10;200,125,10;201,41,10;201,93,10;201,125,10;202,41,10;202,93,10;202,125,10;203,41,10;203,93,10;203,125,10;208,88,-16;208,89,-18;208,198,-10;208,221,-18;210,88,-16;210,89,-18;210,198,-10;210,221,-18;211,88,-16;211,89,-18;211,198,-10;211,221,-18;212,88,-16;212,89,-18;212,198,-10;212,221,-18;213,88,-16;213,89,-18;213,198,-10;213,221,-18;214,88,-16;214,89,-18;214,198,-10;214,221,-18;216,88,-16;216,89,-18;216,198,-10;216,221,-18;217,47,-10;217,198,-15;218,47,-10;218,198,-15;219,47,-10;219,198,-15;220,47,-10;220,198,-15;221,34,10;221,38,-20;221,39,10;221,41,10;221,42,-10;221,44,-93;221,45,-50;221,46,-93;221,47,-55;221,58,-40;221,59,-40;221,63,-10;221,64,-40;221,65,-46;221,67,-18;221,71,-18;221,74,-58;221,79,-18;221,81,-18;221,83,-16;221,93,10;221,125,10;221,192,-46;221,193,-46;221,194,-46;221,195,-46;221,196,-46;221,197,-46;221,198,-78;221,199,-18;221,210,-18;221,211,-18;221,212,-18;221,213,-18;221,214,-18;221,216,-18;222,34,-10;222,39,-10;222,41,-20;222,44,-63;222,45,8;222,46,-63;222,47,-35;222,65,-21;222,74,-52;222,84,-28;222,86,-8;222,88,-41;222,89,-35;222,90,-38;222,93,-20;222,125,-20;222,192,-21;222,193,-21;222,194,-21;222,195,-21;222,196,-21;222,197,-21;222,198,-50;222,221,-35";
        private static readonly string[] BfAtlasData =
        {
            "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",
            "ggAAf4L/AHGEAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/gv8AcaMAALSE/wC2ggAA3oH/AJ6IAABjhf8A1o0AAGOF/wDWjQAAY4X/ANaNAABjhf8A1okA",
            "AQnkjP8AU4UAAO2C/wA7ggAAf4L/AHGDAAAZg/8AEIIAAMaC/wAMggAAmoL/ANeDAAA5gv8AqpUAAIWB/wCFkQAAEIX/AIOJAAEJ5Iz/AFOFAAEJ5Iz/AFOF",
            "AAEJ5Iz/AFOFAAEJ5Iz/AFOFAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/gv8AcYQAAO2C/wA7ggAAf4L/AHGjAAC0hP8B8gWBAADegf8AnogAAIyF/wH6",
            "BYwAAIyF/wH6BYwAAIyF/wH6BYwAAIyF/wH6BYgAAGOE/wLq3vyD/wDIhQAA7YL/ADuCAAB/gv8AcYMAABmD/wAQggAAxoL/AAyCAABGg/8AI4IAAIOC/wBW",
            "lQAAhYH/AIWRAAA5hf8ArYkAAGOE/wLq3vyD/wDIhQAAY4T/Aure/IP/AMiFAABjhP8C6t78g/8AyIUAAGOE/wLq3vyD/wDIhQAA7YL/ADuCAAB/gv8AcYQA",
            "AO2C/wA7ggAAf4L/AHGEAADtgv8AO4IAAH+C/wBxowAAtIX/ADmBAADegf8AnogAALaG/wAqjAAAtob/ACqMAAC2hv8AKowAALaG/wAqiAAAtoL/Be5EAAAX",
            "toP/AByEAADtgv8AO4IAAH+C/wBxgwAAGYP/ABCCAAADggSDAAEF7IL/AG2CAADOgf8B9QuVAACFgf8AhZEAAGOF/wDWiQAAtoL/Be5EAAAXtoP/AByEAAC2",
            "gv8F7kQAABe2g/8AHIQAALaC/wXuRAAAF7aD/wAchAAAtoL/Be5EAAAXtoP/AByEAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/gv8AcYQAAO2C/wA7ggAA",
            "f4L/AHGjAAC0hf8AeoEAAN6B/wCeiAAA34b/AFSMAADfhv8AVIwAAN+G/wBUjAAA34b/AFSIAADugv8AaoEAARH0gv8AVIQAAO2C/wA7ggAAf4L/AHGDAAAZ",
            "g/8AEI8AAJyC/wC4gQABGv6B/wCslgAAhYH/AIWRAACMhf8B+gWIAADugv8AaoEAARH0gv8AVIQAAO6C/wBqgQABEfSC/wBUhAAA7oL/AGqBAAER9IL/AFSE",
            "AADugv8AaoEAARH0gv8AVIQAAO2C/wA7ggAAf4L/AHGEAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/gv8AcaMAALSF/wC7gQAA3oH/AJ6HAAEL/oD/Afb6",
            "gf8AfYsAAQv+gP8B9vqB/wB9iwABC/6A/wH2+oH/AH2LAAEL/oD/Afb6gf8AfYcAABGD/wAeggAAuIL/AHeEAADtgv8AO4IAAH+C/wBxgwAAGYP/ABCPAABI",
            "gv8B9wuAAABjgv8AWJYAAIWB/wCFkQAAtob/ACqHAAARg/8AHoIAALiC/wB3gwAAEYP/AB6CAAC4gv8Ad4MAABGD/wAeggAAuIL/AHeDAAARg/8AHoIAALiC",
            "/wB3hAAA7YL/ADuCAAB/gv8AcYQAAO2C/wA7ggAAf4L/AHGEAADtgv8AO4IAAH+C/wBxowAAtIX/AfYHgAAA3oH/AJ6HAAAzgf8BzdiB/wCniwAAM4H/Ac3Y",
            "gf8Ap4sAADOB/wHN2IH/AKeLAAAzgf8BzdiB/wCnhwAAIoP/AAaCAACfgv8Ah4QAAO2C/wA7ggAAf4L/AHGDAAAZg/8AEI8AAQXtgv8AToAAAK6B/wH2DJYA",
            "AIWB/wCFkQAA34b/AFSHAAAig/8ABoIAAJ+C/wCHgwAAIoP/AAaCAACfgv8Ah4MAACKD/wAGggAAn4L/AIeDAAAig/8ABoIAAJ+C/wCHhAAA7YL/ADuCAAB/",
            "gv8AcYQAAO2C/wA7ggAAf4L/AHGEAADtgv8AO4IAAH+C/wBxowAAtIb/AD+AAADegf8AnocAAF2B/wGptIH/ANCLAABdgf8BqbSB/wDQiwAAXYH/Aam0gf8A",
            "0IsAAF2B/wGptIH/ANCHAAAng/8AAoIAAJyC/wCNhAAA7YL/ADuCAAB/gv8AcYMAABmD/wAQkAAAnoL/BJgAAAbygf8ArpcAAIWB/wCFkAABC/6A/wH2+oH/",
            "AH2HAAAng/8AAoIAAJyC/wCNgwAAJ4P/AAKCAACcgv8AjYMAACeD/wACggAAnIL/AI2DAAAng/8AAoIAAJyC/wCNhAAA7YL/ADuCAAB/gv8AcYQAAO2C/wA7",
            "ggAAf4L/AHGEAADtgv8AO4IAAH+C/wBxowAAtIb/AICAAADegf8AnocAAIaB/wGGkIH/AfcDigAAhoH/AYaQgf8B9wOKAACGgf8BhpCB/wH3A4oAAIaB/wGG",
            "kIH/AfcDhgAAJ4P/AAKCAACcgv8AjYQAAO2C/wA7ggAAf4L/AHGDAAAZg/8AEJAAAEqC/wPiAQBEgv8AWpcAAIWB/wCFkAAAM4H/Ac3Ygf8Ap4cAACeD/wAC",
            "ggAAnIL/AI2DAAAng/8AAoIAAJyC/wCNgwAAJ4P/AAKCAACcgv8AjYMAACeD/wACggAAnIL/AI2EAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/gv8AcYQA",
            "AO2C/wA7ggAAf4L/AHGjAAC0gf8B4/6A/wDBgAAA3oH/AJ6HAACwgf8BY2yC/wAkigAAsIH/AWNsgv8AJIoAALCB/wFjbIL/ACSKAACwgf8BY2yC/wAkhgAA",
            "J4P/AAKCAACcgv8AjYQAAO2C/wA7ggAAf4L/AHGDAAAZg/8AEJAAAQbugv8CLgCOgf8B9w6XAACFgf8AhZAAAF2B/wGptIH/ANCHAAAng/8AAoIAAJyC/wCN",
            "gwAAJ4P/AAKCAACcgv8AjYMAACeD/wACggAAnIL/AI2DAAAng/8AAoIAAJyC/wCNhAAA7YL/ADuCAAB/gv8AcYQAAO2C/wA7ggAAf4L/AHGEAADtgv8AO4IA",
            "AH+C/wBxowAAtIH/AcjRgP8E+AoAAN6B/wCehwAA2YH/AT9Igv8ATooAANmB/wE/SIL/AE6KAADZgf8BP0iC/wBOigAA2YH/AT9Igv8AToYAACeD/wACggAA",
            "nIL/AI2EAADtgv8AO4IAAH+C/wBxgwAAGYP/ABCRAACggv8CeADYgf8AsJgAAIWB/wCFkAAAhoH/AYaQgf8B9wOGAAAng/8AAoIAAJyC/wCNgwAAJ4P/AAKC",
            "AACcgv8AjYMAACeD/wACggAAnIL/AI2DAAAng/8AAoIAAJyC/wCNhAAA7YL/ADuCAAB/gv8AcYQAAO2C/wA7ggAAf4L/AHGEAADtgv8AO4IAAH+C/wBxowAA",
            "tIH/AciPgf8DRAAA3oH/AJ6GAAEH/IH/ARwkgv8Ad4kAAQf8gf8BHCSC/wB3iQABB/yB/wEcJIL/AHeJAAEH/IH/ARwkgv8Ad4YAACeD/wACggAAnIL/AI2E",
            "AADtgv8AO4IAAH+C/wBxgwAAGYP/ABCRAABLgv8BwySC/wBcmAAAhYH/AIWQAACwgf8BY2yC/wAkhgAAJ4P/AAKCAACcgv8AjYMAACeD/wACggAAnIL/AI2D",
            "AAAng/8AAoIAAJyC/wCNgwAAJ4P/AAKCAACcgv8AjYQAAO2C/wA7ggAAf4L/AHGEAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/gv8AcaMAALSB/wHITYH/",
            "A4UAAN6B/wCehgAALYH/A/YBBPqB/wChiQAALYH/A/YBBPqB/wChiQAALYH/A/YBBPqB/wChiQAALYH/A/YBBPqB/wChhgAAJ4P/AAKCAACcgv8AjYQAAO2C",
            "/wA7ggAAf4L/AHGDAAAZg/8AEJEAAQbvgf8B/ICB/wH4D5gAAIWB/wCFkAAA2YH/AT9Igv8AToYAACeD/wACggAAnIL/AI2DAAAng/8AAoIAAJyC/wCNgwAA",
            "J4P/AAKCAACcgv8AjYMAACeD/wACggAAnIL/AI2EAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/gv8AcYQAAO2C/wA7ggAAf4L/AHGjAAC0gf8CyA/7gP8D",
            "xgAA3oH/AJ6GAABXgf8D1AAA2oH/AMuJAABXgf8D1AAA2oH/AMuJAABXgf8D1AAA2oH/AMuJAABXgf8D1AAA2oH/AMuGAAAng/8AAoIAAJyC/wCNhAAA7YL/",
            "ADuCAAB/gv8AcYMAABmD/wAQkgAAooL/APeB/wCymQAAhYH/AIWPAAEH/IH/ARwkgv8Ad4YAACeD/wACggAAnIL/AI2DAAAng/8AAoIAAJyC/wCNgwAAJ4P/",
            "AAKCAACcgv8AjYMAACeD/wACggAAnIL/AI2EAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/gv8AcYQAAO2C/wA7ggAAf4L/AHGjAAC0gf8CyADIgP8D+w0A",
            "3oH/AJ6GAACAgf8DsAAAtoH/AfMBiAAAgIH/A7AAALaB/wHzAYgAAICB/wOwAAC2gf8B8wGIAACAgf8DsAAAtoH/AfMBhQAAJ4P/AAKCAACcgv8AjYQAAO2C",
            "/wA7ggAAf4L/AHGDAAAZg/8AEIIAAHqCngAIhgAATYf/AF6ZAACFgf8AhY8AAC2B/wP2AQT6gf8AoYYAACeD/wACggAAnIL/AI2DAAAng/8AAoIAAJyC/wCN",
            "gwAAJ4P/AAKCAACcgv8AjYMAACeD/wACggAAnIL/AI2EAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/gv8AcYQAAO2C/wA7ggAAf4L/AHGjAAC0gf8CyACG",
            "gf8CSgDegf8AnoYAAKqB/wONAACSgv8AH4gAAKqB/wONAACSgv8AH4gAAKqB/wONAACSgv8AH4gAAKqB/wONAACSgv8AH4UAACeD/wACggAAnIL/AI2EAADt",
            "gv8AO4IAAH+C/wBxgwAAGYP/ABCCAADGgv8ADIYAAQfxhf8B+RCZAACFgf8AhY8AAFeB/wPUAADagf8Ay4YAACeD/wACggAAnIL/AI2DAAAng/8AAoIAAJyC",
            "/wCNgwAAJ4P/AAKCAACcgv8AjYMAACeD/wACggAAnIL/AI2EAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/gv8AcYQAAO2C/wA7ggAAf4L/AHGjAAC0gf8C",
            "yABEgf8CiwDegf8AnoYAANOB/wNqAABugv8ASIgAANOB/wNqAABugv8ASIgAANOB/wNqAABugv8ASIgAANOB/wNqAABugv8ASIUAACeD/wACggAAnIL/AI2E",
            "AADtgv8AO4IAAH+C/wBxgwAAGYP/ABCCAADGgv8ADIcAAKOF/wC0mgAAhYH/AIWPAACAgf8DsAAAtoH/AfMBhQAAJ4P/AAKCAACcgv8AjYMAACeD/wACggAA",
            "nIL/AI2DAAAng/8AAoIAAJyC/wCNgwAAJ4P/AAKCAACcgv8AjYQAAO2C/wA7ggAAf4L/AHGEAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/gv8AcaMAALSB",
            "/wPIAAr4gP8CzADegf8AnoUAAQT5gf8DRgAASoL/AHKHAAEE+YH/A0YAAEqC/wByhwABBPmB/wNGAABKgv8AcocAAQT5gf8DRgAASoL/AHKFAAAng/8AAoIA",
            "AJyC/wCNhAAA7YL/ADuCAAB/gv8AcYMAABmD/wAQggAAxoL/AAyHAABPhf8AYJoAAIWB/wCFjwAAqoH/A40AAJKC/wAfhQAAJ4P/AAKCAACcgv8AjYMAACeD",
            "/wACggAAnIL/AI2DAAAng/8AAoIAAJyC/wCNgwAAJ4P/AAKCAACcgv8AjYQAAO2C/wA7ggAAf4L/AHGEAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/gv8A",
            "caMAALSB/wPIAAC/gP8C/BHegf8AnoUAACiC/wMjAAAmgv8Am4cAACiC/wMjAAAmgv8Am4cAACiC/wMjAAAmgv8Am4cAACiC/wMjAAAmgv8Am4UAACeD/wAC",
            "ggAAnIL/AI2EAADtgv8AO4IAAH+C/wBxgwAAGYP/ABCCAADGgv8ADIcAAQjyg/8B+hGaAACFgf8AhY8AANOB/wNqAABugv8ASIUAACeD/wACggAAnIL/AI2D",
            "AAAng/8AAoIAAJyC/wCNgwAAJ4P/AAKCAACcgv8AjYMAACeD/wACggAAnIL/AI2EAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/gv8AcYQAAO2C/wA7ggAA",
            "f4L/AHGjAAC0gf8DyAAAfoH/AU/egf8AnoUAAFGB/wX6BAAABfuB/wDFhwAAUYH/BfoEAAAF+4H/AMWHAABRgf8F+gQAAAX7gf8AxYcAAFGB/wX6BAAABfuB",
            "/wDFhQAAJ4P/AAKCAACcgv8AjYQAAO2C/wA7ggAAf4L/AHGDAAAZg/8AEIIAAMaC/wAMiAAApYP/ALabAACFgf8AhY4AAQT5gf8DRgAASoL/AHKFAAAng/8A",
            "AoIAAJyC/wCNgwAAJ4P/AAKCAACcgv8AjYMAACeD/wACggAAnIL/AI2DAAAng/8AAoIAAJyC/wCNhAAA7YL/ADuCAAB/gv8AcYQAAO2C/wA7ggAAf4L/AHGE",
            "AADtgv8AO4IAAH+C/wBxowAAtIH/A8gAADyB/wGQ3oH/AJ6FAAB6gf8A24EAANyB/wDuhwAAeoH/ANuBAADcgf8A7ocAAHqB/wDbgQAA3IH/AO6HAAB6gf8A",
            "24EAANyB/wDuhQAAJ4P/AAKCAACcgv8AjYQAAO2C/wA7ggAAf4L/AHGDAAAVg/8AE4IAAMmC/wAHiAAAUYP/AGKbAACFgf8AhY4AACiC/wMjAAAmgv8Am4UA",
            "ACeD/wACggAAnIL/AI2DAAAng/8AAoIAAJyC/wCNgwAAJ4P/AAKCAACcgv8AjYMAACeD/wACggAAnIL/AI2EAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/",
            "gv8AcYQAAO2C/wA7ggAAf4L/AHGjAAC0gf8EyAAABfSA/wHR3oH/AJ6FAACkgf8At4EAALiC/wAZhgAApIH/ALeBAAC4gv8AGYYAAKSB/wC3gQAAuIL/ABmG",
            "AACkgf8At4EAALiC/wAZhAAAJ4P/AAKCAACcgv8AjYQAAO2C/wA7ggAAf4L/AHGDAAEG/oL/ACyCAADigf8A9okAABCD/wAhmwAAhYH/AIWOAABRgf8F+gQA",
            "AAX7gf8AxYUAACeD/wACggAAnIL/AI2DAAAng/8AAoIAAJyC/wCNgwAAJ4P/AAKCAACcgv8AjYMAACeD/wACggAAnIL/AI2EAADtgv8AO4IAAH+C/wBxhAAA",
            "7YL/ADuCAAB/gv8AcYQAAO2C/wA7ggAAf4L/AHGjAAC0gf8AyIAAALeA/wH+9oH/AJ6FAADOgf8AlIEAAJSC/wBChgAAzoH/AJSBAACUgv8AQoYAAM6B/wCU",
            "gQAAlIL/AEKGAADOgf8AlIEAAJSC/wBChAAAJ4P/AAKCAACcgv8AjYQAAO2C/wA7ggAAf4L/AHGEAADhgv8Af4EAADeC/wDTiQAADIP/AB2bAACFgf8AhY4A",
            "AHqB/wDbgQAA3IH/AO6FAAAng/8AAoIAAJyC/wCNgwAAJ4P/AAKCAACcgv8AjYMAACeD/wACggAAnIL/AI2DAAAng/8AAoIAAJyC/wCNhAAA7YL/ADuCAAB/",
            "gv8AcYQAAO2C/wA7ggAAf4L/AHGEAADtgv8AO4IAAH+C/wBxowAAtIH/AMiAAAB1hv8AnoQAAQL1gf8AcYEAAHCC/wBshQABAvWB/wBxgQAAcIL/AGyFAAEC",
            "9YH/AHGBAABwgv8AbIUAAQL1gf8AcYEAAHCC/wBshAAAJ4P/AAKCAACcgv8AjYQAAO2C/wA7ggAAf4L/AHGEAACogv8F+XAbEkzggv8AmokAAAyD/wAdmwAA",
            "hYH/AIWOAACkgf8At4EAALiC/wAZhAAAJ4P/AAKCAACcgv8AjYMAACeD/wACggAAnIL/AI2DAAAng/8AAoIAAJyC/wCNgwAAJ4P/AAKCAACcgv8AjYQAAO2C",
            "/wA7ggAAf4L/AHGEAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/gv8AcaMAALSB/wDIgAAAM4b/AJ6EAAAigv8ATYEAAEyC/wCWhQAAIoL/AE2BAABMgv8A",
            "loUAACKC/wBNgQAATIL/AJaFAAAigv8ATYEAAEyC/wCWhAAAJ4P/AAKCAACcgv8AjYQAAO2C/wA7ggAAf4L/AHGEAABUjf8ARYkAAAyD/wAdmwAAhYH/AIWO",
            "AADOgf8AlIEAAJSC/wBChAAAJ4P/AAKCAACcgv8AjYMAACeD/wACggAAnIL/AI2DAAAng/8AAoIAAJyC/wCNgwAAJ4P/AAKCAACcgv8AjYQAAO2C/wA7ggAA",
            "f4L/AHGEAADtgv8AO4IAAH+C/wBxhAAA7YL/ADuCAAB/gv8AcaMAALSB/wDIgAABA+6F/wCehAAAS4L/AP6B/QD+gv8Av4UAAEuC/wD+gf0A/oL/AL+FAABL",
            "gv8A/oH9AP6C/wC/hQAAS4L/AP6B/QD+gv8Av4QAACeD/wACggAAnIL/AI2EAADtgv8AO4IAAH+C/wBxhAABBNiL/wHNAYkAAAyD/wAdmwAAhYH/AIWNAAEC",
            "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",
            "/wCNhQABHcSC/wn+ogoD4f//9hBYgf8C1cv9gP8AhYUAAHqP/wA7mwAAtIL/AHWOAAC0gv8AdY4AALSC/wB1kQAAtIL/AHWIAAC0gv8AdYQAALSC/wB1iAAA",
            "LYH/A/YBBPqB/wChhwAAtIL/AHWQAAC0gv8AdYUAAHiB/wDOgQAAWoL/AAqBAABmgf8A9YEAAHOB/wA6hwABHtiE/wHxO4gAAAiD/wAhjAAArIL/AH2GAACy",
            "gv8Ad4sAAAKD/wAnhAAA0oH/AfRZjwABGcCC/wBIggAAJ4P/AAKCAACcgv8AjYMAACeD/wA5gP8CuACcgv8AjYYACQE5eJKObicAAEiA/wKjAKSA/wOGAABa",
            "gP8A0IQAAR74gv8F8pVlXFy2gv8CrVwVmwAAtIL/AHWOAAC0gv8AdY4AALSC/wB1kQAAtIL/AHWIAAC0gv8AdYQAALSC/wB1iAAAV4H/A9QAANqB/wDLhwAA",
            "tIL/AHWQAAC0gv8AdYUAAIiB/wC8gQAAdoH/AO6CAACBgf8A2oEAAKKA/wH9DYgAARK+hP8B8C+HAAAIg/8AIYwAAKyC/wB9hgAAsoL/AHeLAAACg/8AJ4QA",
            "ANKD/wGnBYwAAUfwg/8ASIIAACeD/wACggAAnIL/AI2DAAAng/8AoID/AlEAnIL/AI2PAACqgP8CQADLgP8HIwAAAvT///iEAACBgv8B7CSBAACNgv8Af50A",
            "ALSC/wB1jgAAtIL/AHWOAAC0gv8AdZEAALSC/wB1iAAAtIL/AHWEAAC0gv8AdYgAAICB/wOwAAC2gf8B8wGGAAC0gv8AloQ9ADiIAAC0gv8AdYUAAJOB/wCx",
            "gQAAkoH/ANOCAACbgf8AwIEAANyA/wDPigABBZGE/wHgE4YAAAiD/wAhjAAArIL/AH2GAACygv8Ad4sAAAKD/wAnhAABxf2D/wCAiwABGfKD/wH1Q4IAACeD",
            "/wACggAAnIL/AI2DAAAng/8G9v//5AQAnIL/AI2OAAcU+f//2wEA14D/ABKAAADkgP8ABYMAAMiC/wB7ggAAjYL/AH+dAAC0gv8AloQ9ADiGAAC0gv8AloQ9",
            "ADiGAAC0gv8AloQ9ADiJAAC0gv8AdYgAALSC/wB1hAAAtIL/AHWIAACqgf8DjQAAkoL/AB+GAAC0iv8A6IgAALSC/wB1hQAAmIH/AKuBAACtgf8Au4IAALiB",
            "/wClgAAAI4H/AIeMAAFp/IP/AKaGAAAIg/8AIYwAAKyC/wB9hgAAsoL/AHeLAAACg/8AJ4UAAglV84H/AesCigAAeIL/AaUghAAAJ4P/AAKCAACcgv8AjYMA",
            "ACeG/wOBAACcgv8AjY4AAHGA/wN6AADYgP8AEoAAAOSA/wAGggABAfWC/wA2ggAAjYL/AH+dAAC0iv8A6IYAALSK/wDohgAAtIr/AOiJAAC0gv8AdYgAALSC",
            "/wB1hAAAtIL/AHWIAADTgf8DagAAboL/AEiGAAC0iv8A6IgAALSC/wB1hQAAl4H/AK2BAADCgf8AtoEAAQHngf8Ai4AAAHmB/wAujQABW/2D/wA2hQAACIP/",
            "ACGMAACsgv8AfYYAALKC/wB3iwAAAoP/ACeHAACKgv8AIIoAAKuB/wH0CoUAACeD/wACggAAnIL/AI2DAAAnhf8E/B0AAJyC/wCNjgAH0////BsAANiA/wAS",
            "gAAA5ID/AAaCAAAQg/8AGIIAAI2C/wB/nQAAtIr/AOiGAAC0iv8A6IYAALSK/wDoiQAAtIL/AHWIAAC0gv8AdYQAALSC/wB1hwABBPmB/wNGAABKgv8AcoYA",
            "ALSK/wDoiAAAtIL/AHWFAACOgf8AtoEAAMuB/wHjA4AAAEuC/wRyAAAJ44D/AMKPAAB0g/8ApIUAAAiD/wAhjAAArIL/AH2GAACygv8Ad4sAAAKD/wAnhwAA",
            "V4L/ADCKAAC7gf8Ay4YAACeD/wACggAAnIL/AI2DAAAnhf8AsYAAAJyC/wCNjQAAN4D/ALOAAADYgP8AEoAAAOSA/wAGggAAGIP/ABCCAACNgv8Af50AALSK",
            "/wDohgAAtIr/AOiGAAC0iv8A6IkAALSC/wB1iAAAtIL/AHWEAAC0gv8AdYcAACiC/wMjAAAmgv8Am4YAALSK/wDoiAAAtIL/AHWFAAB+gf8AyYEAAMKC/wSV",
            "FAdN6YL/A2oAApqB/wBEjwABAcGC/wHxBIQAAAiD/wAhjAAArIL/AH2GAACygv8Ad4sAAAKD/wAnhwAATIL/ADGKAAC8gf8AwIYAACeD/wACggAAnIL/AI2D",
            "AAAnhf8ASoAAAJyC/wCNjQAAmoD/AFGAAADYgP8AEoAAAOSA/wAGggAAGYP/ABCCAACNgv8Af50AALSK/wDohgAAtIr/AOiGAAC0iv8A6IkAALSC/wB1iAAA",
            "tIL/AHWEAAC0gv8AdYcAAFGB/wX6BAAABfuB/wDFhgAAtIr/AOiIAAC0gv8AdYUAAGWB/wDngQAAooz/AuKRy4H/ALKGAAClgagAjYIAAEeD/wAuhAAACIP/",
            "ACGMAACsgv8AfYYAALKC/wB3iwAAAoP/ACeHAABMgv8AMYoAALyB/wDAhgAAJ4P/AAKCAACcgv8AjYMAACeE/wHgA4AAAJyC/wCNjAAFC/L//+gFgAAA2ID/",
            "ABKAAADkgP8ABoIAABmD/wAQggAAjYL/AH+dAAC0iv8A6IYAALSK/wDohgAAtIr/AOiJAAC0gv8AdYgAALSC/wB1hAAAtIL/AHWHAAB6gf8A24EAANyB/wDu",
            "hgAAtIL/AKeEXABUiAAAtIL/AHWFAABDgv8AE4AAAGaG/wD5iP8B6hqGAAD7gf8A1oIAAQT0gv8AUIQAAAiD/wAhjAAArIL/AH2GAACygv8Ad4sAAAKD/wAn",
            "hwAATIL/ADGKAAC8gf8AwIYAACeD/wACggAAnIL/AIyDAAAnhP8Ae4EAAJyC/wCNjAAAYID/AIqBAADYgP8AEoAAAOSA/wAGggAAGYP/ABCCAACNgv8Af50A",
            "ALSC/wCnhFwAVIYAALSC/wCnhFwAVIYAALSC/wCnhFwAVIkAALSC/wB1iAAAtIL/AHWEAAC0gv8AdYcAAKSB/wC3gQAAuIL/ABmFAAC0gv8AdZAAALSC/wB1",
            "hQAAF4L/AE2AAAER8IX/AWz9hv8B9TuHAAD7gf8A1oMAANCC/wBfhAAACIP/ACGMAACsgv8AfYYAALKC/wB3iwAAAoP/ACeHAABMgv8AMYoAALyB/wDAhgAA",
            "IYP/AAiCAACigv8AhoMAACeD/wH6GIEAAJyC/wCMjAAAw4D/ACiBAADYgP8AEoAAAOSA/wAGggAAGYP/ABKCAACVgv8Af50AALSC/wB1jgAAtIL/AHWOAAC0",
            "gv8AdZEAALSC/wB1iAAAtIL/AHWEAAC0gv8AdYcAAM6B/wCUgQAAlIL/AEKFAAC0gv8AdZAAALSC/wB1hgAA4IH/AJaBAAFf/oP/AqAAsoX/AeM4iAAA94H/",
            "ANqDAADMgv8AXIQAAAiD/wAhjAAArIL/AH2GAACygv8Ad4sAAAKD/wAnhwAATIL/ADGKAAC8gf8AwIYAAAyD/wAoggAAwoL/AHGDAAAhg/8Aq4IAAKKC/wCG",
            "iwAAJ4D/AMSCAADYgP8AEoAAAOSA/wAGggAAE4P/ACmCAADMgv8Af50AALSC/wB1jgAAtIL/AHWOAAC0gv8AdZEAALSC/wB1iAAAtIL/AHWEAAC0gv8AdYYA",
            "AQL1gf8AcYEAAHCC/wBshQAAtIL/AHWQAAC0gv8AdYYAAJ2B/wHrCIEAAVXdgP8F5HACABjJgv8C84oPiQAA5YH/AfUFgQABAuyC/wBIhAAACIP/ACGMAACs",
            "gv8AfYYAALKC/wB3iwAAAoP/ACeHAABMgv8AMYoAALyB/wDAhwAA5IL/AIOBAAEi+4L/AEmDAAAOg/8AS4IAAMKC/wBxiwAAioD/AGGCAADYgP8AEoAAAOSA",
            "/wAGggABA/yC/wB2gQAAQIP/AH+dAAC0gv8AdY4AALSC/wB1jgAAtIL/AHWRAAC0gv8AdYgAALSC/wB1hAAAtIL/AHWGAAAigv8ATYEAAEyC/wCWhQAAtIL/",
            "AHWQAAC0gv8AdYYAAE2C/wBpggAEASI0IQGBAAYCQHiKf1EMiwAAvoL/AGWBAABbg/8AIIQAAAiD/wAhjAAArIL/AH2GAACygv8Ad4sAAAKD/wAnhwAATIL/",
            "ADGKAAC8gf8AwIcAAKeC/wX7dx0RRteC/wH6EIQAAOeC/wB9gQABIvuC/wBKigAFBej///IMggAA14D/ABOAAADmgP8ABIMAANyC/wX2ahgVXOuD/wB/nQAA",
            "tIL/AHWOAAC0gv8AdY4AALSC/wB1kQAAtIL/AHWIAAC0gv8AdYQAALSC/wB1hgAAS4L/AP6B/QD+gv8Av4UAALSC/wB1kAAAtIL/AHWGAAEF6IH/AeoSnwAA",
            "gIL/BfqRUVCN+YL/AOGFAAAIg/8AIYwAAKyC/wB9hgAAsoL/AHeLAAACg/8AJ4cAAEyC/wAxigAAvIH/AMCHAABPjf8AsYUAAKuC/wX5chsRRteC/wH8EYoA",
            "AFCA/wCagwAAxYD/By4AAAj5///yhAAApI7/AICdAAC0gv8AdY4AALSC/wB1jgAAtIL/AHWRAAC0gv8AdYgAALSC/wB1hAAAtIL/AHWGAAB1jf8A6YUAALSC",
            "/wB1kAAAtIL/AHWHAAB9gv8BsAKRAAAEiQABJ/6M/wCFhQAABoP/ACOMAACugv8Ae4YAALKC/wB3iwAAAoP/ACeHAABMgv8AOIoAAMOB/wDAhwABAs+L/wH9",
            "NoUAAFGN/wCziwAAs4D/ADiDAACXgP8DrxAIi4D/AMSEAABRiP8A/IL/AISdAAC0gv8AdY4AALSC/wB1jgAAtIL/AHWRAAC0gv8AdYgAALSC/wB1hAAAtIL/",
            "AHWGAACejv8AE4QAALSC/wB1kAAAtIL/AHWHAAEP64L/AZgDjgACCpI/igAAo4v/Ae4VhQABAfqC/wA5jAAAxIL/AHCGAACygv8Ad4sAAAKD/wAnhwAATIL/",
            "AFiKAADjgf8AwIgAAS/0iv8C9D0ChAAASYz/Af04igAEGvv//9SEAABBgf8B/v2B/wBthAABA9WG/wHpkoL/AJGdAAC0gv8AdY4AALSC/wB1jgAAtIL/AHWR",
            "AAC0gv8AdYgAALSC/wB1hAAAtIL/AHWGAADIjv8APYQAALSC/wB1kAAAtIL/AHWIAABhg/8BuByLAAQCV9//K4oAARPdif8B/VOHAADigv8Ag4sAARb3gv8A",
            "V4YAALKC/wB3iwAAAoP/ACeHAABLgv8AsIkAADyC/wDAiQABQe2L/wL79RCCAACxjP8AiYsAAHmA/wBxhQAArYX/AdEIhQABM/SE/wL6Rl6C/wCynQAAtIL/",
            "AHWOAAC0gv8AdY4AALSC/wB1kQAAtIL/AHWIAAC0gv8AdYQAALSC/wB1hQABAfGO/wBmhAAAtIL/AHWQAAC0gv8AdYkAAKuD/wLyiiWHAAIdb9aA/wAViwAB",
            "Hs6H/wH0WogAALWC/wT7iEc9HoMABAM9P1/Tg/8AKoYAALKC/wCYgD0AHoMAAAOAPQA/g/8AJ4cAAD+D/wOpTz0DggADJUJy64L/ALOKAAIam/aE/wD6g/8A",
            "EIEAAR38i/8BkQKKAAUB2///+RWFAAIJn/6C/wG7GIcAATPTgv8D5kgAJYL/AfAJnAAAtIL/AHWOAAC0gv8AdY4AALSC/wB1kQAAtIL/AHWIAAC0gv8AdYQA",
            "ALSC/wB1hQAAHIL/AKKDVACegv8AkIQAALSC/wB1kAAAtIL/AHWJAAEMyoX/Cdefe2RbXmqDqNmC/wH8A4wAAgZr1IP/AvCZIIkAAG6G/wB/gwAACob/AeEB",
            "hgAAsob/AH+DAAAKh/8AJ4cAARf+hf8ADoIAAJqF/wCKjAAIDEhziIx+XCKBg/8AEIEAAIKA/wKHmfWE/wHISJwABSNpiIpxMYoABgI9douBUwqmAAC0gv8A",
            "dY4AALSC/wB1jgAAtIL/AHWRAAC0gv8AdYgAALSC/wB1hAAAtIL/AHWFAABFgv8AVYMAAFCC/wC5hAAAtIL/AHWQAAC0gv8AdYoAARHBk/8A6pAAAF+B/wHB",
            "BIsAARHvhf8Af4MAAAqG/wB0hwAAsob/AH+DAAAKh/8AJ4gAAMOF/wAOggAAmoX/ADiUAAEX7oL/ABCBAA0chuz3EgALR3OJjH5cIuEAALSC/wB1jgAAtIL/",
            "AHWOAAC0gv8AdZEAALSC/wB1iAAAtIL/AHWEAAC0gv8AdYUAAG+C/wAwgwAAK4L/AOOEAAC0gv8AyIeaAA+FAAC0gv8AdYsAAgWG+5D/AfJskAAAUoH/ALiN",
            "AAFW/YT/AH+DAAAKhf8BwwaHAACyhv8Af4MAAAqH/wAniAABOPmE/wAOggAAmoT/AKaWAAE96IH/ABCDAAEJP+sAALSC/wDIh5oAD4MAALSC/wDIh5oAD4MA",
            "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",
            "ggAAnIL/AI2EAADtgv8AO4IAAH+C/wBxgwAAGYP/ABCCAADGgv8ADIIAACeD/wACggAAnIL/ADeCAACkgv8AkYIAAFaC/wB9hwAAc4L/ALaKAACPgf8Bzo2C",
            "/wCcjQAALoL/AKiAAABlhf8ANIAAANmB/wBehAAAtIH/AOOB/wBygQAAUYD/AeT+gf8A1IMAAgu+8o//AeF8gwAAtIL/AHWDAADvgv8AOYQAALSC/wN1AABP",
            "gv8Ag6EAACeD/wACggAAnIL/AI2EAAD7gf8A1oIAAB2D/wALhAAATYL/AHaQAAD7gv8ALY8AADWC/wDzgwAAjYL/AJuDAABSgv8A1oMAAMaC/wBigwAAJ4P/",
            "AAKCAACcgv8AjYQAAO2C/wA7ggAAf4L/AHGDAAAZg/8AEIIAAMaC/wAMggAAJ4P/AAKCAACcgv8AN4IAAJKC/wDCggAAPoK4AFqHAABzgv8AtooAANOB/wGP",
            "jYL/AJyNAAAUgv8AwIAAAH2F/wBMgAAA8YH/AESEAAC0gf8Bt/6A/wCVgQAAdYD/Abf9gf8A1IUABQMtZJvS/IX/BPK+h1AZhQAAtIL/AHWDAADvgv8AOYQA",
            "ALSC/wN1AADHgf8B7xGhAAAng/8AAoIAAJyC/wCNhACCDgAMggAAHoL/Af0DhAAAWoL/AGiAAAIGFw6KAAD7gv8ALY8AAC2C/wDzgwAAjYL/AJGDAABSgv8A",
            "1oMAAMaC/wBigwAAJ4P/AAKCAACcgv8AjYQAAO2C/wA7ggAAf4L/AHGDAAAZg/8AEIIAAMaC/wAMggAAJ4P/AAKCAACcgv8AN4IAAG2C/wH8HpIAAHOC/wC2",
            "iQABGf6B/wFRjYL/AJyNAAEB+IH/ANeAAACWhf8DZQAACYL/ACqEAAC0gf8BrOKA/wC5gQAAmID/AZD9gf8A1IoAAg1D5IH/AqYtA4kAALSC/wB1gwAA74L/",
            "ADmEAAC0gv8CdQBBgv8AfqIAACeD/wACggAAnIL/AI2PAAAqgv8A5YUAAGeC/wlaAVjH+///5JAYhwAA+4L/AC2PAAAVgv8B/AKCAACXgv8AdoMAAFKC/wDW",
            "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",
            "AAD9gf8A1KAAALSC/wB1gwAA74L/ADmEAAC0g/8CdAAyg/8AN6AAACeD/wACggAAnIL/AI2QAAD5gv8AMJAAAKqC/wB/hAAA+4L/AC2CAABxgv8AuIMAAGWC",
            "/wC8gwAAV4L/AMqJAAIDCwKBAADGgv8AYoMAACeD/wACggAAnIL/AI2EAADtgv8AO4IAAH+C/wBxgwAAGYP/ABCCAADGgv8ADIIAACeD/wACggAAnIL/ADeM",
            "AAEEzIL/Af0UhwAAc4L/ALaGAADVgf8A3YEAAI2C/wCcjwAAjoL/AR7wgP8DbAAAuoD/Ab9Pgf8AvoYAALSB/wOsAADFgP8Bro2A/wN0AAD9gf8A1KAAALSC",
            "/wB1gwAA74L/ADmEAAC0gv8E6QsAAeSC/wCEoAAAJ4P/AAKCAACcgv8AjYMAAA+CYABBgwAA8oL/ADeEAABUgWAAW4MAAKqC/wB/hAAA+4L/AC2CAABxgv8A",
            "uIMAAG6C/wC6gwAAVIL/ANOQAADGgv8AYoMAACeD/wACggAAnIL/AI2EAADtgv8AO4IAAH+C/wBxgwAAGYP/ABCCAADGgv8ADIIAACeD/wACggAAnIL/ADeN",
            "AABGg/8AT4cAAHOC/wC2hQAAG4P/gf0A/oL/AJyPAAB0gv8APoH/A1EAAJ+A/wHXZoH/AKSGAAC0gf8DrAAAn4D/AdGwgP8DTQAA/YH/ANSgAAC0gv8AdYMA",
            "AO+C/wA5hAAAtIL/AIWAAACZgv8A0KAAACeD/wACggAAnIL/AI2DAAAngv8ArIMAAPGC/wA3hAAA3oH/APODAACqgv8Af4QAAPuC/wAtggAAcYL/ALiDAABv",
            "gv8AuoMAAFSC/wDUkAAAxoL/AGKDAAAng/8AAoIAAJyC/wCNhAAA7YL/ADuCAAB/gv8AcYMAABmD/wAQggAAxoL/AAyCAAAng/8AAoIAAJyC/wA3ggAAaYKJ",
            "AAiBAAEC54L/AHiHAABzgv8AtoUAAF+N/wCcjwAAWoL/AG6B/wM2AACEgP8B8H2B/wCKhgAAtIH/A6wAAHmA/wH02ID/AycAAP2B/wDUoAAAtIL/AHWDAADv",
            "gv8AOYQAALSC/wB1gAAATYP/AB6fAAAng/8AAoIAAJyC/wCNgwAAJ4L/AKyDAADxgv8AN4QAAN6B/wDzgwAAqoL/AH+EAAD7gv8ALYIAAHGC/wC4gwAAb4L/",
            "ALqDAABUgv8A1IMAAAGCBgAEgwAAxoL/AGKDAAAng/8AAoIAAJyC/wCNhAAA7YL/ADuCAAB/gv8AcYMAABmD/wAQggAAxoL/AAyCAAAng/8AAoIAAJyC/wA3",
            "ggAAxIL/AA6CAACvgv8Aj4cAAHOC/wC2hQAAo43/AJyPAABAgv8AnoH/AxsAAGmB/wCegf8AcYYAALSB/wOsAABShP8E+gUAAP2B/wDUoAAAtIL/AHWDAADv",
            "gv8AOYQAALSC/wB1gAABCvaC/wBqnwAAJ4P/AAKCAACcgv8AjIMAACeC/wCsgwAA8oL/ADeEAADegf8A84MAAKqC/wB/hAAA+4L/AC2CAABxgv8At4MAAG+C",
            "/wC7gwAAVYL/ANSDAAA1gv8AnoMAAMmC/wBggwAAJ4P/AAKCAACcgv8AjIQAAO2C/wA7ggAAf4L/AHGDAAAZg/8AEIIAAMaC/wAMggAAJ4P/AAKCAACcgv8A",
            "N4IAAMSC/wAOggAAlIL/AJiHAABzgv8AtYQAAQHmjf8AnI8AACaC/wDQgP8E/AMAAE6B/wDQgf8AV4YAALSB/wOsAAArhP8A2IAAAP2B/wDUoAAAtIL/AHWD",
            "AADvgv8AOYQAALSC/wB1gQAAtIL/ALefAAAhg/8ACIIAAKKC/wCGgwAAIoL/ALGCAAEC+4L/ADKEAADYgf8A+IMAAK+C/wB4hAAA9YL/ADKCAAB2gv8AsYMA",
            "AGqC/wDHgwAAYoL/AM+DAAAvgv8Ao4MAANiC/wBYgwAAIYP/AAiCAACigv8AhoQAAOeC/wA+ggAAgoL/AGqDAAAVg/8AE4IAAMmC/wAHggAAIYP/AAeCAACh",
            "gv8AMIIAAL6C/wATggAAk4L/AJKHAAB+gv8Ar4QAACyO/wCcjwAADIb/AOSAAAAzhv8APYYAALSB/wSsAAAH/IP/ALKAAAD9gf8A1KAAALSC/wB1gwAA74L/",
            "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",
            "AFeNAAApkf8ArIgAAHCC/wC+iwAAno7/ABOEAAC0gv8AdYMAANKC/wBWgwAAtIL/AHWCAABGgv8A4oQAALSC/wB1ggAAjYL/AJyGAACogf8D8AcA0YL/AGWg",
            "AAC0gv8AdYMAAJqC/wCPnwAAW4H/Ae4JjQAAtIL/AHWRAAED+IH/AbK+gf8AYIwAAAyD/wAdnQAAtIH/AMiBAAArhf8AnoUAAMCC/wBoggAAU4L/ANWFAACJ",
            "gf8AVYAAALCB/wAujwAAFIP/ABSHAAAqgv8B3gKNAAApkf8ArIgAALuC/wB1iwAAyI7/AD2EAAC0gv8AdYMAANOC/wBWgwAAtIL/AHWCAABHgv8A4YQAALSC",
            "/wB1ggAAjYL/AJyFAAEN9oH/A6IAAH6C/wC/oAAAtIL/AHWDAACagv8AjZ8AAMCB/wCSjgAAtIL/AHWSAADUgf8B0+CB/wA5jAAADIP/AB2dAAC0gf8AyIEA",
            "AQHnhP8AnoUAAMCC/wBoggAAYIL/AMuFAACkgf8AOoAAAMuB/wATjwAAFIP/ABSHAABogv8Ajo4AACmR/wCshwABDfmC/wAsigABAfGO/wBmhAAAtIL/AHWD",
            "AADhgv8AToMAALSC/wB1ggAAVIL/ANeEAAC0gv8AdYIAAI2C/wCchQAAXoL/A0wAACqC/wH9HZ8AALSC/wB1gwAApYL/AIOeAAEm/oH/AC2OAAC0gv8AdZIA",
            "AK2B/wH6/YH/ABKMAAAMg/8AHZ0AALSB/wDIggAApoT/AJ6FAADAgv8AaIIAAJeC/wCxhQAAv4H/ACCAAADmgP8B9wGPAAAUg/8AFIcAAJWC/wBejgAAJIji",
            "AO6C/wP44uKZhwAAUoL/AeIBigAAHIL/AKKDVACegv8AkIQAALSC/wB1ggABFv2C/wA5gwAAtIL/AHWCAACLgv8AvYQAALSC/wB1ggAAjYL/AJyFAAC5gf8B",
            "7waAAADWgv8AdZ8AALSC/wB1gwAA04L/AGmeAACKgf8AyI8AALSC/wB1kgAAh4b/AOuNAAAMg/8AHZ0AALSB/wDIggAAZIT/AJ6FAADAgv8AaIEAATn1gv8A",
            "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",
            "AAC0jP8AmIMAALSC/wB1jQAAyoL/AlAAgYL/AJqEAAAzgv8A9YUAAMqC/wBQhAAAtIL/AHWEAAC0gv8AO4sAAPuA/wBimQADAUGvXYYAAtNtDZMAALSC/wA7",
            "hAAA7Y7/AFSFAAENp4H/AveLDoIAA07/4jqDAACaiP8AuIMAALSC/wA7ggCN/wDMggAAtIL/ADuiAADTgf8AfpEAALSC/wB1kAABW/uI/wGSAYUAALSN/wAZ",
            "gQAAVI//ALaCAABgjv8AGYMAALSM/wCYgwAAtIL/AHWNAACtgv8CMgBkgv8AfIQAADOC/wD1hQAArYL/ADKEAAC0gv8AdYQAALSC/wA7iwAA+4D/AGKXAAUJ",
            "ZNL//2CGAAT5//GQJJEAALSC/wA7hAAA7Y7/AFSEAAEJxIT/AeVVgAAFJe7///phggAAmoj/ALiDAAC0gv8AO4IAjf8AzIIAALSC/wA7ogAAb4H/AeACkAAA",
            "tIL/AHWPAAE1+Yr/AG+FAAC0jf8AGYEAAFSP/wC2ggAAYI7/ABmDAAC0jP8AmIMAALSC/wB1jQAAj4L/AhQAR4L/AF2EAAAzgv8A9YUAAI+C/wAUhAAAtIL/",
            "AHWEAAC0gv8AO4sAAPuA/wBilQACHYfsgf8AYIYAAPmA/wP9s0UBjgAAtIL/ADuEAADtjv8AVIQAAKGH/wO/YXDmgP8B/kGCAACaiP8AuIMAALSC/wA7ggCN",
            "/wDMggAAtIL/ADuiAAES94H/AEiQAAC0gv8AdY8AAMmL/wH0FoQAALSN/wAZgQAAVI//ALaCAABgjv8AGYMAALSM/wCYgwAAtIL/AHWNAABygf8D9AAAKYL/",
            "AD+EAAAzgv8A9YUAAHKB/wD0hQAAtIL/AHWEAAC0gv8AO4sAAPuA/wBikwACPKr7g/8AYIYAAPmD/wLVaAuMAAC0gv8AO4QAAO2O/wBUgwAAV4//AJqDAACa",
            "iP8AuIMAALSC/wA7ggCN/wDMggAAtIL/ADujAACkgf8ArZAAALSC/wB1jgAAOIT/AeLkhP8Ae4QAALSN/wAZgQAAVI//ALaCAABgjv8AGYMAALSM/wCYgwAA",
            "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",
            "kwAAtIL/AHWZAAD7gP8AYo4AAgNQvYX/AtNoDIgAAj2p+oT/AuR7FZYAAB2OHwAK/wCBAACzgf8An4wAALSC/wB1ggAAnYL/AIiMAABLgv8B+xyEAAC0gv8A",
            "dZMAAOKC/wBGjwAANoP/AFqHAAC0gv8AdY0AALSC/wB1owAAM4L/APWTAAC0gv8AdZkAAPuA/wBikQACLZv2hP8B8EOGAADNhf8CxlgF/wCvAABPgf8B9A+L",
            "AAC0gv8AdYIAAJyC/wCNiwABA9CC/wCfhQAAtIL/AJaEPQA4iwAA4oL/AEaPAACegv8B6weHAAC0gv8AdY0AALSC/wB1owAAM4L/APWTAAC0gv8AdZkAAPuA",
            "/wBikwACE3fig/8AYIYAAPmC/wL5ozX/ALIAAQTlgf8AaYsAALSC/wB1ggAAnIL/AI2LAABtgv8B9R2FAAC0iv8A6IsAAOKC/wBGjgABEPWC/wCKiAAAtIL/",
            "ANOErgBHhQAAtIL/AHWjAAAugv8A8JMAALSC/wB1mQAA+4D/AGKVAAIEVMKB/wBghgAA+YD/AuiAGP8AtQAAhIH/AM2LAAC0gv8AdYIAAJyC/wCNigABIvOC",
            "/wB0hgAAtIr/AOiLAADigv8ARo4AAG6C/wH+JIgAALSK/wBohQAAtIL/AHWjAAAegv8A4JMAALSC/wB1mQAA+4D/AGKYAAQyn/j/YIYABPn/y10H/wC3AAEh",
            "/YH/ADOKAAC0gv8AdYIAAJyC/wCNiQABAsKC/wHCA4YAALSK/wDoiwAA4oL/AEaNAAEB1YL/ALqJAAC0iv8AaIUAALSC/wB1owAADYL/AM+TAAC0gv8AdZkA",
            "APuA/wBimgACFnxLhgABozr/ALsAALqB/wCXigAAtIL/AHWCAACegv8AiIkAAGmC/wHtHocAALSK/wDoiwAA4oL/AEaNAAA+g/8AUokAALSK/wBohQAAtIL/",
            "AHWjAAEB/IH/AMCTAAC0gv8AdZkAAEGAQgAZ/wDmAABWgf8B8QuJAAC0gv8AdYIAALSC/wB4iAABD+yC/wBViAAAtIr/AOiLAADigv8ARo0AAKaC/wHlBIkA",
            "ALSK/wBohQAAtIL/AHWkAADtgf8AsJMAALSC/wB1/wD/AIUAAQbqgf8AYYkAALSC/wB1gQABDe+C/wBXiAAAeIL/AKyJAAC0gv8Ap4RcAFSLAADigv8ARowA",
            "ARX5gv8AgooAALSC/wD0hOsAYIUAALSC/wB1pAAA3IH/AJ+TAAC0gv8AdYQAAKmC7wA30gAAqYLvADf/AJ4AAIyB/wDGiQAAtIL/BXcEBAgxvIP/ACKIAADZ",
            "gf8B9x6JAAC0gv8AdZMAAOKC/wBGjAAAdoL/AfwdigAAtIL/AHWNAAC0gv8AdaQAAMyB/wCPkwAAtIL/AHWEAAC0gv8AO9IAALSC/wA7/wCeAAAngv8ALIgA",
            "ALSN/wDSiAAAIYL/AJmKAAC0gv8AdZMAAOKC/wBGiwABAtyC/wCxiwAAtIL/AHWNAAC0gv8AdaQAALyB/wB/kwAAtIL/AHWEAAC0gv8AO9IAALSC/wA7/wCf",
            "AADBgf8AkIgAALSN/wBgiAAAUIL/AD6KAAC0gv8AdZMAAOKC/wBGiwAARoP/AEqLAAC0gv8AdY0AALSC/wB1pAAArIH/AG+TAAC0gv8AdYQAALSC/wA70gAA",
            "tIL/ADv/AJ8AAF2B/wHtCIcAALSM/wG9AogAAGqB/wH8CIoAALSC/wB1kwAA4oL/AEaLAACugv8B3wKLAAC0gv8AdY0AALSC/wB1pAAAnIH/AF+TAAC0gv8A",
            "dYQAALSC/wA70gAAtIL/ADv/AJ8AAQnugf8AWocAALSL/wHFEYkAAHOB/wDviwAAtIL/AHWTAADigv8ARooAARv7gv8AeowAALSC/wB1jQAAtIL/AHWkAACM",
            "gf8AT5MAALSC/wB1hAAAtIH/Af4l0gAAtIL/ADv/AKAAAJOB/wC/hwAAtIn/AuZ1BYoAAHOB/wDtiwAAtIL/AHWTAADigv8ARooAAH6C/wH6GIwAALSC/wB1",
            "jQAAtIL/AHWkAAB8gf8AP5MAALSC/wB1hQAEAdz//7X/AP0AAC6B/wH+JYYAALSC/wfGlpaUiW06A4wAAEqBpACYiwAAtIL/AHWTAADigv8ARokAAQTjgv8A",
            "qY0AALSC/wB1jQAAtIL/AHWkAABHgaQAIJMAALSC/wB1hQAANoD/AD//AP4AAMmB/wCJhgAAtIL/AHWnAAC0gv8AdZMAAOKC/wBGiQAAT4P/AEKNAAC0gv8A",
            "dY0AALSC/wB1wAAAtIL/AHWFAAOQ///H/wD/AABkgf8B6AWFAAC0gv8AdacAALSC/wB1kwAA4oL/AEaJAAC2gv8B2AGNAAC0gv8AdY0AALSC/wB1wAAAtIL/",
            "AHWEAAQD5v//UP8A/wABDPKB/wBThQAAtIL/AHWnAAC0gv8AdZMAAOKC/wBGiAABIf2C/wBxjgAAtIL/AHWNAAC0gv8AdcAAALSC/wB1hAAEQ///1wL/AP8A",
            "AQCagf8At4UAALSC/wB1pwAAtIL/AHWTAADigv8ARogAAIaC/wH3Eo4AALSC/wB1jQAAtIL/AHXAAAC0gv8AdYQAA53//2L/AP8AAgAANYH/Af0fhAAAtIL/",
            "AHWTAACvgu8AMooAALSC/wDIh5oAD4gAAOKC/wBGiAAA4oL/AOaImgAPgwAAtIL/AHWNAAC0gv8AyIaaAFyZAAAWgu8Ay5MAALSC/wB1gwAEAae4rgb/AP8A",
            "gAAA0IH/AIKEAAC0gv8AdZMAALqC/wA1igAAtI3/ABmIAADigv8ARogAAO+O/wAZgwAAtIL/AHWNAAC0jP8AmJkAABeC/wDYkwAAtIL/AHX/AP8AiwAAbIH/",
            "AeMDgwAAtIL/AHWTAAC6gv8ANYoAALSN/wAZiAAA4oL/AEaIAADvjv8AGYMAALSC/wB1jQAAtIz/AJiZAAAXgv8A2JMAALSC/wB1/wD/AIsAARD2gf8ATIMA",
            "ALSC/wB1kwAAuoL/ADWKAAC0jf8AGYgAAOKC/wBGiAAA747/ABmDAAC0gv8AdY0AALSM/wCYmQAAF4L/ANiTAAC0gv8Adf8A/wCMAAChgf8AsIMAALSC/wB1",
            "kwAAuoL/ADWKAAC0jf8AGYgAAOKC/wBGiAAA747/ABmDAAC0gv8AdY0AALSM/wCYmQAAF4L/ANiTAAC0gv8Adf8A/wCMAAA9gf8B+xqCAAC0gv8AdZMAALqC",
            "/wA1igAAtI3/ABmIAADigv8ARogAAO+O/wAZgwAAtIL/AHWNAAC0jP8AmJkAABeC/wDYkwAAtIL/AHX/AP8A/wD/AP8A/wD/AP8A/wD/AP8A/wD/AP8A/wD/",
            "AP8A/wD/AP8A/wD/AP8A/wD/AMwA"
        };

        private class BfGlyph { public int Code; public float W, H, L, T, Adv; public Rect Uv; }
        private class BfWrapEntry { public float Size, Width; public List<string> Lines; }
        private readonly Dictionary<char, BfGlyph> bfGlyphs = new Dictionary<char, BfGlyph>();
        private readonly Dictionary<int, float> bfKern = new Dictionary<int, float>();
        private readonly Dictionary<string, BfWrapEntry> bfWrapCache = new Dictionary<string, BfWrapEntry>();
        private bool bfOn;
        private Texture2D bfTex;

        private bool BuildBitmapFont()
        {
            byte[] packed = Convert.FromBase64String(string.Concat(BfAtlasData));
            byte[] raw = new byte[BfW * BfH];
            int o = 0, i = 0;
            while (i < packed.Length && o < raw.Length)
            {
                int c = packed[i++];
                if (c < 128)
                {
                    int n = c + 1;
                    for (int k = 0; k < n && o < raw.Length && i < packed.Length; k++) raw[o++] = packed[i++];
                }
                else
                {
                    int n = c - 128 + 3;
                    byte v = packed[i++];
                    for (int k = 0; k < n && o < raw.Length; k++) raw[o++] = v;
                }
            }
            if (o != raw.Length)
            {
                Logger.LogWarning("Built-in font: the glyph picture is damaged (" + o + " of " + raw.Length + " bytes).");
                return false;
            }

            // white letters, the glyph in the alpha channel (the picture is stored top row first, a texture starts at the bottom row)
            var px = new Color32[BfW * BfH];
            for (int y = 0; y < BfH; y++)
            {
                int rowFrom = y * BfW;
                int rowTo = (BfH - 1 - y) * BfW;
                for (int x = 0; x < BfW; x++) px[rowTo + x] = new Color32(255, 255, 255, raw[rowFrom + x]);
            }
            var tex = new Texture2D(BfW, BfH, TextureFormat.RGBA32, true);
            tex.SetPixels32(px);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Trilinear;
            tex.hideFlags = HideFlags.HideAndDontSave;
            tex.Apply(true);

            bfGlyphs.Clear();
            bfKern.Clear();
            foreach (string rec in BfGlyphData.Split(new char[] { ';' }))
            {
                if (rec.Length == 0) continue;
                string[] f = rec.Split(new char[] { ',' });
                if (f.Length < 8) continue;
                var g = new BfGlyph();
                g.Code = int.Parse(f[0], CultureInfo.InvariantCulture);
                int ax = int.Parse(f[1], CultureInfo.InvariantCulture);
                int ay = int.Parse(f[2], CultureInfo.InvariantCulture);
                g.W = int.Parse(f[3], CultureInfo.InvariantCulture);
                g.H = int.Parse(f[4], CultureInfo.InvariantCulture);
                g.L = int.Parse(f[5], CultureInfo.InvariantCulture);
                g.T = int.Parse(f[6], CultureInfo.InvariantCulture);
                g.Adv = int.Parse(f[7], CultureInfo.InvariantCulture) / 1000f;
                g.Uv = new Rect((float)ax / BfW, 1f - (float)(ay + g.H) / BfH, g.W / BfW, g.H / BfH);
                bfGlyphs[(char)g.Code] = g;
            }
            foreach (string rec in BfKernData.Split(new char[] { ';' }))
            {
                if (rec.Length == 0) continue;
                string[] f = rec.Split(new char[] { ',' });
                if (f.Length < 3) continue;
                int a = int.Parse(f[0], CultureInfo.InvariantCulture);
                int b = int.Parse(f[1], CultureInfo.InvariantCulture);
                bfKern[(a << 16) | b] = int.Parse(f[2], CultureInfo.InvariantCulture) / 1000f;
            }
            if (!bfGlyphs.ContainsKey('?') || !bfGlyphs.ContainsKey('A'))
            {
                Logger.LogWarning("Built-in font: the glyph table is incomplete.");
                return false;
            }
            bfTex = tex;
            Logger.LogInfo("Menu font: the built-in Bebas Neue v2.000 (" + bfGlyphs.Count + " glyphs, " + bfKern.Count + " kerning pairs, " + BfW + "x" + BfH + " picture).");
            return true;
        }

        private BfGlyph BfGet(char c)
        {
            BfGlyph g;
            if (bfGlyphs.TryGetValue(char.ToUpperInvariant(c), out g)) return g;
            bfGlyphs.TryGetValue('?', out g);
            return g;
        }

        private bool BfHas(char c) { return bfGlyphs.ContainsKey(char.ToUpperInvariant(c)); }

        private float BfPair(int a, int b)
        {
            float v;
            return a != 0 && bfKern.TryGetValue((a << 16) | b, out v) ? v : 0f;
        }

        private float BfWidth(string s, float size)
        {
            float x = 0f;
            int prev = 0;
            for (int i = 0; i < s.Length; i++)
            {
                BfGlyph g = BfGet(s[i]);
                if (g == null) continue;
                x += (BfPair(prev, g.Code) + g.Adv) * size;
                prev = g.Code;
            }
            return x;
        }

        // x = where the text starts, baseline = the line the letters stand on (GUI.color is the text colour)
        private void BfDraw(float x, float baseline, string s, float size)
        {
            float k = size / BfEm;
            int prev = 0;
            for (int i = 0; i < s.Length; i++)
            {
                BfGlyph g = BfGet(s[i]);
                if (g == null) continue;
                x += BfPair(prev, g.Code) * size;
                if (g.W > 0f)
                    GUI.DrawTextureWithTexCoords(new Rect(Mathf.Round(x + g.L * k), Mathf.Round(baseline - g.T * k), g.W * k, g.H * k), bfTex, g.Uv);
                x += g.Adv * size;
                prev = g.Code;
            }
        }

        // The lines of a text that is wrapped at the given width (explicit line breaks too). Remembered, since the menu asks every frame.
        private List<string> BfWrap(string s, float size, float width)
        {
            BfWrapEntry en;
            if (bfWrapCache.TryGetValue(s, out en) && en.Size == size && en.Width == width) return en.Lines;
            var lines = new List<string>();
            float space = BfWidth(" ", size);
            foreach (string para in s.Split(new char[] { '\n' }))
            {
                string line = "";
                float lw = 0f;
                bool first = true;
                foreach (string word in para.Split(new char[] { ' ' }))
                {
                    float ww = BfWidth(word, size);
                    if (first) { line = word; lw = ww; first = false; }
                    else if (lw + space + ww > width) { lines.Add(line); line = word; lw = ww; }
                    else { line += " " + word; lw += space + ww; }
                }
                lines.Add(line);
            }
            if (bfWrapCache.Count > 400) bfWrapCache.Clear();
            bfWrapCache[s] = new BfWrapEntry { Size = size, Width = width, Lines = lines };
            return lines;
        }

        // ---- text through the menu's styles: the built-in font when it is on, otherwise a normal GUI.Label
        private float TextW(GUIStyle st, string s)
        {
            if (bfOn) return BfWidth(s, st.fontSize);
            return st.CalcSize(new GUIContent(s)).x;
        }

        private float TextH(GUIStyle st, string s, float width)
        {
            if (bfOn) return BfWrap(s, st.fontSize, width).Count * st.fontSize * 1.2f;
            return st.CalcHeight(new GUIContent(s), width);
        }

        private void Txt(Rect r, string s, GUIStyle st)
        {
            if (!bfOn)
            {
                GUI.Label(r, s, st);
                return;
            }
            if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(s)) return;
            if (!hitClip.Overlaps(r)) return;                     // inside a scrolling list: only what is in view is drawn
            float size = st.fontSize;
            Color old = GUI.color;
            Color tc = st.normal.textColor;
            GUI.color = new Color(tc.r, tc.g, tc.b, tc.a * old.a);
            try
            {
                TextAnchor a = st.alignment;
                bool upper = a == TextAnchor.UpperLeft || a == TextAnchor.UpperCenter || a == TextAnchor.UpperRight;
                if (st.wordWrap)
                {
                    List<string> lines = BfWrap(s, size, r.width);
                    float y = r.y + 0.95f * size;
                    for (int i = 0; i < lines.Count; i++)
                    {
                        BfDraw(r.x, y, lines[i], size);
                        y += size * 1.2f;
                    }
                }
                else
                {
                    float w = BfWidth(s, size);
                    float x = r.x;
                    if (a == TextAnchor.MiddleRight || a == TextAnchor.UpperRight || a == TextAnchor.LowerRight) x = r.xMax - w;
                    else if (a == TextAnchor.MiddleCenter || a == TextAnchor.UpperCenter || a == TextAnchor.LowerCenter) x = r.x + (r.width - w) * 0.5f;
                    float baseline = upper ? r.y + 0.95f * size : r.y + r.height * 0.5f + 0.35f * size;     // capitals are 0.7 em tall
                    if (w > r.width + 0.5f)
                    {
                        GUI.BeginGroup(r);                              // too long even in the smallest size: cut it at the edge
                        try { BfDraw(x - r.x, baseline - r.y, s, size); }
                        finally { GUI.EndGroup(); }
                    }
                    else BfDraw(x, baseline, s, size);
                }
            }
            finally { GUI.color = old; }
        }

        // The blue X: the same as a GUI.Button, but it draws its letter through Txt.
        private bool DoXButton(Rect r)
        {
            Event e = Event.current;
            bool hover = r.Contains(e.mousePosition);
            if (e.type == EventType.Repaint)
            {
                Color keep = stX.normal.textColor;
                stX.normal.textColor = hover ? stX.hover.textColor : keep;
                Txt(r, "X", stX);
                stX.normal.textColor = keep;
            }
            if (e.type == EventType.MouseDown && e.button == 0 && hover)
            {
                e.Use();
                return true;
            }
            return false;
        }

        // ---------------------------------------------------------------- 0.10.0: camera
        // The game's camera is a rig: a pivot (CameraController.cameraRigidbody) that follows the skater, with the camera as its child
        // (CameraController.actualCamera). The game reads the camera's local position and rotation into its data and writes them back every
        // physics step (CameraController.CollectData / ApplyData), so the camera must never be left changed. CameraLate (called by
        // StatsMenuLateHook after every other LateUpdate) changes it for the picture of this frame; CamEndOfFrame puts it back as soon as the
        // picture has been drawn, which is before the next physics step.
        private const float CamRange = 6f;                  // metres at the ends of the up / down and left / right sliders
        private float camUp, camSide;                       // metres (0 = the game's camera)
        private float camZoom = 1f;                         // 1 = the game's lens
        private float camLightMult = 1f;                    // 0.10.1: the brightness slider (1 = 100 %)
        private ConfigEntry<bool> camAimCfg, camLightCfg;
        private Camera camCached;
        private float camFindAt;
        private Camera camTouched;                          // the camera that is changed right now (null = none)
        private Vector3 camSavedPos;
        private Quaternion camSavedRot;
        private float camSavedFov, camSavedFocal;
        private bool camSavedPhysical;
        private Light camLight;                             // 0.10.1: the light on the camera (null = none made)
        private float camLightApplied = -1f;
        private bool camLightFailed;

        private static string CamMetres(float m, string neg, string pos)
        {
            float d = (m - 1f) * CamRange;
            if (Mathf.Abs(d) < 0.05f) return "NORMAL";
            return (d < 0f ? neg : pos) + " " + Mathf.Abs(d).ToString("0.0", CultureInfo.InvariantCulture) + " M";
        }

        private static string CamZoomText(float m)
        {
            float f = Mathf.Pow(5f, m - 1f);
            if (f > 1.05f) return "IN " + f.ToString("0.0", CultureInfo.InvariantCulture) + "X";
            if (f < 0.95f) return "OUT " + (1f / f).ToString("0.0", CultureInfo.InvariantCulture) + "X";
            return "NORMAL";
        }

        private void ToggleCamAim()
        {
            camAimCfg.Value = !camAimCfg.Value;
        }

        private void ToggleCamLight()
        {
            camLightCfg.Value = !camLightCfg.Value;
            camLightFailed = false;                         // try again if it did not work before
            Logger.LogInfo(camLightCfg.Value ? "Camera light on." : "Camera light off.");
        }

        private void StartCameraHook()
        {
            try
            {
                StatsMenuLateHook hook = gameObject.AddComponent<StatsMenuLateHook>();
                hook.Late = CameraLate;
                StartCoroutine(CamEndOfFrame());
                Logger.LogInfo("Camera: ready (the camera is changed after the other scripts and put back after each picture).");
            }
            catch (Exception ex) { LogOnce("Camera hook", ex); }
        }

        private IEnumerator CamEndOfFrame()
        {
            WaitForEndOfFrame wait = new WaitForEndOfFrame();
            while (true)
            {
                yield return wait;
                try { CamRestore(); }
                catch (Exception ex) { LogOnce("Camera restore", ex); }
            }
        }

        // Everything put back as the game had it.
        private void CamRestore()
        {
            Camera cam = camTouched;
            camTouched = null;
            if (cam == null) return;
            Transform t = cam.transform;
            t.localPosition = camSavedPos;
            t.localRotation = camSavedRot;
            if (camSavedPhysical) cam.focalLength = camSavedFocal;
            else cam.fieldOfView = camSavedFov;
        }

        private void CamCleanup()
        {
            try { CamRestore(); }
            catch (Exception ex) { LogOnce("Camera cleanup", ex); }
            CamLightDrop();
        }

        private Camera CamFind()
        {
            if (camCached != null && camCached.enabled && camCached.gameObject.activeInHierarchy) return camCached;
            if (Time.unscaledTime < camFindAt) return null;
            camFindAt = Time.unscaledTime + 0.5f;
            camCached = Camera.main;
            return camCached;
        }

        private bool CamSkaterPos(out Vector3 p)
        {
            p = Vector3.zero;
            if (gc == null || gc.playerData == null) return false;
            p = gc.playerData.skater.skaterRigidbody.position;
            return true;
        }

        // Called after every other LateUpdate: puts the camera settings on the camera for this frame's picture.
        private void CameraLate()
        {
            try
            {
                if (camTouched != null) CamRestore();                   // not expected: it is put back after every picture
                bool on = !vanilla && gc != null && !ModHeld;
                bool moved = Mathf.Abs(camUp) > 0.001f || Mathf.Abs(camSide) > 0.001f || Mathf.Abs(camZoom - 1f) > 0.001f;
                bool wantLight = camLightCfg != null && camLightCfg.Value && camLightMult > 0.004f && CamLightNight();
                if (!on || (!moved && !wantLight))
                {
                    if (camLight != null) CamLightDrop();
                    return;
                }
                Camera cam = CamFind();
                if (cam == null) return;

                if (moved)
                {
                    Transform t = cam.transform;
                    camTouched = cam;
                    camSavedPos = t.localPosition;
                    camSavedRot = t.localRotation;
                    camSavedPhysical = cam.usePhysicalProperties;
                    camSavedFov = cam.fieldOfView;
                    camSavedFocal = cam.focalLength;

                    Vector3 origPos = t.position;
                    Vector3 fwd = t.forward;
                    Vector3 rightFlat = t.right;
                    rightFlat.y = 0f;
                    rightFlat = rightFlat.sqrMagnitude < 0.0001f ? t.right : rightFlat.normalized;
                    Vector3 pos = origPos + Vector3.up * camUp + rightFlat * camSide;
                    Quaternion rot = t.rotation;
                    if (camAimCfg.Value && (Mathf.Abs(camUp) > 0.001f || Mathf.Abs(camSide) > 0.001f))
                    {
                        // turn to look at the point the game's camera looks at (as far away as the skater is), seen from the new place
                        float d = 3.5f;
                        Vector3 sp;
                        if (CamSkaterPos(out sp)) d = Mathf.Clamp(Vector3.Distance(origPos, sp + Vector3.up * 0.9f), 1.5f, 12f);
                        Vector3 dir = origPos + fwd * d - pos;
                        if (dir.sqrMagnitude > 0.0001f) rot = Quaternion.LookRotation(dir, Vector3.up);
                    }
                    t.position = pos;
                    t.rotation = rot;

                    if (Mathf.Abs(camZoom - 1f) > 0.001f)
                    {
                        if (camSavedPhysical) cam.focalLength = camSavedFocal * camZoom;
                        else cam.fieldOfView = Mathf.Clamp(2f * Mathf.Atan(Mathf.Tan(camSavedFov * 0.5f * Mathf.Deg2Rad) / camZoom) * Mathf.Rad2Deg, 1f, 170f);
                    }
                }

                if (wantLight) CamLightUpdate(cam);
                else if (camLight != null) CamLightDrop();
            }
            catch (Exception ex)
            {
                LogOnce("Camera", ex);
                try { CamRestore(); }
                catch (Exception) { }
            }
        }

        // ---- 0.10.1: the camera light. An HDRP spot light (candela) that sits on the camera and shines the way the camera looks.
        // Its strength is counted from the sun's strength and the night exposure, like the lamps of the night mode (TodRefreshLights), so
        // 100 % is a sensible light by day and by night.
        // 0.10.3: the light is for the night only (the time of day the menu asked for and the map is at)
        private bool CamLightNight()
        {
            return tod == Tod.Night && todApplied == Tod.Night;
        }

        private float CamLightCd()
        {
            float ev = todNightOn ? NightPostEv() : 0f;
            return TodSunRef() * 2f / Mathf.Pow(2f, ev) * camLightMult;
        }

        private void CamLightUpdate(Camera cam)
        {
            if (camLight == null)
            {
                if (camLightFailed) return;
                CamLightMake();
                if (camLight == null) return;
            }
            Transform ct = cam.transform;
            Transform lt = camLight.transform;
            lt.position = ct.position + ct.up * 0.12f;                  // a little above the lens, like a light on top of the camera
            lt.rotation = ct.rotation;
            if (!camLight.gameObject.activeSelf) camLight.gameObject.SetActive(true);
            float cd = CamLightCd();
            if (Mathf.Abs(cd - camLightApplied) > camLightApplied * 0.01f + 1f)
            {
                camLightApplied = cd;
                TodSetLux(camLight, cd);
            }
        }

        private void CamLightMake()
        {
            camLightFailed = true;                              // until it has worked once, so that a failure is not retried every frame
            try
            {
                TodInit();                                      // finds the HDRP types (shared with the time of day)
                GameObject go = null;
                Light l = null;
                if (mAddHDLight != null && tLightShape != null)
                {
                    foreach (string shape in new string[] { "ConeSpot", "Spot" })
                    {
                        if (!Enum.IsDefined(tLightShape, shape)) continue;
                        try
                        {
                            go = new GameObject("StatsMenu camera light");
                            mAddHDLight.Invoke(null, new object[] { go, Enum.Parse(tLightShape, shape) });
                            l = go.GetComponent<Light>();
                        }
                        catch (Exception ex)
                        {
                            LogOnce("Camera light AddHDLight", ex);
                            if (go != null) UnityEngine.Object.Destroy(go);
                            go = null;
                            l = null;
                        }
                        break;
                    }
                }
                if (l == null)
                {
                    l = TodNewLight("StatsMenu camera light", false);       // a point light first, turned into a spot light below
                    l.type = LightType.Spot;
                }
                l.shadows = LightShadows.None;
                l.type = LightType.Spot;
                l.spotAngle = 85f;
                l.range = 30f;
                l.color = new Color(1f, 0.96f, 0.88f);
                TodSetUnit(l, "Candela");
                TodNoVolumetric(l);
                Component hd = tHDLight != null ? l.GetComponent(tHDLight) : null;
                if (hd != null) SetM(hd, "innerSpotPercent", 50f);
                camLight = l;
                camLightApplied = -1f;
                camLightFailed = false;
                Logger.LogInfo("Camera light: made (" + l.type + " light, " + (hd != null ? "HDRP data found" : "NO HDRP data") + ").");
            }
            catch (Exception ex)
            {
                LogOnce("Camera light", ex);
                CamLightDrop();
                camLightFailed = true;
            }
        }

        private void CamLightDrop()
        {
            try
            {
                if (camLight != null)
                {
                    camLight.gameObject.SetActive(false);
                    UnityEngine.Object.Destroy(camLight.gameObject);
                }
            }
            catch (Exception ex) { LogOnce("Camera light drop", ex); }
            camLight = null;
            camLightApplied = -1f;
        }

        // ---------------------------------------------------------------- 0.9.8: typing and click-through
        // While a name field has the focus the game's keyboard (Rewired's keyboard controller, found by reflection) is switched off; it is
        // switched on again as soon as the focus is gone, the menu closes or the plugin is disabled.
        private void SetKeyboardBlocked(bool block)
        {
            if (!block && keyboardOff)
            {
                keyboardOff = false;
                try { rwEnabled.SetValue(rwKeyboard, true, null); }
                catch (Exception ex) { LogOnce("Keyboard give-back", ex); }
                return;
            }
            if (!block || keyboardOff || rwBroken || pauseKeysCfg == null || !pauseKeysCfg.Value) return;
            try
            {
                if (rwEnabled == null)
                {
                    Type reInput = FindType("Rewired.ReInput");
                    if (reInput == null)
                    {
                        rwBroken = true;
                        Logger.LogInfo("Typing: Rewired was not found, so the game's keys are not paused while you type.");
                        return;
                    }
                    System.Reflection.PropertyInfo pc = reInput.GetProperty("controllers",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                    object controllers = pc != null ? pc.GetValue(null, null) : null;
                    if (controllers == null) return;                       // Rewired is not ready yet: try again next time
                    System.Reflection.PropertyInfo pk = controllers.GetType().GetProperty("Keyboard");
                    object kb = pk != null ? pk.GetValue(controllers, null) : null;
                    if (kb == null) return;
                    System.Reflection.PropertyInfo pe = kb.GetType().GetProperty("enabled");
                    if (pe == null)
                    {
                        rwBroken = true;
                        Logger.LogInfo("Typing: Rewired's keyboard has no 'enabled' switch, so the game's keys are not paused while you type.");
                        return;
                    }
                    rwKeyboard = kb;
                    rwEnabled = pe;
                }
                if (!(bool)rwEnabled.GetValue(rwKeyboard, null)) return;      // already off, not by us: leave it alone
                rwEnabled.SetValue(rwKeyboard, false, null);
                keyboardOff = true;
                Logger.LogInfo("Typing: the game's keyboard input is paused while a name field has the focus.");
            }
            catch (Exception ex)
            {
                rwBroken = true;
                LogOnce("Keyboard pause", ex);
                if (keyboardOff) SetKeyboardBlocked(false);
            }
        }

        private void SetTyping(bool t)
        {
            if (t == typingNow) return;
            typingNow = t;
            SetKeyboardBlocked(t);
        }

        // Switches the game's Unity UI raycasters off (want = true) or back on (false). The ones switched off are remembered, and only those
        // are switched on again.
        private void SetUiBlock(bool want)
        {
            if (blockClicksCfg == null || !blockClicksCfg.Value) want = false;
            if (!want && !uiBlocked) return;
            try
            {
                if (want)
                {
                    float now = Time.unscaledTime;
                    if (uiBlocked && now < nextRaycasterScan) return;
                    if (!raycasterTried)
                    {
                        raycasterTried = true;
                        raycasterType = FindType("UnityEngine.UI.GraphicRaycaster");
                        if (raycasterType == null) Logger.LogInfo("Click block: the game has no Unity UI raycaster type, so clicks go through the menu.");
                    }
                    if (raycasterType == null) return;
                    nextRaycasterScan = now + 0.5f;
                    int before = blockedRaycasters.Count;
                    UnityEngine.Object[] found = UnityEngine.Object.FindObjectsOfType(raycasterType);
                    foreach (UnityEngine.Object o in found)
                    {
                        Behaviour b = o as Behaviour;
                        if (b == null || !b.enabled) continue;
                        b.enabled = false;
                        blockedRaycasters.Add(b);
                    }
                    if (!uiBlocked && blockLogs < 3)
                    {
                        blockLogs++;
                        Logger.LogInfo("Click block: " + (blockedRaycasters.Count - before) + " raycaster(s) off while the mouse is over the menu.");
                    }
                    uiBlocked = true;
                }
                else
                {
                    uiBlocked = false;
                    foreach (Behaviour b in blockedRaycasters)
                        if (b != null) b.enabled = true;
                    blockedRaycasters.Clear();
                }
            }
            catch (Exception ex)
            {
                LogOnce("Click block", ex);
                uiBlocked = false;
                try { foreach (Behaviour b in blockedRaycasters) if (b != null) b.enabled = true; }
                catch (Exception) { }
                blockedRaycasters.Clear();
            }
        }

        // Everything this plugin switched off for typing or clicking goes back on.
        private void ReleaseInput()
        {
            editSlot = 0;
            try { SetTyping(false); }
            catch (Exception ex) { LogOnce("Release typing", ex); }
            try { SetUiBlock(false); }
            catch (Exception ex) { LogOnce("Release clicks", ex); }
            overPanel = false;
        }

        private void OnDisable() { ReleaseInput(); CamCleanup(); }
        private void OnDestroy() { ReleaseInput(); CamCleanup(); }

        // The name of a save slot is typed here (the menu's own text field, so it looks the same with any font): characters, Backspace, Delete,
        // the arrow keys, Home and End; Return or Escape ends it, and so does a click anywhere outside the field.
        private void HandleTypingKeys(Event e)
        {
            if (e.type == EventType.Layout)
            {
                if (editSlot > 0 && Time.frameCount - fieldFrame > 2) editSlot = 0;       // the field is not on screen any more (BACK, another menu)
                SetTyping(editSlot > 0);
            }
            if (editSlot == 0) return;
            if (e.type == EventType.MouseDown)
            {
                if (editSlot > SlotCount || !slotFieldRect[editSlot].Contains(e.mousePosition)) editSlot = 0;      // the field takes its own clicks
                return;
            }
            if (e.type != EventType.KeyDown) return;

            string name = slotNames[editSlot] ?? "";
            if (caret > name.Length) caret = name.Length;
            bool changed = false;
            KeyCode k = e.keyCode;
            if (k == KeyCode.Return || k == KeyCode.KeypadEnter || k == KeyCode.Escape) editSlot = 0;
            else if (k == KeyCode.Backspace)
            {
                if (caret > 0) { name = name.Remove(caret - 1, 1); caret--; changed = true; }
            }
            else if (k == KeyCode.Delete)
            {
                if (caret < name.Length) { name = name.Remove(caret, 1); changed = true; }
            }
            else if (k == KeyCode.LeftArrow) caret = Mathf.Max(0, caret - 1);
            else if (k == KeyCode.RightArrow) caret = Mathf.Min(name.Length, caret + 1);
            else if (k == KeyCode.Home) caret = 0;
            else if (k == KeyCode.End) caret = name.Length;
            else
            {
                char c = e.character;
                if (c >= ' ' && c != (char)127 && name.Length < 24 && (!bfOn || BfHas(c)) && TextW(stField, name.Insert(caret, c.ToString())) <= SlotTextMax())
                {
                    name = name.Insert(caret, c.ToString());
                    caret++;
                    changed = true;
                }
            }
            if (changed)
            {
                slotNames[editSlot] = name;
                SaveSlotNames();
            }
            e.Use();
        }

        // Where in the text a click at this x (measured from the start of the text) puts the caret.
        private int CaretAt(string s, float px)
        {
            float prev = 0f;
            for (int i = 1; i <= s.Length; i++)
            {
                float w = TextW(stField, s.Substring(0, i));
                if (px < (prev + w) * 0.5f) return i - 1;
                prev = w;
            }
            return s.Length;
        }

        // ---------------------------------------------------------------- open / close
        private void SetOpen(bool value)
        {
            if (value == open) return;
            open = value;
            Logger.LogInfo("Menu " + (open ? "opened." : "closed."));
            if (open)
            {
                errorCount = 0;
                RefreshSlotFlags();
                prevCursorVisible = Cursor.visible;
                prevLockState = Cursor.lockState;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.visible = prevCursorVisible;
                Cursor.lockState = prevLockState;
                ReleaseInput();
            }
        }

        // ---------------------------------------------------------------- drawing
        private void OnGUI()
        {
            try
            {
                Event e = Event.current;
                if (e != null && e.type == EventType.KeyDown && e.keyCode == toggleKey.Value)
                {
                    // IMGUI repeats KeyDown while a key is held, so debounce the toggle
                    if (Time.unscaledTime >= nextToggle)
                    {
                        nextToggle = Time.unscaledTime + 0.25f;
                        SetOpen(!open);
                    }
                    e.Use();
                }
                if (!open)
                {
                    if (typingNow || uiBlocked || editSlot > 0) ReleaseInput();
                    return;
                }

                EnsureStyles();

                // lay everything out in a 1080-high virtual screen so it scales with resolution
                float sc = Mathf.Max(0.5f, Screen.height / 1080f);
                Matrix4x4 old = GUI.matrix;
                GUI.matrix = Matrix4x4.Scale(new Vector3(sc, sc, 1f));
                try { DrawPanel(Screen.width / sc, Screen.height / sc); }
                finally { GUI.matrix = old; }
                if (e != null && e.type == EventType.Layout) SetUiBlock(open && overPanel);

                if (!drawLogged && e != null && e.type == EventType.Repaint)
                {
                    drawLogged = true;
                    Logger.LogInfo(string.Format(CultureInfo.InvariantCulture,
                        "Menu drawn OK ({0}x{1}, scale {2:0.00}).", Screen.width, Screen.height, sc));
                }
            }
            catch (Exception ex)
            {
                LogOnce("OnGUI", ex);
                errorCount++;
                if (errorCount >= 60)
                {
                    errorCount = 0;
                    SetOpen(false);
                    Logger.LogError("Closing the menu after repeated errors (see the error above).");
                }
            }
        }

        private void DrawPanel(float vw, float vh)
        {
            Event e = Event.current;
            Rect panel = new Rect(vw - PanelW, 0f, PanelW, vh);
            if (e.type == EventType.Layout || e.type == EventType.Repaint || e.isMouse) overPanel = panel.Contains(e.mousePosition);
            HandleTypingKeys(e);

            if (e.type == EventType.Repaint)
            {
                GUI.DrawTexture(new Rect(panel.x - 5f, 0f, 5f, vh), texShadow);
                GUI.DrawTexture(panel, texPaper);
                GUI.DrawTexture(new Rect(panel.x + Pad, 88f, PanelW - 2f * Pad, 2f), texRule);
                Txt(new Rect(panel.x + Pad, 14f, PanelW - 150f, 64f), "STATS MENU", stTitle);
            }

            // blue X, top right
            if (DoXButton(new Rect(panel.xMax - 84f, 14f, 64f, 64f)))
            {
                SetOpen(false);
                return;
            }

            if (gc == null)
            {
                if (e.type == EventType.Repaint)
                    Txt(new Rect(panel.x + Pad, 110f, PanelW - 2f * Pad, 120f),
                        "WAITING FOR THE SKATER TO SPAWN. LOAD INTO A MAP.", stNote);
                return;
            }

            if (current < 0) DrawMain(panel, vh);
            else DrawSub(panel, categories[current], vh);
        }

        private void DrawMain(Rect panel, float vh)
        {
            float y = 104f;
            for (int i = 0; i < categories.Count; i++)
            {
                Rect r = new Rect(panel.x, y, panel.width, RowH);
                if (DoRow(r, categories[i].Title.ToUpperInvariant()))
                {
                    current = i;
                    scroll = 0f;
                    return;
                }
                y += RowH;
            }
            if (Event.current.type == EventType.Repaint)
                Txt(new Rect(panel.x + Pad, vh - 64f, PanelW - 2f * Pad, 40f),
                    vanilla ? "REVERSE TO VANILLA IS ON (TURN IT OFF IN PRESETS)" : "RIGHT-CLICK A SLIDER TO RESET IT", stNote);
        }

        private void DrawSub(Rect panel, Category cat, float vh)
        {
            Event e = Event.current;

            if (DoRow(new Rect(panel.x, 100f, panel.width, RowH), "< BACK"))
            {
                current = -1;
                scroll = 0f;
                return;
            }
            if (e.type == EventType.Repaint)
            {
                string title = cat.Title.ToUpperInvariant();
                GUIStyle ts = titleSteps != null ? FitStyle(titleSteps, title, PanelW - 2f * Pad) : stTitle;
                Txt(new Rect(panel.x + Pad, 164f, PanelW - 2f * Pad, 60f), title, ts);
                GUI.DrawTexture(new Rect(panel.x + Pad, 230f, PanelW - 2f * Pad, 2f), texRule);
            }

            float footH = cat.Footer != null ? FooterH : 0f;
            Rect view = new Rect(panel.x, 240f, panel.width, vh - 240f - 20f - footH);
            float cw = PanelW - 2f * Pad;

            float total = 0f;
            foreach (Item it in cat.Items) total += ItemHeight(it, cw);
            float maxScroll = Mathf.Max(0f, total - view.height);

            if (e.type == EventType.ScrollWheel && view.Contains(e.mousePosition))
            {
                scroll += e.delta.y * 40f;
                e.Use();
            }
            scroll = Mathf.Clamp(scroll, 0f, maxScroll);

            hitClip = new Rect(0f, 0f, view.width, view.height);
            listOrigin = new Vector2(view.x, view.y);
            GUI.BeginGroup(view);
            try
            {
                float y = -scroll;
                foreach (Item it in cat.Items)
                {
                    float h = ItemHeight(it, cw);
                    DrawItem(it, new Rect(0f, y, view.width, h), cw);
                    y += h;
                }
            }
            finally
            {
                GUI.EndGroup();
                hitClip = new Rect(-100000f, -100000f, 200000f, 200000f);
            }

            // 0.9.9: the message of the page, under the list (it stays in view while the list scrolls)
            if (cat.Footer != null && e.type == EventType.Repaint)
            {
                string foot = cat.Footer() ?? "";
                if (foot.Length > 120) foot = foot.Substring(0, 117) + "...";
                float fy = vh - 20f - footH;
                GUI.DrawTexture(new Rect(panel.x + Pad, fy, PanelW - 2f * Pad, 2f), texRule);
                if (foot.Length > 0) Txt(new Rect(panel.x + Pad, fy + 8f, PanelW - 2f * Pad, footH - 8f), foot, stNote);
            }
        }

        private float ItemHeight(Item it, float cw)
        {
            switch (it.Kind)
            {
                case ItemKind.Header:
                    return 64f;
                case ItemKind.Action:
                case ItemKind.Load:
                    return RowH;
                case ItemKind.Name:
                    return 68f;                 // 0.9.9: a name box and two buttons on one line (was 72)
                case ItemKind.Note:
                {
                    string t = it.Text();
                    return t.Length == 0 ? 0f : TextH(stNote, t, cw) + 10f;
                }
                default:
                {
                    float h = 90f;
                    if (!string.IsNullOrEmpty(it.Stat.Note))
                        h += TextH(stNote, it.Stat.Note, cw) + 4f;
                    return h;
                }
            }
        }

        private void DrawItem(Item it, Rect r, float cw)
        {
            Event e = Event.current;
            float x = r.x + Pad;
            switch (it.Kind)
            {
                case ItemKind.Header:
                    if (e.type == EventType.Repaint)
                        Txt(new Rect(x, r.y + 26f, cw, 28f), it.Text().ToUpperInvariant(), stHeader);
                    break;
                case ItemKind.Note:
                {
                    string t = it.Text();
                    if (t.Length > 0 && e.type == EventType.Repaint)
                        Txt(new Rect(x, r.y + 4f, cw, r.height - 4f), t, stNote);
                    break;
                }
                case ItemKind.Action:
                    if (DoRow(r, it.Text().ToUpperInvariant()) && it.Click != null && (!vanilla || it.Free)) it.Click();
                    break;
                case ItemKind.Name:
                    DrawSlotRow(it.Slot, r, x, cw);
                    break;
                case ItemKind.Load:
                    DrawLoadRow(it, r, x, cw);
                    break;
                default:
                    DrawSlider(it.Stat, r, x, cw);
                    break;
            }
        }

        // How wide a typed name may be (the name box without its margins).
        private float SlotTextMax()
        {
            return PanelW - 2f * Pad - 2f * (BtnW + BtnGap) - 32f;
        }

        // 0.9.9: one save slot on one line: the name box (see HandleTypingKeys for the keys), then a Save and a Load button.
        // Every change of the name is written to the names file at once.
        private void DrawSlotRow(int n, Rect r, float x, float cw)
        {
            Event e = Event.current;
            Rect box = new Rect(x, r.y + 9f, cw - 2f * (BtnW + BtnGap), BtnH);
            Rect textR = new Rect(box.x + 14f, box.y, box.width - 28f, box.height);
            slotFieldRect[n] = new Rect(box.x + listOrigin.x, box.y + listOrigin.y, box.width, box.height);
            fieldFrame = Time.frameCount;
            string cur = slotNames[n] ?? "";

            if (e.type == EventType.MouseDown && e.button == 0 && box.Contains(e.mousePosition) && hitClip.Contains(e.mousePosition))
            {
                editSlot = n;
                caret = CaretAt(cur, e.mousePosition.x - textR.x);
                e.Use();
            }

            if (e.type == EventType.Repaint)
            {
                bool editing = editSlot == n;
                GUI.DrawTexture(box, editing ? texBlue : texTrack);
                GUI.DrawTexture(new Rect(box.x + 2f, box.y + 2f, box.width - 4f, box.height - 4f), texField);
                if (cur.Length > 0) Txt(textR, cur, stField);
                else if (!editing) Txt(textR, ("Slot " + n + " - click to name it").ToUpperInvariant(), stHeader);
                if (editing && ((int)(Time.unscaledTime * 2f)) % 2 == 0)
                {
                    float cx = textR.x + TextW(stField, cur.Substring(0, Mathf.Min(caret, cur.Length))) + 1f;
                    GUI.DrawTexture(new Rect(Mathf.Round(cx), box.y + 9f, 2f, box.height - 18f), texInk);
                }
            }

            Rect saveR = new Rect(box.xMax + BtnGap, box.y, BtnW, BtnH);
            Rect loadR = new Rect(saveR.xMax + BtnGap, box.y, BtnW, BtnH);
            if (DoButton(saveR, "SAVE", vanilla)) SaveSlot(n);
            if (DoButton(loadR, "LOAD", vanilla || !slotHave[n])) LoadSlot(n);
        }

        // 0.9.9: a row with a label on the left and a Load button on the right (Recommended settings).
        private void DrawLoadRow(Item it, Rect r, float x, float cw)
        {
            Event e = Event.current;
            float labelW = cw - BtnW - BtnGap;
            if (e.type == EventType.Repaint)
            {
                string text = it.Text().ToUpperInvariant();
                GUIStyle fit = rowSteps != null ? FitStyle(rowSteps, text, labelW) : stRow;
                fit.normal.textColor = Ink;
                Txt(new Rect(x, r.y, labelW, r.height), text, fit);
            }
            if (DoButton(new Rect(x + cw - BtnW, r.y + (r.height - BtnH) * 0.5f, BtnW, BtnH), "LOAD", vanilla) && it.Click != null) it.Click();
        }

        // 0.9.9: a filled button: dark, blue under the mouse, grey when dim (a click on a grey one still counts, so the caller can say why
        // nothing happened). Returns true when it is clicked.
        private bool DoButton(Rect r, string text, bool dim)
        {
            Event e = Event.current;
            bool hover = r.Contains(e.mousePosition) && hitClip.Contains(e.mousePosition);
            if (e.type == EventType.Repaint)
            {
                GUI.DrawTexture(r, dim ? texTrack : (hover ? texBlueDark : texBlue));
                Color c = dim ? Grey : Color.white;
                stBtn.normal.textColor = c;
                stBtn.hover.textColor = c;
                stBtn.active.textColor = c;
                stBtn.focused.textColor = c;
                Txt(r, text, stBtn);
            }
            if (e.type == EventType.MouseDown && e.button == 0 && hover)
            {
                e.Use();
                return true;
            }
            return false;
        }

        // The largest of the given styles in which the text fits the width (the smallest one if none does).
        private GUIStyle FitStyle(GUIStyle[] steps, string text, float width)
        {
            for (int i = 0; i < steps.Length; i++)
                if (TextW(steps[i], text) <= width) return steps[i];
            return steps[steps.Length - 1];
        }

        // A full-width list row. Highlights blue under the mouse. Returns true when clicked.
        private bool DoRow(Rect r, string text)
        {
            Event e = Event.current;
            bool hover = r.Contains(e.mousePosition) && hitClip.Contains(e.mousePosition);
            if (e.type == EventType.Repaint)
            {
                if (hover) GUI.DrawTexture(r, texBlue);
                float avail = r.width - 2f * Pad;
                GUIStyle fit = rowSteps != null ? FitStyle(rowSteps, text, avail) : stRow;
                Rect tr = new Rect(r.x + Pad, r.y, r.width - Pad, r.height);
                string state = text.EndsWith(": ON") ? "ON" : (text.EndsWith(": OFF") ? "OFF" : (text.EndsWith("(ON)") ? "(ON)" : null));
                fit.normal.textColor = hover ? Color.white : Ink;
                if (state == null) Txt(tr, text, fit);
                else
                {
                    // 0.9.10: "Clothing physics: ON" - the label in ink, the word ON or OFF in blue (white while the row is blue)
                    float headW = TextW(fit, text) - TextW(fit, state);
                    Txt(tr, text.Substring(0, text.Length - state.Length), fit);
                    fit.normal.textColor = hover ? Color.white : Blue;
                    Txt(new Rect(tr.x + headW, tr.y, Mathf.Max(1f, tr.width - headW), tr.height), state, fit);
                    fit.normal.textColor = hover ? Color.white : Ink;
                }
            }
            if (e.type == EventType.MouseDown && e.button == 0 && hover)
            {
                e.Use();
                return true;
            }
            return false;
        }

        private void DrawSlider(Stat s, Rect r, float x, float cw)
        {
            Event e = Event.current;
            bool noBase = Mathf.Approximately(s.Baseline, 0f);

            if (e.type == EventType.Repaint)
            {
                string val = noBase
                    ? "N/A"
                    : (s.Fmt != null
                        ? s.Fmt(s.Mult)
                        : string.Format(CultureInfo.InvariantCulture, "{0:0.###}   {1:0.00}x", s.Baseline * s.Mult, s.Mult));
                // the value (e.g. "0.05   1.00x") takes only the room it needs; the name gets the rest, and is set smaller
                // if it still does not fit, so no name is cut off
                float valW = Mathf.Min(190f, TextW(stValue, val) + 8f);
                string label = s.Label.ToUpperInvariant();
                float labW = cw - valW - 10f;
                GUIStyle ls = labelSteps != null ? FitStyle(labelSteps, label, labW) : stLabel;
                Txt(new Rect(x, r.y + 8f, labW, 34f), label, ls);
                Txt(new Rect(x + cw - valW, r.y + 8f, valW, 34f), val, stValue);
                if (!string.IsNullOrEmpty(s.Note))
                    Txt(new Rect(x, r.y + 84f, cw, r.height - 84f), s.Note, stNote);
            }

            float nv = DoSlider(new Rect(x, r.y + 46f, cw, 32f), s.Mult, s.Min, s.Max, noBase);
            if (!vanilla && !Mathf.Approximately(nv, s.Mult)) SetMult(s, nv);
        }

        private static float Snap(float v, float min, float max)
        {
            v = Mathf.Round(v * 100f) / 100f;
            if (Mathf.Abs(v - 1f) < 0.02f) v = 1f;          // magnet to stock
            return Mathf.Clamp(v, min, max);
        }

        private static float ValueFromX(Rect hit, float mouseX, float min, float max)
        {
            return Snap(Mathf.Lerp(min, max, Mathf.Clamp01((mouseX - hit.x) / hit.width)), min, max);
        }

        // Custom slider: grey track, blue fill + thumb, tick at 1.00x. Left drag sets, right-click resets.
        private float DoSlider(Rect hit, float value, float min, float max, bool disabled)
        {
            Event e = Event.current;
            int id = GUIUtility.GetControlID(FocusType.Passive);   // always taken so ids stay stable
            if (disabled) return value;

            switch (e.GetTypeForControl(id))
            {
                case EventType.MouseDown:
                {
                    if (hit.Contains(e.mousePosition) && hitClip.Contains(e.mousePosition))
                    {
                        if (e.button == 1)
                        {
                            value = Mathf.Clamp(1f, min, max);
                            e.Use();
                        }
                        else if (e.button == 0)
                        {
                            GUIUtility.hotControl = id;
                            value = ValueFromX(hit, e.mousePosition.x, min, max);
                            e.Use();
                        }
                    }
                    break;
                }
                case EventType.MouseDrag:
                {
                    if (GUIUtility.hotControl == id)
                    {
                        value = ValueFromX(hit, e.mousePosition.x, min, max);
                        e.Use();
                    }
                    break;
                }
                case EventType.MouseUp:
                {
                    if (GUIUtility.hotControl == id)
                    {
                        GUIUtility.hotControl = 0;
                        e.Use();
                    }
                    break;
                }
                case EventType.Repaint:
                {
                    float t = Mathf.InverseLerp(min, max, value);
                    float tick = Mathf.InverseLerp(min, max, 1f);
                    float cy = hit.y + hit.height * 0.5f;
                    GUI.DrawTexture(new Rect(hit.x, cy - 3f, hit.width, 6f), texTrack);
                    GUI.DrawTexture(new Rect(hit.x, cy - 3f, hit.width * t, 6f), texBlue);
                    GUI.DrawTexture(new Rect(hit.x + hit.width * tick - 1f, cy - 10f, 2f, 20f), texInk);
                    GUI.DrawTexture(new Rect(hit.x + hit.width * t - 8f, cy - 14f, 16f, 28f), texBlue);
                    break;
                }
            }
            return value;
        }
    }
}
