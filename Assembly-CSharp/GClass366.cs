using System;
using UnityEngine;

// Token: 0x020000F2 RID: 242
public class GClass366
{
	// Token: 0x06000677 RID: 1655 RVA: 0x00179C47 File Offset: 0x00177E47
	public GClass366(float dx, float dy)
	{
		this.x = dx;
		this.y = dy;
	}

	// Token: 0x06000678 RID: 1656 RVA: 0x00179C5D File Offset: 0x00177E5D
	public GClass366(Vector3 v)
	{
		this.x = v.x;
		this.y = v.z;
	}

	// Token: 0x040005FB RID: 1531
	public float x;

	// Token: 0x040005FC RID: 1532
	public float y;
}
