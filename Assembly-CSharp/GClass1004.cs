using System;
using UnityEngine;

// Token: 0x0200096D RID: 2413
public abstract class GClass1004
{
	// Token: 0x06004EB6 RID: 20150 RVA: 0x003BFD0C File Offset: 0x003BDF0C
	public static void Fill(this Texture2D t, Color c)
	{
		Color[] array = new Color[t.width * t.height];
		for (int i = 0; i < t.width * t.height; i++)
		{
			array[i] = c;
		}
		t.SetPixels(array);
	}

	// Token: 0x06004EB7 RID: 20151 RVA: 0x001AC607 File Offset: 0x001AA807
	public static void DrawLine(this Texture2D tex, Vector2 v1, Vector2 v2, Color col)
	{
		tex.DrawLine((int)v1.x, (int)v1.y, (int)v2.x, (int)v2.y, col);
	}

	// Token: 0x06004EB8 RID: 20152 RVA: 0x003BFD54 File Offset: 0x003BDF54
	public static void DrawLine(this Texture2D tex, int x0, int y0, int x1, int y1, Color col)
	{
		int num = y1 - y0;
		int num2 = x1 - x0;
		int num3;
		if (num < 0)
		{
			num = -num;
			num3 = -1;
		}
		else
		{
			num3 = 1;
		}
		int num4;
		if (num2 < 0)
		{
			num2 = -num2;
			num4 = -1;
		}
		else
		{
			num4 = 1;
		}
		num <<= 1;
		num2 <<= 1;
		tex.SetPixel(x0, y0, col);
		float num5;
		if (num2 > num)
		{
			num5 = (float)(num - (num2 >> 1));
			while (Mathf.Abs(x0 - x1) > 1)
			{
				if (num5 >= 0f)
				{
					y0 += num3;
					num5 -= (float)num2;
				}
				x0 += num4;
				num5 += (float)num;
				tex.SetPixel(x0, y0, col);
			}
			return;
		}
		num5 = (float)(num2 - (num >> 1));
		while (Mathf.Abs(y0 - y1) > 1)
		{
			if (num5 >= 0f)
			{
				x0 += num4;
				num5 -= (float)num;
			}
			y0 += num3;
			num5 += (float)num2;
			tex.SetPixel(x0, y0, col);
		}
	}
}
