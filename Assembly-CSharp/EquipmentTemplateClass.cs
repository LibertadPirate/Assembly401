using System;

// Token: 0x02001986 RID: 6534
public class EquipmentTemplateClass : CompoundItemTemplateClass, GInterface405
{
	// Token: 0x17002107 RID: 8455
	// (get) Token: 0x0600C96E RID: 51566 RVA: 0x001FCFBE File Offset: 0x001FB1BE
	public bool BlocksEarpiece
	{
		get
		{
			return this.BlocksEarpiece;
		}
	}

	// Token: 0x17002108 RID: 8456
	// (get) Token: 0x0600C96F RID: 51567 RVA: 0x001FCFC6 File Offset: 0x001FB1C6
	public bool BlocksEyewear
	{
		get
		{
			return this.BlocksEyewear;
		}
	}

	// Token: 0x17002109 RID: 8457
	// (get) Token: 0x0600C970 RID: 51568 RVA: 0x001FCFCE File Offset: 0x001FB1CE
	public bool BlocksFaceCover
	{
		get
		{
			return this.BlocksFaceCover;
		}
	}

	// Token: 0x1700210A RID: 8458
	// (get) Token: 0x0600C971 RID: 51569 RVA: 0x001FCFD6 File Offset: 0x001FB1D6
	public bool BlocksHeadwear
	{
		get
		{
			return this.BlocksHeadwear;
		}
	}

	// Token: 0x1700210B RID: 8459
	// (get) Token: 0x0600C972 RID: 51570 RVA: 0x001FCFDE File Offset: 0x001FB1DE
	public bool BlocksArmorVest
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04009DA6 RID: 40358
	public bool BlocksEarpiece;

	// Token: 0x04009DA7 RID: 40359
	public bool BlocksEyewear;

	// Token: 0x04009DA8 RID: 40360
	public bool BlocksFaceCover;

	// Token: 0x04009DA9 RID: 40361
	public bool BlocksHeadwear;
}
