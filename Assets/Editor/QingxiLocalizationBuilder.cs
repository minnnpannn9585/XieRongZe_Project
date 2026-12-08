using System.IO;
using Qingxi;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.SceneManagement;

namespace Qingxi.Editor
{
    public static class QingxiLocalizationBuilder
    {
        const string Folder = "Assets/Localization";

        [MenuItem("Clearbrook/Localization/Import English String Table")]
        public static void ImportTables()
        {
            Directory.CreateDirectory(Folder + "/Locales");
            Directory.CreateDirectory(Folder + "/Tables");
            AssetDatabase.Refresh();
            string settingsPath = Folder + "/LocalizationSettings.asset";
            var settings = AssetDatabase.LoadAssetAtPath<LocalizationSettings>(settingsPath);
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<LocalizationSettings>();
                AssetDatabase.CreateAsset(settings, settingsPath);
            }
            LocalizationEditorSettings.ActiveLocalizationSettings = settings;
            settings.GetStartupLocaleSelectors().Clear();
            settings.GetStartupLocaleSelectors().Add(new SpecificLocaleSelector { LocaleId = new LocaleIdentifier("en") });
            string localePath = Folder + "/Locales/en.asset";
            var locale = AssetDatabase.LoadAssetAtPath<Locale>(localePath);
            if (locale == null)
            {
                locale = Locale.CreateLocale("en");
                locale.LocaleName = "English";
                AssetDatabase.CreateAsset(locale, localePath);
            }
            LocalizationEditorSettings.AddLocale(locale);
            LocalizationSettings.ProjectLocale = locale;
            var collection = LocalizationEditorSettings.GetStringTableCollection(QingxiLocalization.TableName);
            if (collection == null)
                collection = LocalizationEditorSettings.CreateStringTableCollection(QingxiLocalization.TableName, Folder + "/Tables", new[] { locale });
            var table = (StringTable)collection.GetTable(locale.Identifier);
            var entries = QingxiLocalization.ReloadEnglish();
            foreach (var entry in entries)
                table.AddEntry(entry.Key, entry.Value);
            LocalizationEditorSettings.SetPreloadTableFlag(table, true);
            EditorUtility.SetDirty(table);
            EditorUtility.SetDirty(collection.SharedData);
            EditorUtility.SetDirty(collection);
            EditorUtility.SetDirty(settings);
            var addressables = AddressableAssetSettingsDefaultObject.Settings;
            addressables.BuildAddressablesWithPlayerBuild = AddressableAssetSettings.PlayerBuildOption.BuildWithPlayer;
            EditorUtility.SetDirty(addressables);
            AssetDatabase.SaveAssets();
            Debug.Log("QINGXI LOCALIZATION: imported " + entries.Count + " entries into the English String Table.");
        }

        [MenuItem("Clearbrook/Localization/Configure Authored Scenes")]
        public static void ConfigureFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Configure();
        }

        public static void Configure()
        {
            ImportTables();
            var setup = EditorSceneManager.GetSceneManagerSetup();
            foreach (string sceneName in QingxiSceneBuilder.SceneNames)
            {
                Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/" + sceneName + ".unity", OpenSceneMode.Single);
                var game = UnityEngine.Object.FindAnyObjectByType<QingxiGame>();
                if (game == null) throw new InvalidDataException("No QingxiGame in " + sceneName);
                game.EditorConfigureLocalization();
                EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();
            if (setup.Length > 0 && !string.IsNullOrEmpty(setup[0].path)) EditorSceneManager.RestoreSceneManagerSetup(setup);
            else EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
            Debug.Log("QINGXI LOCALIZATION: four authored scenes configured.");
        }
    }
}
