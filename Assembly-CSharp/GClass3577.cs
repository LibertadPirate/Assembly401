using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02001BC3 RID: 7107
public class GClass3577 : GClass3542
{
	// Token: 0x170024DF RID: 9439
	// (get) Token: 0x0600D7A8 RID: 55208 RVA: 0x00206F9B File Offset: 0x0020519B
	// (set) Token: 0x0600D7A9 RID: 55209 RVA: 0x00206FA3 File Offset: 0x002051A3
	public int ProjectileID { get; set; }

	// Token: 0x170024E0 RID: 9440
	// (get) Token: 0x0600D7AA RID: 55210 RVA: 0x00206FAC File Offset: 0x002051AC
	// (set) Token: 0x0600D7AB RID: 55211 RVA: 0x00206FB4 File Offset: 0x002051B4
	public Vector3 StartPosition { get; set; }

	// Token: 0x170024E1 RID: 9441
	// (get) Token: 0x0600D7AC RID: 55212 RVA: 0x00206FBD File Offset: 0x002051BD
	// (set) Token: 0x0600D7AD RID: 55213 RVA: 0x00206FC5 File Offset: 0x002051C5
	public Transform ProjectileTransform { get; set; }

	// Token: 0x0600D7AE RID: 55214 RVA: 0x00206FCE File Offset: 0x002051CE
	public void Invoke(int projectileID, Vector3 startPosition, Transform projectileTransform)
	{
		this.ProjectileID = projectileID;
		this.StartPosition = startPosition;
		this.ProjectileTransform = projectileTransform;
		base.Invoke();
	}

	// Token: 0x0600D7AF RID: 55215 RVA: 0x005779EC File Offset: 0x00575BEC
	public override void Reset()
	{
		this.ProjectileID = 0;
		this.StartPosition = default(Vector3);
		this.ProjectileTransform = null;
	}

	// Token: 0x0400A599 RID: 42393
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A59A RID: 42394
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400A59B RID: 42395
	[CompilerGenerated]
	[NonSerialized]
	public Transform Transform_0;
}
