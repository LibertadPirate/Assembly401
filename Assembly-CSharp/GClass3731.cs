using System;
using UnityEngine;

// Token: 0x02001D37 RID: 7479
public class GClass3731 : GClass3726<float>
{
	// Token: 0x0600E4E6 RID: 58598 RVA: 0x005A6BB0 File Offset: 0x005A4DB0
	public GClass3731(int randomsCount, int seed, int nextValueID = 0) : base(randomsCount, nextValueID)
	{
		this.Int_2 = seed;
		UnityEngine.Random.InitState(seed);
		int num = 0;
		float minInclusive = -1f;
		float maxInclusive = (float)-0.6666666567325592;
		for (int i = 0; i < this.Int_1; i++)
		{
			float num2 = (float)i / (float)this.Int_1;
			if (num2 > GClass3731.Float_2[num] && num2 < 1f)
			{
				num++;
				minInclusive = -1f + (float)num * 0.33333334f;
				maxInclusive = -1f + (float)(num + 1) * 0.33333334f;
			}
			this.Gparam_0[i] = UnityEngine.Random.Range(minInclusive, maxInclusive);
		}
		UnityEngine.Random.InitState(seed);
		int j = this.Gparam_0.Length;
		while (j > 1)
		{
			j--;
			int num3 = UnityEngine.Random.Range(0, j + 1);
			float num4 = this.Gparam_0[num3];
			this.Gparam_0[num3] = this.Gparam_0[j];
			this.Gparam_0[j] = num4;
		}
	}

	// Token: 0x0600E4E7 RID: 58599 RVA: 0x00210378 File Offset: 0x0020E578
	public GClass3731(GClass3723 setupInfo) : this(setupInfo.Count, setupInfo.Seed, setupInfo.Index)
	{
	}

	// Token: 0x17002783 RID: 10115
	// (get) Token: 0x0600E4E8 RID: 58600 RVA: 0x00210392 File Offset: 0x0020E592
	public int Seed
	{
		get
		{
			return this.Int_2;
		}
	}

	// Token: 0x0600E4E9 RID: 58601 RVA: 0x0021039A File Offset: 0x0020E59A
	public float GetNormalDistributedValue(int randomIndex, float mean, float stdDev)
	{
		return (this.Gparam_0[randomIndex % this.Int_1] - 0f) / 1f * stdDev + mean;
	}

	// Token: 0x0400ACD0 RID: 44240
	[NonSerialized]
	public const float Float_0 = 0f;

	// Token: 0x0400ACD1 RID: 44241
	[NonSerialized]
	public const float Float_1 = 1f;

	// Token: 0x0400ACD2 RID: 44242
	[NonSerialized]
	public static float[] Float_2 = new float[]
	{
		0.021f,
		0.157f,
		0.498f,
		0.8389999f,
		0.9749999f,
		1f
	};

	// Token: 0x0400ACD3 RID: 44243
	[NonSerialized]
	public int Int_2;
}
