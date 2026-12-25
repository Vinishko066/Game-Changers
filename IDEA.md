# IDEA.md: The Game

Sources, newest first:

- **v3 diagram "Choice Columns"** (2026-11-28): 3 stations, 8 options, 18 combinations, 6 endings. Sections 8-10 are built on it.
- Recordings `Записи/v2 обсъдена.txt` and `Записи/v1 измисляне.txt`.
- When sources conflict, the newest wins.

Markers used in this file:

- `TBD(Qn)`: a specific not decided yet. `Qn` = the matching question in `CLAUDE.md` → "Open questions".
- `ASSUMED(Qn)`: Claude's reading of the diagram. Used until the team confirms or changes it in `Qn`.
- `STRETCH`: not in the first version. Built only if time allows.
- `REFERENCE`: an idea that was discussed and set aside. Kept for inspiration.

---

## 1. Pitch

One room, two times.
A student is stuck in a hackathon.
He does the hackathon's tasks in the **Now**.
Every choice changes the same room in the **Future**.
Small choices, big consequences: the butterfly effect.
The set of choices decides how the hackathon ends.

Example: plug a charger into a socket. Nothing happens. Travel to the Future. The whole room is on fire.

## 2. Event and theme

- Event: Amusnet Hackathon.
- Theme: the recordings refer to the **butterfly effect** (the mentors' guidance). CLAUDE.md says "a game about game development". `TBD(Q1)`
- The mentors said that being abstract is fine, as long as the game stays tied to the butterfly effect.
- Team view: don't reinvent anything. Use something people know and relate to. Everyone at the hackathon will see the game and think "that's us".

## 3. Story

- Setting: a team room at a hackathon. It is modeled on our own room.
- Hero: 1 student who signed up for a hackathon. He doesn't know what's going on and tries to cope on his own.
- Teammate: a second student sits at the desk (NPC, visual only). His Future look shows the consequences too.
- Goal (one sentence): get through the hackathon and see which ending you get.
- Time travel: the hero moves between the Now and the Future to see how his actions played out.
- Why he can travel in time: not defined. `TBD(Q24)`
- Hero name: no name, just a character.

## 4. Tone

- Funny and absurd. Logic is not the point. Fun is.
- Consequences are big and silly on purpose. A wrong socket burns the whole room down.
- The room should feel familiar: laptops, chargers, sleep deprivation, a 24h deadline, the AC war, AI vs. coding by hand.
- Language: English (v2 said "maybe").
- Humor level for the audience (the judges are a company): keep it friendly. The AI ending pokes at the industry, not at the judges.

## 5. The world: one room, two times

### 5.1 The two rooms

| | Now | Future |
|---|---|---|
| What it is | The team room during the hackathon | The same room later, at the end of the hackathon |
| What happens there | All stations are used here | Consequences of the choices are visible here |
| Player actions | Move, interact, use stations, submit at the door | Look around. No actions for now |
| Changes over a run | Only the station objects show their setting | One visible change per station, based on its choice |

- The two rooms share one layout. Same walls, same furniture positions.
- The Future starts as a "default" version of the room. Each choice adds a visible change to it.
- Several changes are visible at once. One per station, so up to 3 at a time. Example: fire + trashed room + heat haze.
- Wish (v2): give the Future room its own actions, because "only watching is boring". `STRETCH` `TBD(Q16)`
- Idea (v2): a code that exists only in the Future is used in the Now. `TBD(Q19)`
- Idea (v2): each run starts in the Future room, with a different note each time. `TBD(Q20)`

### 5.2 Objects in the room

| Object | Role |
|---|---|
| Wall outlet with **3 sockets** (top, middle, bottom) + laptop charger | Station 1: Outlet / Power |
| Server rack (or a desk PC) + water cooler next to it | Station 2: AI / Server |
| Meeting table with six chairs, two laptops and the NPC teammate | Two chairs on each long side and one at each end. The laptops and teammate show power and mood changes in the Future. |
| AC unit on the wall + remote on the meeting table | Station 3: 24h deadline / Room temperature |
| Window | Opens in the Future when the AC is off (option 8). The butterfly's way in |
| Whiteboard | Optional station. What you write changes how the board reads in the Future. |
| Fridge, coffee machine, trash bin, plant and pizza boxes | Now-only flavor interactions (§5.4). |
| Pink beanbag ("барбарон") | Time travel. No task (ARCHITECTURE D4) |
| Door | Submit the project. Ends the run (ARCHITECTURE D1) |

Room sketch (room 16 × 10 units):

```
+------------------------------------------------------------------+
| [window]       [AC unit]       [whiteboard]     [outlet+charger] |
|                         [chair]    [chair]       [coffee machine] |
| [server rack]  [chair]  [table: laptops, NPC, remote]   [chair]   |
| [water cooler]                                         [trash]  |
|                         [chair]    [chair]               [plant] |
| [fridge]     [pink beanbag]      [door]         [pizza boxes]    |
+------------------------------------------------------------------+
```

### 5.3 Butterfly in the world

- The butterfly is the theme's symbol.
- It appears in the secret ending (1 + 4 + 8). It flies in through the open window.
- The window opens because the AC is off (option 8). So the window is part of Station 3, not a separate toggle.
- Whether it is visible in the Future before the ending (as a hint): `TBD(Q34)`

### 5.4 Flavor objects (no gameplay effect)

| Object | Prompt | Lines (in order) | Loop |
|---|---|---|---|
| Fridge | Open the fridge | "You take a Red Bull. 5 left." / "Another one. 4 left." / "3 left. Your hands are shaking." / "2 left. You can hear colors." / "Last one. No regrets." / "The fridge is empty. Your heart rate is not." | no |
| Coffee machine | Make coffee | "Out of order. Since 2019." / "You press it anyway. Nothing." / "It hums at you, judgmentally." | yes |
| Trash bin | Look in the bin | "Full of failed prototypes." / "You find yesterday's code. It still doesn't compile." | yes |
| Plant | Check the plant | "It needs water. So do you." / "It looks healthier than you." | yes |
| Pizza boxes | Check the pizza | "Empty. Someone left the crusts." / "Still empty. You checked twice." | yes |

Flavor objects change nothing in the Run, the Future or the endings. They reset on restart.

## 6. Core loop

```
   [NOW room] -- walk to a station --> [Station pop-up]
       ^   |                              | pick one option
       |   |                              v
       |   |<---------------------- choice recorded (can be changed any time)
       |   |
       |   |-- beanbag (optional) --> [fade] --> [FUTURE room]
       |   |                                     shows 1 change per station
       |   |<----------------- beanbag ----------------+
       |   |
       |   +-- door, all 3 stations set --> "Submit?" --> Yes --> [ENDING screen]
       |                                                 No --> back to the room
       +---------------------------- restart (new socket shuffle) <--+
```

- Visiting the Future is optional. The player is not forced to look.
- A run allows **2 naps** into the Future. Waking up back in the Now is always free. The beanbag prompt counts the naps down ("Nap on the beanbag (2 naps left)"). On the last trip a line says it is the final peek; back in the Now the beanbag reads "No naps left this run". The mode menu's controls text and the student select hint both say "only 2 naps per run". This makes each look at the Future a decision: set the stations first, then check.
- The run ends when the player submits at the door (ARCHITECTURE D1). Answers Q12.

## 7. Game states

The real state machine is in ARCHITECTURE §5.11. Player view:

| State | What the player sees and can do |
|---|---|
| Intro | Game logo, one line of premise, and a menu: Single Player / Co-op / Endings. Then the student select (§13.2b) |
| Endings gallery | From the menu: "Endings  X / 6 found". Found endings show their art and fastest submit time. The others are darkened behind a "?" with a riddle. Back returns to the menu |
| Explore (Now) | Top-down Now room. Move, use stations, use the beanbag, submit at the door |
| Station pop-up | A pop-up over the room. The station's options and its small interaction |
| Traveling | Fade between times |
| Explore (Future) | Top-down Future room. Move and look. Only the beanbag works |
| Confirm submit | "Submit your project? Yes / No" |
| Ending | The ending art, its text, "X / 6 endings found", the submit time ("Submitted in 3:42 · Record 2:58" or "New hackathon record!"), and Replay ("Press E to play again") |

## 8. Stations (tasks)

### 8.1 What a station is

- A station is one of the hackathon's jobs. It lives on one object in the room.
- There are **3 stations**. They have **3, 2 and 3 options** (v3 diagram).
- No option is "wrong" the way a failed escape-room lock is. Each one leads to a different future.
- Each station has a small physical interaction (pick a socket, press a button on a remote).
- Order does not matter. Any station can be done first.
- The player can come back and change a choice any time before submitting (ARCHITECTURE D1).
- A station may have an **effort challenge** (mash, key sequence, timing, hold). A challenge only gates the commit. It never decides the outcome by skill, and a failed or abandoned challenge changes nothing. See §8.7. (Answers Q16, decided 2026-11-28.)

### 8.2 Opening a station

- The hero walks to the object and presses interact.
- A pop-up opens over the room. The station is played inside the pop-up.
- In the Now, nothing changes in the room except the station's own state (e.g. the remote's display). The real effect shows only in the Future.
- In 2-player mode both players must stand at the station. `STRETCH`

### 8.3 Station 1: Outlet / Power

- Object: a wall outlet with **3 sockets**, top, middle and bottom. A laptop charger hangs next to it.
- Pop-up: the outlet, close up. ↑/↓ picks a socket. E starts a **Timing Bar** check (§8.7). A hit plugs the charger in. A click, nothing else.
- Each socket gives one of 3 outcomes. **Which socket gives which outcome is shuffled every run** `ASSUMED(Q32)`.

| ID | Outcome | What it means | Future shows |
|---|---|---|---|
| 1 | **Fire** (пожар) | The socket was faulty | Flames, smoke, black walls, a charred charger. Fire glow lights the room |
| 2 | **No power** (няма ток / сървър) | The fuse blew. Power stops. The boiler dies, so there is **no hot water** | Dark room (dim overlay), dead monitors, server LEDs off, a cold kettle, uncooked instant noodles, the NPC using a phone flashlight |
| 3 | **Power** (ток) | Nothing happens. It just works | Lights on, laptops show a full battery, monitors glow |

- Option 2 vs. Station 3: can the AC still be set when the power is out? `TBD(Q30)`

### 8.4 Station 2: AI / Server

- Object: the server rack (with a water cooler beside it). The choice: how do we build the project?
- Pop-up: a laptop screen with 2 buttons, "Prompt the AI" and "Code it myself". Each option has an effort challenge (§8.7): "Prompt the AI" = **Key Sequence** (type the prompt), "Code it myself" = **Button Mashing**. (Answers Q36, decided 2026-11-28.)
- Fixed mapping. The labels say what they do.

| ID | Option | Cause | Future shows |
|---|---|---|---|
| 4 | **Use AI** (вода / охлаждане) | The AI server runs all night. It uses all the water for cooling `ASSUMED(Q31)` | The server hums and steams. The water cooler is empty and cracked dry. A dead plant. A "NO WATER" sign. The NPC is relaxed but thirsty |
| 5 | **Code by hand** (трошат стая) | 24 hours of manual coding. Stress, coffee, rage | Trashed room: pizza boxes, paper everywhere, a broken chair, coffee cups, a keyboard snapped in half. The NPC is exhausted with red eyes |

### 8.5 Station 3: 24h deadline / Room temperature

- Object: the AC unit on the wall. The player uses a dial on the AC (the remote may stay a prop). The dial is a **Charge & Release** gauge (§8.7). `ASSUMED(Q37)`
- Pop-up: the dial. Hold E and the gauge runs Cold → Off → Hot. The zone under the needle is labeled live. Release locks it. A plain 3-button list is the fallback (`ChoiceListPopup`).
- Fixed mapping `ASSUMED(Q32)`.
- Why it matters (the "24h deadline" link) `ASSUMED(Q39)`: cold keeps you awake for the deadline and keeps the AI server cool. Hot makes you sleepy. Off makes the room stuffy, so someone opens the window.

| ID | Option | Cause | Future shows |
|---|---|---|---|
| 6 | **Cold** (студено) | AC on max cold all night | Frost on the window, icicles on the AC, breath clouds. The NPC in a blanket, awake |
| 7 | **Hot** (топло) | AC on max heat | Heat shimmer, a melted chocolate bar, a fan blowing hot air. The NPC sweating, half asleep |
| 8 | **AC off** (изключват климатик) | No air control. Someone opens the window for air | AC shows "OFF". The **window is open**. Stale-air lines, papers lifting in the draft |

### 8.6 Whiteboard (optional, Future-visible)

Pick one line with ↑/↓. The whiteboard is optional, can stay blank when you submit, and never changes an ending.

| # | Now line | Future line |
|---|---|---|
| 1 | TODO: sleep | TODO: sleep<br>(never happened) |
| 2 | AI will save us | AI will save us<br>- signed, the AI |
| 3 | Deadline: yesterday | Deadline: yesterday<br>Now: last week |
| 4 | Who ate my pizza? | Who ate my pizza?<br>WE ALL DID |
| 5 | It works on my machine | It works on my machine<br>(the machine is gone) |
| 6 | Hire us pls | Hire us pls<br>UPDATE: no |

### 8.7 Effort challenges (mini-games)

Decided 2026-11-28. A challenge is a short skill check inside a station pop-up.

**Rule: a challenge gates the commit. It never picks the outcome by skill.**

```
pick option --> (challenge for THAT option, if any)
                  success --> Completed(option)   --> choice saved
                  fail/Esc --> back to the list   --> nothing changes
```

- Single player has no timer. Co-op challenges have a countdown and restart in place with fresh content on expiry. A timeout does not change the run.
- In co-op a station needs both players: the owner plays the challenge below and the helper plays a parallel helper game (§13.2).
- Re-picking the option that is already set skips the challenge. Otherwise every change would repeat it.
- Esc inside a challenge goes back to the option list. Esc in the list closes the pop-up.
- A challenge takes about 2-5 seconds, so a run stays 3-6 minutes.
- Challenges are skill/execution only. They never read the narrative, the Future or the ending rules.

| Station | Option | Challenge | Rules (starting values, tune in play) |
|---|---|---|---|
| 1 Outlet | each socket | **Timing Bar** | A needle ping-pongs across a bar. E inside the green zone (about 25% wide) = plug in. 1 hit. A miss resets the needle and shows sparks. The socket's outcome never depends on the hit. |
| 2 AI | 4 Prompt the AI | **Key Sequence** | Five to eight random arrows, five by default, with no adjacent repeats (WASD, arrows, or gamepad navigate). A correct key turns green. A wrong key turns red and resets the sequence. Diagonals are ignored. |
| 2 AI | 5 Code it myself | **Button Mashing** | Mash E. +8% per press, -25% per second of decay. Full bar = done. Simulated: 8 presses/s fills it in 2.4 s, 6/s in 4.2 s, 5/s in 6.2 s, 4/s in 13 s, 3/s never. |
| 3 AC | the dial (selector) | **Charge & Release** | Hold E: the gauge rises 0 → 100% in about 2.5 s. 3 equal zones: Cold, Off, Hot. Release locks the zone under the needle. Any release is valid, so there is no fail state. |

- Mash tuning: the 0.08 / 0.25 starting values have a cliff between 3 and 4 presses/s. A softer alternative is +10% per press and -20% per second: 8/s = 1.6 s, 6/s = 2.3 s, 5/s = 3.2 s, 4/s = 4.8 s, 3/s = 9.3 s, and it never fills only below 2/s. Decide after the first play-test.
- Balance: the Mash is slower than the Sequence, so "AI" stays slightly easier. Ending I and the secret ending III both need AI. Keep the Mash short.
- Hardware `STRETCH`: an arcade button = the Mash input. The potentiometer = the AC dial.
- Cut order if late: Charge & Release (fall back to the plain list), then Timing, then Sequence. Mash stays.
- Flavor mini-games (coffee, bug fix) are **not** planned.

### 8.8 Earlier task ideas `REFERENCE`

Replaced by the v3 stations. Kept as a source of mini-games.

- Make the presentation: spam X within a time limit. Future: screen intact / board smashed.
- Sleep: sleep or not. Future: fine / room wrecked. (Now covered by Station 3's "awake" logic.)
- Draw the game's art: a note gives a job with two ways to do it.
- Two sockets (top / bottom): the first slice. Station 1 grows it to 3.

## 9. Choices, randomness and endings

### 9.1 How the choices are recorded

- Each run keeps one choice per station.
- A record is 3 option IDs: one from {1, 2, 3}, one from {4, 5}, one from {6, 7, 8}. Example: {3, 5, 6}.
- Order of solving does not change the record.
- 3 × 2 × 3 = **18 possible records**.

### 9.2 What is random `ASSUMED(Q32)`

- **Shuffled every run:** which socket gives Fire / No power / Power.
- **Fixed:** Station 2 and Station 3 (their buttons say what they do).
- **Fixed:** the ending table (9.4). It is written over outcomes (1-8), never over sockets.
- Effect: the same socket can burn the room in one run and work in the next. That is the butterfly effect the team wanted (v2).

### 9.3 What the player actually does

This answers Q6 and Q8 under the assumption above.

1. Set each station.
2. Travel to the Future to see what the socket did this run.
3. Change choices until the Future looks like the ending he wants.
4. Submit at the door.

- The Future is the only way to learn which socket is which. That is why the player goes there.
- The endings are hidden at first. Finding all 6 is the replay goal.
- A returning player knows the ending table, but still has to find the safe socket again.

### 9.4 The 6 endings

| # | Record | Name | Type | Color in the diagram |
|---|---|---|---|---|
| I | 3 + 4 + 6 | Win with AI / don't get a job (Печелят с AI / нямат работа) | Good, with a twist `TBD(Q33)` | Yellow |
| II | 3 + 5 + 6 | Win without AI / get a job (Печелят без AI / имат работа) | Good | Green |
| III | 1 + 4 + 8 | Butterfly + tornado (Пеперуда + торнадо) | Secret | Red |
| IV | 2 + 5 + 7 | Lose, well-fed (Губят, но са наядени) | Bad, soft | Red |
| V | 1 + 5 + 7 | Get beaten up (Пребиват ги) | Bad | Red |
| VI | the other 13 | Lose (Губят) | Bad, fallback | Red |

- 2 positive endings (I and II). Answers Q11.
- Fire is never part of a win. It is part of the secret ending and of "beaten up". Answers Q7.
- The arrow from I to II in the diagram is read as a contrast only (with AI vs. without AI). No game logic `ASSUMED(Q38)`.
- Every named ending is one exact record. No partial matches.

### 9.5 All 18 combinations: cause → effect

Rule of thumb behind the table:

- A win needs **Power (3)** and **Cold (6)**. Power runs the laptops. Cold keeps you awake for the 24h deadline and keeps the AI server from overheating.
- The weird endings come from three causes stacking into one absurd effect.

| # | Record | Ending | Cause → effect (also usable as the lose line) |
|---|---|---|---|
| 1 | 1 4 6 | VI Lose | The AI finished the code. On a laptop. In a burning room. The cold AC lost to the fire |
| 2 | 1 4 7 | VI Lose | Fire plus the heater on max. The server boiled its last water and melted |
| 3 | **1 4 8** | **III Butterfly + tornado** | Fire = heat. The AI server boils its water = steam. AC off = window open. Hot, wet, rising air: perfect storm weather. A butterfly flies in and flaps once |
| 4 | 1 5 6 | VI Lose | You coded all night by hand. Then the room burned. The printed code burned first |
| 5 | **1 5 7** | **V Get beaten up** | Fire + trashed room + heat on max. Smoke and heat spread to the next rooms. Every team loses their work. They know who did it |
| 6 | 1 5 8 | VI Lose | Coding by hand in a burning room with no air. You passed out before the demo |
| 7 | 2 4 6 | VI Lose | No power, no AI. You prompted a black screen in a freezing room |
| 8 | 2 4 7 | VI Lose | No power, so the AI never answered. You sweated, waiting |
| 9 | 2 4 8 | VI Lose | No power, no AI, no air. Nothing happened. That was the problem |
| 10 | 2 5 6 | VI Lose | You coded by phone light, frozen. The laptops died before you could submit |
| 11 | **2 5 7** | **IV Lose, well-fed** | No power: the fridge dies and there is no hot water. Hot room: the food will spoil fast. No laptops, nothing to do. So you eat all the hackathon food. All of it |
| 12 | 2 5 8 | VI Lose | Hand-written code, no power to run it, no air. The judges couldn't read your handwriting |
| 13 | **3 4 6** | **I Win with AI / no job** | Power on. The AI writes everything. The cold room keeps the server alive. You win. Then the company hires the AI instead of you |
| 14 | 3 4 7 | VI Lose | The AI ran hot. The room ran hotter. The server crashed mid-demo |
| 15 | 3 4 8 | VI Lose | AC off, window open. The AI drank all the water and still overheated. Demo crashed |
| 16 | **3 5 6** | **II Win without AI / get a job** | Power on. You code by hand and wreck the room doing it. The cold keeps you awake to the deadline. You win, and they hire you |
| 17 | 3 5 7 | VI Lose | Too warm. You fell asleep on the keyboard and missed the 24h deadline |
| 18 | 3 5 8 | VI Lose | Stuffy room, open window, pigeons. You ran out of time |

Near misses (one choice away from a special ending), useful for hints and playtests:

| Ending | Its record | One change away (VI unless marked) |
|---|---|---|
| I | 3 4 6 | 1 4 6, 2 4 6, 3 5 6 (= II), 3 4 7, 3 4 8 |
| II | 3 5 6 | 1 5 6, 2 5 6, 3 4 6 (= I), 3 5 7, 3 5 8 |
| III | 1 4 8 | 2 4 8, 3 4 8, 1 5 8, 1 4 6, 1 4 7 |
| IV | 2 5 7 | 1 5 7 (= V), 3 5 7, 2 4 7, 2 5 6, 2 5 8 |
| V | 1 5 7 | 2 5 7 (= IV), 3 5 7, 1 4 7, 1 5 6, 1 5 8 |

- I ↔ II differ only in Station 2. IV ↔ V differ only in Station 1. Nice for the pitch: one socket decides "fed" vs. "beaten up".

### 9.6 How each ending looks on screen

Each ending shows an illustration, a title, any body text supplied by the source, and the counter.

| # | Scene | Title | Text | Art file | Extra |
|---|---|---|---|---|---|
| I | Illustration in `image4.png` | Win with AI, don't get a job | "Huh. We actually finished everything. The project works, the servers are alive... and I think my fingers just froze to the keyboard. Anyway, apparently AI did such a good job that nobody needs to hire me." | `End_I_WinWithAi.png` | "So close. Try again?" `TBD(Q33)` |
| II | Illustration in `image6.png` | Win without AI, get a job | "Wait... we actually did it? No AI, no shortcuts, just pure human suffering. Look at that! The project works! And someone left a job offer on the desk. Finally, my questionable life decisions are paying off." | `End_II_WinGetJob.png` | Confetti |
| III | Illustration in `image2.png` | Butterfly + Tornado | "Okay... why is there a tornado in our room? And why is that butterfly just casually flying around like it pays rent here? I swear this place was normal five minutes ago. Actually, no. I don't think it ever was." | `End_III_ButterflyTornado.png` | Secret badge. Screen shake |
| IV | Illustration in `image5.png` | Lose, but well-fed | "Well... the project is dead. The deadline is gone. I don't even know what day it is. But look at all this food! Honestly, I may have lost the hackathon, but I have never eaten this well in my life." | `End_IV_LoseWellFed.png` | "Try again" |
| V | A student sits in the burning room saying "This is fine." | Get Beaten Up | "I don't want to talk about what happened here. There's a shoe print on the ceiling, my laptop is in three different locations, and I think someone is still looking for me. At least the presentation is over." | `ThisIsFine.png` | "Try again". Screen shake |
| VI | Illustration in `image1.png` | Lose the Hackathon | — | `End_VI_BasicLose.png` | "Try again" |

Source: ENDINGS.docx (2026-11-28). Newest source wins.

Ending V uses the later `ThisIsFine.png` illustration supplied for that ending.

### 9.7 End screen and replay

- The ending scene plays.
- Art I-IV already contain the ending's title, so the screen hides the separate title for them. V (`ThisIsFine.png`) and VI show the title. An ending with no body text (VI) shows none.
- Text: "X / 6 endings found". It persists across runs.
- Every ending, good or bad, offers the same "Press E to play again" (A on a gamepad) and a Replay button.
- Restart = a new run with a new socket shuffle.
- **Hackathon clock:** each run is timed from the moment play starts to the submit. The clock stops on the intro and the ending. The ending screen shows "Submitted in m:ss" with the record for that ending, "First record set!" or "New hackathon record!". Records are kept per ending, next to the found flags, and Ctrl+Shift+F9 clears both.
- The main menu's Endings button opens the gallery, in order I-VI, with "X / 6 found" in the heading. A found ending shows its art and "Fastest submit m:ss". A hidden ending is darkened, with a big "?" and a riddle:

| # | Riddle |
|---|---|
| I | The code writes itself. So who needs you? |
| II | No shortcuts. Just pure human suffering. Someone is hiring. |
| III | One flap of tiny wings in a burning, steaming, windy room. |
| IV | You lose the hackathon, but you never go hungry. |
| V | This is fine. The teams next door disagree. |
| VI | The easiest way to fail a hackathon. |
- In the hackathon presentation, the team shows the endings the audience did not find.

## 10. What the Future looks like on screen

### 10.1 One layer per station

The Future = the default room + 3 overlay layers. Exactly one layer per station is on (after it is set).

| Station | Screen zone it may change | Layers |
|---|---|---|
| 1 Outlet | Lights (global tint), outlet wall, monitors | Fire / Dark / Lit |
| 2 AI | Server corner, water cooler, floor clutter | Steam + empty cooler / Trashed room |
| 3 AC | Window, AC unit, the NPC's clothes and pose | Frost + blanket / Heat haze + sweat / AC off + open window |

- Each station owns its own zone. So any 3 layers can stack without drawing over each other.
- The NPC's look comes from Station 3 only (blanket / sweat / normal). Station 2 adds props around him (red-eye coffee cups or a relaxed laptop). This avoids 18 NPC variants.
- Lighting: "Dark" (2) dims the whole room. "Fire" (1) adds an orange glow. Fire + anything still reads as fire.
- An unset station shows its default (nothing special).

### 10.2 Example Futures

```
Record 3 5 6 (Win, get a job)       Record 1 4 8 (Secret)
+----------------------------+      +----------------------------+
| *frost* [AC: COLD, icicles]|      | [window OPEN] [AC: OFF]  ^^|
| lights ON                  |      | fire glow everywhere     ^^|
| [server]                   |      | [server ~~steam~~]         |
|  pizza  paper    [desk]    |      | [cooler: EMPTY]  [desk]    |
|  boxes  broken   NPC in a  |      |   papers drifting in the   |
|         chair    blanket   |      |   draft         [beanbag]  |
|              [beanbag]     |      |                            |
+----------------------------+      +----------------------------+
  ^^ = flames
```

### 10.3 Ending foreshadowing `STRETCH` `TBD(Q34)`

When all 3 parts of a special record are set, the Future shows one extra cue:

| Ending | Cue in the Future |
|---|---|
| I | A tie lies on top of the server rack |
| II | A letter with a company logo on the desk |
| III | A butterfly sits on the open window |
| IV | A tower of pizza boxes by the fridge |
| V | Angry faces behind the door's glass |

- Pro: the Future becomes a real preview, and the player can aim for an ending.
- Con: makes the secret less secret.

## 11. How the butterfly effect shows

1. Small action, big result: plug in a charger → the room burns.
2. Delay: the action shows nothing in the Now. The result is seen only in the Future.
3. Stacking: three small choices add up to one shared future.
4. Unpredictability: the same socket gives a different result in a different run.
5. The ending depends on the whole set of choices, not on one (IV vs. V differ by one socket).
6. The literal butterfly: fire + steam + an open window, and one butterfly makes a tornado.

## 12. Camera and presentation

- 2D, top-down view.
- One screen. No split screen, even in 2-player mode.
- Stations are pop-ups over the room.
- Now and Future: one shared room, two visual layers, swapped behind a fade (ARCHITECTURE D3).
- The camera follows the player (ARCHITECTURE D12).
- Art style: an early sketch was described as looking a bit like a Minecraft bed. Style, artist and assets: `TBD(Q29)`

Audio is synthesized by `tools/audio/generate_audio.py`. Both times play hard-techno loops of the same length (§13.2b). Now is bright, Future is dark and heavier. Short cues mark inputs and challenge results, and each ending tone has its own stinger. The Now TV can swap the music for one of four channels.

The Future fire is an animated flame loop on the table. The table, laptops and energy drinks use the artist's sprites.

## 13. Controls

### 13.1 First version

- Single player.
- Keyboard or an Xbox-style gamepad (ARCHITECTURE D7). Pressing A on Single Player starts on that gamepad; E, Enter or Space starts on the keyboard. The player then follows the device used last: a key press switches to the keyboard, a button or a clear stick push switches to the gamepad. Prompts and hints follow the device (E/Esc on the keyboard, A/B on the gamepad). F1 and F9 stay keyboard-only debug keys (development builds). `TBD(Q26)`
- Actions: move, interact, choose an option (↑/↓), confirm, back, and station-specific inputs (e.g. mash).
- Demo operator keys, in every build: hold Esc (or Start on a gamepad) for 2 seconds to abandon the run and go back to the main menu, with a bar "Hold Esc / Start: main menu" that appears after a short delay (on the main menu itself the hold does nothing; the game never closes from the keyboard or pad, Alt+F4 closes the window); Ctrl+Shift+F9 resets the found endings and shows a short notice.
- The player controls the student they picked (§13.2b). There is no NPC teammate any more.
- The menus and the ending screen also have mouse buttons (Single Player, Co-op, Endings, Back, Replay). In the build the cursor appears when the mouse moves and hides after 3 seconds of rest.

### 13.2 Local co-op

- Both players share one screen, room, time layer, and run. The intro offers Single Player or Co-op. Whoever picks Co-op is P1, and P2 joins with the next press on a free device: two gamepads, a gamepad and the keyboard, or one shared keyboard (WASD + E + Esc on the left, arrows + Enter + Backspace on the right).
- The camera follows the midpoint of the two players. Each player has their own station input and a color-coded prompt. The mode and pairing carry over when the ending restarts the game.
- Either player can use the beanbag to take both players to the Future or back. Close any station popup or dialog before traveling.
- Once the required choices are complete, both players must overlap the door. The player who presses Interact controls confirmation and the ending.
- Co-op challenges use a visible countdown. Timing and Mash start at 10 seconds. Key Sequence and Charge & Release start at 8 seconds.
- Every station needs both players in co-op, including the whiteboard. Both stand at the station and both press Interact. The first press marks the station ready ("P1 ready, partner press to start (1/2)"); nothing opens and both can still move. Pressing again, or walking away, cancels it. While one station waits, the partner cannot start a different one. When the partner presses at the same station, it opens for both and both stay in place until it ends. The first player to press is the **owner**: they pick the option and play its challenge. The partner is the **helper** and plays a different game in parallel, or watches ("P1 is choosing") at a station with no helper game. Esc on either side closes the station for both.
- Both join together, so the helper waits with "Waiting for your partner to choose" until the owner picks. Then one shared countdown starts. The choice commits once, when both players succeed in time.
- Timeout: "Too slow!", then both players restart in place with fresh content and a fresh countdown. A pending dial release is discarded. Esc or B by either player cancels the whole session and changes nothing.
- Only one station runs at a time. The other stations show "Finish Build the project first" until it ends.
- Re-picking the option that is already set, or an option with no challenge, commits at once with no helper. The whiteboard has no challenge and commits at once.

| Station | Owner option | Owner challenge | Helper game |
|---|---|---|---|
| 1 Outlet | each socket | Timing Bar | **Hold & Balance** |
| 2 AI | Prompt the AI | Key Sequence | **Key Sequence**: own arrows, different from the owner's at every position, re-rolled together on restart |
| 2 AI | Code it myself | Button Mashing | **Button Mashing**: own bar, both bars must fill |
| 3 AC | the dial | Charge & Release | **Hold & Balance** |

- Hold & Balance: hold Submit to push a marker up the track, release to let it fall. Keep it inside the target zone (0.28 of the track, random position per attempt) for 3.0 s in total to fill the meter. Outside the zone the meter drains at half speed. A normal player finishes in about 4-5 s. An idle player never does.
- The shared countdown uses the smaller of the owner and helper limits: Outlet 10 s, Prompt the AI 8 s, Code it myself 10 s, AC 8 s. Helper kinds and limits are data on the station popup prefabs.

### 13.2b Students, lounge and TV (wave 6)

- After choosing the mode, each player picks one of five students: Pink Hair (the original hero), Green Cap, Overalls, Orange Hoodie, Purple Dress. In co-op, each player picks on their own device, and they cannot pick the same student. A confirmed pick stays. Esc / B or the Back button returns to the mode menu, and in co-op this also removes P2, who joins again from the menu. A restart keeps the picks and skips the menu.
- The students nobody picked sleep in the room with floating Zs: on the blue, green and orange beanbags in the lounge, and the fourth (single player only) head-down at the desk. They stay asleep in both times.
- **Poke a sleeper** (E / A, prompt "Poke Green Cap"): they stir for a second, the Zs stop, and they mumble a line in the message bar. Which lines they pick depends on the moment. The Now lines never say which socket is safe (§14): the Future stays the only way to learn that.

| When | Example lines |
|---|---|
| Now, no station set yet | "...three jobs... the socket... the server... the AC... zzz..." · "...the pink beanbag... one nap and you see tomorrow..." · "...whatever you plug in... we only find out later..." |
| Now, some stations set | "...you can redo a job... nothing is final until the door..." · "...peek at the future before you submit... trust me..." |
| Now, all stations set | "...all done? ...then go knock on the door..." · "...submit it... before the deadline eats us..." |
| Now, no naps left (added) | "...no more naps for you... the beanbag is mine now..." · "...you've seen enough of tomorrow... trust it..." |
| Future: Fire | "...why is it so warm... and so orange..." · "...this is fine... zzz... this is fine..." |
| Future: No power | "...who turned off the sun..." · "...my laptop died before I did..." |
| Future: Laptops charged | "...100% battery... the sweetest dream..." |
| Future: AI drank the water | "...the server is drinking... so thirsty..." · "...the water cooler is empty... was it the AI?..." |
| Future: Room trashed | "...pizza... papers... I'm sleeping on a keyboard..." |
| Future: Cold / Hot | "...so cold... who stole my blanket..." / "...so hot... I'm melting into the beanbag..." |
| Future: AC off, window open | "...who opened the window..." · "...a breeze... and something with wings..." (a nudge toward the secret ending) |
| Future: whiteboard line | "...\"It works on my machine\"... who wrote that on the board?..." |
| Future, nothing set | "...tomorrow looks just like today... boring... do something..." |
| Any time, per student | Green Cap: "...my thinking cap is thinking... without me..." · Overalls: "...I can fix it... I just need more tape..." · Orange Hoodie: "...hood up... deadline down..." · Purple Dress: "...I made the slides... you present them..." · Pink Hair: "...pink hair... pink beanbag... pink dreams..." |
| Poked 3 times in a row | "...five more minutes..." · "...poke me again and I push straight to main..." · "...ZZZ! ...go away..." |

- In the Future a sleeper mixes lines for every consequence that is showing, so poking around is a second way to read the room. A line never repeats twice in a row.
- Spoken and flavor lines (sleepers, fridge, pizza, plant, coffee, bin, nap notices) appear in a light speech bubble, with the speaker's name on the first line. The bubble always sits above the dark interaction prompts (above both in co-op), so a line and a prompt never overlap.
- The NPC student is gone from the room, in the Now and in the Future. AC outcomes read through frost, heat haze and the open window.
- The lounge TV works in the Now only: Interact steps Off → Lo-fi → Chiptune → Jazz → Synthwave → Off. A channel replaces the Now music; the Future keeps its own music and shows the TV broken.
- Both times play original hard-techno loops at 150 BPM, 16 bars each. They follow the spirit of hard-techno remixes, with no copied melody. The Now is brighter and lighter: bouncy offbeat bass, a clean high riff over A–D–C–G, rising arpeggio stabs. The Future is darker and driven: rumble kick, a minor rave riff and hoover stabs. The loops match in length, so a trip keeps the beat and only the mood changes. The TV channels still replace the Now loop. Art for the TV and the sleeping poses is placeholder.

### 13.3 Custom hardware `STRETCH`

- A second controller built on an Arduino.
- Parts on hand (v1): Arduino, a shield, 3 buttons, a potentiometer, maybe a stepper motor.
- Fits the new design well: 3 buttons = 3 sockets or the remote's 3 buttons. The potentiometer = the AC dial.
- Board model: `TBD(Q27)`
- Is hardware scored by the judges? `TBD(Q2)`
- The first thing cut if time runs out: this controller.

## 14. Information given to the player

- No notes, no riddles for now (v2).
- The stations themselves are the hint: an outlet, a laptop with "AI?", an AC remote.
- The Future is the feedback. It shows what each choice did this run.
- v1 noted a problem: a note that gives the correct answer turns the task back into right/wrong.
- How the player knows where to start: `TBD(Q23)`. Proposal: the interaction prompt on each station ("E: Plug in the charger").

## 15. Length and replayability

- One run: about 3-6 minutes for 3 stations (fewer tasks than v2, plus Future checks).
- Replayability comes from:
  - 6 endings and a "found X of 6" counter, with riddles for the hidden ones in the gallery
  - a fastest-submit record per ending
  - a new socket shuffle every run
  - a secret ending to discover

## 16. Scope

| Tier | Content |
|---|---|
| Must (first version) | Graphics (it must look finished even if little works), movement and interaction, 3 stations, travel to the Future, one Future layer per option, the door, endings I, II, VI |
| Then | Endings III, IV, V. Lose lines per record |
| Later | Ending foreshadowing, multiplayer, custom hardware |
| Cut first if late | The custom controller |

## 17. Reference: the escape-room idea (not chosen)

`REFERENCE`. The other board from v1. It may supply task mechanics.

- Two players: one in the Past, one in the Future. They work together across time.
- A chain of puzzles: cut a tree → a key behind the tree → a safe with a code → a key for the door.
- Safe: a symbol code. A sheet maps symbols to digits; colors give the order.
- A code written on a wall only in the Future. A window. A flashlight found under the bed lights up the code.
- A clue behind a picture (a screwdriver).
- A smaller second room behind a code-locked door.
- Why it was set aside: too linear. One fixed path, true/false locks. The chosen idea gives different outcomes instead.
- What survived into v2: "a code visible only in the Future, used in the Now". `TBD(Q19)`

## 18. Glossary

- **Local co-op** — Two players, on gamepads, the keyboard or both, share a screen, room, time layer, and run.
- **Owner / helper** — In co-op, the first player to press at a station picks and plays the challenge. The partner, who pressed second, helps with a parallel game or watches.
- **Station session** — One co-op attempt at a station, from the owner's pick to one commit or a cancel.
- **Hold & Balance** — The helper game: hold to lift a marker, release to let it fall, and keep it in the zone to fill a meter.

| Term | Meaning here |
|---|---|
| Now | The present-time room, where stations are used (also called "the past" in the recordings) |
| Future | The same room later, where consequences are visible |
| Station / task | A hackathon job on one object, with 2 or 3 options |
| Option | One choice at a station. IDs 1-8 in the v3 diagram |
| Outcome / consequence | What an option does, visible in the Future (Fire, No power, Cold, ...) |
| Record | The set of 3 outcomes in a run, e.g. {3, 5, 6} |
| Run | One playthrough from the intro to the ending screen |
| Shuffle | What is drawn at the start of a run: which socket gives which outcome |
| Ending | One of the 6 final outcomes (I-VI) |
| Near miss | A record one choice away from a special ending |
| Juice | Small feedback effects that make actions feel good (sparks, sound, shake) |

## 19. Open specifics (index)

Full questions are in `CLAUDE.md` → "Open questions".

- Theme and judging: Q1, Q2, Q3
- Randomness and endings: Q5, Q10, Q32, Q33, Q34, Q35, Q38
- Stations: Q16, Q19, Q30, Q31, Q36, Q37, Q39, Q40
- Start, first steps: Q20, Q23
- Lore: Q24
- Controls and hardware: Q26, Q27
- Team and art: Q28, Q29
