using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TG3ModLoader.Util;

namespace TG3ModLoader.Core
{
    public sealed class ModSelection
    {
        public string Id;
        public string Name;
        public bool Enabled;
    }

    /// <summary>ModLoader.config.json: which mods are merged, in which order, and manual conflict decisions.</summary>
    public sealed class ToolConfig
    {
        public string GameDir;
        public string WorkshopDir;
        public bool UpdateLauncherConfig = true;
        public bool IncludeMapsOfMixedMods = true;
        /// <summary>The desktop shortcut was offered once (Workshop copies only).</summary>
        public bool ShortcutOffered;
        /// <summary>Priority order: the first entry has the highest priority and wins real conflicts.</summary>
        public List<ModSelection> Mods = new List<ModSelection>();
        /// <summary>"file::path" -> mod id that should win this conflict.</summary>
        public Dictionary<string, string> ConflictOverrides = new Dictionary<string, string>(StringComparer.Ordinal);
        public bool Exists;
        /// <summary>Set when the settings file could not be read (it is then kept as ModLoader.config.json.broken).</summary>
        public string LoadProblem;

        public static ToolConfig Load(string path)
        {
            var c = new ToolConfig();
            if (!File.Exists(path)) return c;
            Dictionary<string, object> d;
            try
            {
                d = Json.Parse(File.ReadAllText(path, Encoding.UTF8)) as Dictionary<string, object>;
                if (d == null) throw new FormatException("no settings found in it");
            }
            catch (FormatException ex)
            {
                // E.g. cut off by a crash or power loss while it was written, or a typo after editing it by hand. Start with
                // fresh settings instead of failing on every start, and keep the damaged file for a look.
                c.LoadProblem = "The settings file could not be read (" + ex.Message + ") - starting with fresh settings.";
                try { File.Copy(path, path + ".broken", true); c.LoadProblem += " The damaged file was kept as " + Path.GetFileName(path) + ".broken."; } catch { }
                return c;
            }
            c.Exists = true;
            c.GameDir = d.Str("gameDir");
            c.WorkshopDir = d.Str("workshopDir");
            c.UpdateLauncherConfig = d.Bool("updateLauncherConfig", true);
            c.IncludeMapsOfMixedMods = d.Bool("includeMapsOfMixedMods", true);
            c.ShortcutOffered = d.Bool("shortcutOffered", false);
            if (d.TryGetValue("mods", out var mv) && mv is List<object> ml)
                foreach (var o in ml.OfType<Dictionary<string, object>>())
                {
                    var id = o.Str("id");
                    if (string.IsNullOrEmpty(id) || c.Mods.Any(x => x.Id == id)) continue;
                    c.Mods.Add(new ModSelection { Id = id, Name = o.Str("name", id), Enabled = o.Bool("enabled", false) });
                }
            if (d.TryGetValue("conflictOverrides", out var ov) && ov is Dictionary<string, object> od)
                foreach (var kv in od) if (kv.Value != null) c.ConflictOverrides[kv.Key] = kv.Value.ToString();
            return c;
        }

        public void Save(string path)
        {
            var d = new Dictionary<string, object>
            {
                ["_info"] = "TG3 ModLoader configuration. Mod order: the first entry has the highest priority and wins real conflicts.",
                ["gameDir"] = GameDir,
                ["workshopDir"] = WorkshopDir,
                ["updateLauncherConfig"] = UpdateLauncherConfig,
                ["includeMapsOfMixedMods"] = IncludeMapsOfMixedMods,
                ["shortcutOffered"] = ShortcutOffered,
                ["mods"] = Mods.Select(m => (object)new Dictionary<string, object> { ["id"] = m.Id, ["name"] = m.Name, ["enabled"] = m.Enabled }).ToList(),
                ["conflictOverrides"] = ConflictOverrides.ToDictionary(kv => kv.Key, kv => (object)kv.Value)
            };
            TextIO.WriteAllTextSafely(path, Json.Write(d));
            Exists = true;
        }

        /// <summary>Independent copy, e.g. to compute a fingerprint on a background thread.</summary>
        public ToolConfig Clone() => new ToolConfig
        {
            GameDir = GameDir,
            WorkshopDir = WorkshopDir,
            UpdateLauncherConfig = UpdateLauncherConfig,
            IncludeMapsOfMixedMods = IncludeMapsOfMixedMods,
            ShortcutOffered = ShortcutOffered,
            Mods = Mods.Select(m => new ModSelection { Id = m.Id, Name = m.Name, Enabled = m.Enabled }).ToList(),
            ConflictOverrides = new Dictionary<string, string>(ConflictOverrides, StringComparer.Ordinal),
            Exists = Exists
        };

        /// <summary>Adds newly found mods (disabled) and keeps the stored order for known ones.</summary>
        public void Reconcile(List<ModInfo> catalog)
        {
            var known = new HashSet<string>(Mods.Select(m => m.Id), StringComparer.OrdinalIgnoreCase);
            foreach (var m in catalog)
            {
                if (known.Contains(m.Id))
                {
                    var sel = Mods.First(x => x.Id.Equals(m.Id, StringComparison.OrdinalIgnoreCase));
                    if (!string.IsNullOrEmpty(m.Name) && m.Name != m.Id) sel.Name = m.Name;
                    continue;
                }
                Mods.Add(new ModSelection { Id = m.Id, Name = m.Name, Enabled = false });
            }
        }

        /// <summary>
        /// Takes over the selection and order of the official Mod Launcher: every content mod enabled
        /// there is selected for merging, and the launcher order is applied.
        /// </summary>
        public int ImportFromLauncher(List<ModInfo> catalog)
        {
            Reconcile(catalog);
            int added = 0;
            var byId = catalog.ToDictionary(m => m.Id, StringComparer.OrdinalIgnoreCase);
            foreach (var s in Mods)
            {
                if (!byId.TryGetValue(s.Id, out var m)) continue;
                if (m.LauncherEnabled && m.Mergeable && !s.Enabled) { s.Enabled = true; added++; }
            }
            var order = Mods.Select((s, i) => (s, i)).OrderBy(x => byId.TryGetValue(x.s.Id, out var m) ? m.LauncherIndex : int.MaxValue).ThenBy(x => x.i).Select(x => x.s).ToList();
            Mods = order;
            return added;
        }

        /// <summary>
        /// Takes over the mods, their order and the conflict choices of the last combine (stored in build_manifest.json).
        /// Used when the settings file was damaged: the Mod Launcher no longer knows the selection once it was combined.
        /// Returns the number of mods that are selected again.
        /// </summary>
        public int RestoreFromManifest(List<ModInfo> catalog, Dictionary<string, object> manifest)
        {
            Reconcile(catalog);
            if (manifest == null || !manifest.TryGetValue("mods", out var o) || !(o is List<object> list)) return 0;
            var restored = new List<ModSelection>();
            foreach (var id in list.OfType<Dictionary<string, object>>().Select(d => d.Str("id")))
            {
                var sel = Mods.FirstOrDefault(m => string.Equals(m.Id, id, StringComparison.OrdinalIgnoreCase));
                if (sel == null || restored.Contains(sel)) continue;
                sel.Enabled = true;
                restored.Add(sel);
            }
            Mods = restored.Concat(Mods.Where(m => !restored.Contains(m))).ToList();
            foreach (var c in Builder.ConflictsFromManifest(manifest))
                if (c.ByOverride && !string.IsNullOrEmpty(c.WinnerId)) ConflictOverrides[c.Id] = c.WinnerId;
            return restored.Count;
        }
    }
}
