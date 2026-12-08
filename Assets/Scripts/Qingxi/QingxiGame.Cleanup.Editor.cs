#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Qingxi
{
    public sealed partial class QingxiGame
    {
        /// <summary>Adds only the treatment panel; existing world objects, bridges and UI stay authored in place.</summary>
        public void EditorInstallCleanup()
        {
            if (sceneCaseIndex < 0) return;
            uiFont = LoadUiFont();
            EditorBuildCleanup(transform.Find("Canvas"), sceneCaseIndex);
            EditorConfigureLocalization();
            EditorUtility.SetDirty(this);
        }

        static Sprite TreatmentSprite(string name)
        {
            string path = "Assets/Art/FieldUI/Treatment/Treatment" + name + ".png";
            return AssetDatabase.LoadAssetAtPath<Sprite>(path) ??
                throw new System.InvalidOperationException("Missing treatment illustration at " + path);
        }

        static Image TreatmentImage(Transform parent, string name, string art, Vector2 min, Vector2 max,
            bool raycast = false)
        {
            Image image = CreateImage(parent, name, Color.white, min, max, raycast);
            image.sprite = TreatmentSprite(art);
            return image;
        }

        void EditorBuildCleanup(Transform parent, int chapter)
        {
            Transform old = parent.Find("Cleanup");
            if (old != null) DestroyImmediate(old.gameObject);
            var root = CreatePanel(parent, "Cleanup", ModalShade(155));
            cleanupGame = root.AddComponent<CleanupGame>();
            var card = TreatmentImage(root.transform, "Paper", "Clipboard", new Vector2(.027f,.022f), new Vector2(.973f,.978f), true);
            Transform sheet = card.transform;

            CreateText(sheet, "Kicker", "现场治理", 20, BlueInk, TextAnchor.MiddleLeft, new Vector2(.049f,.902f), new Vector2(.62f,.956f), FontStyle.Bold);
            Text heading = CreateText(sheet, "Heading", "", 46, Pencil, TextAnchor.MiddleLeft, new Vector2(.047f,.825f), new Vector2(.79f,.914f), FontStyle.Bold);
            Text instruction = CreateText(sheet, "Instruction", "", 23, Muted, TextAnchor.MiddleLeft, new Vector2(.049f,.775f), new Vector2(.948f,.834f));

            // A square illustration is clipped to a curved, printed edge inside its taped photo mount.
            var photoArea = CreateRect(sheet, "SitePrint", new Vector2(.045f,.246f), new Vector2(.365f,.749f));
            var photo = CreateRect(photoArea, "Photo", Vector2.zero, Vector2.one);
            var fit = photo.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fit.aspectRatio = 1f;
            TreatmentImage(photo, "Mount", "PhotoMat", new Vector2(-.008f,-.02f), new Vector2(1.018f,1.022f));
            Image mask = TreatmentImage(photo, "PrintEdge", "Cutout", new Vector2(.026f,.043f), new Vector2(.976f,.975f));
            mask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            string[] images = { "river_cleanup_simple", "reservoir_cleanup_simple", "mine_cleanup_simple" };
            var art = CreateImage(mask.transform, "SourceIllustration", Color.white, Vector2.zero, Vector2.one, false);
            art.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Cleanup/" + images[chapter] + ".png");
            art.material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Cleanup/FlatCleanupUI.mat");
            var tape = TreatmentImage(photo, "PaperTape", "Tape", new Vector2(.317f,.939f), new Vector2(.686f,1.026f));
            tape.rectTransform.localEulerAngles = new Vector3(0, 0, 4.5f);

            CreateText(sheet, "SourceCaption", chapter == 0 ? "养殖场排污沟" : chapter == 1 ? "化肥厂应急收集区" : "废弃矿硐入口", 24, BlueInk,
                TextAnchor.MiddleLeft, new Vector2(.054f,.184f), new Vector2(.366f,.242f), FontStyle.Bold);
            CreateText(sheet, "SourceNote", "先控制污染源，再交由后续处理。", 19, Muted, TextAnchor.UpperLeft,
                new Vector2(.054f,.124f), new Vector2(.365f,.185f));

            string[] diagrams = { "RiverBoard", "ReservoirBoard", "MineBoard" };
            Image board = TreatmentImage(sheet, "TreatmentBoard", diagrams[chapter], new Vector2(.383f,.221f), new Vector2(.953f,.754f));
            Transform map = board.transform;
            if (chapter == 1)
                TreatmentImage(map, "FixedPipeAndTank", "Pipeworks", Vector2.zero, Vector2.one);
            CreateText(map, "Inlet", chapter == 1 ? "溢流口" : "污染源", 18, Pencil, TextAnchor.MiddleLeft,
                new Vector2(.041f,.819f), new Vector2(.37f,.94f), FontStyle.Bold);
            CreateText(map, chapter == 1 ? "TankLabel" : "Outlet", chapter == 0 ? "河流" : chapter == 1 ? "收集池" : "收集区",
                18, Pencil, TextAnchor.MiddleRight, new Vector2(.64f,.838f), new Vector2(.947f,.955f), FontStyle.Bold);

            var water = CreateRect(map, "WaterFlow", Vector2.zero, Vector2.one).gameObject.AddComponent<CleanupFlow>();
            water.Configure(chapter);
            CreateText(map, "TrayLabel", "拖动材料", 17, Pencil, TextAnchor.MiddleLeft, new Vector2(.043f,.29f), new Vector2(.40f,.35f), FontStyle.Bold);

            var pieces = new CleanupPiece[chapter == 1 ? 4 : 5];
            var slots = new Image[chapter == 1 ? 4 : 3];
            Vector2[] pipeLocations = { new Vector2(.22f,.72f), new Vector2(.22f,.43f), new Vector2(.54f,.43f), new Vector2(.54f,.72f) };
            Vector2 size = chapter == 1 ? new Vector2(101,101) : new Vector2(137,101);
            for (int i = 0; i < slots.Length; i++)
            {
                var shape = CleanupPuzzle.SlotShape(chapter,i);
                Vector2 target = chapter == 1 ? pipeLocations[i] : new Vector2(.27f + i * .24f,.60f);
                Image slot = TreatmentImage(map, "Slot_" + i, "Well", target, target);
                slot.rectTransform.sizeDelta = size + new Vector2(14,14);
                var guide = CreateRect(slot.transform, "ShapeGuide", new Vector2(.04f,.04f), new Vector2(.96f,.96f)).gameObject.AddComponent<CleanupShape>();
                guide.Configure(shape);
                guide.SetIllustration(TreatmentSprite(shape + "Guide"));
                guide.color = Color.white;
                if (chapter == 1)
                {
                    guide.rectTransform.localRotation = Quaternion.Euler(0, 0, -90 * CleanupGame.TargetRotation(i));
                    // Beside the corresponding elbow, clear of the pipe and the tray below.
                    var number = CreateText(slot.transform, "SlotNumber", (i + 1).ToString(), 18, Pencil, TextAnchor.MiddleCenter,
                        new Vector2(0, .53f), new Vector2(.16f, .91f), FontStyle.Bold);
                    number.rectTransform.sizeDelta = new Vector2(8, 0);
                }
                slots[i] = slot;
            }
            for (int i = 0; i < pieces.Length; i++)
            {
                var shape = CleanupPuzzle.PieceShape(chapter,i);
                Vector2 home = new Vector2(chapter == 1 ? .185f + i * .21f : .125f + i * .188f,.151f);
                Image part = TreatmentImage(map, "Part_" + i, "Well", home, home, true);
                part.rectTransform.sizeDelta = size;
                part.gameObject.AddComponent<CanvasGroup>();
                var graphic = CreateRect(part.transform, "EquipmentArt", new Vector2(.02f,.02f), new Vector2(.98f,.98f)).gameObject.AddComponent<CleanupShape>();
                graphic.Configure(shape);
                graphic.SetIllustration(TreatmentSprite(shape.ToString()));
                if (chapter == 1)
                    CreateText(part.transform, "PartNumber", (i + 1).ToString(), 18, Pencil, TextAnchor.MiddleCenter,
                        new Vector2(.01f,.03f), new Vector2(.26f,.31f), FontStyle.Bold);
                pieces[i] = part.gameObject.AddComponent<CleanupPiece>();
                pieces[i].Configure(cleanupGame, i, home, chapter == 1 ? slots[i].rectTransform : null, graphic.rectTransform);
            }

            Text progress = CreateText(sheet, "Progress", "", 22, BlueInk, TextAnchor.MiddleLeft, new Vector2(.401f,.166f), new Vector2(.953f,.222f), FontStyle.Bold);
            Text hint = CreateText(sheet, "Feedback", "", 18, Muted, TextAnchor.UpperLeft, new Vector2(.401f,.11f), new Vector2(.953f,.168f));
            Button back = CreateButton(sheet, "BtnCleanupMenu", "保存并返回", SecondaryTab, Pencil, 21, new Vector2(.046f,.042f), new Vector2(.251f,.11f));
            BindAction(back, QingxiUiAction.Action.ReturnToMenu);
            Button reset = CreateButton(sheet, "BtnCleanupReset", "重新摆放", SecondaryTab, Pencil, 21, new Vector2(.395f,.042f), new Vector2(.626f,.11f));
            BindAction(reset, QingxiUiAction.Action.ResetCleanup);
            Button primary = CreateButton(sheet, "BtnCleanupPrimary", "", CoralTab, Pencil, 23, new Vector2(.655f,.042f), new Vector2(.945f,.11f));
            BindAction(primary, QingxiUiAction.Action.CleanupPrimary);
            cleanupGame.Configure(this, chapter, pieces, slots, primary, heading, instruction, progress, hint, primary.GetComponentInChildren<Text>(), water);
            cleanupGame.Begin(new CleanupState { chapter = chapter });
            var group = root.GetComponent<CanvasGroup>(); group.alpha = 0; group.interactable = group.blocksRaycasts = false;
            root.SetActive(false);
        }
    }
}
#endif
