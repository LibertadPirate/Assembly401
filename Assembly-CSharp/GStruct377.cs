using System;
using EFT;
using UnityEngine;

// Token: 0x020017F7 RID: 6135
public struct GStruct377
{
	// Token: 0x0600C1B2 RID: 49586 RVA: 0x0053FC10 File Offset: 0x0053DE10
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}, {4}: {5}", new object[]
		{
			"BodyPart",
			this.BodyPart,
			"DamageType",
			this.DamageType,
			"Damage",
			this.Damage
		});
	}

	// Token: 0x04009979 RID: 39289
	public EBodyPart BodyPart;

	// Token: 0x0400997A RID: 39290
	public EDamageType DamageType;

	// Token: 0x0400997B RID: 39291
	public float Damage;

	// Token: 0x0400997C RID: 39292
	public Vector3 HitPoint;

	// Token: 0x0400997D RID: 39293
	public string DamagerPlayerProfileID;

	// Token: 0x0400997E RID: 39294
	public Vector3 HitNormal;
}
