#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Qingxi
{
    public sealed partial class QingxiGame
    {
        const string MenuArtFolder = "Assets/Art/FieldUI/Menu/";
        static readonly string[] ChapterPrints = { "RiverTownPrint", "ReservoirPrint", "MountainCreekPrint" };

        static void SetMenuSprite(Image image, string art)
        {
            string path = MenuArtFolder + art + ".png";
            image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (image.sprite == null)
                throw new System.InvalidOperationException("Missing menu illustration at " + path);
            image.type = Image.Type.Simple;
        }

        GameObject BuildMenu(Transform parent)
        {
            GameObject root = CreatePanel(parent, "Menu", Color.clear);
            Image page = CreateImage(root.transform, "Sheet", Color.white,
                new Vector2(0.46f, 0f), Vector2.one, false);
            SetMenuSprite(page, "FieldFolio");
            Transform sheet = page.transform;

            CreateText(sheet, "Kicker", "环保专员  ·  现场手记", 21, BlueInk, TextAnchor.MiddleLeft,
                new Vector2(0.13f, 0.812f), new Vector2(0.91f, 0.865f));
            CreateText(sheet, "Title", "清溪治理手记", 62, Pencil, TextAnchor.MiddleLeft,
                new Vector2(0.127f, 0.646f), new Vector2(0.94f, 0.817f), FontStyle.Bold);
            CreateText(sheet, "Lead", "三点调查权限。先看表面，再决定把实锤花在哪里。", 24, Muted, TextAnchor.MiddleLeft,
                new Vector2(0.13f, 0.552f), new Vector2(0.87f, 0.643f));
            CreateText(sheet, "SheetTitle", "选择关卡", 34, Pencil, TextAnchor.MiddleLeft,
                new Vector2(0.13f, 0.443f), new Vector2(0.90f, 0.509f), FontStyle.Bold);
            CreateText(sheet, "SheetSub", "通关解锁下一关 · 调查自动保存，可随时续玩", 20, Muted, TextAnchor.MiddleLeft,
                new Vector2(0.13f, 0.391f), new Vector2(0.92f, 0.452f));

            levelButtons = new LevelButton[QingxiCases.Count];
            for (int i = 0; i < levelButtons.Length; i++)
            {
                float top = 0.371f - i * 0.105f;
                Button button = CreateButton(sheet, "BtnLevel_" + i, "", i == 0 ? SkyTab : InactiveTab, i == 0 ? Pencil : Muted, 25,
                    new Vector2(0.126f, top - 0.091f), new Vector2(0.908f, top));
                Image tab = button.GetComponent<Image>();
                SetMenuSprite(tab, "CaseTab");
                ColorBlock colors = button.colors;
                colors.disabledColor = new Color32(241, 238, 234, 230);
                button.colors = colors;
                button.interactable = i == 0;
                BindAction(button, QingxiUiAction.Action.EnterCase, i);

                Text label = button.GetComponentInChildren<Text>();
                label.alignment = TextAnchor.MiddleLeft;
                label.rectTransform.offsetMin = new Vector2(98, 7);
                label.rectTransform.offsetMax = new Vector2(-64, -7);
                Image stamp = CreateImage(tab.transform, "CaseMark", Color.white,
                    new Vector2(0, 0.5f), new Vector2(0, 0.5f), false);
                stamp.sprite = StationerySprite(ChapterPrints[i]);
                stamp.preserveAspect = true;
                stamp.rectTransform.sizeDelta = new Vector2(78, 52);
                stamp.rectTransform.anchoredPosition = new Vector2(52, 0);
                levelButtons[i] = new LevelButton { Index = i, Button = button, Image = tab, Label = label };
            }
            return root;
        }
    }
}
#endif
