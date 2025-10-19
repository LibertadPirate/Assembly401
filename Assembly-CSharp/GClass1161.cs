using System;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000AC0 RID: 2752
public class GClass1161
{
	// Token: 0x060058C8 RID: 22728 RVA: 0x003E8220 File Offset: 0x003E6420
	public void Compute(Vector3 listenerPos, Vector3 sourcePos, AudioGroupOcclusionSettings settings, bool isPropagationActive, out float lowPassResonance, out float highPassResonance)
	{
		if (!isPropagationActive)
		{
			lowPassResonance = 1f;
			highPassResonance = 1f;
			return;
		}
		float num = GClass1162.CalculateVerticalDot(listenerPos, sourcePos);
		float num2 = Mathf.Abs(num);
		float t = Mathf.Clamp01((num2 - 0.1f) / 0.9f);
		float b = settings.propagationEQPreset.lpfSettings.resonanceCurve.Evaluate(num2);
		lowPassResonance = Mathf.Lerp(1f, b, t);
		if (num > 0.1f)
		{
			float b2 = settings.propagationEQPreset.hpfSettings.resonanceCurve.Evaluate(num2);
			highPassResonance = Mathf.Lerp(1f, b2, t);
			return;
		}
		highPassResonance = 1f;
	}

	// Token: 0x04004D8D RID: 19853
	[NonSerialized]
	public const float Float_0 = 0.1f;
}
