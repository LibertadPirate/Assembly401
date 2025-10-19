using System;
using UnityEngine;

// Token: 0x02001D3D RID: 7485
public struct GStruct439
{
	// Token: 0x0600E50B RID: 58635 RVA: 0x002104D5 File Offset: 0x0020E6D5
	public GStruct439(EftBulletClass shot, Transform visualAmmoTransform, GameObject visualAmmoGameObject, bool needReturnToPool = true)
	{
		this.EftBulletClass = shot;
		this.Transform_0 = visualAmmoTransform;
		this.GameObject_0 = visualAmmoGameObject;
		this.Bool_0 = needReturnToPool;
	}

	// Token: 0x17002787 RID: 10119
	// (get) Token: 0x0600E50C RID: 58636 RVA: 0x002104F4 File Offset: 0x0020E6F4
	public bool NeedReturnToPool
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x17002788 RID: 10120
	// (get) Token: 0x0600E50D RID: 58637 RVA: 0x002104FC File Offset: 0x0020E6FC
	public GameObject VisualAmmoGameObject
	{
		get
		{
			return this.GameObject_0;
		}
	}

	// Token: 0x0600E50E RID: 58638 RVA: 0x005A6FF4 File Offset: 0x005A51F4
	public void UpdatePosition()
	{
		if (this.GameObject_0 == null)
		{
			return;
		}
		this.Transform_0.position = this.EftBulletClass.CurrentPosition;
		this.Transform_0.rotation = Quaternion.LookRotation(this.EftBulletClass.CurrentDirection, Vector3.up);
	}

	// Token: 0x0600E50F RID: 58639 RVA: 0x00210504 File Offset: 0x0020E704
	public bool ShotIsFinished()
	{
		return this.EftBulletClass.IsShotFinished;
	}

	// Token: 0x0400ACE5 RID: 44261
	[NonSerialized]
	public EftBulletClass EftBulletClass;

	// Token: 0x0400ACE6 RID: 44262
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x0400ACE7 RID: 44263
	[NonSerialized]
	public GameObject GameObject_0;

	// Token: 0x0400ACE8 RID: 44264
	[NonSerialized]
	public bool Bool_0;
}
