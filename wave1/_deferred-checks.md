# Wave 1 deferred / human checks

Local mode: the user asked for no confirmation, so [Human] checks are collected here instead of blocking.

| Task | Check | Steps | Expected | Result |
|---|---|---|---|---|
| T01 | 6 | Open `Main.unity`, Play. Walk to the outlet, press E. Press ↑/↓. Press E. Press F1. | Popup shows 2 sockets; highlight moves and stops at the ends (no wrap); E closes; F1 shows the chosen option for ChargeLaptops. | pending |
| T03 | 6 | After W01 (ChoiceListPopup prefab + tasks): Play, press E at Station_Server and Station_AC. Use ↑/↓ and ←/→. Press E. F1. Then open again and press Esc. | List shows OptionCount entries (2 / 3); highlight moves on both axes and stops at the ends; E closes, F1 shows the choice; Esc closes with no change. | deferred (needs wiring) |
| T03 | 7 | After W01 (Future holders): Play, travel to the Future before setting the AC, then set the AC and travel again. | Default NPC (Fut_S3_Unset_NpcDefault) visible before the AC is set, hidden after. | deferred (needs wiring) |
| T04 | 7 | After ChoiceListPopup.prefab exists (W01): run GameChangers/Content/Build v3 content, then Preview v3 content. Play, press F1. | Second Preview: `0 create, 0 update, 0 rename`. F1 shows 3 tasks with 3 / 2 / 3 options. | deferred (needs wiring) |
| T05 | 6 | After Build v3 content (W01): run EditMode tests. | Every `V3ContentAssetTests` test passes (none ignored). | deferred (needs wiring) |
