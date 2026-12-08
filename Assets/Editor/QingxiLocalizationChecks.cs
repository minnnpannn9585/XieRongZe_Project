using System;
using System.Linq;
using System.Text.RegularExpressions;
using Qingxi;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;

namespace Qingxi.Editor
{
    public static class QingxiLocalizationChecks
    {
        // These entry points are also used by older chapter-authoring batch commands.
        public static void BuildPlayer() => QingxiWindowsBuild.Build();
        public static void RunUsingBuiltContent() => PolishChecks.Run();

        public const string LegacyLanguageKey = "Qingxi.Language";
        static readonly Regex HanCharacters = new Regex(@"[\u3400-\u9fff\uf900-\ufaff]");

        public static void ValidateTables()
        {
            var collection = LocalizationEditorSettings.GetStringTableCollection(QingxiLocalization.TableName);
            Require(collection != null, "Missing English String Table collection");
            var english = (StringTable)collection.GetTable("en");
            Require(english != null && collection.StringTables.Count == 1, "Expected a single English String Table");
            var json = Resources.Load<TextAsset>("Localization/Translations");
            Require(json != null, "Missing English text catalog");
            var catalog = JsonUtility.FromJson<QingxiLocalization.Catalog>(json.text);
            Require(catalog.entries.Length > 0, "Empty English text catalog");
            foreach (var row in catalog.entries)
            {
                Require(!string.IsNullOrWhiteSpace(row.english) && !HanCharacters.IsMatch(row.english), "Expected English for " + row.source);
                Require(english.GetEntry(row.source)?.LocalizedValue == row.english, "English table differs from catalog: " + row.source);
                Require(QingxiLocalization.Text(row.source) == row.english, "English lookup failed for " + row.source);
                Require(Placeholders(row.source) == Placeholders(row.english), "Mismatched format placeholders: " + row.source);
            }

            void Check(string source) => Require(!string.IsNullOrWhiteSpace(english.GetEntry(source)?.LocalizedValue), "Missing case text: " + source);
            foreach (var definition in QingxiCases.All)
            {
                Check(definition.ChapterName); Check(definition.PlaceName); Check(definition.MapCaption);
                Check(definition.IntroBody); Check(definition.SuccessText); Check(definition.FailText); Check(definition.ClueHint);
                foreach (var area in definition.Areas) { Check(area.Name); Check(area.ShortName); Check(area.SurfaceClue); Check(area.DeepClue); }
                foreach (var suspect in definition.Suspects) Check(suspect.Label);
            }
            Debug.Log("ENGLISH CHECK: " + catalog.entries.Length + " catalog entries, format placeholders and all three cases passed.");
        }

        static string Placeholders(string text) => string.Join(",", Regex.Matches(text, @"\{\d+\}").Cast<Match>().Select(m => m.Value).OrderBy(v => v));

        public static void ValidateScene(QingxiGame game, bool isMenu)
        {
            Require(game != null, "Missing scene controller");
            Require(game.GetComponentsInChildren<Dropdown>(true).Length == 0, "Unexpected language dropdown");
            foreach (var obj in game.gameObject.scene.GetRootGameObjects())
                foreach (Text label in obj.GetComponentsInChildren<Text>(true))
                    CheckLabel(label);

            if (!isMenu) return;
            CheckMenuTitle(game);
            var buttons = game.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < QingxiCases.Count; i++)
            {
                var button = buttons.Single(b => b.name == "BtnLevel_" + i);
                string chapter = QingxiLocalization.Text(QingxiCases.Get(i).ChapterName);
                string format = i == 0 ? "第 {0} 关 · {1}" : "第 {0} 关 · {1} · 未解锁";
                Require(button.GetComponentInChildren<Text>(true).text == QingxiLocalization.Format(format, i + 1, chapter), "Incorrect case preview: " + button.name);
            }
        }

        public static void CheckMenuTitle(QingxiGame game)
        {
            Require(game.GetComponentsInChildren<Text>(true).Any(t => t.text == "Clearbrook:\nA Riverkeeper's Journal"), "Missing English menu title");
        }

        public static void CheckLabel(Text label)
        {
            Require(!HanCharacters.IsMatch(label.text ?? ""), "Untranslated text on " + label.name + ": " + label.text);
        }

        public static void CheckLegacySaves()
        {
            // Fixtures retain the original on-disk chapter identifiers independently of current display names.
            string[] chapters = { "河流浊水", "水库藻华", "山溪赤浊" };
            for (int i = 0; i < chapters.Length; i++)
            {
                string json = "{\"version\":1,\"chapter\":\"" + chapters[i] + "\",\"actions\":[0,1]}";
                Require(InvestigationSave.TryDecode(QingxiCases.Get(i), json, out var restored) &&
                    restored.Points == 2 && restored.Clues.Count == 2 && restored.GetProgress(0).DeepDone, "Legacy investigation save did not restore: " + chapters[i]);
                Require(InvestigationSave.Encode(restored) == json, "Re-saving changed the legacy investigation format: " + chapters[i]);
            }
        }

        static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
