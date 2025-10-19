using System;
using EFT.UI.Settings;
using UnityEngine;

// Token: 0x02001FA2 RID: 8098
public abstract class GClass3852
{
	// Token: 0x0600F9B3 RID: 63923 RVA: 0x005F49EC File Offset: 0x005F2BEC
	public static Color GetBodyPartColor(this EHealthColorScheme colorScheme, float healthNormalized, bool destroyed)
	{
		healthNormalized = Mathf.Clamp(healthNormalized, 0f, 1f);
		healthNormalized *= healthNormalized;
		if (destroyed)
		{
			return Color.black;
		}
		if (colorScheme == EHealthColorScheme.WhiteToRed)
		{
			Color result = Color.red.Gamma(healthNormalized);
			result.a = 0.8f - healthNormalized * 0.6f;
			return result;
		}
		if (colorScheme == EHealthColorScheme.GreenToRed)
		{
			return GClass808.ColorFromHSV(healthNormalized * 120f, 1f, 1f);
		}
		throw new ArgumentOutOfRangeException();
	}
}
