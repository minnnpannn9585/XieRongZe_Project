#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;

namespace Qingxi
{
    public sealed partial class QingxiGame
    {
        // Artwork is baked as ordinary sprite references, including in player builds.
        static Image JournalArt(Transform parent, string name, string plate,
            Vector2 anchorMin, Vector2 anchorMax, bool raycast = false)
        {
            Image image = CreateImage(parent, name, Color.white, anchorMin, anchorMax, raycast);
            string assetPath = "Assets/Art/FieldUI/Journal/" + plate + ".png";
            image.sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (image.sprite == null) throw new System.InvalidOperationException("Missing journal artwork at " + assetPath);
            return image;
        }

        static Image CenteredJournalArt(Transform parent, string name, string plate, Vector2 size, bool raycast = false)
        {
            var center = new Vector2(0.5f, 0.5f);
            Image image = JournalArt(parent, name, plate, center, center, raycast);
            image.rectTransform.sizeDelta = size;
            return image;
        }

        GameObject BuildInvestigation(Transform parent)
        {
            var root = CreatePanel(parent, "Investigate", new Color(0f, 0f, 0f, 0f));

            // Split the HUD into a field tag and two actions to keep the map centre visible.
            var hud = CreateRect(root.transform, "Hud", new Vector2(.018f, .89f), new Vector2(.982f, .985f));
            JournalArt(hud, "CompassTag", "CompassTag", Vector2.zero, new Vector2(.47f, 1f));
            headerTitle = CreateText(hud, "Title", "", 29, Pencil, TextAnchor.LowerLeft,
                new Vector2(.0705f, .47f), new Vector2(.3055f, .89f), FontStyle.Bold);
            mapCaption = CreateText(hud, "Caption", "", 16, Muted, TextAnchor.MiddleLeft,
                new Vector2(.0705f, .12f), new Vector2(.3055f, .47f));
            pointsText = CreateText(hud, "Points", "", 22, BlueInk, TextAnchor.MiddleCenter,
                new Vector2(.3102f, .19f), new Vector2(.4324f, .79f));
            Button abandon = CreateButton(hud, "BtnAbandon", "保存并返回", SecondaryTab, Pencil, 20,
                new Vector2(.69f, .16f), new Vector2(.84f, .84f));
            BindAction(abandon, QingxiUiAction.Action.ReturnToMenu);
            Button submit = CreateButton(hud, "BtnSubmitConclusion", "提交结论", CoralTab, Pencil, 20,
                new Vector2(.85f, .16f), new Vector2(1f, .84f));
            BindAction(submit, QingxiUiAction.Action.OpenDeduction);

            var promptBg = JournalArt(root.transform, "PromptBg", "TrailPrompt",
                new Vector2(.5f, .05f), new Vector2(.5f, .05f));
            promptBg.rectTransform.sizeDelta = new Vector2(710f, 64f);
            promptText = CreateText(promptBg.transform, "Prompt", "WASD 移动    ·    靠近场所后按 E", 21, Cream,
                TextAnchor.MiddleCenter, new Vector2(.07f, .06f), new Vector2(.93f, .94f));

            var journal = JournalArt(root.transform, "Journal", "PocketBook", Vector2.zero, Vector2.zero);
            journal.rectTransform.pivot = Vector2.zero;
            journal.rectTransform.sizeDelta = new Vector2(535f, 302f);
            journal.rectTransform.anchoredPosition = new Vector2(28f, 26f);
            notesHeader = CreateText(journal.transform, "NotesHeader", "线索笔记", 24, Pencil, TextAnchor.MiddleLeft,
                new Vector2(.145f, .72f), new Vector2(.59f, .95f), FontStyle.Bold);
            CreateNotebook(journal.transform, new Vector2(.135f, .115f), new Vector2(.923f, .715f));
            Button expand = CreateButton(journal.transform, "BtnExpandNotes", "展开 N", SecondaryTab, Pencil, 17,
                new Vector2(.625f, .75f), new Vector2(.918f, .917f));
            BindAction(expand, QingxiUiAction.Action.ToggleJournal);

            var overlay = CreateRect(root.transform, "Interact", Vector2.zero, Vector2.one);
            interactDim = overlay.gameObject;
            Image dim = CreateImage(overlay, "Dim", ModalShade(110),
                Vector2.zero, Vector2.one, true);
            var dimButton = dim.gameObject.AddComponent<Button>();
            dimButton.targetGraphic = dim;
            StyleButton(dimButton);
            BindAction(dimButton, QingxiUiAction.Action.CloseInteract);

            var card = CenteredJournalArt(overlay, "Card", "ObservationPad", new Vector2(928f, 654f), true);
            detailGroup = card.gameObject.AddComponent<CanvasGroup>();

            detailTitle = CreateText(card.transform, "AreaTitle", "", 38, Pencil, TextAnchor.MiddleLeft,
                new Vector2(.115f, .813f), new Vector2(.718f, .955f), FontStyle.Bold);
            Button leave = CreateButton(card.transform, "BtnLeave", "离开", SecondaryTab, Pencil, 19,
                new Vector2(.755f, .839f), new Vector2(.932f, .929f));
            BindAction(leave, QingxiUiAction.Action.CloseInteract);

            surfaceButton = CreateButton(card.transform, "BtnSurface", "表面观察 · 免费", SkyTab, Pencil, 22,
                new Vector2(.115f, .642f), new Vector2(.51f, .770f));
            surfaceLabel = surfaceButton.GetComponentInChildren<Text>();
            BindAction(surfaceButton, QingxiUiAction.Action.ObserveSurface);

            deepButton = CreateButton(card.transform, "BtnDeep", "深入核查 · 1点", CoralTab, Pencil, 22,
                new Vector2(.535f, .642f), new Vector2(.932f, .770f));
            deepLabel = deepButton.GetComponentInChildren<Text>();
            BindAction(deepButton, QingxiUiAction.Action.InvestigateDeep);

            CreateText(card.transform, "SurfaceHead", "表面观察", 19, BlueInk, TextAnchor.MiddleLeft,
                new Vector2(.114f, .484f), new Vector2(.925f, .565f), FontStyle.Bold);
            surfaceBody = CreateText(card.transform, "SurfaceBody", "", 23, Pencil, TextAnchor.UpperLeft,
                new Vector2(.114f, .345f), new Vector2(.925f, .48f));
            CreateText(card.transform, "DeepHead", "深入核查", 19, RedInk, TextAnchor.MiddleLeft,
                new Vector2(.114f, .264f), new Vector2(.925f, .35f), FontStyle.Bold);
            deepBody = CreateText(card.transform, "DeepBody", "", 23, BlueInk, TextAnchor.UpperLeft,
                new Vector2(.114f, .077f), new Vector2(.925f, .26f));

            promptBg.transform.SetAsLastSibling();
            journal.transform.SetAsLastSibling();
            hud.transform.SetAsLastSibling();
            overlay.SetAsLastSibling();
            interactDim.SetActive(false);
            return root;
        }

        void CreateNotebook(Transform parent, Vector2 anchorMin, Vector2 anchorMax)
        {
            var bg = CreateImage(parent, "Notebook", Color.clear, anchorMin, anchorMax, true);
            notebookGroup = bg.gameObject.AddComponent<CanvasGroup>();
            notebookScroll = bg.gameObject.AddComponent<ScrollRect>();
            notebookScroll.horizontal = false;
            notebookScroll.vertical = true;
            notebookScroll.movementType = ScrollRect.MovementType.Clamped;
            notebookScroll.scrollSensitivity = 40f;
            notebookScroll.inertia = true;

            var viewport = CreateRect(bg.transform, "Viewport", Vector2.zero, Vector2.one);
            viewport.offsetMin = new Vector2(4f, 4f);
            viewport.offsetMax = new Vector2(-4f, -4f);
            viewport.gameObject.AddComponent<RectMask2D>();

            notebookText = CreateText(viewport, "Content", "", 20, Muted, TextAnchor.UpperLeft,
                new Vector2(0f, 1f), new Vector2(1f, 1f), FontStyle.Normal, VerticalWrapMode.Overflow);
            RectTransform content = notebookText.rectTransform;
            content.pivot = new Vector2(0.5f, 1f);
            var fitter = notebookText.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            notebookScroll.viewport = viewport;
            notebookScroll.content = content;
        }

        GameObject BuildDeduction(Transform parent)
        {
            var root = CreatePanel(parent, "Deduce", new Color(0f, 0f, 0f, 0f));
            CreateImage(root.transform, "Dim", ModalShade(88), Vector2.zero, Vector2.one, true);
            var card = CenteredJournalArt(root.transform, "Card", "EvidenceFile", new Vector2(1010f, 834f));

            CreateText(card.transform, "Title", "锁定主要污染源", 40, Pencil, TextAnchor.MiddleLeft,
                new Vector2(.10f, .815f), new Vector2(.80f, .931f), FontStyle.Bold);
            CreateText(card.transform, "Sub",
                "先查看调查笔记，再选择主因。确认后公布答案；也可以返回继续调查。",
                22, Muted, TextAnchor.MiddleLeft,
                new Vector2(.10f, .736f), new Vector2(.90f, .815f));

            choices = new ChoiceView[session.Case.Suspects.Length];
            for (int i = 0; i < session.Case.Suspects.Length; i++)
            {
                float top = .684f - i * .143f;
                float bottom = top - .105f;
                int index = i;
                string label = session.Case.Suspects[i].Label;
                Button button = CreateButton(card.transform, "BtnSuspect_" + index, label, SecondaryTab, Pencil, 28,
                    new Vector2(0.1f, bottom), new Vector2(0.9f, top));
                BindAction(button, QingxiUiAction.Action.SelectSuspect, index);
                choices[i] = new ChoiceView
                {
                    Index = index,
                    Image = button.GetComponent<Image>(),
                    Label = button.GetComponentInChildren<Text>()
                };
            }

            Button giveUp = CreateButton(card.transform, "BtnDeduceNotes", "查看笔记 N", SecondaryTab, Pencil, 22,
                new Vector2(.10f, .097f), new Vector2(0.352f, .191f));
            BindAction(giveUp, QingxiUiAction.Action.ToggleJournal);

            Button back = CreateButton(card.transform, "BtnBackToMap", "返回调查", SecondaryTab, Pencil, 22,
                new Vector2(.368f, .097f), new Vector2(0.620f, .191f));
            BindAction(back, QingxiUiAction.Action.BackToInvestigation);

            confirmButton = CreateButton(card.transform, "BtnConfirmSuspect", "确认结论", CoralTab, Pencil, 22,
                new Vector2(.637f, .097f), new Vector2(0.889f, .191f));
            BindAction(confirmButton, QingxiUiAction.Action.ConfirmSuspect);
            return root;
        }

        GameObject BuildResult(Transform parent)
        {
            var root = CreatePanel(parent, "Result", new Color(0f, 0f, 0f, 0f));
            resultDim = CreateImage(root.transform, "Dim", ModalShade(77), Vector2.zero, Vector2.one, true);
            var card = CenteredJournalArt(root.transform, "Card", "VerdictReport", new Vector2(1040f, 815f));
            resultStrip = JournalArt(card.transform, "Strip", "WaterSeal", new Vector2(.803f, .823f), new Vector2(.885f, .922f));
            resultStrip.color = MeadowInk;

            resultTitle = CreateText(card.transform, "Title", "通关", 48, MeadowInk, TextAnchor.MiddleLeft,
                new Vector2(.106f, .786f), new Vector2(.772f, .946f), FontStyle.Bold);
            resultComment = CreateText(card.transform, "Comment", "", 26, Pencil, TextAnchor.UpperLeft,
                new Vector2(.106f, .662f), new Vector2(.891f, .756f));
            resultChoice = CreateText(card.transform, "Choice", "", 24, Pencil, TextAnchor.MiddleLeft,
                new Vector2(.106f, .599f), new Vector2(.891f, .665f));
            resultTruth = CreateText(card.transform, "Truth", "", 24, BlueInk,
                TextAnchor.MiddleLeft, new Vector2(.106f, .528f), new Vector2(.891f, .599f));

            CreateText(card.transform, "HintHead", "线索提示", 20, Muted, TextAnchor.LowerLeft,
                new Vector2(.106f, .457f), new Vector2(.891f, .512f));
            resultHint = CreateText(card.transform, "Hint", "", 22, Pencil, TextAnchor.UpperLeft,
                new Vector2(.106f, .186f), new Vector2(.891f, .452f));

            Button menu = CreateButton(card.transform, "BtnResultMenu", "返回主菜单", SecondaryTab, Pencil, 24,
                new Vector2(.106f, .079f), new Vector2(.477f, .168f));
            BindAction(menu, QingxiUiAction.Action.ReturnToMenu);

            Button restart = CreateButton(card.transform, "BtnRestart", "重新调查", CoralTab, Pencil, 24,
                new Vector2(.510f, .079f), new Vector2(.881f, .168f));
            restartLabel = restart.GetComponentInChildren<Text>();
            BindAction(restart, QingxiUiAction.Action.ContinueAfterResult);
            return root;
        }

        void BuildJournalOverlay(Transform parent)
        {
            journalOverlay = CreateRect(parent, "ExpandedJournal", Vector2.zero, Vector2.one).gameObject;
            Image shade = CreateImage(journalOverlay.transform, "Shade", ModalShade(155),
                Vector2.zero, Vector2.one, true);
            var dismiss = shade.gameObject.AddComponent<Button>();
            dismiss.targetGraphic = shade;
            BindAction(dismiss, QingxiUiAction.Action.CloseJournal);
            Image card = CenteredJournalArt(journalOverlay.transform, "Paper", "EgretJournal", new Vector2(1350f, 800f), true);
            CreateText(card.transform, "Title", "调查笔记", 42, Pencil, TextAnchor.MiddleLeft,
                new Vector2(.071f, .79f), new Vector2(.331f, .925f), FontStyle.Bold);
            journalSummary = CreateText(card.transform, "Summary", "", 22, Muted, TextAnchor.UpperLeft,
                new Vector2(.073f, .645f), new Vector2(.335f, .785f));
            CreateText(card.transform, "EvidenceTitle", "线索笔记", 32, BlueInk, TextAnchor.MiddleLeft,
                new Vector2(.42f, .834f), new Vector2(.76f, .927f), FontStyle.Bold);
            Button close = CreateButton(card.transform, "Close", "关闭 Esc", SecondaryTab, Pencil, 20,
                new Vector2(.793f, .833f), new Vector2(.94f, .9f));
            BindAction(close, QingxiUiAction.Action.CloseJournal);
            Image scrollArea = CreateImage(card.transform, "Scroll", Color.clear,
                new Vector2(.417f, .132f), new Vector2(.939f, .800f), true);
            expandedScroll = scrollArea.gameObject.AddComponent<ScrollRect>();
            expandedScroll.horizontal = false;
            expandedScroll.movementType = ScrollRect.MovementType.Clamped;
            expandedScroll.scrollSensitivity = 45f;
            RectTransform viewport = CreateRect(scrollArea.transform, "Viewport", Vector2.zero, Vector2.one);
            viewport.offsetMin = new Vector2(8f, 4f);
            viewport.offsetMax = new Vector2(-8f, -4f);
            viewport.gameObject.AddComponent<RectMask2D>();
            journalBody = CreateText(viewport, "Content", "", 24, Pencil, TextAnchor.UpperLeft,
                new Vector2(0f, 1f), Vector2.one, FontStyle.Normal, VerticalWrapMode.Overflow);
            journalBody.rectTransform.pivot = new Vector2(0.5f, 1f);
            journalBody.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            expandedScroll.viewport = viewport;
            expandedScroll.content = journalBody.rectTransform;
            CreateText(card.transform, "Tip", "滚轮 / 拖动阅读   ·   关键证据比表面现象更可靠", 18, Muted, TextAnchor.MiddleLeft,
                new Vector2(.075f, .10f), new Vector2(.337f, .245f));
            journalOverlay.SetActive(false);
        }

    }
}
#endif
