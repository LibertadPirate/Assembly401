using System;
using UnityEngine;

// Token: 0x0200068F RID: 1679
public abstract class GClass819
{
	// Token: 0x060037CA RID: 14282 RVA: 0x0034B234 File Offset: 0x00349434
	public static Color smethod_0(float h, float s, float v, bool hdr)
	{
		Color white_COLOR = GClass842.WHITE_COLOR;
		white_COLOR.r = 0f;
		white_COLOR.g = 0f;
		white_COLOR.b = 0f;
		float num = h * 6f;
		int num2 = (int)Mathf.Floor(num);
		float num3 = num - (float)num2;
		float num4 = v * (1f - s);
		float r = v * (float)(1.0 - (double)s * (double)num3);
		float num5 = v * (float)(1.0 - (double)s * (1.0 - (double)num3));
		switch (num2 + 1)
		{
		case 1:
			white_COLOR.r = v;
			white_COLOR.g = num5;
			white_COLOR.b = num4;
			break;
		case 2:
			white_COLOR.r = r;
			white_COLOR.g = v;
			white_COLOR.b = num4;
			break;
		case 3:
			white_COLOR.r = num4;
			white_COLOR.g = v;
			white_COLOR.b = num5;
			break;
		}
		if (hdr)
		{
			return white_COLOR;
		}
		white_COLOR.r = Mathf.Clamp(white_COLOR.r, 0f, 1f);
		white_COLOR.g = Mathf.Clamp(white_COLOR.g, 0f, 1f);
		white_COLOR.b = Mathf.Clamp(white_COLOR.b, 0f, 1f);
		return white_COLOR;
	}

	// Token: 0x060037CB RID: 14283 RVA: 0x0034B38C File Offset: 0x0034958C
	static GClass819()
	{
		Color.RGBToHSV(GClass842.GREEN_COLOR, out GClass819.Vector3_1.x, out GClass819.Vector3_1.y, out GClass819.Vector3_1.z);
		GClass819.Vector3_0 = default(Vector3);
		Color.RGBToHSV(GClass842.RED_COLOR, out GClass819.Vector3_0.x, out GClass819.Vector3_0.y, out GClass819.Vector3_0.z);
	}

	// Token: 0x060037CC RID: 14284 RVA: 0x0019BE03 File Offset: 0x0019A003
	public static double smethod_1(double a, double b, double value)
	{
		if (Math.Abs(a - b) <= (double)Mathf.Epsilon)
		{
			return 0.0;
		}
		return GClass819.smethod_2((value - a) / (b - a));
	}

	// Token: 0x060037CD RID: 14285 RVA: 0x0019BE2B File Offset: 0x0019A02B
	public static double smethod_2(double value)
	{
		if (value < 0.0)
		{
			return 0.0;
		}
		if (value <= 1.0)
		{
			return value;
		}
		return 1.0;
	}

	// Token: 0x060037CE RID: 14286 RVA: 0x0019BE5A File Offset: 0x0019A05A
	public static Color smethod_3(this double value, double minValue, double maxValue, Vector3 minColorHsv, Vector3 maxColorHsv)
	{
		return GClass819.smethod_0(Mathf.Lerp(minColorHsv.x, maxColorHsv.x, (float)GClass819.smethod_1(minValue, maxValue, value)), GClass819.Vector3_1.y, GClass819.Vector3_1.z, true);
	}

	// Token: 0x060037CF RID: 14287 RVA: 0x0019BE91 File Offset: 0x0019A091
	public static Color GetColor(this double value, double minValue, double maxValue)
	{
		return value.smethod_3(minValue, maxValue, GClass819.Vector3_1, GClass819.Vector3_0);
	}

	// Token: 0x060037D0 RID: 14288 RVA: 0x0034B400 File Offset: 0x00349600
	public static string GetRichTextColor(this Color color)
	{
		if (color == Color.black)
		{
			return "black";
		}
		if (color == Color.white)
		{
			return "white";
		}
		if (color == Color.yellow)
		{
			return "yellow";
		}
		if (color == Color.red)
		{
			return "red";
		}
		if (color == Color.green)
		{
			return "green";
		}
		if (color == Color.blue)
		{
			return "blue";
		}
		if (color == Color.cyan)
		{
			return "cyan";
		}
		if (color == Color.magenta)
		{
			return "magenta";
		}
		if (color == Color.gray)
		{
			return "gray";
		}
		if (color == Color.clear)
		{
			return "clear";
		}
		return "#" + ColorUtility.ToHtmlStringRGB(color);
	}

	// Token: 0x04002BF3 RID: 11251
	[NonSerialized]
	public static Vector3 Vector3_0;

	// Token: 0x04002BF4 RID: 11252
	[NonSerialized]
	public static Vector3 Vector3_1 = default(Vector3);
}
