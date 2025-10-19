using System;
using UnityEngine;

// Token: 0x020002CF RID: 719
public class CallEnemyTargetInfo
{
	// Token: 0x1700049C RID: 1180
	// (get) Token: 0x060014A3 RID: 5283 RVA: 0x001839C7 File Offset: 0x00181BC7
	public bool HasValue
	{
		get
		{
			return this.Target != null;
		}
	}

	// Token: 0x1700049D RID: 1181
	// (get) Token: 0x060014A4 RID: 5284 RVA: 0x001839D4 File Offset: 0x00181BD4
	public Vector3 Value
	{
		get
		{
			return this.Target.Value;
		}
	}

	// Token: 0x1700049E RID: 1182
	// (get) Token: 0x060014A5 RID: 5285 RVA: 0x001839E1 File Offset: 0x00181BE1
	public int EnvId
	{
		get
		{
			return this.EnvId_1;
		}
	}

	// Token: 0x060014A6 RID: 5286 RVA: 0x001839E9 File Offset: 0x00181BE9
	public CallEnemyTargetInfo(Vector3 trg, int envId)
	{
		this.Target = new Vector3?(trg);
		this.EnvId_1 = envId;
	}

	// Token: 0x060014A7 RID: 5287 RVA: 0x00183A0B File Offset: 0x00181C0B
	public CallEnemyTargetInfo()
	{
		this.Target = null;
		this.EnvId_1 = -1;
	}

	// Token: 0x04000FB1 RID: 4017
	[NonSerialized]
	public Vector3? Target;

	// Token: 0x04000FB2 RID: 4018
	[NonSerialized]
	public int EnvId_1 = -1;
}
