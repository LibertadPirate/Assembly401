using System;
using EFT.Weather;
using UnityEngine;

// Token: 0x02001563 RID: 5475
public abstract class GClass2603
{
	// Token: 0x0600AD94 RID: 44436 RVA: 0x001EB55A File Offset: 0x001E975A
	public static float ToValue(this EFogType currentEnum)
	{
		switch (currentEnum)
		{
		case EFogType.NoFog:
			return 0.004f;
		case EFogType.Faint:
			return 0.015f;
		case EFogType.Fog:
			return 0.035f;
		case EFogType.Heavy:
			return 0.075f;
		case EFogType.Continuous:
			return 0.01f;
		default:
			return 0.004f;
		}
	}

	// Token: 0x0600AD95 RID: 44437 RVA: 0x00507E74 File Offset: 0x00506074
	public static float NormalizeFogValueToActualMinMax(float curveParameterFog)
	{
		float a = EFogType.NoFog.ToValue();
		float b = EFogType.Continuous.ToValue();
		return Mathf.InverseLerp(a, b, curveParameterFog);
	}

	// Token: 0x04008BFA RID: 35834
	[NonSerialized]
	public const float Float_0 = 0.004f;

	// Token: 0x04008BFB RID: 35835
	[NonSerialized]
	public const float Float_1 = 0.015f;

	// Token: 0x04008BFC RID: 35836
	[NonSerialized]
	public const float Float_2 = 0.035f;

	// Token: 0x04008BFD RID: 35837
	[NonSerialized]
	public const float Float_3 = 0.075f;

	// Token: 0x04008BFE RID: 35838
	[NonSerialized]
	public const float Float_4 = 0.01f;
}
