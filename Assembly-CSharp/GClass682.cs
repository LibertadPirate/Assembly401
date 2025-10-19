using System;
using UnityEngine;

// Token: 0x02000588 RID: 1416
public class GClass682
{
	// Token: 0x06002DF7 RID: 11767 RVA: 0x00195529 File Offset: 0x00193729
	public GClass682(Vector3 pos, int corePointId, bool isUsed)
	{
		this.position = pos;
		this.CorePointId = corePointId;
		this.alreadyUsedToSpawn = isUsed;
	}

	// Token: 0x04002490 RID: 9360
	public Vector3 position;

	// Token: 0x04002491 RID: 9361
	public bool alreadyUsedToSpawn;

	// Token: 0x04002492 RID: 9362
	public int CorePointId;
}
