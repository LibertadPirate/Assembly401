using System;
using UnityEngine;

// Token: 0x02000550 RID: 1360
public struct ArmorResistanceStruct
{
	// Token: 0x06002C51 RID: 11345 RVA: 0x003269D8 File Offset: 0x00324BD8
	public float GetPenetrationChance(float penetrationPower)
	{
		float result;
		if (this.RealResistance >= penetrationPower + 15f)
		{
			result = 0f;
		}
		else if (this.RealResistance >= penetrationPower)
		{
			result = 0.4f * Mathf.Pow(this.RealResistance - penetrationPower - 15f, 2f);
		}
		else if (this.RealResistance <= penetrationPower + -15f)
		{
			result = 100f;
		}
		else
		{
			result = 100f + penetrationPower / (0.9f * this.RealResistance - penetrationPower);
		}
		return result;
	}

	// Token: 0x0400234B RID: 9035
	[NonSerialized]
	public const float Float_0 = 0f;

	// Token: 0x0400234C RID: 9036
	[NonSerialized]
	public const float Float_1 = 100f;

	// Token: 0x0400234D RID: 9037
	[NonSerialized]
	public const float Float_2 = 15f;

	// Token: 0x0400234E RID: 9038
	[NonSerialized]
	public const float Float_3 = -15f;

	// Token: 0x0400234F RID: 9039
	[NonSerialized]
	public const float Float_4 = 0.4f;

	// Token: 0x04002350 RID: 9040
	[NonSerialized]
	public const float Float_5 = 0.9f;

	// Token: 0x04002351 RID: 9041
	public float RealResistance;

	// Token: 0x04002352 RID: 9042
	public float ArmorClassResistance;

	// Token: 0x04002353 RID: 9043
	public float CF;
}
