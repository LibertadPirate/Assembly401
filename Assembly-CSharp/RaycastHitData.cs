using System;
using UnityEngine;

// Token: 0x020005F3 RID: 1523
public struct RaycastHitData
{
	// Token: 0x0600317E RID: 12670 RVA: 0x00336C6C File Offset: 0x00334E6C
	public static implicit operator RaycastHitData(RaycastHit hit)
	{
		return new RaycastHitData
		{
			normal = hit.normal,
			point = hit.point,
			hasHit = (hit.collider != null)
		};
	}

	// Token: 0x04002720 RID: 10016
	public bool hasHit;

	// Token: 0x04002721 RID: 10017
	public Vector3 normal;

	// Token: 0x04002722 RID: 10018
	public Vector3 point;
}
