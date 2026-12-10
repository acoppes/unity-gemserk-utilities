using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.DataAssets
{
    public static class ColorSetExtensions
    {
        public static Texture2D CreateLutTexture(this ColorSet colorSet)
        {
            return CreateLutTexture(colorSet.colors);
        }
        
        public static Texture2D CreateLutTexture(Color[] colors)
        {
            var lutColors = new Color[colors.Length];
                    
            Array.Copy(colors, lutColors, lutColors.Length);
                    
            var lutTexture = new Texture2D(lutColors.Length, 1, TextureFormat.ARGB32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            
            lutTexture.SetPixels(lutColors);
            lutTexture.Apply();
            
            return lutTexture;
        }
        
        public static List<Color> CopyPalFileContentsToColorSet(string[] palContents)
        {
            var parsedColors = new List<Color>();

            for (var i = 3; i < palContents.Length; i++)
            {
                var colors = palContents[i].Split(' ');
                var alpha = 1f;

                if (colors.Length > 3)
                {
                    alpha = int.Parse(colors[3]) / 255f;
                }
                
                var parsedColor = new Color(int.Parse(colors[0]) / 255f, int.Parse(colors[1]) / 255f, 
                    int.Parse(colors[2]) / 255f, alpha);
                if (parsedColor.Equals(new Color(0, 0, 0, 0)))
                {
                    continue;
                }
                parsedColors.Add(parsedColor);
            }

            return parsedColors;
        }
        
        public static string[] ConverToPalFormat(ColorSet colorSet)
        {
            var contents = new string[3 + colorSet.colors.Length];
            contents[0] = "JASC-PAL";
            contents[1] = "0100";
            contents[2] = $"{colorSet.colors.Length}";
                    
            for (var i = 0; i < colorSet.colors.Length; i++)
            {
                var color = colorSet.colors[i];
                contents[i + 3] = $"{(int)(color.r * 255f)} {(int)(color.g * 255f)} {(int)(color.b * 255f)}";
            }

            return contents;
        }

        public static bool CompareColors(Color a, Color b)
        {
            if (Mathf.RoundToInt(a.r * 255) != Mathf.RoundToInt(b.r * 255))
                return false;
            if (Mathf.RoundToInt(a.g * 255) != Mathf.RoundToInt(b.g * 255))
                return false;
            if (Mathf.RoundToInt(a.b * 255) != Mathf.RoundToInt(b.b * 255))
                return false;
            if (Mathf.RoundToInt(a.a * 255) != Mathf.RoundToInt(b.a * 255))
                return false;
            return true;
        }
    }
}