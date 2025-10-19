using System;
using UnityEngine;

// Token: 0x020007C4 RID: 1988
public abstract class GClass935
{
	// Token: 0x06004206 RID: 16902 RVA: 0x00374FE8 File Offset: 0x003731E8
	public static void UpdateHueVariation(this Material material, EHueVariationEnabledState state, string hueVariationEffect, int hueVariationId, Color hueVariationColor)
	{
		bool enable = state > EHueVariationEnabledState.Disabled;
		material.SetKeyword(hueVariationEffect, enable);
		if (state == EHueVariationEnabledState.EnabledWithColorModification)
		{
			material.SetColor(hueVariationId, hueVariationColor);
		}
	}
}
