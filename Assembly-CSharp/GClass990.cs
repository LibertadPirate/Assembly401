using System;
using UnityEngine;

// Token: 0x0200093E RID: 2366
public abstract class GClass990
{
	// Token: 0x06004C98 RID: 19608 RVA: 0x003B2054 File Offset: 0x003B0254
	public static void FuncGraph(ref Texture2D texture, ref Color32[] colors, Func<float, float> func, Vector2 gSize, int width, int height, float start, float softness)
	{
		if (texture == null)
		{
			texture = new Texture2D(width, height, TextureFormat.RGB24, false);
			texture.name = "OlegUtils";
			colors = texture.GetPixels32();
		}
		Color32 color = new Color32(0, 0, 0, byte.MaxValue);
		Color32 color2 = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		for (int i = 0; i < colors.Length; i++)
		{
			colors[i] = color;
		}
		float num = gSize.x / (float)width;
		float num2 = 1f / gSize.y;
		for (int j = 0; j < width; j++)
		{
			float arg = (float)j * num;
			float num3 = Mathf.Clamp01(func(arg) * num2);
			colors[j + width * (int)(num3 * (float)(height - 1))] = color2;
		}
		texture.SetPixels32(colors);
		texture.Apply();
	}

	// Token: 0x06004C99 RID: 19609 RVA: 0x001AAFA7 File Offset: 0x001A91A7
	public static Texture2D GetTexture(int width, int heigth, params Color[] colors)
	{
		Texture2D texture2D = new Texture2D(width, heigth, TextureFormat.RGBA32, false);
		texture2D.name = "OlegUtils";
		texture2D.SetPixels(colors);
		texture2D.filterMode = FilterMode.Point;
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x06004C9A RID: 19610 RVA: 0x001AAFD1 File Offset: 0x001A91D1
	public static Color[] GetColors(Texture texture)
	{
		return ((Texture2D)texture).GetPixels();
	}

	// Token: 0x06004C9B RID: 19611 RVA: 0x001AAFDE File Offset: 0x001A91DE
	public static Texture GetTexture(Color[] colors)
	{
		int num = (int)Mathf.Sqrt((float)colors.Length);
		Texture2D texture2D = new Texture2D(num, num);
		texture2D.name = "OlegUtils";
		texture2D.SetPixels(colors);
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x06004C9C RID: 19612 RVA: 0x003B213C File Offset: 0x003B033C
	public static Color[] ColorSelect(Color[] colors, Color color, float contrast)
	{
		float num = color.r / color.g;
		float num2 = color.r / color.b;
		float num3 = color.r + color.g + color.b;
		for (int i = 0; i < colors.Length; i++)
		{
			Color color2 = colors[i];
			float num4 = num - color2.r / color2.g;
			float num5 = num2 - color2.r / color2.b;
			float num6 = num3 - (color2.r + color2.g + color2.b);
			if (num4 < 0f)
			{
				num4 = -num4;
			}
			if (num5 < 0f)
			{
				num5 = -num5;
			}
			if (num6 < 0f)
			{
				num6 = -num5;
			}
			float num7 = 1f - (num4 + num5 + num6) * contrast;
			colors[i] = new Color(num7, num7, num7, 1f);
		}
		return colors;
	}

	// Token: 0x06004C9D RID: 19613 RVA: 0x003B222C File Offset: 0x003B042C
	public static Color[] GetMipMap(Color[] inColors, int level)
	{
		int num = 1 << level;
		int num2 = num * num;
		int num3 = (int)Mathf.Sqrt((float)inColors.Length) >> level;
		Color[] array = new Color[num3 * num3];
		float num4 = 1f / (float)num2;
		int i = 0;
		int num5 = -1;
		int num6 = -1;
		while (i < inColors.Length)
		{
			if (i % num == 0)
			{
				num5++;
				if (num5 % num3 == 0)
				{
					num6++;
					if (num6 % num != 0)
					{
						num5 -= num3;
					}
				}
			}
			Color[] array2 = array;
			int num7 = num5;
			array2[num7].r = array2[num7].r + inColors[i].r * num4;
			Color[] array3 = array;
			int num8 = num5;
			array3[num8].g = array3[num8].g + inColors[i].g * num4;
			Color[] array4 = array;
			int num9 = num5;
			array4[num9].b = array4[num9].b + inColors[i].b * num4;
			i++;
		}
		return array;
	}
}
