using System;
using UnityEngine;

// Token: 0x020001C6 RID: 454
public class ShuttleMoveDebugObject : MonoBehaviour
{
	// Token: 0x06000A4B RID: 2635 RVA: 0x002914A0 File Offset: 0x0028F6A0
	public void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(base.transform.position, 0.1f);
		Gizmos.DrawWireSphere(base.transform.position, 0.5f);
		Gizmos.DrawWireSphere(base.transform.position, 0.6f);
	}
}
