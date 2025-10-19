using System;
using EFT;

// Token: 0x02000FC2 RID: 4034
public class GClass1847 : GClass1839
{
	// Token: 0x17001285 RID: 4741
	// (get) Token: 0x06007D45 RID: 32069 RVA: 0x001CBA24 File Offset: 0x001C9C24
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.UnlockItemCharge;
		}
	}

	// Token: 0x06007D46 RID: 32070 RVA: 0x001CBA28 File Offset: 0x001C9C28
	public GClass1847(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
