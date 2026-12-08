using UnityEngine;
using UnityEngine.UI;

namespace Qingxi
{
    /// <summary>Animated flat-color water on the treatment diagram, positioned in board coordinates.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class CleanupFlow : MaskableGraphic
    {
        [SerializeField] int chapter;
        float progress;
        float finishing;

        static readonly Vector2[] PipeRoute =
        {
            new Vector2(.035f,.72f), new Vector2(.22f,.72f), new Vector2(.22f,.43f),
            new Vector2(.54f,.43f), new Vector2(.54f,.72f), new Vector2(.82f,.72f)
        };
        static readonly Color Sediment = new Color32(173, 121, 103, 255);
        static readonly Color Eddy = new Color32(230, 199, 157, 255);
        static readonly Color PumpWater = new Color32(123, 165, 178, 255);

        public void Configure(int value) { chapter = value; raycastTarget = false; }
        public void SetProgress(float value, float complete = 0)
        {
            progress = value;
            finishing = complete;
            SetVerticesDirty();
        }

        void Update()
        {
            if (Application.isPlaying && (chapter != 1 || finishing > 0)) SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = rectTransform.rect;
            void Vertex(float x, float y, Color tint) => vh.AddVert(
                new Vector2(r.xMin + x * r.width, r.yMin + y * r.height), tint, Vector2.zero);

            void Droplet(Vector2 center, float width, float height, Color tint)
            {
                // Two curved sides of a small lens rather than a box on the water surface.
                int start = vh.currentVertCount;
                for (int j = 0; j <= 8; j++)
                {
                    float t = j / 8f;
                    float x = center.x + (t - .5f) * width;
                    float y = center.y + Mathf.Sin(t * Mathf.PI * 2f) * height * .27f;
                    float half = Mathf.Sin(t * Mathf.PI) * height * .5f;
                    Vertex(x, y - half, tint); Vertex(x, y + half, tint);
                    if (j > 0) ConnectStrip(vh, start + (j - 1) * 2);
                }
            }

            float time = Application.isPlaying ? Time.unscaledTime : 0;
            if (chapter == 1)
            {
                if (finishing <= 0) return;
                // Fill the drawn basin from its rounded floor; crop every column at the waterline.
                float surface = Mathf.Lerp(.492f, .811f, finishing);
                int start = vh.currentVertCount;
                for (int i = 0; i <= 36; i++)
                {
                    float t = i / 36f;
                    float x = Mathf.Lerp(.823f, .945f, t);
                    float floor = .493f + Mathf.Pow(Mathf.Abs(t * 2 - 1f), 3f) * .037f;
                    float edge = surface + Mathf.Sin(t * 10f + time * 3f) * .003f;
                    Vertex(x, floor, PumpWater); Vertex(x, Mathf.Max(floor, edge), PumpWater);
                    if (i > 0) ConnectStrip(vh, start + (i - 1) * 2);
                }
                for (int i = 0; i < 12; i++)
                {
                    float t = Mathf.Repeat(time * .24f + i / 12f, 1) * (PipeRoute.Length - 1);
                    int segment = Mathf.Min(PipeRoute.Length - 2, (int)t);
                    Vector2 p = Vector2.Lerp(PipeRoute[segment], PipeRoute[segment + 1], t - segment);
                    bool vertical = segment == 1 || segment == 3;
                    Droplet(p, vertical ? .008f : .023f, vertical ? .029f : .014f, PumpWater);
                }
                return;
            }

            float length = Mathf.Lerp(.815f, .075f, progress);
            float depth = (1f - finishing) * .081f;
            if (depth <= 0) return;
            float Midline(float x) => .603f + Mathf.Sin(x * 13f + .3f) * .012f;
            int ribbon = vh.currentVertCount;
            for (int i = 0; i <= 56; i++)
            {
                float t = i / 56f;
                float x = .024f + t * length;
                float middle = Midline(x);
                float roundedFront = Mathf.Sqrt(Mathf.Clamp01((1f - t) * 9f));
                float half = depth * roundedFront * (.90f + .10f * Mathf.Sin(x * 23f + time * .35f));
                Vertex(x, middle - half, Sediment); Vertex(x, middle + half, Sediment);
                if (i > 0) ConnectStrip(vh, ribbon + (i - 1) * 2);
            }
            for (int i = 0; i < 12; i++)
            {
                float x = .035f + Mathf.Repeat(time * .13f + i / 12f, 1f) * .78f;
                if (x > length - .012f) continue;
                float y = Midline(x) + (i % 3 - 1) * depth * .48f;
                Droplet(new Vector2(x, y), .028f + i % 2 * .012f, depth * .14f, Eddy);
            }
        }

        static void ConnectStrip(VertexHelper vh, int index)
        {
            vh.AddTriangle(index, index + 1, index + 2);
            vh.AddTriangle(index + 2, index + 1, index + 3);
        }
    }
}
