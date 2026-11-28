using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace NevernamedsSigils
{
    public static class TexTools
    {
        public static Sprite ConvertTexToSprite(Texture2D tex, Vector2? pivot = null)
        {
            Vector2 actualPivot = new Vector2(0.5f, 0.5f);
            if (pivot != null)
            {
                actualPivot = new Vector2(pivot.Value.x, pivot.Value.y);
            }
            tex.filterMode = FilterMode.Point;
            Sprite texSprite1 = Sprite.Create(tex, new Rect(0.0f, 0.0f, tex.width, tex.height), actualPivot, 100.0f);
            return texSprite1;
        }
        public static Sprite GenerateAct2Portrait(Texture2D tex)
        {
            tex.filterMode = FilterMode.Point;
            Sprite texSprite1 = Sprite.Create(tex, new Rect(0.0f, 0.0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100.0f);
            return texSprite1;
        }
        public static Texture2D LoadTex(string path)
        {
            byte[] imgBytes = ExtractEmbeddedResource(path);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.LoadImage(imgBytes);
            tex.filterMode = FilterMode.Point;
            return tex;
        }
        public static byte[] ExtractEmbeddedResource(String filePath)
        {
            filePath = filePath.Replace("/", ".");
            filePath = filePath.Replace("\\", ".");
            var baseAssembly = Assembly.GetCallingAssembly();
            using (Stream resFilestream = baseAssembly.GetManifestResourceStream(filePath))
            {
                if (resFilestream == null)
                {

                    return null;
                }
                byte[] ba = new byte[resFilestream.Length];
                resFilestream.Read(ba, 0, ba.Length);
                return ba;
            }
        }
    }
}
