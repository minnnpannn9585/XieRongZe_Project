using UnityEngine;

namespace Qingxi
{
    /// <summary>The menu's saved illustration and camera. No procedural scenery is created at runtime.</summary>
    public sealed class QingxiPoster : MonoBehaviour
    {
        [SerializeField] Camera posterCamera;
        [SerializeField] Vector3 cameraCenter = new Vector3(5.13f, 0f, -10f);
        [SerializeField] float sway = 0.06f;
        Bounds illustrationBounds;
        float authoredSize;

        public void Configure(Camera camera, Vector3 center)
        {
            posterCamera = camera;
            cameraCenter = center;
        }

        void Start()
        {
            if (posterCamera == null) return;
            authoredSize = posterCamera.orthographicSize;
            SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();
            if (renderers.Length == 0) return;
            illustrationBounds = renderers[0].bounds;
            foreach (SpriteRenderer renderer in renderers)
                illustrationBounds.Encapsulate(renderer.bounds);
        }

        void LateUpdate()
        {
            if (posterCamera == null) return;
            Vector3 center = cameraCenter;
            if (illustrationBounds.size.x > 2f * Mathf.Abs(sway) && posterCamera.aspect > 0f)
            {
                // The left half of the screen is the landscape. Fill it through resizes
                // and leave enough overscan for the poster's gentle horizontal motion.
                float halfWidth = Mathf.Min(authoredSize * posterCamera.aspect,
                    illustrationBounds.size.x - 2f * Mathf.Abs(sway));
                posterCamera.orthographicSize = halfWidth / posterCamera.aspect;
                center.x = illustrationBounds.center.x + 0.5f * halfWidth;
            }
            center.x += Mathf.Sin(Time.unscaledTime * 0.25f) * sway;
            posterCamera.transform.position = center;
        }
    }
}
