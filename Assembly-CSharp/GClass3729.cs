using System;
using UnityEngine;

// Token: 0x02001D35 RID: 7477
public class GClass3729 : GClass3726<Vector3>
{
	// Token: 0x0600E4E4 RID: 58596 RVA: 0x005A6B30 File Offset: 0x005A4D30
	public GClass3729(int randomsCount, int seed, int nextValueID = 0) : base(randomsCount, nextValueID)
	{
		UnityEngine.Random.InitState(seed);
		for (int i = 0; i < this.Int_1; i++)
		{
			this.Gparam_0[i] = UnityEngine.Random.onUnitSphere;
		}
	}
}
