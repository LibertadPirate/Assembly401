using System;
using UnityEngine;

// Token: 0x020004EE RID: 1262
public class AIPlaceWithPoint : AIPlaceInfo
{
	// Token: 0x060029DF RID: 10719 RVA: 0x0019271B File Offset: 0x0019091B
	public void OnDrawGizmos()
	{
		Gizmos.DrawSphere(base.transform.position, 0.3f);
		Gizmos.DrawSphere(base.transform.position, 0.5f);
	}

	// Token: 0x04002172 RID: 8562
	public Transform Point;
}
