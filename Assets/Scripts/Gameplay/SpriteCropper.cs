using System.Collections.Generic;
using UnityEngine;

namespace MasakMasak.Gameplay
{
    /// <summary>
    /// Memotong area transparan berlebih pada sprite (mis. aset layer 1920x1080)
    /// agar tampil penuh dan jelas di Buku Resep maupun animasi seret.
    /// </summary>
    public static class SpriteCropper
    {
        private static readonly Dictionary<Sprite, Sprite> Cache = new Dictionary<Sprite, Sprite>();

        public static Sprite GetTightSprite(Sprite source)
        {
            if (source == null) return null;
            if (Cache.TryGetValue(source, out Sprite cached) && cached != null)
            {
                return cached;
            }

            Texture2D tex = source.texture;
            if (tex == null) return source;

            Rect fullRect = source.rect;
            Rect srcRect = source.textureRect;
            int srcX = Mathf.Clamp(Mathf.FloorToInt(srcRect.x), 0, tex.width - 1);
            int srcY = Mathf.Clamp(Mathf.FloorToInt(srcRect.y), 0, tex.height - 1);
            int w = Mathf.Min(Mathf.RoundToInt(srcRect.width), tex.width - srcX);
            int h = Mathf.Min(Mathf.RoundToInt(srcRect.height), tex.height - srcY);
            if (w <= 4 || h <= 4) return source;

            bool flippedY;
            Color32[] pixels = ReadRectPixels(tex, srcX, srcY, w, h, out flippedY);
            if (pixels == null || pixels.Length != w * h)
            {
                Cache[source] = source;
                return source;
            }

            int minX = w;
            int minY = h;
            int maxX = -1;
            int maxY = -1;

            for (int y = 0; y < h; y++)
            {
                int rowOffset = y * w;
                for (int x = 0; x < w; x++)
                {
                    if (pixels[rowOffset + x].a > 12)
                    {
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
                }
            }

            if (maxX < minX || maxY < minY)
            {
                Cache[source] = source;
                return source;
            }

            if (flippedY)
            {
                int origMinY = h - 1 - maxY;
                int origMaxY = h - 1 - minY;
                minY = origMinY;
                maxY = origMaxY;
            }

            int pad = 4;
            minX = Mathf.Max(0, minX - pad);
            minY = Mathf.Max(0, minY - pad);
            maxX = Mathf.Min(w - 1, maxX + pad);
            maxY = Mathf.Min(h - 1, maxY + pad);

            int cropW = maxX - minX + 1;
            int cropH = maxY - minY + 1;

            // Bandingkan dengan source.rect (bukan textureRect), karena sprite Tight-mesh
            // punya textureRect yang sudah kecil tapi source.rect masih ukuran kanvas penuh (mis. 735x339).
            if (cropW >= fullRect.width * 0.92f && cropH >= fullRect.height * 0.92f)
            {
                Cache[source] = source;
                return source;
            }

            int texX = Mathf.Clamp(srcX + minX, 0, tex.width - 1);
            int texY = Mathf.Clamp(srcY + minY, 0, tex.height - 1);
            int finalW = Mathf.Min(cropW, tex.width - texX);
            int finalH = Mathf.Min(cropH, tex.height - texY);
            if (finalW <= 0 || finalH <= 0)
            {
                Cache[source] = source;
                return source;
            }

            Rect tightRect = new Rect(texX, texY, finalW, finalH);
            Sprite cropped = Sprite.Create(tex, tightRect, new Vector2(0.5f, 0.5f), source.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            cropped.name = source.name + "_Cropped";
            Cache[source] = cropped;
            return cropped;
        }

        private static Color32[] ReadRectPixels(Texture2D tex, int x, int y, int w, int h, out bool flippedY)
        {
            if (tex.isReadable)
            {
                flippedY = false;
                Color[] block = tex.GetPixels(x, y, w, h);
                Color32[] result = new Color32[block.Length];
                for (int i = 0; i < block.Length; i++)
                {
                    result[i] = block[i];
                }
                return result;
            }

            flippedY = SystemInfo.graphicsUVStartsAtTop;
            RenderTexture rt = null;
            RenderTexture prev = null;
            try
            {
                rt = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32);
                prev = RenderTexture.active;
                Graphics.Blit(tex, rt);
                RenderTexture.active = rt;

                Texture2D readable = new Texture2D(w, h, TextureFormat.RGBA32, false);
                int readY = flippedY ? (tex.height - y - h) : y;
                readable.ReadPixels(new Rect(x, readY, w, h), 0, 0);
                readable.Apply(false, false);

                RenderTexture.active = prev;
                prev = null;
                RenderTexture.ReleaseTemporary(rt);
                rt = null;

                Color32[] pixels = readable.GetPixels32();
                Object.Destroy(readable);
                return pixels;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[SpriteCropper] Gagal baca piksel untuk " + tex.name + ": " + e.Message);
                if (prev != null) RenderTexture.active = prev;
                if (rt != null) RenderTexture.ReleaseTemporary(rt);
                flippedY = false;
                return null;
            }
        }
    }
}
