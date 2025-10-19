using System;
using UnityEngine;

// Token: 0x020001E6 RID: 486
public class GClass408
{
	// Token: 0x06000B2F RID: 2863 RVA: 0x0017D0B2 File Offset: 0x0017B2B2
	public void SetData(ActorDataStruct dataBot)
	{
		this.LastUpdate = Time.time;
		this.Data = dataBot;
	}

	// Token: 0x04000997 RID: 2455
	public float LastUpdate;

	// Token: 0x04000998 RID: 2456
	public ActorDataStruct Data;
}
