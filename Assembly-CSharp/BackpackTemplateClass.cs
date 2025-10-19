using System;

// Token: 0x02001953 RID: 6483
public class BackpackTemplateClass : SearchableItemTemplateClass, GInterface391, GInterface385
{
	// Token: 0x170020E8 RID: 8424
	// (get) Token: 0x0600C907 RID: 51463 RVA: 0x001FCB12 File Offset: 0x001FAD12
	public string LayoutName
	{
		get
		{
			return this.GridLayoutName;
		}
	}

	// Token: 0x170020E9 RID: 8425
	// (get) Token: 0x0600C908 RID: 51464 RVA: 0x001FCB1A File Offset: 0x001FAD1A
	public float SpeedPenaltyPercent
	{
		get
		{
			return this.speedPenaltyPercent;
		}
	}

	// Token: 0x170020EA RID: 8426
	// (get) Token: 0x0600C909 RID: 51465 RVA: 0x001FCB22 File Offset: 0x001FAD22
	public float MousePenalty
	{
		get
		{
			return this.mousePenalty;
		}
	}

	// Token: 0x170020EB RID: 8427
	// (get) Token: 0x0600C90A RID: 51466 RVA: 0x001FCB2A File Offset: 0x001FAD2A
	public float WeaponErgonomicPenalty
	{
		get
		{
			return this.weaponErgonomicPenalty;
		}
	}

	// Token: 0x04009D7E RID: 40318
	public bool LeanWeaponAgainstBody;

	// Token: 0x04009D7F RID: 40319
	public string GridLayoutName;

	// Token: 0x04009D80 RID: 40320
	public float speedPenaltyPercent;

	// Token: 0x04009D81 RID: 40321
	public float mousePenalty;

	// Token: 0x04009D82 RID: 40322
	public float weaponErgonomicPenalty;
}
