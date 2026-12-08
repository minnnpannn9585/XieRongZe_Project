#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Qingxi
{
    public sealed partial class QingxiGame
    {
        /// <summary>Bakes the English display copy and text sizing into the authored UI.</summary>
        public void EditorConfigureLocalization()
        {
            uiFont = LoadUiFont();
            foreach (Text label in GetComponentsInChildren<Text>(true))
            {
                if (!string.IsNullOrEmpty(label.text))
                    label.text = QingxiLocalization.Text(label.text);
                if (label.font == null) label.font = uiFont;
                if (label.verticalOverflow != VerticalWrapMode.Overflow)
                {
                    label.resizeTextForBestFit = true;
                    label.resizeTextMaxSize = label.fontSize;
                    label.resizeTextMinSize = Mathf.Max(12, Mathf.RoundToInt(label.fontSize * 0.60f));
                }
                EditorUtility.SetDirty(label);
            }

            // Preview a fresh player's case list independently of the editor's saved progress.
            if (sceneCaseIndex < 0)
            {
                foreach (var level in levelButtons)
                {
                    string format = level.Index == 0 ? "第 {0} 关 · {1}" : "第 {0} 关 · {1} · 未解锁";
                    level.Label.text = QingxiLocalization.Format(format, level.Index + 1,
                        QingxiLocalization.Text(QingxiCases.Get(level.Index).ChapterName));
                    EditorUtility.SetDirty(level.Label);
                }
            }
            EditorUtility.SetDirty(this);
        }
    }
}
#endif
