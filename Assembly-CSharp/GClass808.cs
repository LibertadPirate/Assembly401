using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

// Token: 0x02000684 RID: 1668
public abstract class GClass808
{
	// Token: 0x0600375B RID: 14171 RVA: 0x0019B90C File Offset: 0x00199B0C
	public static Color Saturation(this Color color, float value)
	{
		return new Color(color.r * value, color.g * value, color.b * value);
	}

	// Token: 0x0600375C RID: 14172 RVA: 0x0034887C File Offset: 0x00346A7C
	public static Color Gamma(this Color color, float value)
	{
		GClass808.Struct84 @struct;
		@struct.value = value;
		return new Color(GClass808.smethod_0(color.r, ref @struct), GClass808.smethod_0(color.g, ref @struct), GClass808.smethod_0(color.b, ref @struct));
	}

	// Token: 0x0600375D RID: 14173 RVA: 0x003488C0 File Offset: 0x00346AC0
	public static Color ColorFromHSV(float hue, float saturation, float value)
	{
		int num = Convert.ToInt32(Math.Floor((double)(hue / 60f))) % 6;
		double num2 = (double)(hue / 60f) - Math.Floor((double)(hue / 60f));
		value *= 255f;
		byte b = Convert.ToByte(value);
		byte b2 = Convert.ToByte(value * (1f - saturation));
		byte b3 = Convert.ToByte((double)value * (1.0 - num2 * (double)saturation));
		byte b4 = Convert.ToByte((double)value * (1.0 - (1.0 - num2) * (double)saturation));
		switch (num)
		{
		case 0:
			return new Color32(b, b4, b2, byte.MaxValue);
		case 1:
			return new Color32(b3, b, b2, byte.MaxValue);
		case 2:
			return new Color32(b2, b, b4, byte.MaxValue);
		case 3:
			return new Color32(b2, b3, b, byte.MaxValue);
		case 4:
			return new Color32(b4, b2, b, byte.MaxValue);
		default:
			return new Color32(b, b2, b3, byte.MaxValue);
		}
	}

	// Token: 0x0600375E RID: 14174 RVA: 0x0019B92B File Offset: 0x00199B2B
	public static Color SetAlpha(this Color color, float alpha)
	{
		color.a = alpha;
		return color;
	}

	// Token: 0x0600375F RID: 14175 RVA: 0x0019B936 File Offset: 0x00199B36
	[CompilerGenerated]
	public static float smethod_0(float originalChannel, ref GClass808.Struct84 struct84_0)
	{
		if (struct84_0.value > 0f)
		{
			return originalChannel + (1f - originalChannel) * struct84_0.value;
		}
		return originalChannel - originalChannel * struct84_0.value;
	}

	// Token: 0x02002408 RID: 9224
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct84
	{
		// Token: 0x0400D640 RID: 54848
		public float value;
	}
}
