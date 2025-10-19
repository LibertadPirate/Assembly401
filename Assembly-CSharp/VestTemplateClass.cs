using System;
using EFT.Ballistics;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001A2D RID: 6701
public class VestTemplateClass : SearchableItemTemplateClass, GInterface402, GInterface391, GInterface383, GInterface385
{
	// Token: 0x17002262 RID: 8802
	// (get) Token: 0x0600CC1C RID: 52252 RVA: 0x001FEB0D File Offset: 0x001FCD0D
	public int Durability
	{
		get
		{
			return this.Durability;
		}
	}

	// Token: 0x17002263 RID: 8803
	// (get) Token: 0x0600CC1D RID: 52253 RVA: 0x001FEB15 File Offset: 0x001FCD15
	public int MaxDurability
	{
		get
		{
			return this.MaxDurability;
		}
	}

	// Token: 0x17002264 RID: 8804
	// (get) Token: 0x0600CC1E RID: 52254 RVA: 0x001FEB1D File Offset: 0x001FCD1D
	public float MinRepairDegradation
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x17002265 RID: 8805
	// (get) Token: 0x0600CC1F RID: 52255 RVA: 0x001FEB24 File Offset: 0x001FCD24
	public float MaxRepairDegradation
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x17002266 RID: 8806
	// (get) Token: 0x0600CC20 RID: 52256 RVA: 0x001FEB2B File Offset: 0x001FCD2B
	public float MinRepairKitDegradation
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x17002267 RID: 8807
	// (get) Token: 0x0600CC21 RID: 52257 RVA: 0x001FEB32 File Offset: 0x001FCD32
	public float MaxRepairKitDegradation
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x17002268 RID: 8808
	// (get) Token: 0x0600CC22 RID: 52258 RVA: 0x001FEB39 File Offset: 0x001FCD39
	public string LayoutName
	{
		get
		{
			return this.RigLayoutName;
		}
	}

	// Token: 0x17002269 RID: 8809
	// (get) Token: 0x0600CC23 RID: 52259 RVA: 0x001FEB41 File Offset: 0x001FCD41
	public int ArmorClass
	{
		get
		{
			return this.armorClass;
		}
	}

	// Token: 0x1700226A RID: 8810
	// (get) Token: 0x0600CC24 RID: 52260 RVA: 0x001FEB49 File Offset: 0x001FCD49
	public float SpeedPenaltyPercent
	{
		get
		{
			return this.speedPenaltyPercent;
		}
	}

	// Token: 0x1700226B RID: 8811
	// (get) Token: 0x0600CC25 RID: 52261 RVA: 0x001FEB51 File Offset: 0x001FCD51
	public float MousePenalty
	{
		get
		{
			return this.mousePenalty;
		}
	}

	// Token: 0x1700226C RID: 8812
	// (get) Token: 0x0600CC26 RID: 52262 RVA: 0x001FEB59 File Offset: 0x001FCD59
	public float WeaponErgonomicPenalty
	{
		get
		{
			return this.weaponErgonomicPenalty;
		}
	}

	// Token: 0x1700226D RID: 8813
	// (get) Token: 0x0600CC27 RID: 52263 RVA: 0x001FEB61 File Offset: 0x001FCD61
	public MaterialType Material
	{
		get
		{
			return this.MaterialType;
		}
	}

	// Token: 0x1700226E RID: 8814
	// (get) Token: 0x0600CC28 RID: 52264 RVA: 0x001FEB69 File Offset: 0x001FCD69
	public EArmorType ArmorType
	{
		get
		{
			return this.ArmorType;
		}
	}

	// Token: 0x1700226F RID: 8815
	// (get) Token: 0x0600CC29 RID: 52265 RVA: 0x001FEB71 File Offset: 0x001FCD71
	public float BluntThroughput
	{
		get
		{
			return this.BluntThroughput;
		}
	}

	// Token: 0x17002270 RID: 8816
	// (get) Token: 0x0600CC2A RID: 52266 RVA: 0x001FEB79 File Offset: 0x001FCD79
	public EArmorMaterial ArmorMaterial
	{
		get
		{
			return this.ArmorMaterial;
		}
	}

	// Token: 0x17002271 RID: 8817
	// (get) Token: 0x0600CC2B RID: 52267 RVA: 0x001FEB81 File Offset: 0x001FCD81
	public Vector3 RicochetVals
	{
		get
		{
			return this.RicochetParams;
		}
	}

	// Token: 0x17002272 RID: 8818
	// (get) Token: 0x0600CC2C RID: 52268 RVA: 0x001FEB89 File Offset: 0x001FCD89
	public EDeafStrength Deaf
	{
		get
		{
			return this.DeafStrength;
		}
	}

	// Token: 0x17002273 RID: 8819
	// (get) Token: 0x0600CC2D RID: 52269 RVA: 0x001FEB91 File Offset: 0x001FCD91
	public EBodyPartColliderType[] ArmorColliders
	{
		get
		{
			return this.armorColliders;
		}
	}

	// Token: 0x17002274 RID: 8820
	// (get) Token: 0x0600CC2E RID: 52270 RVA: 0x0055A870 File Offset: 0x00558A70
	public EArmorPlateCollider ArmorPlateColliders
	{
		get
		{
			EArmorPlateCollider earmorPlateCollider = (EArmorPlateCollider)0;
			foreach (EArmorPlateCollider earmorPlateCollider2 in this.armorPlateColliders)
			{
				earmorPlateCollider |= earmorPlateCollider2;
			}
			return earmorPlateCollider;
		}
	}

	// Token: 0x04009F29 RID: 40745
	public int Durability;

	// Token: 0x04009F2A RID: 40746
	public int MaxDurability;

	// Token: 0x04009F2B RID: 40747
	public string RigLayoutName;

	// Token: 0x04009F2C RID: 40748
	public EBodyPart[] armorZone;

	// Token: 0x04009F2D RID: 40749
	public int armorClass;

	// Token: 0x04009F2E RID: 40750
	public float speedPenaltyPercent;

	// Token: 0x04009F2F RID: 40751
	public float mousePenalty;

	// Token: 0x04009F30 RID: 40752
	public float weaponErgonomicPenalty;

	// Token: 0x04009F31 RID: 40753
	public MaterialType MaterialType;

	// Token: 0x04009F32 RID: 40754
	public EArmorType ArmorType;

	// Token: 0x04009F33 RID: 40755
	public float BluntThroughput;

	// Token: 0x04009F34 RID: 40756
	public EArmorMaterial ArmorMaterial;

	// Token: 0x04009F35 RID: 40757
	public Vector3 RicochetParams;

	// Token: 0x04009F36 RID: 40758
	public EDeafStrength DeafStrength;

	// Token: 0x04009F37 RID: 40759
	public EBodyPartColliderType[] armorColliders;

	// Token: 0x04009F38 RID: 40760
	public EArmorPlateCollider[] armorPlateColliders;
}
