using System;
using UnityEngine;

// Token: 0x020001C7 RID: 455
public class DangerPoint : MonoBehaviour
{
	// Token: 0x06000A4D RID: 2637 RVA: 0x0017C65B File Offset: 0x0017A85B
	public void Awake()
	{
		this.Position = base.transform.position;
	}

	// Token: 0x040008AF RID: 2223
	public float Radius;

	// Token: 0x040008B0 RID: 2224
	[HideInInspector]
	public Vector3 Position;
}
