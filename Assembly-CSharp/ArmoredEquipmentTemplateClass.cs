using System;
using EFT.Ballistics;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001943 RID: 6467
public class ArmoredEquipmentTemplateClass : EquipmentTemplateClass, GInterface402, GInterface383, GInterface385, GInterface387
{
	// Token: 0x170020CD RID: 8397
	// (get) Token: 0x0600C8D5 RID: 51413 RVA: 0x001FC8D9 File Offset: 0x001FAAD9
	public int Durability
	{
		get
		{
			return this.Durability;
		}
	}

	// Token: 0x170020CE RID: 8398
	// (get) Token: 0x0600C8D6 RID: 51414 RVA: 0x001FC8E1 File Offset: 0x001FAAE1
	public int MaxDurability
	{
		get
		{
			return this.MaxDurability;
		}
	}

	// Token: 0x170020CF RID: 8399
	// (get) Token: 0x0600C8D7 RID: 51415 RVA: 0x001FC8E9 File Offset: 0x001FAAE9
	public float MinRepairDegradation
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x170020D0 RID: 8400
	// (get) Token: 0x0600C8D8 RID: 51416 RVA: 0x001FC8F0 File Offset: 0x001FAAF0
	public float MaxRepairDegradation
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x170020D1 RID: 8401
	// (get) Token: 0x0600C8D9 RID: 51417 RVA: 0x001FC8F7 File Offset: 0x001FAAF7
	public float MinRepairKitDegradation
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x170020D2 RID: 8402
	// (get) Token: 0x0600C8DA RID: 51418 RVA: 0x001FC8FE File Offset: 0x001FAAFE
	public float MaxRepairKitDegradation
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x170020D3 RID: 8403
	// (get) Token: 0x0600C8DB RID: 51419 RVA: 0x001FC905 File Offset: 0x001FAB05
	public EBodyPartColliderType[] ArmorColliders
	{
		get
		{
			if (this.armorColliders == null)
			{
				return Array.Empty<EBodyPartColliderType>();
			}
			return this.armorColliders;
		}
	}

	// Token: 0x170020D4 RID: 8404
	// (get) Token: 0x0600C8DC RID: 51420 RVA: 0x00553FA0 File Offset: 0x005521A0
	public EArmorPlateCollider ArmorPlateColliders
	{
		get
		{
			EArmorPlateCollider earmorPlateCollider = (EArmorPlateCollider)0;
			if (this.armorPlateColliders == null)
			{
				return earmorPlateCollider;
			}
			foreach (EArmorPlateCollider earmorPlateCollider2 in this.armorPlateColliders)
			{
				earmorPlateCollider |= earmorPlateCollider2;
			}
			return earmorPlateCollider;
		}
	}

	// Token: 0x170020D5 RID: 8405
	// (get) Token: 0x0600C8DD RID: 51421 RVA: 0x001FC91B File Offset: 0x001FAB1B
	public int ArmorClass
	{
		get
		{
			return this.armorClass;
		}
	}

	// Token: 0x170020D6 RID: 8406
	// (get) Token: 0x0600C8DE RID: 51422 RVA: 0x001FC923 File Offset: 0x001FAB23
	public float SpeedPenaltyPercent
	{
		get
		{
			return this.speedPenaltyPercent;
		}
	}

	// Token: 0x170020D7 RID: 8407
	// (get) Token: 0x0600C8DF RID: 51423 RVA: 0x001FC92B File Offset: 0x001FAB2B
	public float MousePenalty
	{
		get
		{
			return this.mousePenalty;
		}
	}

	// Token: 0x170020D8 RID: 8408
	// (get) Token: 0x0600C8E0 RID: 51424 RVA: 0x001FC933 File Offset: 0x001FAB33
	public float WeaponErgonomicPenalty
	{
		get
		{
			return this.weaponErgonomicPenalty;
		}
	}

	// Token: 0x170020D9 RID: 8409
	// (get) Token: 0x0600C8E1 RID: 51425 RVA: 0x001FC93B File Offset: 0x001FAB3B
	public MaterialType Material
	{
		get
		{
			return this.MaterialType;
		}
	}

	// Token: 0x170020DA RID: 8410
	// (get) Token: 0x0600C8E2 RID: 51426 RVA: 0x001FC943 File Offset: 0x001FAB43
	public EArmorType ArmorType
	{
		get
		{
			return this.ArmorType;
		}
	}

	// Token: 0x170020DB RID: 8411
	// (get) Token: 0x0600C8E3 RID: 51427 RVA: 0x001FC94B File Offset: 0x001FAB4B
	public float BluntThroughput
	{
		get
		{
			return this.BluntThroughput;
		}
	}

	// Token: 0x170020DC RID: 8412
	// (get) Token: 0x0600C8E4 RID: 51428 RVA: 0x001FC953 File Offset: 0x001FAB53
	public EArmorMaterial ArmorMaterial
	{
		get
		{
			return this.ArmorMaterial;
		}
	}

	// Token: 0x170020DD RID: 8413
	// (get) Token: 0x0600C8E5 RID: 51429 RVA: 0x001FC95B File Offset: 0x001FAB5B
	public Vector3 RicochetVals
	{
		get
		{
			return this.RicochetParams;
		}
	}

	// Token: 0x170020DE RID: 8414
	// (get) Token: 0x0600C8E6 RID: 51430 RVA: 0x001FC963 File Offset: 0x001FAB63
	public EDeafStrength Deaf
	{
		get
		{
			return this.DeafStrength;
		}
	}

	// Token: 0x170020DF RID: 8415
	// (get) Token: 0x0600C8E7 RID: 51431 RVA: 0x001FC96B File Offset: 0x001FAB6B
	public FaceShieldComponent.EMask Mask
	{
		get
		{
			return this.FaceShieldMask;
		}
	}

	// Token: 0x170020E0 RID: 8416
	// (get) Token: 0x0600C8E8 RID: 51432 RVA: 0x001FC973 File Offset: 0x001FAB73
	public float BlindnessProtection
	{
		get
		{
			return this.BlindnessProtection;
		}
	}

	// Token: 0x04009D5A RID: 40282
	public bool FaceShieldComponent;

	// Token: 0x04009D5B RID: 40283
	public bool HasHinge;

	// Token: 0x04009D5C RID: 40284
	public int Durability;

	// Token: 0x04009D5D RID: 40285
	public int MaxDurability;

	// Token: 0x04009D5E RID: 40286
	public int armorClass;

	// Token: 0x04009D5F RID: 40287
	public float speedPenaltyPercent;

	// Token: 0x04009D60 RID: 40288
	public float mousePenalty;

	// Token: 0x04009D61 RID: 40289
	public float weaponErgonomicPenalty;

	// Token: 0x04009D62 RID: 40290
	public MaterialType MaterialType;

	// Token: 0x04009D63 RID: 40291
	public EArmorType ArmorType;

	// Token: 0x04009D64 RID: 40292
	public float BluntThroughput;

	// Token: 0x04009D65 RID: 40293
	public EArmorMaterial ArmorMaterial;

	// Token: 0x04009D66 RID: 40294
	public Vector3 RicochetParams;

	// Token: 0x04009D67 RID: 40295
	public EDeafStrength DeafStrength;

	// Token: 0x04009D68 RID: 40296
	public EBodyPartColliderType[] armorColliders;

	// Token: 0x04009D69 RID: 40297
	public EArmorPlateCollider[] armorPlateColliders;

	// Token: 0x04009D6A RID: 40298
	public FaceShieldComponent.EMask FaceShieldMask;

	// Token: 0x04009D6B RID: 40299
	public float BlindnessProtection;
}
