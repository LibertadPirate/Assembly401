using System;
using EFT;

// Token: 0x02000FBB RID: 4027
public class GClass1836 : GClass1833
{
	// Token: 0x1700127E RID: 4734
	// (get) Token: 0x06007D37 RID: 32055 RVA: 0x001CB9CB File Offset: 0x001C9BCB
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.ReceiveItemBonus;
		}
	}

	// Token: 0x06007D38 RID: 32056 RVA: 0x001CB9CF File Offset: 0x001C9BCF
	public GClass1836(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
