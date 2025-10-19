using System;
using UnityEngine;

// Token: 0x02001D33 RID: 7475
public class GClass3727 : GClass3726<float>
{
	// Token: 0x0600E4E0 RID: 58592 RVA: 0x005A6AA8 File Offset: 0x005A4CA8
	public GClass3727(int randomsCount, int seed, int nextValueID = 0) : base(randomsCount, nextValueID)
	{
		this.Int_2 = seed;
		UnityEngine.Random.InitState(seed);
		for (int i = 0; i < this.Int_1; i++)
		{
			this.Gparam_0[i] = UnityEngine.Random.value;
		}
	}

	// Token: 0x0600E4E1 RID: 58593 RVA: 0x00210356 File Offset: 0x0020E556
	public GClass3727(GClass3723 setupInfo) : this(setupInfo.Count, setupInfo.Seed, setupInfo.Index)
	{
	}

	// Token: 0x17002782 RID: 10114
	// (get) Token: 0x0600E4E2 RID: 58594 RVA: 0x00210370 File Offset: 0x0020E570
	public int Seed
	{
		get
		{
			return this.Int_2;
		}
	}

	// Token: 0x0400ACCF RID: 44239
	[NonSerialized]
	public int Int_2;
}
