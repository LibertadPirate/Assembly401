using System;
using UnityEngine;

// Token: 0x0200094B RID: 2379
public class CullingLightObjectInverse : CullingLightObject
{
	// Token: 0x06004D1C RID: 19740 RVA: 0x003B5088 File Offset: 0x003B3288
	public override void UpdateCullingObject(float multiplier, float shadowMultiplier)
	{
		this.CullDistance = base.GetFadEndDistance();
		float num = (CullingManager.Instance.IsOpticEnabled() & Mathf.Approximately(multiplier, 0f)) ? 1f : multiplier;
		num *= base.IntensityMultiplier;
		if (base.GetFlicker() != null && base.GetFlicker().enabled)
		{
			base.GetFlicker().CullingCoef = 1f - num;
			return;
		}
		base.GetLight().intensity = base.getMaxIntensityFinal() * (1f - num);
	}
}
