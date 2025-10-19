using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02001BC4 RID: 7108
public class GClass3578 : GClass3542
{
	// Token: 0x170024E2 RID: 9442
	// (get) Token: 0x0600D7B1 RID: 55217 RVA: 0x00206FF3 File Offset: 0x002051F3
	// (set) Token: 0x0600D7B2 RID: 55218 RVA: 0x00206FFB File Offset: 0x002051FB
	public int ProjectileID { get; set; }

	// Token: 0x170024E3 RID: 9443
	// (get) Token: 0x0600D7B3 RID: 55219 RVA: 0x00207004 File Offset: 0x00205204
	// (set) Token: 0x0600D7B4 RID: 55220 RVA: 0x0020700C File Offset: 0x0020520C
	public Vector3 ExplosionPosition { get; set; }

	// Token: 0x0600D7B5 RID: 55221 RVA: 0x00207015 File Offset: 0x00205215
	public void Invoke(int projectileID, Vector3 explosionPosition)
	{
		this.ProjectileID = projectileID;
		this.ExplosionPosition = explosionPosition;
		base.Invoke();
	}

	// Token: 0x0600D7B6 RID: 55222 RVA: 0x00577A18 File Offset: 0x00575C18
	public override void Reset()
	{
		this.ExplosionPosition = default(Vector3);
	}

	// Token: 0x0400A59C RID: 42396
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A59D RID: 42397
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;
}
