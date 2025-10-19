using System;
using EFT;

// Token: 0x02000FAC RID: 4012
public class GClass1820 : GClass1818
{
	// Token: 0x17001261 RID: 4705
	// (get) Token: 0x06007D07 RID: 32007 RVA: 0x001CB7B5 File Offset: 0x001C99B5
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.HydrationRegeneration;
		}
	}

	// Token: 0x17001262 RID: 4706
	// (get) Token: 0x06007D08 RID: 32008 RVA: 0x001CB7B8 File Offset: 0x001C99B8
	public override string BaseValueFormat
	{
		get
		{
			return "{0} wp/hr ({1} wp/hr in total)";
		}
	}

	// Token: 0x06007D09 RID: 32009 RVA: 0x001CB7BF File Offset: 0x001C99BF
	public GClass1820(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
