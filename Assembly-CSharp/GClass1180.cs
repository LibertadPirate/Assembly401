using System;
using System.Runtime.CompilerServices;
using Audio.AuxiliaryAudioUtils;
using UnityEngine;

// Token: 0x02000B11 RID: 2833
public class GClass1180
{
	// Token: 0x17000D0E RID: 3342
	// (get) Token: 0x06005A03 RID: 23043 RVA: 0x001B4344 File Offset: 0x001B2544
	public int HighAudioSourcePriority { get; }

	// Token: 0x17000D0F RID: 3343
	// (get) Token: 0x06005A04 RID: 23044 RVA: 0x001B434C File Offset: 0x001B254C
	public int MedAudioSourcePriority { get; }

	// Token: 0x17000D10 RID: 3344
	// (get) Token: 0x06005A05 RID: 23045 RVA: 0x001B4354 File Offset: 0x001B2554
	public int LowAudioSourcePriority { get; }

	// Token: 0x06005A06 RID: 23046 RVA: 0x003EDFA4 File Offset: 0x003EC1A4
	public GClass1180(int lowPriority = 256, int medPriority = 128, int highPriority = 64)
	{
		this.HighAudioSourcePriority = highPriority;
		this.MedAudioSourcePriority = medPriority;
		this.LowAudioSourcePriority = lowPriority;
		this.Int_3 = new int[]
		{
			this.LowAudioSourcePriority,
			this.MedAudioSourcePriority,
			this.HighAudioSourcePriority
		};
	}

	// Token: 0x06005A07 RID: 23047 RVA: 0x003EDFF4 File Offset: 0x003EC1F4
	public int CalculatePriority(float currentDistance, float maxDistance)
	{
		float num = Mathf.Clamp01(currentDistance / maxDistance);
		int num2 = Mathf.RoundToInt((1f - num) * (float)(this.Int_3.Length - 1));
		num2 = Mathf.Clamp(num2, 0, this.Int_3.Length - 1);
		return this.Int_3[num2];
	}

	// Token: 0x06005A08 RID: 23048 RVA: 0x003EE040 File Offset: 0x003EC240
	public float CalculateQualityFactorSq(float currentDistanceSquared, float maxDistanceSquared)
	{
		int num = this.CalculatePriority(currentDistanceSquared, maxDistanceSquared);
		if (num == this.HighAudioSourcePriority)
		{
			return 1f;
		}
		if (num == this.MedAudioSourcePriority)
		{
			return 0.6666667f;
		}
		return 0.33333334f;
	}

	// Token: 0x06005A09 RID: 23049 RVA: 0x003EE07C File Offset: 0x003EC27C
	public EAudioSourcePriority GetPriority(float currentDistance, float maxDistance)
	{
		if (currentDistance > maxDistance)
		{
			return EAudioSourcePriority.OutOfRange;
		}
		int num = this.CalculatePriority(currentDistance, maxDistance);
		if (num == this.HighAudioSourcePriority)
		{
			return EAudioSourcePriority.High;
		}
		if (num == this.MedAudioSourcePriority)
		{
			return EAudioSourcePriority.Medium;
		}
		return EAudioSourcePriority.Low;
	}

	// Token: 0x04004FCD RID: 20429
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04004FCE RID: 20430
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x04004FCF RID: 20431
	[CompilerGenerated]
	[NonSerialized]
	public int Int_2;

	// Token: 0x04004FD0 RID: 20432
	[NonSerialized]
	public int[] Int_3;
}
