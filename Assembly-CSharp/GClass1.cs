using System;
using UnityEngine;

// Token: 0x02000090 RID: 144
public class GClass1
{
	// Token: 0x06000388 RID: 904 RVA: 0x00177E5D File Offset: 0x0017605D
	public GClass1(bool success, RaycastHit hit)
	{
		this.success = success;
		this.hit = hit;
	}

	// Token: 0x0400029D RID: 669
	public bool success;

	// Token: 0x0400029E RID: 670
	public RaycastHit hit;
}
