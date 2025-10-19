using System;
using UnityEngine;

// Token: 0x020005A4 RID: 1444
public class UnspawnPoint : MonoBehaviour, IPositionPoint
{
	// Token: 0x170007F7 RID: 2039
	// (get) Token: 0x06002F64 RID: 12132 RVA: 0x00196148 File Offset: 0x00194348
	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x06002F65 RID: 12133 RVA: 0x00330030 File Offset: 0x0032E230
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(0.7f, 0.2f, 0.2f, 0.4f);
		GClass850.DrawCube(base.transform.position + Vector3.up * 60f * 0.5f, base.transform.rotation, new Vector3(1f, 60f, 1f));
	}
}
