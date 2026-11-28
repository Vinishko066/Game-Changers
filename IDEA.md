# IDEA.md: The Game

Markers used in this file:

- `TBD(Qn)`: a specific not decided yet. `Qn` = the matching question in `CLAUDE.md` → "Open questions".
- `STRETCH`: not in the first version. Built only if time allows.
- `REFERENCE`: an idea that was discussed and set aside. Kept for inspiration.

---

## 1. Pitch

One room, two times.
Two students are stuck in a hackathon.
They do the hackathon's tasks in the **Now**.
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
- Heroes: 1 student who signed up for a hackathon. He don't know what's going on and try to cope on his own.
- Goal (one sentence): get through the hackathon and see which ending you get.
- Time travel: the heroes move between the Now and the Future to see how their actions played out.
- Both heroes are always in the same time. They are never split between Now and Future.
- Why they can travel in time: not defined. `TBD(Q24)`
- Hero names: no name just character.

## 4. Tone

- Funny and absurd. Logic is not the point. Fun is.
- Consequences are big and silly on purpose. A wrong socket burns the whole room down.
- The room should feel familiar: laptops, chargers, sleep deprivation, a presentation due, AI vs. coding by hand.
- Language: English (v2 said "maybe").
- Humor level for the audience (the judges are a company)

## 5. The world: one room, two times

### 5.1 The two rooms

| | Now | Future |
|---|---|---|
| What it is | The team room during the hackathon | The same room later, at the end of the hackathon |
| What happens there | All tasks are done here | Consequences of the choices are visible here |
| Player actions | Move, interact, do tasks | Look around. No actions for now |
| Changes over a run | Only the task objects change state | Changes after every task, based on its choice |

- The two rooms share one layout. Same walls, same furniture positions.
- The Future starts as a "default" version of the room. Each choice adds a visible change to it.
- Several changes can be visible at once. Example: the room burned (socket) and the room wrecked (no sleep) → fire and a wrecked room together.
- Wish (v2): give the Future room its own actions, because "only watching is boring". `STRETCH` `TBD(Q16)`
- Idea (v2): a code that exists only in the Future is used in the Now. Example: a code written on a wall in the Future opens a safe in the Now. `TBD(Q19)`
- Idea (v2): each run starts in the Future room, and the note found there is different each time. `TBD(Q20)`

### 5.2 Objects in the room

Mentioned across the recordings. The final set depends on the final tasks. `TBD(Q13)`

| Object | Role |
|---|---|
| Two wall sockets (top and bottom) + laptop charger | Task: charge the laptops |
| Laptops / desk | Task: build the project |
| Screen / whiteboard | Task: presentation. In the Future it is either intact or smashed |
| Bed / beanbag ("барбарон") | Sleep spot. Way to travel in time and/or a sleep task `TBD(Q21)` |
| Window | Possible way in for the butterfly in the secret ending `TBD(Q9)` |
| Door | Room exit. Whether consequences can block it: `TBD(Q18)` |
| Safe | Only if the "code from the Future" idea is used `TBD(Q19)` |
| Travel spot (portal in a corner / floor pad) | Alternative to the bed for time travel `TBD(Q21)` |

### 5.3 Butterfly in the world

- The butterfly is the theme's symbol.
- It appears in the secret ending: it flies into the room right before the win.
- v1 idea: one choice is "open the window", and the open window lets the butterfly in.
- v2 alternative: a butterfly placed inside the game somewhere.
- Whether it is visible before the secret ending:

## 6. Core loop

```
            +-----------------------------------------------+
            |                                               |
            v                                               |
   [NOW room] -- walk to a task --> [Task pop-up]           |
       |                              | pick option A or B  |
       |                              v                     |
       |                        choice recorded             |
       |                              |                     |
       |<-----------------------------+                     |
       |                                                    |
       |-- go to the travel spot (optional) --> [loading] --+--> [FUTURE room]
       |                                                    |     shows the consequences
       |                                                    |     of all choices so far
       |<----------------------- travel back --------------------+
       |
       +-- all 3 tasks done --> evaluate the choices --> [ENDING screen] --> restart
```

- Visiting the Future is optional. The player is not forced to look.
- Exact end trigger (right after the 3rd task, or a final action):

## 7. Game states

```
 BOOT --> INTRO --> NOW_EXPLORE <--> TASK_POPUP
                       |   ^
              travel   v   |  travel
                    LOADING
                       |   ^
                       v   |
                  FUTURE_EXPLORE

 NOW_EXPLORE --(3 tasks done)--> EVALUATE --> ENDING_SCREEN --> (restart) --> BOOT
```

| State | What the player sees and can do |
|---|---|
| BOOT | A new run starts. The run's random setup is drawn (see 9.3) |
| INTRO | Start of the run. Content:  |
| NOW_EXPLORE | Top-down Now room. Move, interact with objects |
| TASK_POPUP | A pop-up over the room. The task's mini-interaction and the A/B choice |
| LOADING | Transition between times. E.g. the hero falls asleep on the beanbag, a loading screen, then the other room `TBD(Q21)` |
| FUTURE_EXPLORE | Top-down Future room. Move and look. No task interactions for now |
| EVALUATE | Invisible. The set of choices is matched to an ending |
| ENDING_SCREEN | The ending scene, its text, and "You found X of 4 endings" |

## 8. Tasks

### 8.1 What a task is

- A task is one of the hackathon's jobs. Example: charge the laptops, build the project, make the presentation.
- There are **3 tasks**. v1 began with 4 and cut one because the combinations grew too fast.
- Each task has **exactly 2 outcomes** (A or B).
- Neither outcome is "wrong" the way a failed escape-room lock is. Both are valid. They lead to different futures.
- Contrast (v1): an escape-room safe is true/false, open or closed. Here a task is 1 or 2.
- Each task has a small physical interaction (choose a direction, spam a button, turn a knob).
- The order of the tasks does not matter. Any task can be done first.
- The task itself does not have to be clever. One input from one place, maybe another input from another place. Mash a button, scroll something. The point is that the tasks work.
- Redoing a task after seeing the Future: `STRETCH` (v2 "future extension"). `TBD` (not yet in CLAUDE.md)
- Can the player fail a task's interaction (not mash fast enough)? `TBD(Q16)`

### 8.2 Opening a task

- The hero walks to the task's object and presses interact.
- A pop-up opens over the room, on the same screen. The task is played inside the pop-up.
- In 2-player mode both heroes must stand at the same task to start it, then play it together. `STRETCH`

### 8.3 Task list

The final list is not decided. `TBD(Q13, Q14)`
Below are the tasks as discussed. The numbers in brackets are the option IDs from v1 (see 9.1).

#### Task: Charge the laptops (the socket)

- Object: two wall sockets, top and bottom. Next to them is a laptop charger.
- Options: plug into the **top** socket or the **bottom** socket.
- Interaction (single player): choose up or down with the controller, then perform the "plug in" action.
- Interaction (2 players): player 1 chooses up or down on the controller. Player 2 turns a potentiometer to push the plug in. `STRETCH`
- Future, safe socket: the room is fine. Laptops charged.
- Future, faulty socket: the room is on fire.
- Which socket is faulty is random per run. In one run the top one is safe, in the next run the bottom one can be.
- In the Now nothing visible happens when you plug in. The effect shows only in the Future.
- v1 idea of a vague note next to the socket ("the northern one, relative to the wind"). v2: no notes for now. `TBD(Q23)`

#### Task: Build the project

- Options: write the code **by hand** or **prompt it with AI**.
- Future, by hand: both heroes are completely exhausted and have trashed the room.
- Future, AI: the project is finished, but with some other outcome. `TBD(Q15)`
- Interaction: `TBD(Q14)`. One idea mentioned for coding: press buttons very fast (spam).

#### Task: Make the presentation (from v1)

- Options: the presentation gets done / does not get done.
- Interaction: spam a button (X) within a time limit. Reaching the required press count = presentation done.
- Future, done: the screen / whiteboard is intact.
- Future, not done: someone got angry and smashed the board. The board is gone.
- Whether a failed spam = option B, or is a separate fail state: `TBD(Q16)`

#### Task: Sleep (mentioned, may be replaced)

- v1: you have to sleep during the hackathon.
- v1 Future: if you manage to sleep, all is fine. If not, everyone is irritable and the room gets wrecked.
- v2: "there is a task for the bed, but we may change it". The bed / beanbag is also the travel trigger, which conflicts. `TBD(Q13, Q21)`

#### Task: Draw the game's art (mentioned in v1)

- The player reads a note telling them to do something, and has two ways to do it.
- Details: `TBD(Q14)`

## 9. Choices, randomness and endings

### 9.1 How the choices are recorded

- Each run keeps a record of the 3 choices.
- v1 representation: every option has a number. Task 1 = options 1/2, Task 2 = 3/4, Task 3 = 5/6. A run's record is the 3 numbers picked. Example: {2, 3, 6}.
- Order of solving does not change the record (v2). {2, 3, 6} done in any order is the same run.
- 3 tasks × 2 options = 8 possible records.

### 9.2 Luck is the design

- The player does not know which option leads where. That is intentional.
- The butterfly effect, as the team read it: an understandable input, but the same input does not always give the same result.
- So the same action (plug into the top socket) can lead to different consequences in different runs.
- What the player can do to steer toward the win, if anything: `TBD(Q6)`
- Whether the Future helps the player decide: `TBD(Q8)`
- Whether a visibly "bad" consequence (fire) can still be part of a winning set: `TBD(Q7)`. v2 said the fire might be part of the "right" choices.

### 9.3 What is randomized per run

At BOOT, a new random setup is drawn. Discussed so far:

- Which option of each task gives which Future consequence (e.g. which socket is faulty).
- Which choice records lead to which ending ("the winning combinations"). In v1 this is hidden data: constants not shown to the player, regenerated on every start.
- Whether both are randomized, or only one: `TBD(Q5)`
- v1 claimed "120 possible games". That number is not verified against the rules above.

### 9.4 Evaluation

- After the 3rd task, the record is matched against the run's ending table.
- v1: "all other combinations lead to the bad ending".
- v1 also: you don't need everything "right" to win. Two right choices may be enough. If all three are right, you may "mess up". This suggests the secret ending.
- The full mapping from the 8 records to the 4 endings: `TBD(Q4)`

### 9.5 The 4 endings (v2)

| # | Name | What happens | Type |
|---|---|---|---|
| 1 | Win | We win the hackathon. The project is done. Everything is OK | Good |
| 2 | Lose, but made friends | We lose the hackathon, but made friends along the way. (Replaced v1/v2 "everyone dies") | Bad / soft |
| 3 | Secret: butterfly + tornado | Everything goes well. Right before winning, a butterfly flies into the room. A tornado follows it and destroys everything | Secret |
| 4 | Basic lose | We lose the hackathon and go cry in the corner | Bad |

- Count: 1 good, 2 bad, 1 secret. v2 wanted one more positive ending. `TBD(Q11)`
- Win = a specific pattern of choices. Not a partial set. `TBD(Q4)`
- Secret trigger: `TBD(Q9)`
- Exact scene and text of each ending: `TBD(Q10)`
- Minimum for the first version: 2 endings.

### 9.6 End screen and replay

- The ending scene plays.
- Text: "You found 1 of 4 endings" (counter).
- Bad endings add "Try again".
- Restart starts a new run with a new random setup, so the same choices may lead elsewhere.
- In the hackathon presentation, the team shows the endings the audience did not find.

## 10. How the butterfly effect shows

1. Small action, big result: plug in a charger → the room burns.
2. Delay: the action shows nothing in the Now. The result is seen only in the Future.
3. Stacking: several small choices add up to one shared future (several changes in one room).
4. Unpredictability: the same action can have a different result in a different run.
5. The ending depends on the whole set of choices, not on one.
6. The literal butterfly: in the secret ending a butterfly causes a tornado.

## 11. Camera and presentation

- 2D, top-down view (v1).
- One screen. No split screen, even in 2-player mode.
- Tasks are pop-ups over the room.
- Now and Future live in one scene: two copies of the room at different coordinates (e.g. one at x = 0, the other at x = 50). Travel moves between them behind a loading screen, so the scene is never reloaded. The team said "whichever is easier".
- Art style: an early sketch was described as looking a bit like a Minecraft bed. Style, artist and assets: `TBD(Q29)`

## 12. Controls

### 12.1 First version

- Single player.
- One Xbox controller.
- Actions needed: move, interact (open a task / use an object), choose an option (e.g. up / down), confirm, close a pop-up, and the task-specific inputs (spam a button, turn a stick).
- Keyboard as a backup: v2 "rather no". `TBD(Q26)`
- In single player, does the player control one hero or both? Lore has 2 heroes. `TBD`

### 12.2 Two players `STRETCH`

- 2 players on one screen. 2 controllers.
- Both heroes move together. Both must reach the same task to start it.
- Tasks split their input: each player gives a different part. Example: the socket (one picks, one plugs in).
- v1: the design works for 1 or 2 players. The 2-player version only adds a second input.

### 12.3 Custom hardware `STRETCH`

- A second controller built on an Arduino.
- Parts on hand (v1): Arduino, a shield, 3 buttons, a potentiometer, maybe a stepper motor.
- Example use: turning the potentiometer pushes the charger into the socket.
- Board model: `TBD(Q27)`
- Is hardware scored by the judges? `TBD(Q2)`
- The first thing cut if time runs out: this controller.

## 13. Information given to the player

- No notes, no hints, no riddles for now (v2).
- v1 had an intro note that vaguely pointed at the target combination and notes next to tasks. Set aside in v2.
- v1 noted a problem: a note that gives the correct answer turns the task back into right/wrong.
- How the player knows where to start: `TBD(Q23)`

## 14. Length and replayability

- One run: about 5-10 minutes for 3 tasks.
- Replayability comes from:
  - 4 endings and a "found X of 4" counter
  - a new random setup every run
  - a secret ending to discover

## 15. Scope

| Tier | Content |
|---|---|
| Must (first version) | Graphics (it must look finished even if little works), movement and interaction, tasks (at least 2), travel to the Future, cause → effect (different outcomes for different choices), an end screen / lose screen, at least 2 endings |
| Then | More endings (up to 4) |
| Later | Multiplayer, custom hardware |
| Cut first if late | The custom controller |

## 16. Reference: the escape-room idea (not chosen)

`REFERENCE`. The other board from v1. It may supply task mechanics.

- Two players: one in the Past, one in the Future. They work together across time.
- A chain of puzzles: cut a tree → a key behind the tree → a safe with a code → a key for the door.
- Safe: a symbol code. A sheet maps symbols to digits; colors give the order.
- A code written on a wall only in the Future. A window. A flashlight found under the bed lights up the code.
- A clue behind a picture (a screwdriver).
- A smaller second room behind a code-locked door.
- Why it was set aside: too linear. One fixed path, true/false locks. The chosen idea gives different outcomes instead.
- What survived into v2: "a code visible only in the Future, used in the Now". `TBD(Q19)`

## 17. Glossary

| Term | Meaning here |
|---|---|
| Now | The present-time room, where tasks are done (also called "the past" in the recordings) |
| Future | The same room later, where consequences are visible |
| Task / puzzle | A hackathon job with 2 outcomes |
| Option | One of the 2 outcomes of a task (A/B, or IDs 1-6) |
| Record | The set of the 3 options picked in a run |
| Run | One playthrough from BOOT to the ending screen |
| Random setup | What is drawn at BOOT: which option does what, and which records win |
| Consequence | A visible change in the Future room caused by one option |
| Ending | One of the 4 final outcomes |
| Juice | Small feedback effects that make actions feel good (sparks, sound, shake) |

## 18. Open specifics (index)

Full questions are in `CLAUDE.md` → "Open questions".

- Theme and judging: Q1, Q2, Q3
- Ending mapping and randomness: Q4-Q12
- Final tasks and their details: Q13-Q19
- Start, travel, order, first steps: Q20-Q23
- Lore and butterfly: Q24, Q25
- Controls and hardware: Q26, Q27
- Team and art: Q28, Q29
- One hero or two in single player: not yet in CLAUDE.md
