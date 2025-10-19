using System;
using EFT.Ballistics;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020018B3 RID: 6323
public interface GInterface383 : GInterface385
{
	// Token: 0x17001F81 RID: 8065
	// (get) Token: 0x0600C5B8 RID: 50616
	EBodyPartColliderType[] ArmorColliders { get; }

	// Token: 0x17001F82 RID: 8066
	// (get) Token: 0x0600C5B9 RID: 50617
	EArmorPlateCollider ArmorPlateColliders { get; }

	// Token: 0x17001F83 RID: 8067
	// (get) Token: 0x0600C5BA RID: 50618
	int ArmorClass { get; }

	// Token: 0x17001F84 RID: 8068
	// (get) Token: 0x0600C5BB RID: 50619
	MaterialType Material { get; }

	// Token: 0x17001F85 RID: 8069
	// (get) Token: 0x0600C5BC RID: 50620
	EDeafStrength Deaf { get; }

	// Token: 0x17001F86 RID: 8070
	// (get) Token: 0x0600C5BD RID: 50621
	float BluntThroughput { get; }

	// Token: 0x17001F87 RID: 8071
	// (get) Token: 0x0600C5BE RID: 50622
	Vector3 RicochetVals { get; }

	// Token: 0x17001F88 RID: 8072
	// (get) Token: 0x0600C5BF RID: 50623
	EArmorMaterial ArmorMaterial { get; }

	// Token: 0x17001F89 RID: 8073
	// (get) Token: 0x0600C5C0 RID: 50624
	EArmorType ArmorType { get; }
}
