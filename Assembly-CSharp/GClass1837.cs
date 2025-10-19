using System;
using EFT;

// Token: 0x02000FBD RID: 4029
public class GClass1837 : GClass1833
{
	// Token: 0x17001280 RID: 4736
	// (get) Token: 0x06007D3B RID: 32059 RVA: 0x001CB9E5 File Offset: 0x001C9BE5
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.IncreaseCanisterSlots;
		}
	}

	// Token: 0x06007D3C RID: 32060 RVA: 0x001CB9E9 File Offset: 0x001C9BE9
	public GClass1837(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
