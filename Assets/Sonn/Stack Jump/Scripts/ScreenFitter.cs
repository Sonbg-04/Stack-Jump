using UnityEngine;

namespace Sonn.StackJump
{
    public class ScreenFitter : MonoBehaviour
    {
        [Header("Target")]
        public SpriteRenderer sp;
        public Camera targetCamera;

        [Header("Fit Settings")]
        [Tooltip("Cover: phủ kín màn hình & giữ đúng tỉ lệ (khuyên dùng cho màn hình dọc).\nContain: nằm gọn trong màn hình.\nFitWidth / FitHeight: giữ tỉ lệ theo 1 chiều.\nStretch: kéo giãn X/Y độc lập.")]
        public SpriteFitMode fitMode = SpriteFitMode.Cover;
        public bool updateOnResize = true;
        public bool resetScale, fitX = true, fitY = true, isOverride;
        public float offsetX, offsetY;

        private int m_lastScreenWidth;
        private int m_lastScreenHeight;
        private float m_lastOrthoSize;

        private void Reset()
        {
            if (sp == null)
                sp = GetComponent<SpriteRenderer>();
        }

        private void Awake()
        {
            if (sp == null)
                sp = GetComponent<SpriteRenderer>();

            if (!isOverride)
                Fit();
        }

        private void Update()
        {
            if (isOverride || !updateOnResize)
                return;

            Camera cam = targetCamera != null ? targetCamera : Camera.main;
            if (cam == null)
                return;

            if (Screen.width != m_lastScreenWidth ||
                Screen.height != m_lastScreenHeight ||
                !Mathf.Approximately(cam.orthographicSize, m_lastOrthoSize))
            {
                Fit();
            }
        }

        [ContextMenu("Fit Now")]
        public void Fit()
        {
            if (sp == null)
                sp = GetComponent<SpriteRenderer>();

            Camera cam = targetCamera != null ? targetCamera : Camera.main;
            if (cam == null)
                return;

            Helper.FitSpriteToScreen(sp, fitMode, cam, resetScale, fitX, fitY, offsetX, offsetY);

            m_lastScreenWidth = Screen.width;
            m_lastScreenHeight = Screen.height;
            m_lastOrthoSize = cam.orthographicSize;
        }
    }
}
