# Wave 1 deferred / human checks

Local mode: the user asked for no confirmation, so [Human] checks are collected here instead of blocking.
W01 (scene wiring) is done, so every check below can be run now.

| Task | Check | Steps | Expected | Result |
|---|---|---|---|---|
| T01 | 6 | Open `Main.unity`, Play. Walk to the outlet (Station_Socket), press E. Press ↑/↓. Press E. Press F1. | Popup shows 3 sockets (top / middle / bottom; ChargeLaptops now has 3 options after W01); highlight moves and stops at the ends (no wrap); E closes; F1 shows the chosen option for ChargeLaptops. | PASS (human playtest, 2026-11-29) |
| T03 | 6 | Play, press E at Station_Server and Station_AC. Use ↑/↓ and ←/→. Press E. F1. Then open again and press Esc. | List shows OptionCount entries (2 / 3); highlight moves on both axes and stops at the ends; E closes, F1 shows the choice; Esc closes with no change. | PASS (human playtest, 2026-11-29) |
| T03 | 7 | Play, travel to the Future before setting the AC, then set the AC and travel again. | Default NPC (Fut_S3_Unset_NpcDefault) visible before the AC is set, hidden after. | PASS (human playtest, 2026-11-29) |
| T04 | 7 | Build v3 content, then Preview v3 content. Play, press F1. | Second Preview: `0 create, 0 update, 0 rename`. F1 shows 3 tasks with 3 / 2 / 3 options. | Preview part PASS (orchestrator: `[preview] v3 content: 0 create, 0 update, 0 rename, 0 warnings`; tasks 3 / 2 / 3 via script eval). F1 part PASS (human playtest, 2026-11-29). |
| T05 | 6 | Run EditMode tests. | Every `V3ContentAssetTests` test passes (none ignored). | PASS (orchestrator: 21/21 passed; full suite 85/85) |
