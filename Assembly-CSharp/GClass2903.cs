using System;
using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001761 RID: 5985
public class GClass2903
{
	// Token: 0x0600BC3E RID: 48190 RVA: 0x001F4B82 File Offset: 0x001F2D82
	public bool ShotMatches(EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider)
	{
		if (this.isComposite && this.isToggledAndOff)
		{
			return false;
		}
		if (armorPlateCollider == (EArmorPlateCollider)0)
		{
			return this.armorColliders.Contains(colliderType);
		}
		return this.armorPlateColliderMask.HasFlag(armorPlateCollider);
	}

	// Token: 0x04009694 RID: 38548
	public MongoID itemID;

	// Token: 0x04009695 RID: 38549
	public EArmorType armorType;

	// Token: 0x04009696 RID: 38550
	public float maxDurability;

	// Token: 0x04009697 RID: 38551
	public float durability;

	// Token: 0x04009698 RID: 38552
	public int templateDurability;

	// Token: 0x04009699 RID: 38553
	public List<EBodyPartColliderType> armorColliders = new List<EBodyPartColliderType>();

	// Token: 0x0400969A RID: 38554
	public EArmorPlateCollider armorPlateColliderMask;

	// Token: 0x0400969B RID: 38555
	public Vector3 ricochetValues;

	// Token: 0x0400969C RID: 38556
	public int armorClass;

	// Token: 0x0400969D RID: 38557
	public MaterialType material;

	// Token: 0x0400969E RID: 38558
	public bool isComposite;

	// Token: 0x0400969F RID: 38559
	public bool isToggledAndOff = true;
}
