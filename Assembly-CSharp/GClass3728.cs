using System;
using UnityEngine;

// Token: 0x02001D34 RID: 7476
public class GClass3728 : GClass3726<Vector2>
{
	// Token: 0x0600E4E3 RID: 58595 RVA: 0x005A6AE8 File Offset: 0x005A4CE8
	public GClass3728(int randomsCount, int seed, int nextValueID = 0) : base(randomsCount, nextValueID)
	{
		UnityEngine.Random.InitState(seed);
		for (int i = 0; i < this.Int_1; i++)
		{
			this.Gparam_0[i] = UnityEngine.Random.insideUnitCircle.normalized;
		}
	}
}
