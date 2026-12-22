using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Sonn.StackJump
{
    public enum SpriteFitMode
    {
        Cover,      // Giữ tỉ lệ gốc, phủ kín toàn bộ màn hình (khuyên dùng cho background màn hình dọc)
        Contain,    // Giữ tỉ lệ gốc, nằm gọn trong màn hình (không bị cắt ảnh)
        FitWidth,   // Giữ tỉ lệ gốc, fit vừa chiều ngang màn hình
        FitHeight,  // Giữ tỉ lệ gốc, fit vừa chiều dọc màn hình
        Stretch     // Kéo giãn độc lập X/Y theo fitX, fitY (cách cũ)
    }

    public static class Helper
    {
        public static void ClearChilds(Transform root)
        {
            if (root)
            {
                int childs = root.childCount;

                if (childs > 0)
                {
                    for (int i = 0; i < childs; i++)
                    {
                        var child = root.GetChild(i);

                        if (child)
                            MonoBehaviour.Destroy(child.gameObject);
                    }
                }
            }
        }

        public static Vector2 Get2DCamSize()
        {
            return new Vector2(2f * Camera.main.aspect * Camera.main.orthographicSize, 2f * Camera.main.orthographicSize);
        }

        public static void FitSpriteToScreen(SpriteRenderer sp, bool resetScale = true, bool fitX = true, bool fixY = true, float offsetX = 0, float offsetY = 0)
        {
            FitSpriteToScreen(sp, SpriteFitMode.Stretch, Camera.main, resetScale, fitX, fixY, offsetX, offsetY);
        }

        public static void FitSpriteToScreen(
            SpriteRenderer sp,
            SpriteFitMode fitMode,
            Camera cam = null,
            bool resetScale = true,
            bool fitX = true,
            bool fitY = true,
            float offsetX = 0f,
            float offsetY = 0f)
        {
            if (cam == null)
                cam = Camera.main;

            if (sp == null || sp.sprite == null || cam == null || !cam.orthographic)
                return;

            if (resetScale)
                sp.transform.localScale = Vector3.one;

            float spriteWidth = sp.sprite.bounds.size.x;
            float spriteHeight = sp.sprite.bounds.size.y;

            if (spriteWidth <= 0f || spriteHeight <= 0f)
                return;

            float worldScreenHeight = cam.orthographicSize * 2f;
            float worldScreenWidth = worldScreenHeight * cam.aspect;

            float parentScaleX = 1f;
            float parentScaleY = 1f;
            if (sp.transform.parent != null)
            {
                Vector3 parentLossy = sp.transform.parent.lossyScale;
                if (!Mathf.Approximately(parentLossy.x, 0f))
                    parentScaleX = Mathf.Abs(parentLossy.x);
                if (!Mathf.Approximately(parentLossy.y, 0f))
                    parentScaleY = Mathf.Abs(parentLossy.y);
            }

            float worldScaleX = worldScreenWidth / spriteWidth;
            float worldScaleY = worldScreenHeight / spriteHeight;

            Vector3 newScale = sp.transform.localScale;

            switch (fitMode)
            {
                case SpriteFitMode.Cover:
                {
                    float uniformScale = Mathf.Max(worldScaleX, worldScaleY);
                    newScale.x = uniformScale / parentScaleX + offsetX;
                    newScale.y = uniformScale / parentScaleY + offsetY;
                    break;
                }
                case SpriteFitMode.Contain:
                {
                    float uniformScale = Mathf.Min(worldScaleX, worldScaleY);
                    newScale.x = uniformScale / parentScaleX + offsetX;
                    newScale.y = uniformScale / parentScaleY + offsetY;
                    break;
                }
                case SpriteFitMode.FitWidth:
                {
                    newScale.x = worldScaleX / parentScaleX + offsetX;
                    newScale.y = worldScaleX / parentScaleY + offsetY;
                    break;
                }
                case SpriteFitMode.FitHeight:
                {
                    newScale.x = worldScaleY / parentScaleX + offsetX;
                    newScale.y = worldScaleY / parentScaleY + offsetY;
                    break;
                }
                case SpriteFitMode.Stretch:
                default:
                {
                    if (fitX)
                        newScale.x = worldScaleX / parentScaleX + offsetX;
                    if (fitY)
                        newScale.y = worldScaleY / parentScaleY + offsetY;
                    break;
                }
            }

            sp.transform.localScale = newScale;
        }
    }
}
