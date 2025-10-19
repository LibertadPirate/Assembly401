using System;
using UnityEngine;

// Token: 0x020000C0 RID: 192
public abstract class GClass5
{
	// Token: 0x06000519 RID: 1305 RVA: 0x00178C9E File Offset: 0x00176E9E
	public static Color MulRGB(Color color, float multiplier)
	{
		if (multiplier == 1f)
		{
			return color;
		}
		return new Color(color.r * multiplier, color.g * multiplier, color.b * multiplier, color.a);
	}

	// Token: 0x0600051A RID: 1306 RVA: 0x00178CCD File Offset: 0x00176ECD
	public static Color MulRGBA(Color color, float multiplier)
	{
		if (multiplier == 1f)
		{
			return color;
		}
		return new Color(color.r * multiplier, color.g * multiplier, color.b * multiplier, color.a * multiplier);
	}

	// Token: 0x0600051B RID: 1307 RVA: 0x00178CFE File Offset: 0x00176EFE
	public static Color PowRGB(Color color, float power)
	{
		if (power == 1f)
		{
			return color;
		}
		return new Color(Mathf.Pow(color.r, power), Mathf.Pow(color.g, power), Mathf.Pow(color.b, power), color.a);
	}

	// Token: 0x0600051C RID: 1308 RVA: 0x0027C1CC File Offset: 0x0027A3CC
	public static Color PowRGBA(Color color, float power)
	{
		if (power == 1f)
		{
			return color;
		}
		return new Color(Mathf.Pow(color.r, power), Mathf.Pow(color.g, power), Mathf.Pow(color.b, power), Mathf.Pow(color.a, power));
	}
}
