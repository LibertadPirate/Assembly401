using System;
using UnityEngine;

// Token: 0x02001D36 RID: 7478
public class GClass3730 : GClass3726<Quaternion>
{
	// Token: 0x0600E4E5 RID: 58597 RVA: 0x005A6B70 File Offset: 0x005A4D70
	public GClass3730(int randomsCount, int seed, int nextValueID = 0) : base(randomsCount, nextValueID)
	{
		UnityEngine.Random.InitState(seed);
		for (int i = 0; i < this.Int_1; i++)
		{
			this.Gparam_0[i] = UnityEngine.Random.rotation;
		}
	}
}
