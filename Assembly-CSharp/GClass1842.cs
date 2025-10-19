using System;
using EFT;

// Token: 0x02000FBA RID: 4026
public class GClass1842 : GClass1839
{
	// Token: 0x1700127D RID: 4733
	// (get) Token: 0x06007D35 RID: 32053 RVA: 0x001CB9BE File Offset: 0x001C9BBE
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.UnlockAddOffer;
		}
	}

	// Token: 0x06007D36 RID: 32054 RVA: 0x001CB9C2 File Offset: 0x001C9BC2
	public GClass1842(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
