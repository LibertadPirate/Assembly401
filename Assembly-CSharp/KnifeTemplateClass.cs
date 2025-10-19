using System;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020019B2 RID: 6578
public class KnifeTemplateClass : ItemTemplate, GInterface403, GInterface392, GInterface414, GInterface395, GInterface402
{
	// Token: 0x17002165 RID: 8549
	// (get) Token: 0x0600CA2B RID: 51755 RVA: 0x001FD780 File Offset: 0x001FB980
	public float MaxResource
	{
		get
		{
			return this.MaxResource;
		}
	}

	// Token: 0x17002166 RID: 8550
	// (get) Token: 0x0600CA2C RID: 51756 RVA: 0x001FD788 File Offset: 0x001FB988
	public string StimulatorBuffs
	{
		get
		{
			return this.StimulatorBuffs;
		}
	}

	// Token: 0x17002167 RID: 8551
	// (get) Token: 0x0600CA2D RID: 51757 RVA: 0x001FD790 File Offset: 0x001FB990
	public float KnifeHitDelay
	{
		get
		{
			return this.knifeHitDelay;
		}
	}

	// Token: 0x17002168 RID: 8552
	// (get) Token: 0x0600CA2E RID: 51758 RVA: 0x001FD798 File Offset: 0x001FB998
	public float KnifeHitSlashRate
	{
		get
		{
			return this.knifeHitSlashRate;
		}
	}

	// Token: 0x17002169 RID: 8553
	// (get) Token: 0x0600CA2F RID: 51759 RVA: 0x001FD7A0 File Offset: 0x001FB9A0
	public float KnifeHitStabRate
	{
		get
		{
			return this.knifeHitStabRate;
		}
	}

	// Token: 0x1700216A RID: 8554
	// (get) Token: 0x0600CA30 RID: 51760 RVA: 0x001FD7A8 File Offset: 0x001FB9A8
	public float KnifeHitRadius
	{
		get
		{
			return this.knifeHitRadius;
		}
	}

	// Token: 0x1700216B RID: 8555
	// (get) Token: 0x0600CA31 RID: 51761 RVA: 0x001FD7B0 File Offset: 0x001FB9B0
	public int KnifeHitSlashDam
	{
		get
		{
			return this.knifeHitSlashDam;
		}
	}

	// Token: 0x1700216C RID: 8556
	// (get) Token: 0x0600CA32 RID: 51762 RVA: 0x001FD7B8 File Offset: 0x001FB9B8
	public int KnifeHitStabDam
	{
		get
		{
			return this.knifeHitStabDam;
		}
	}

	// Token: 0x1700216D RID: 8557
	// (get) Token: 0x0600CA33 RID: 51763 RVA: 0x001FD7C0 File Offset: 0x001FB9C0
	public float PrimaryDistance
	{
		get
		{
			return this.PrimaryDistance;
		}
	}

	// Token: 0x1700216E RID: 8558
	// (get) Token: 0x0600CA34 RID: 51764 RVA: 0x001FD7C8 File Offset: 0x001FB9C8
	public float SecondaryDistance
	{
		get
		{
			return this.SecondryDistance;
		}
	}

	// Token: 0x1700216F RID: 8559
	// (get) Token: 0x0600CA35 RID: 51765 RVA: 0x001FD7D0 File Offset: 0x001FB9D0
	public int StabPenetration
	{
		get
		{
			return this.StabPenetration;
		}
	}

	// Token: 0x17002170 RID: 8560
	// (get) Token: 0x0600CA36 RID: 51766 RVA: 0x001FD7D8 File Offset: 0x001FB9D8
	public int SlashPenetration
	{
		get
		{
			return this.SlashPenetration;
		}
	}

	// Token: 0x17002171 RID: 8561
	// (get) Token: 0x0600CA37 RID: 51767 RVA: 0x001FD7E0 File Offset: 0x001FB9E0
	public float PrimaryConsumption
	{
		get
		{
			return this.PrimaryConsumption;
		}
	}

	// Token: 0x17002172 RID: 8562
	// (get) Token: 0x0600CA38 RID: 51768 RVA: 0x001FD7E8 File Offset: 0x001FB9E8
	public float SecondaryConsumption
	{
		get
		{
			return this.SecondryConsumption;
		}
	}

	// Token: 0x17002173 RID: 8563
	// (get) Token: 0x0600CA39 RID: 51769 RVA: 0x001FD7F0 File Offset: 0x001FB9F0
	public float DeflectionConsumption
	{
		get
		{
			return this.DeflectionConsumption;
		}
	}

	// Token: 0x17002174 RID: 8564
	// (get) Token: 0x0600CA3A RID: 51770 RVA: 0x001FD7F8 File Offset: 0x001FB9F8
	public Vector2 AppliedTrunkRotation
	{
		get
		{
			return this.AppliedTrunkRotation;
		}
	}

	// Token: 0x17002175 RID: 8565
	// (get) Token: 0x0600CA3B RID: 51771 RVA: 0x001FD800 File Offset: 0x001FBA00
	public Vector2 AppliedHeadRotation
	{
		get
		{
			return this.AppliedHeadRotation;
		}
	}

	// Token: 0x17002176 RID: 8566
	// (get) Token: 0x0600CA3C RID: 51772 RVA: 0x001FD808 File Offset: 0x001FBA08
	public int AdditionalAnimationLayer
	{
		get
		{
			return this.AdditionalAnimationLayer;
		}
	}

	// Token: 0x17002177 RID: 8567
	// (get) Token: 0x0600CA3D RID: 51773 RVA: 0x001FD810 File Offset: 0x001FBA10
	public bool DisplayOnModel
	{
		get
		{
			return this.DisplayOnModel;
		}
	}

	// Token: 0x17002178 RID: 8568
	// (get) Token: 0x0600CA3E RID: 51774 RVA: 0x001FD818 File Offset: 0x001FBA18
	public float StaminaBurnRate
	{
		get
		{
			return this.StaminaBurnRate;
		}
	}

	// Token: 0x17002179 RID: 8569
	// (get) Token: 0x0600CA3F RID: 51775 RVA: 0x001FD820 File Offset: 0x001FBA20
	public Vector3 ColliderScaleMultiplier
	{
		get
		{
			return this.ColliderScaleMultiplier;
		}
	}

	// Token: 0x1700217A RID: 8570
	// (get) Token: 0x0600CA40 RID: 51776 RVA: 0x001FD828 File Offset: 0x001FBA28
	public int Durability
	{
		get
		{
			return this.Durability;
		}
	}

	// Token: 0x1700217B RID: 8571
	// (get) Token: 0x0600CA41 RID: 51777 RVA: 0x001FD830 File Offset: 0x001FBA30
	public int MaxDurability
	{
		get
		{
			return this.MaxDurability;
		}
	}

	// Token: 0x1700217C RID: 8572
	// (get) Token: 0x0600CA42 RID: 51778 RVA: 0x001FD838 File Offset: 0x001FBA38
	public float MinRepairDegradation
	{
		get
		{
			return this.MinRepairDegradation;
		}
	}

	// Token: 0x1700217D RID: 8573
	// (get) Token: 0x0600CA43 RID: 51779 RVA: 0x001FD840 File Offset: 0x001FBA40
	public float MaxRepairDegradation
	{
		get
		{
			return this.MaxRepairDegradation;
		}
	}

	// Token: 0x1700217E RID: 8574
	// (get) Token: 0x0600CA44 RID: 51780 RVA: 0x001FD848 File Offset: 0x001FBA48
	public float MinRepairKitDegradation
	{
		get
		{
			return this.MinRepairKitDegradation;
		}
	}

	// Token: 0x1700217F RID: 8575
	// (get) Token: 0x0600CA45 RID: 51781 RVA: 0x001FD850 File Offset: 0x001FBA50
	public float MaxRepairKitDegradation
	{
		get
		{
			return this.MaxRepairKitDegradation;
		}
	}

	// Token: 0x04009E2C RID: 40492
	public float knifeDurab;

	// Token: 0x04009E2D RID: 40493
	public float MaxResource;

	// Token: 0x04009E2E RID: 40494
	public string StimulatorBuffs;

	// Token: 0x04009E2F RID: 40495
	public float knifeHitDelay;

	// Token: 0x04009E30 RID: 40496
	public float knifeHitSlashRate;

	// Token: 0x04009E31 RID: 40497
	public float knifeHitStabRate;

	// Token: 0x04009E32 RID: 40498
	public float knifeHitRadius;

	// Token: 0x04009E33 RID: 40499
	public int knifeHitSlashDam;

	// Token: 0x04009E34 RID: 40500
	public int knifeHitStabDam;

	// Token: 0x04009E35 RID: 40501
	public float PrimaryDistance;

	// Token: 0x04009E36 RID: 40502
	public float SecondryDistance;

	// Token: 0x04009E37 RID: 40503
	public int StabPenetration;

	// Token: 0x04009E38 RID: 40504
	public int SlashPenetration;

	// Token: 0x04009E39 RID: 40505
	public float PrimaryConsumption;

	// Token: 0x04009E3A RID: 40506
	public float SecondryConsumption;

	// Token: 0x04009E3B RID: 40507
	public float DeflectionConsumption;

	// Token: 0x04009E3C RID: 40508
	public Vector2 AppliedTrunkRotation;

	// Token: 0x04009E3D RID: 40509
	public Vector2 AppliedHeadRotation;

	// Token: 0x04009E3E RID: 40510
	public bool DisplayOnModel;

	// Token: 0x04009E3F RID: 40511
	public int AdditionalAnimationLayer;

	// Token: 0x04009E40 RID: 40512
	public float StaminaBurnRate;

	// Token: 0x04009E41 RID: 40513
	public Vector3 ColliderScaleMultiplier = Vector3.one;

	// Token: 0x04009E42 RID: 40514
	public int Durability;

	// Token: 0x04009E43 RID: 40515
	public int MaxDurability;

	// Token: 0x04009E44 RID: 40516
	public float MinRepairDegradation;

	// Token: 0x04009E45 RID: 40517
	public float MaxRepairDegradation;

	// Token: 0x04009E46 RID: 40518
	public float MinRepairKitDegradation;

	// Token: 0x04009E47 RID: 40519
	public float MaxRepairKitDegradation;
}
