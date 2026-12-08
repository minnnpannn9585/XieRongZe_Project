using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Qingxi
{
    /// <summary>English field-guide copy, keyed by the original case and clue identifiers.</summary>
    public static class QingxiLocalization
    {
        public const string TableName = "Qingxi";
        const string ResourcePath = "Localization/Translations";

        [Serializable] public sealed class Translation { public string source; public string english; }
        [Serializable] public sealed class Catalog { public Translation[] entries; }

        static Dictionary<string, string> english;

        // The first scene can be any chapter. Its Awake and OnEnable handlers can resolve
        // text before Start, including when a player opens an older investigation save.
        public static IReadOnlyDictionary<string, string> ReloadEnglish()
        {
            var asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null) throw new InvalidOperationException("Missing English catalog: " + ResourcePath);
            var catalog = JsonUtility.FromJson<Catalog>(asset.text);
            if (catalog?.entries == null || catalog.entries.Length == 0)
                throw new InvalidOperationException("Empty English catalog: " + ResourcePath);
            var entries = new Dictionary<string, string>(catalog.entries.Length, StringComparer.Ordinal);
            foreach (var row in catalog.entries)
            {
                if (row == null || string.IsNullOrWhiteSpace(row.source) || string.IsNullOrWhiteSpace(row.english))
                    throw new InvalidOperationException("The English catalog contains an empty entry.");
                entries.Add(row.source, row.english);
            }
            english = entries;
            return entries;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => english = null;

        public static string Text(string source)
        {
            if (string.IsNullOrEmpty(source)) return source;
            if (english == null) ReloadEnglish();
            return english.TryGetValue(source, out string value) ? value : source;
        }

        public static string Format(string source, params object[] values) =>
            string.Format(CultureInfo.InvariantCulture, Text(source), values);
    }
}
