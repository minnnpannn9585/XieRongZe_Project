#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Qingxi
{
    public sealed partial class QingxiGame
    {
        /// <summary>Bakes editable UI objects and references into the current scene. Never called in a player.</summary>
        public void EditorBuildUi(int levelIndex)
        {
            if (levelIndex < -1 || levelIndex >= QingxiCases.Count)
                throw new System.ArgumentOutOfRangeException(nameof(levelIndex));
            sceneCaseIndex = levelIndex;
            caseIndex = Mathf.Max(0, levelIndex);
            selectedArea = selectedSuspect = null;
            shownPoints = shownClues = -1;
            session = new InvestigationSession(QingxiCases.Get(caseIndex));
            uiFont = Resources.Load<Font>("Fonts/QingxiUI");
            if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            explorer = FindAnyObjectByType<TownExplorer>(FindObjectsInactive.Include);
            // Rebuilding is explicit and editor-only; runtime never creates or removes UI.
            Transform previous = transform.Find("Canvas");
            if (previous != null) DestroyImmediate(previous.gameObject);
            EnsureEditorEventSystem();
            var canvasGo = new GameObject("Canvas", typeof(RectTransform));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            canvasGo.AddComponent<GraphicRaycaster>();

            if (levelIndex < 0)
                menuPanel = BuildMenu(canvasGo.transform);
            else
            {
                introPanel = BuildIntro(canvasGo.transform);
                investigatePanel = BuildInvestigation(canvasGo.transform);
                deducePanel = BuildDeduction(canvasGo.transform);
                resultPanel = BuildResult(canvasGo.transform);
                EditorBuildCleanup(canvasGo.transform, levelIndex);
                BuildJournalOverlay(canvasGo.transform);
                ApplyCaseChrome();
                RefreshInvestigation();
            }
            EditorConfigureLocalization();
            PreparePanels();
            CanvasGroup initial = GroupOf(levelIndex < 0 ? Phase.Menu : Phase.Intro);
            initial.gameObject.SetActive(true);
            initial.alpha = 1f;
            initial.interactable = initial.blocksRaycasts = true;
            UnityEditor.EditorUtility.SetDirty(this);
        }

        void EnsureEditorEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem));
            go.transform.SetParent(transform, false);
#if ENABLE_INPUT_SYSTEM
            go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }

        void BindAction(Button button, QingxiUiAction.Action action, int index = -1)
        {
            button.gameObject.AddComponent<QingxiUiAction>().Configure(this, action, index);
        }

        static Sprite StationerySprite(string name)
        {
            string path = "Assets/Art/FieldUI/Stationery/" + name + ".png";
            var sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new System.InvalidOperationException("Missing field stationery at " + path);
            return sprite;
        }

        GameObject BuildIntro(Transform parent)
        {
            var root = CreatePanel(parent, "Intro", Color.clear);
            CreateImage(root.transform, "Dim", ModalShade(120), Vector2.zero, Vector2.one, true);

            var center = new Vector2(.5f, .5f);
            Image folio = CreateImage(root.transform, "MissionFolio", Color.white, center, center, false);
            folio.sprite = StationerySprite("SurveyFolio");
            folio.rectTransform.sizeDelta = new Vector2(1440f, 836f);

            CreateText(folio.transform, "Kicker", "本次任务", 24, Pencil, TextAnchor.MiddleLeft,
                new Vector2(.066f, .79f), new Vector2(.36f, .87f));
            introChapter = CreateText(folio.transform, "Chapter", "", 46, Pencil, TextAnchor.MiddleLeft,
                new Vector2(.064f, .666f), new Vector2(.371f, .80f), FontStyle.Bold);
            var print = CreateImage(folio.transform, "ChapterPrint", Color.white,
                new Vector2(.049f, .290f), new Vector2(.361f, .654f), false);
            print.sprite = StationerySprite(ChapterPrints[caseIndex]);
            CreateText(folio.transform, "Title", "清溪治理手记", 23, Pencil, TextAnchor.MiddleLeft,
                new Vector2(.071f, .18f), new Vector2(.35f, .28f));

            introBody = CreateText(folio.transform, "Body", "", 31, Pencil, TextAnchor.MiddleLeft,
                new Vector2(.466f, .545f), new Vector2(.906f, .819f));
            CreateText(folio.transform, "Rule",
                "WASD / 方向键移动，靠近场所按 E。\n表面观察免费；深入核查消耗 1 点行动点。\n按 N 展开笔记，Esc 返回。调查自动保存。",
                23, Muted, TextAnchor.MiddleLeft, new Vector2(.466f, .246f), new Vector2(.907f, .509f));
            Button back = CreateButton(folio.transform, "BtnIntroMenu", "返回主菜单", SecondaryTab, Pencil, 23,
                new Vector2(.466f, .129f), new Vector2(.666f, .226f));
            BindAction(back, QingxiUiAction.Action.ReturnToMenu);
            Button start = CreateButton(folio.transform, "BtnStart", "开始调查", CoralTab, Pencil, 25,
                new Vector2(.684f, .129f), new Vector2(.911f, .226f));
            BindAction(start, QingxiUiAction.Action.BeginInvestigation);
            return root;
        }

        static void StyleButton(Button button)
        {
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color32(255, 249, 235, 255);
            colors.pressedColor = new Color32(230, 223, 218, 255);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color32(223, 218, 215, 180);
            colors.fadeDuration = 0.14f;
            colors.colorMultiplier = 1f;
            button.colors = colors;

            Navigation nav = button.navigation;
            nav.mode = Navigation.Mode.None;
            button.navigation = nav;
        }

        Button CreateButton(
            Transform parent,
            string name,
            string label,
            Color baseColor,
            Color labelColor,
            int fontSize,
            Vector2 anchorMin,
            Vector2 anchorMax)
        {
            Image image = CreateImage(parent, name, baseColor, anchorMin, anchorMax, true);
            image.sprite = StationerySprite("PaperTab");
            image.type = Image.Type.Sliced;
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            StyleButton(button);
            image.gameObject.AddComponent<UiPress>();
            Text text = CreateText(image.transform, "Label", label, fontSize, labelColor, TextAnchor.MiddleCenter,
                Vector2.zero, Vector2.one);
            text.rectTransform.offsetMin = new Vector2(12f, 4f);
            text.rectTransform.offsetMax = new Vector2(-12f, -4f);
            return button;
        }

        GameObject CreatePanel(Transform parent, string name, Color color)
        {
            Image image = CreateImage(parent, name, color, Vector2.zero, Vector2.one, false);
            var group = image.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            return image.gameObject;
        }

        static RectTransform CreateRect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            rt.localScale = Vector3.one;
            return rt;
        }

        static Image CreateImage(
            Transform parent,
            string name,
            Color color,
            Vector2 anchorMin,
            Vector2 anchorMax,
            bool raycast)
        {
            RectTransform rt = CreateRect(parent, name, anchorMin, anchorMax);
            var image = rt.gameObject.AddComponent<Image>();
            image.sprite = null;
            image.type = Image.Type.Simple;
            image.color = color;
            image.raycastTarget = raycast;
            return image;
        }

        Text CreateText(
            Transform parent,
            string name,
            string content,
            int size,
            Color color,
            TextAnchor anchor,
            Vector2 anchorMin,
            Vector2 anchorMax,
            FontStyle style = FontStyle.Normal,
            VerticalWrapMode vertical = VerticalWrapMode.Truncate)
        {
            RectTransform rt = CreateRect(parent, name, anchorMin, anchorMax);
            var text = rt.gameObject.AddComponent<Text>();
            text.font = uiFont;
            text.fontStyle = style;
            text.text = content;
            text.fontSize = size;
            text.color = color;
            text.alignment = anchor;
            text.alignByGeometry = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = vertical;
            text.lineSpacing = 1.16f;
            text.supportRichText = true;
            text.raycastTarget = false;
            return text;
        }

    }
}
#endif
