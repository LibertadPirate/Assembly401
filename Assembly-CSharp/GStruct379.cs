using System;
using EFT.NetworkPackets;
using UnityEngine;

// Token: 0x020017F9 RID: 6137
public struct GStruct379
{
	// Token: 0x17001EE4 RID: 7908
	// (get) Token: 0x0600C1B4 RID: 49588 RVA: 0x001F8774 File Offset: 0x001F6974
	public bool HasHitSomething
	{
		get
		{
			return this.HittedId != -1;
		}
	}

	// Token: 0x04009984 RID: 39300
	public const int EMPTY_ID = -1;

	// Token: 0x04009985 RID: 39301
	public int HittedId;

	// Token: 0x04009986 RID: 39302
	public EBodyPart EBodyPart;

	// Token: 0x04009987 RID: 39303
	public EBodyPartColliderType EColliderType;

	// Token: 0x04009988 RID: 39304
	public EArmorPlateCollider ArmorPlateCollider;

	// Token: 0x04009989 RID: 39305
	public ulong ServerFrame;

	// Token: 0x0400998A RID: 39306
	public Vector3 HitPosition;

	// Token: 0x0400998B RID: 39307
	public EHitType HitType;

	// Token: 0x0400998C RID: 39308
	public bool IsStab;

	// Token: 0x0400998D RID: 39309
	public float TimeStamp;
}
