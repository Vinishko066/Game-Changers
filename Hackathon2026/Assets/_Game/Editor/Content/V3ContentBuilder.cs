using System;
using System.Collections.Generic;
using System.IO;
using GameChangers.Core;
using GameChangers.Endings;
using GameChangers.Model;
using GameChangers.Tasks;
using GameChangers.Tasks.Challenges;
using GameChangers.Tasks.Popups;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GameChangers.EditorTools
{
    public static class V3ContentBuilder
    {
        private const string DataRoot = "Assets/_Game/Data";
        private const string ConfigPath = DataRoot + "/GameConfig.asset";
        private const string LegacyWinPath = DataRoot + "/Endings/Win.asset";
        private const string WinGetJobPath = DataRoot + "/Endings/WinGetJob.asset";
        private const string SocketPopupPath = "Assets/_Game/Prefabs/Popups/SocketChallengePopup.prefab";
        private const string AiPopupPath = "Assets/_Game/Prefabs/Popups/AiChallengePopup.prefab";
        private const string AcPopupPath = "Assets/_Game/Prefabs/Popups/AcDialPopup.prefab";
        private const string BoardPopupPath = "Assets/_Game/Prefabs/Popups/BoardPopup.prefab";
        private const string CoopHelperPath = "Assets/_Game/Prefabs/Popups/CoopHelperPopup.prefab";
        private const string CoopClockPath = "Assets/_Game/Prefabs/Popups/CoopSessionCountdown.prefab";
        private const string EndingArtRoot = "Assets/_Game/Art/Sprites/Endings/";
        private const string PlaceholderEndingArtRoot = "Assets/_Game/Art/Sprites/Placeholders/V3/Endings/";

        // Riddles on the darkened gallery cards, by ending id. They nudge without naming the choices.
        private static readonly System.Collections.Generic.Dictionary<string, string> GalleryHints = new()
        {
            ["win_with_ai"] = "The code writes itself.\nSo who needs you?",
            ["win"] = "No shortcuts. Just pure human suffering.\nSomeone is hiring.",
            ["butterfly_tornado"] = "One flap of tiny wings\nin a burning, steaming, windy room.",
            ["lose_well_fed"] = "You lose the hackathon,\nbut you never go hungry.",
            ["beaten_up"] = "This is fine.\nThe teams next door disagree.",
            ["basic_lose"] = "The easiest way\nto fail a hackathon.",
        };

        [MenuItem("GameChangers/Content/Preview v3 content")]
        public static void Preview() => Run(preview: true, confirm: false);

        [MenuItem("GameChangers/Content/Build v3 content")]
        public static void Build() => Run(preview: false, confirm: !Application.isBatchMode);

        public static void BuildFromCommandLine() => Run(preview: false, confirm: false);

        private static void Run(bool preview, bool confirm)
        {
            var config = AssetDatabase.LoadAssetAtPath<GameConfig>(ConfigPath);
            if (!config)
            {
                Debug.LogError($"Missing GameConfig at {ConfigPath}. Restore it before building v3 content.");
                return;
            }

            using var plan = new BuildPlan();
            try
            {
                Populate(plan, config);
                if (confirm && !EditorUtility.DisplayDialog(
                    "Build v3 content", $"{plan.ChangeCount} changes. Continue?", "Build", "Cancel"))
                {
                    return;
                }

                if (!preview)
                    plan.Apply();

                plan.Log(preview);
            }
            catch (InvalidOperationException error)
            {
                Debug.LogError(error.Message);
            }
        }

        private static void Populate(BuildPlan plan, GameConfig config)
        {
            plan.EnsureFolder(DataRoot + "/Consequences");
            plan.EnsureFolder(DataRoot + "/Tasks");
            plan.EnsureFolder(DataRoot + "/Endings");

            var roomOnFire = Consequence(plan, "RoomOnFire", "room_on_fire", "Room on fire");
            var powerOut = Consequence(plan, "PowerOut", "power_out", "Power out, no hot water");
            var laptopsCharged = Consequence(plan, "LaptopsCharged", "laptops_charged", "Laptops charged");
            var aiDrankWater = Consequence(plan, "AiDrankWater", "ai_drank_water", "AI drank the water");
            var roomTrashed = Consequence(plan, "RoomTrashed", "room_trashed", "Room trashed");
            var roomCold = Consequence(plan, "RoomCold", "room_cold", "Room cold");
            var roomHot = Consequence(plan, "RoomHot", "room_hot", "Room hot");
            var acOffWindowOpen = Consequence(plan, "AcOffWindowOpen", "ac_off_window_open", "AC off, window open");

            var boardLabels = new[]
            {
                "TODO: sleep", "AI will save us", "Deadline: yesterday",
                "Who ate my pizza?", "It works on my machine", "Hire us pls"
            };
            var boardLines = new ConsequenceDefinition[boardLabels.Length];
            for (int i = 0; i < boardLabels.Length; i++)
                boardLines[i] = Consequence(plan, $"BoardLine{i + 1}", $"board_line_{i + 1}", boardLabels[i]);

            var socketPopup = LoadPopup(SocketPopupPath);
            if (!(socketPopup is ChallengePopup))
                throw new InvalidOperationException($"Missing ChallengePopup at {SocketPopupPath}. Restore it before building v3 content.");

            var aiPopup = LoadPopup(AiPopupPath);
            if (!(aiPopup is ChallengePopup))
                throw new InvalidOperationException($"Missing ChallengePopup at {AiPopupPath}. Restore it before building v3 content.");

            var acPopup = LoadPopup(AcPopupPath);
            if (!(acPopup is DialPopup))
                throw new InvalidOperationException($"Missing DialPopup at {AcPopupPath}. Restore it before building v3 content.");

            var clock = AssetDatabase.LoadAssetAtPath<GameObject>(CoopClockPath);
            if (!(LoadPopup(CoopHelperPath) is CoopHelperPopup) || !clock || !clock.GetComponent<ChallengeCountdown>())
                throw new InvalidOperationException("Restore the co-op helper and countdown prefabs before building v3 content.");
            ValidateHelperSettings(socketPopup);
            ValidateHelperSettings(aiPopup);
            ValidateHelperSettings(acPopup);

            var boardPopup = LoadPopup(BoardPopupPath);
            if (!boardPopup)
            {
                plan.Warn("BoardPopup prefab missing: create it, then run Build again. " +
                    "The game will not start until WriteOnBoard has a popup prefab.");
            }

            var chargeLaptops = Task(plan, "ChargeLaptops", "charge_laptops", "Charge the laptops",
                new[] { "Top socket", "Middle socket", "Bottom socket" }, true, false, socketPopup,
                roomOnFire, powerOut, laptopsCharged);
            var buildProject = Task(plan, "BuildProject", "build_project", "Build the project",
                new[] { "Prompt the AI", "Code it myself" }, false, false, aiPopup, aiDrankWater, roomTrashed);
            var setTemperature = Task(plan, "SetTemperature", "set_temperature", "Set the AC",
                new[] { "Cold", "Hot", "Off" }, false, false, acPopup, roomCold, roomHot, acOffWindowOpen);
            var writeOnBoard = Task(plan, "WriteOnBoard", "write_on_board", "Write on the board",
                boardLabels, false, true, boardPopup, boardLines);

            var winWithAi = Ending(plan, "WinWithAi", "win_with_ai", "Win with AI, don't get a job",
                "\"Huh. We actually finished everything. The project works, the servers are alive... and I think my fingers just froze to the keyboard. Anyway, apparently AI did such a good job that nobody needs to hire me.\"",
                EndingTone.Good, "End_I_WinWithAi", 1, laptopsCharged, aiDrankWater, roomCold);
            var legacyWin = plan.PlanWinRename();
            var winGetJob = Ending(plan, "WinGetJob", "win", "Win without AI, get a job",
                "\"Wait... we actually did it? No AI, no shortcuts, just pure human suffering. Look at that! The project works! And someone left a job offer on the desk. Finally, my questionable life decisions are paying off.\"",
                EndingTone.Good, "End_II_WinGetJob", 2, new[] { laptopsCharged, roomTrashed, roomCold }, legacyWin);
            var butterflyTornado = Ending(plan, "ButterflyTornado", "butterfly_tornado", "Butterfly + Tornado",
                "\"Okay... why is there a tornado in our room? And why is that butterfly just casually flying around like it pays rent here? I swear this place was normal five minutes ago. Actually, no. I don't think it ever was.\"",
                EndingTone.Secret, "End_III_ButterflyTornado", 3, roomOnFire, aiDrankWater, acOffWindowOpen);
            var loseWellFed = Ending(plan, "LoseWellFed", "lose_well_fed", "Lose, but well-fed",
                "\"Well... the project is dead. The deadline is gone. I don't even know what day it is. But look at all this food! Honestly, I may have lost the hackathon, but I have never eaten this well in my life.\"",
                EndingTone.Bad, "End_IV_LoseWellFed", 4, powerOut, roomTrashed, roomHot);
            var beatenUp = Ending(plan, "BeatenUp", "beaten_up", "Get Beaten Up",
                "\"I don't want to talk about what happened here. There's a shoe print on the ceiling, my laptop is in three different locations, and I think someone is still looking for me. At least the presentation is over.\"",
                EndingTone.Bad, "End_V_BeatenUp", 5, new[] { roomOnFire, roomTrashed, roomHot },
                source: null, artOverridePath: "Assets/GraphicsMagi/ThisIsFine.png");
            var basicLose = Ending(plan, "BasicLose", "basic_lose", "Lose the Hackathon",
                string.Empty,
                EndingTone.Bad, "End_VI_BasicLose", 6);

            plan.Edit(ConfigPath, config, isNew: false, fields =>
            {
                fields.References("tasks", chargeLaptops, buildProject, setTemperature, writeOnBoard);
                fields.References("endings", butterflyTornado, winWithAi, winGetJob, loseWellFed, beatenUp);
                fields.Reference("fallbackEnding", basicLose);
            });

            plan.ValidateAfterSave(chargeLaptops, buildProject, setTemperature, writeOnBoard);
            plan.ValidateAfterSave(winWithAi, winGetJob, butterflyTornado, loseWellFed, beatenUp, basicLose);
        }

        private static TaskPopupBase LoadPopup(string path)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            return prefab ? prefab.GetComponent<TaskPopupBase>() : null;
        }

        private static void ValidateHelperSettings(TaskPopupBase popup)
        {
            using var data = new SerializedObject(popup);
            if (popup is DialPopup)
            {
                Require(data.FindProperty("helper"), ChallengeKind.HoldBalance);
                return;
            }
            var options = data.FindProperty("optionChallenges");
            for (int i = 0; i < options.arraySize; i++)
            {
                var option = options.GetArrayElementAtIndex(i);
                var kind = (ChallengeKind)option.FindPropertyRelative("kind").intValue;
                var expected = kind == ChallengeKind.Timing ? ChallengeKind.HoldBalance : kind;
                Require(option.FindPropertyRelative("helper"), expected);
            }

            void Require(SerializedProperty profile, ChallengeKind expected)
            {
                if (profile == null || (ChallengeKind)profile.FindPropertyRelative("kind").intValue != expected)
                    throw new InvalidOperationException($"Invalid co-op helper settings on {popup.name}. Expected {expected}.");
            }
        }

        private static ConsequenceDefinition Consequence(BuildPlan plan, string name, string id, string displayName)
        {
            return plan.Define<ConsequenceDefinition>($"{DataRoot}/Consequences/{name}.asset", id,
                fields => fields.String("displayName", displayName));
        }

        private static TaskDefinition Task(BuildPlan plan, string name, string id, string displayName,
            string[] labels, bool randomize, bool isOptional, TaskPopupBase popup, params ConsequenceDefinition[] pool)
        {
            return plan.Define<TaskDefinition>($"{DataRoot}/Tasks/{name}.asset", id, fields =>
            {
                fields.String("displayName", displayName);
                fields.Strings("optionLabels", labels);
                fields.References("consequencePool", pool);
                fields.Set("randomizeMapping", randomize, p => p.boolValue, (p, value) => p.boolValue = value);
                fields.Set("isOptional", isOptional, p => p.boolValue, (p, value) => p.boolValue = value);
                if (popup)
                    fields.Reference("popupPrefab", popup);
            });
        }

        private static EndingDefinition Ending(BuildPlan plan, string name, string id, string title,
            string body, EndingTone tone, string artName, int galleryOrder, params ConsequenceDefinition[] requires) =>
            Ending(plan, name, id, title, body, tone, artName, galleryOrder, requires, null);

        private static EndingDefinition Ending(BuildPlan plan, string name, string id, string title,
            string body, EndingTone tone, string artName, int galleryOrder, ConsequenceDefinition[] requires,
            EndingDefinition source, string artOverridePath = null)
        {
            return plan.Define<EndingDefinition>($"{DataRoot}/Endings/{name}.asset", id, fields =>
            {
                fields.String("title", title);
                fields.String("body", body);
                fields.Set("galleryOrder", galleryOrder, p => p.intValue, (p, value) => p.intValue = value);
                fields.String("galleryHint", GalleryHints.TryGetValue(id, out var hint) ? hint : string.Empty);
                fields.Set("tone", (int)tone, p => p.intValue, (p, value) => p.intValue = value);
                fields.References("requiresAll", requires);
                fields.References("forbids");
                fields.SetEndingArt(artName, artOverridePath, officialArtIncludesTitle: galleryOrder <= 5);
            }, source);
        }

        private sealed class BuildPlan : IDisposable
        {
            private readonly List<(string Message, bool Warning)> log = new();
            private readonly List<Action> writes = new();
            private readonly List<ScriptableObject> newAssets = new();
            private readonly HashSet<string> newFolders = new();
            private readonly List<Action> validations = new();
            private int creates;
            private int updates;
            private int renames;
            private int warnings;

            public int ChangeCount => creates + updates + renames;

            public void Warn(string message)
            {
                warnings++;
                log.Add(($"WARN {message}", true));
            }

            private void LogCreate(string path)
            {
                creates++;
                log.Add(($"CREATE {path}", false));
            }

            public void EnsureFolder(string path)
            {
                if (AssetDatabase.IsValidFolder(path) || !newFolders.Add(path))
                    return;

                string parent = path.Substring(0, path.LastIndexOf('/'));
                string name = Path.GetFileName(path);
                EnsureFolder(parent);
                LogCreate(path);
                writes.Add(() =>
                {
                    string guid = AssetDatabase.CreateFolder(parent, name);
                    if (string.IsNullOrEmpty(guid) || AssetDatabase.GUIDToAssetPath(guid) != path)
                        throw new InvalidOperationException($"Could not create folder {path}.");
                });
            }

            public EndingDefinition PlanWinRename()
            {
                var legacy = AssetDatabase.LoadMainAssetAtPath(LegacyWinPath);
                if (!legacy)
                    return null;

                if (AssetDatabase.LoadMainAssetAtPath(WinGetJobPath))
                {
                    Warn($"Both {LegacyWinPath} and {WinGetJobPath} exist. Using {WinGetJobPath}.");
                    return null;
                }

                if (!(legacy is EndingDefinition ending))
                    throw new InvalidOperationException($"{LegacyWinPath} is not an EndingDefinition.");

                renames++;
                log.Add(($"RENAME {LegacyWinPath} -> WinGetJob", false));
                writes.Add(() =>
                {
                    string error = AssetDatabase.RenameAsset(LegacyWinPath, "WinGetJob");
                    if (!string.IsNullOrEmpty(error))
                        throw new InvalidOperationException($"Could not rename {LegacyWinPath}: {error}");
                });
                return ending;
            }

            public T Define<T>(string path, string id, Action<AssetFields> configure, T source = null)
                where T : ScriptableObject
            {
                Object existing = source ? source : AssetDatabase.LoadMainAssetAtPath(path);
                if (existing && !(existing is T))
                    throw new InvalidOperationException($"{path} already contains an asset of a different type.");

                bool isNew = !existing;
                var asset = isNew ? ScriptableObject.CreateInstance<T>() : (T)existing;
                // Temporary assets let Preview compare references to assets that Build would create.
                if (isNew)
                    newAssets.Add(asset);

                Edit(path, asset, isNew, fields =>
                {
                    if (isNew)
                    {
                        fields.String("id", id);
                    }
                    else
                    {
                        string existingId = fields.CurrentString("id");
                        if (existingId != id)
                            Warn($"{path}: existing id '{existingId}' differs from '{id}'. Keeping it.");
                    }

                    configure(fields);
                });
                return asset;
            }

            public void Edit(string path, ScriptableObject asset, bool isNew, Action<AssetFields> configure)
            {
                using var serialized = new SerializedObject(asset);
                var fields = new AssetFields(serialized);
                configure(fields);

                if (isNew)
                    LogCreate(path);
                else if (fields.Changes.Count == 0)
                    log.Add(($"OK {path}", false));
                else
                {
                    foreach (var change in fields.Changes)
                    {
                        updates++;
                        log.Add(($"UPDATE {path}: {change.Field}", false));
                    }
                }

                if (isNew || fields.Changes.Count > 0)
                {
                    writes.Add(() =>
                    {
                        using var target = new SerializedObject(asset);
                        foreach (var change in fields.Changes)
                            change.Write(target.FindProperty(change.Field));
                        target.ApplyModifiedPropertiesWithoutUndo();

                        if (isNew)
                            AssetDatabase.CreateAsset(asset, path);
                        EditorUtility.SetDirty(asset);
                    });
                }
            }

            public void ValidateAfterSave(params TaskDefinition[] tasks)
            {
                validations.Add(() =>
                {
                    foreach (var task in tasks)
                    {
                        if (!task.IsValid(out string error))
                            Debug.LogError($"{AssetDatabase.GetAssetPath(task)}: {error}", task);
                    }
                });
            }

            public void ValidateAfterSave(params EndingDefinition[] endings)
            {
                validations.Add(() =>
                {
                    foreach (var ending in endings)
                    {
                        if (!ending.IsValid(out string error))
                            Debug.LogError($"{AssetDatabase.GetAssetPath(ending)}: {error}", ending);
                    }
                });
            }

            public void Apply()
            {
                foreach (var write in writes)
                    write();
                AssetDatabase.SaveAssets();

                foreach (var validate in validations)
                    validate();
            }

            public void Log(bool preview)
            {
                foreach (var entry in log)
                {
                    if (entry.Warning)
                        Debug.LogWarning(entry.Message);
                    else
                        Debug.Log(entry.Message);
                }

                string prefix = preview ? "[preview] " : "";
                Debug.Log($"{prefix}v3 content: {creates} create, {updates} update, {renames} rename, {warnings} warnings");
            }

            public void Dispose()
            {
                foreach (var asset in newAssets)
                {
                    if (asset && !EditorUtility.IsPersistent(asset))
                        Object.DestroyImmediate(asset);
                }
            }
        }

        private sealed class AssetFields
        {
            private readonly SerializedObject source;

            public List<(string Field, Action<SerializedProperty> Write)> Changes { get; } = new();

            public AssetFields(SerializedObject source) => this.source = source;

            public string CurrentString(string field) => source.FindProperty(field).stringValue;

            public void String(string field, string value) =>
                Set(field, value, p => p.stringValue, (p, next) => p.stringValue = next);

            public void Strings(string field, string[] values) =>
                SetArray(field, values, p => p.stringValue, (p, next) => p.stringValue = next);

            public void Reference(string field, Object value) =>
                Set(field, value, p => p.objectReferenceValue, (p, next) => p.objectReferenceValue = next);

            public void References(string field, params Object[] values) =>
                SetArray(field, values, p => p.objectReferenceValue, (p, next) => p.objectReferenceValue = next);

            public void SetEndingArt(string artName, string artOverridePath, bool officialArtIncludesTitle)
            {
                var art = string.IsNullOrEmpty(artOverridePath) ? null : AssetDatabase.LoadAssetAtPath<Sprite>(artOverridePath);
                bool includesTitle = !art && officialArtIncludesTitle;
                if (!art)
                    art = AssetDatabase.LoadAssetAtPath<Sprite>($"{EndingArtRoot}{artName}.png");
                if (art)
                {
                    Reference("art", art);
                    Set("artIncludesTitle", includesTitle, p => p.boolValue, (p, value) => p.boolValue = value);
                    return;
                }

                if (source.FindProperty("art").objectReferenceValue)
                    return;

                var placeholder = AssetDatabase.LoadAssetAtPath<Sprite>($"{PlaceholderEndingArtRoot}{artName}.png");
                if (placeholder)
                {
                    Reference("art", placeholder);
                    Set("artIncludesTitle", false, p => p.boolValue, (p, value) => p.boolValue = value);
                }
            }

            public void Set<T>(string field, T value, Func<SerializedProperty, T> read,
                Action<SerializedProperty, T> write)
            {
                if (!EqualityComparer<T>.Default.Equals(read(source.FindProperty(field)), value))
                    Changes.Add((field, property => write(property, value)));
            }

            private void SetArray<T>(string field, T[] values, Func<SerializedProperty, T> read,
                Action<SerializedProperty, T> write)
            {
                var property = source.FindProperty(field);
                if (ArrayMatches(property, values, read))
                    return;

                Changes.Add((field, target =>
                {
                    target.arraySize = values.Length;
                    for (int i = 0; i < values.Length; i++)
                        write(target.GetArrayElementAtIndex(i), values[i]);
                }));
            }

            private static bool ArrayMatches<T>(SerializedProperty property, T[] values,
                Func<SerializedProperty, T> read)
            {
                if (property.arraySize != values.Length)
                    return false;

                for (int i = 0; i < values.Length; i++)
                {
                    if (!EqualityComparer<T>.Default.Equals(read(property.GetArrayElementAtIndex(i)), values[i]))
                        return false;
                }

                return true;
            }
        }
    }
}
