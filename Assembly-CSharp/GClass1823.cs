using System;
using EFT;

// Token: 0x02000FB0 RID: 4016
public class GClass1823 : GClass1817
{
	// Token: 0x17001269 RID: 4713
	// (get) Token: 0x06007D13 RID: 32019 RVA: 0x001CB817 File Offset: 0x001C9A17
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.QuestMoneyReward;
		}
	}

	// Token: 0x06007D14 RID: 32020 RVA: 0x001CB81A File Offset: 0x001C9A1A
	public GClass1823(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
