// Read-only discovery. Callers must still validate build hashes before installation.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.Win32;

internal static class SteamLocator
{
    internal static string[] Find(int episode)
    {
        if (episode != 1 && episode != 2) return new string[0];
        var roots = new List<string>();
        foreach (var hive in new[] { RegistryHive.CurrentUser, RegistryHive.LocalMachine })
        foreach (var view in new[] { RegistryView.Registry32, RegistryView.Registry64 })
        {
            try
            {
                using (var registry = RegistryKey.OpenBaseKey(hive, view))
                using (var key = registry.OpenSubKey(@"Software\Valve\Steam", false))
                {
                    if (key == null) continue;
                    foreach (string name in new[] { "SteamPath", "InstallPath" })
                        roots.Add(key.GetValue(name, null, RegistryValueOptions.DoNotExpandEnvironmentNames) as string);
                }
            }
            catch (Exception e) { if (!Unavailable(e)) throw; }
        }
        foreach (var folder in new[] { Environment.SpecialFolder.ProgramFilesX86, Environment.SpecialFolder.ProgramFiles })
        {
            string root = Environment.GetFolderPath(folder);
            if (!String.IsNullOrEmpty(root)) roots.Add(Path.Combine(root, "Steam"));
        }
        return FindIn(episode, roots);
    }

    internal static string[] FindIn(int episode, IEnumerable<string> roots)
    {
        if (roots == null || (episode != 1 && episode != 2)) return new string[0];
        string id = episode == 1 ? "1671340" : "1763050";
        string stem = episode == 1 ? "Fears To Fathom" : "Fears To Fathom - Norwood Hitchhike";
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var libraries = new List<string>();
        var candidates = new List<string>();
        foreach (string raw in roots)
        {
            string root = LocalRoot(raw);
            if (root != null && seen.Add(root)) libraries.Add(root);
        }
        // Only explicit Steam roots supply library lists; do not follow chains.
        int sourceCount = libraries.Count;
        for (int i = 0; i < sourceCount; i++)
        {
            foreach (string folder in new[] { "steamapps", "config" })
            {
                var folders = Read(Path.Combine(libraries[i], folder, "libraryfolders.vdf"), "libraryfolders");
                if (folders == null) continue;
                foreach (var item in folders)
                {
                    uint index;
                    if (!UInt32.TryParse(item.Key, System.Globalization.NumberStyles.None,
                        System.Globalization.CultureInfo.InvariantCulture, out index)) continue;
                    var entry = item.Value as Fields;
                    string path = LocalRoot(entry == null ? item.Value as string : entry.Get("path"));
                    if (path != null && seen.Add(path)) libraries.Add(path);
                }
            }
        }
        foreach (string root in libraries)
        {
            string apps = Path.Combine(root, "steamapps");
            var app = Read(Path.Combine(apps, "appmanifest_" + id + ".acf"), "AppState");
            if (app == null || app.Get("appid") != id || app.Get("StateFlags") != "4") continue;
            string leaf = app.Get("installdir");
            if (!ValidName(leaf)) continue;
            string dir = Path.Combine(apps, "common", leaf);
            if (OrdinaryFile(Path.Combine(dir, stem + ".exe")) &&
                OrdinaryFile(Path.Combine(dir, stem + "_Data", "Managed", "Assembly-CSharp.dll")))
                candidates.Add(dir);
        }
        return candidates.ToArray();
    }

    private static bool Unavailable(Exception e)
    {
        return e is IOException || e is UnauthorizedAccessException || e is System.Security.SecurityException
            || e is ArgumentException || e is NotSupportedException;
    }

    private static bool ValidName(string s)
    {
        if (String.IsNullOrEmpty(s) || s.Length > 255 || s != s.Trim() || s.EndsWith(".", StringComparison.Ordinal)
            || s.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return false;
        string device = s.Split('.')[0].TrimEnd().ToUpperInvariant();
        if (device == "CON" || device == "AUX" || device == "NUL" || device == "PRN"
            || device == "CONIN$" || device == "CONOUT$") return false;
        return !(device.Length == 4 && (device.StartsWith("COM", StringComparison.Ordinal)
            || device.StartsWith("LPT", StringComparison.Ordinal)) && "0123456789\u00b9\u00b2\u00b3".IndexOf(device[3]) >= 0);
    }

    private static string LocalRoot(string raw)
    {
        if (String.IsNullOrEmpty(raw) || raw.Length < 3 || raw.Length >= 260) return null;
        string path = raw.Replace('/', '\\');
        if ("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz".IndexOf(path[0]) < 0 ||
            path[1] != ':' || path[2] != '\\') return null;
        if (path.Length > 3) path = path.TrimEnd('\\');
        if (path.Length < 3) return null;
        if (path.Length > 3)
            foreach (string part in path.Substring(3).Split('\\')) if (!ValidName(part)) return null;
        try
        {
            DriveType type = new DriveInfo(path.Substring(0, 3)).DriveType;
            if (type != DriveType.Fixed && type != DriveType.Removable && type != DriveType.Ram) return null;
            return Path.GetFullPath(path);
        }
        catch (Exception e) { if (!Unavailable(e)) throw; return null; }
    }

    // Inspect each parent before touching the next component, including the metadata files.
    private static bool OrdinaryFile(string path)
    {
        try
        {
            if (path.Length >= 260) return false;
            string current = path.Substring(0, 3);
            foreach (string part in path.Substring(3).Split('\\'))
            {
                current = Path.Combine(current, part);
                FileAttributes attrs = File.GetAttributes(current);
                if ((attrs & FileAttributes.ReparsePoint) != 0) return false;
                if (((attrs & FileAttributes.Directory) != 0) == (current.Length == path.Length)) return false;
            }
            return true;
        }
        catch (Exception e) { if (!Unavailable(e)) throw; return false; }
    }

    private sealed class Fields : Dictionary<string, object>
    {
        internal Fields() : base(StringComparer.OrdinalIgnoreCase) { }
        internal string Get(string name)
        {
            object value;
            return TryGetValue(name, out value) ? value as string : null;
        }
    }

    private static Fields Read(string file, string tag)
    {
        if (!OrdinaryFile(file)) return null;
        try
        {
            using (var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (stream.Length > 4 * 1024 * 1024) return null;
                using (var reader = new StreamReader(stream, new UTF8Encoding(false, true)))
                {
                    var vdf = new Vdf(reader.ReadToEnd());
                    return vdf.Parse(tag);
                }
            }
        }
        catch (FormatException) { return null; }
        catch (Exception e) { if (!Unavailable(e)) throw; return null; }
    }

    // Only consider fields in their actual object, never matches inside comments or child objects.
    private sealed class Vdf
    {
        private readonly string text;
        private int pos;
        internal Vdf(string text) { this.text = text; }

        private char Peek()
        {
            while (pos < text.Length)
            {
                if (Char.IsWhiteSpace(text[pos])) { pos++; continue; }
                if (text[pos] != '/' || pos + 1 >= text.Length || text[pos + 1] != '/') return text[pos];
                while (pos < text.Length && text[pos] != '\n') pos++;
            }
            return '\0';
        }

        private string Token()
        {
            if (Peek() != '"') throw new FormatException();
            pos++;
            var result = new StringBuilder();
            while (pos < text.Length)
            {
                char c = text[pos++];
                if (c == '"') return result.ToString();
                if (c == '\\' && pos < text.Length && (text[pos] == '\\' || text[pos] == '"')) c = text[pos++];
                result.Append(c);
            }
            throw new FormatException();
        }

        private Fields ObjectFields(int depth)
        {
            if (depth > 16 || Peek() != '{') throw new FormatException();
            pos++;
            var fields = new Fields();
            while (Peek() != '}')
            {
                string key = Token();
                if (fields.ContainsKey(key)) throw new FormatException();
                fields.Add(key, Peek() == '{' ? (object)ObjectFields(depth + 1) : Token());
            }
            pos++;
            return fields;
        }

        internal Fields Parse(string tag)
        {
            if (!String.Equals(Token(), tag, StringComparison.OrdinalIgnoreCase)) return null;
            var fields = ObjectFields(0);
            return Peek() == '\0' && pos == text.Length ? fields : null;
        }
    }
}
