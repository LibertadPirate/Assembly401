using System;
using EFT;

// Token: 0x02000FC0 RID: 4032
public class GClass1845 : GClass1839
{
	// Token: 0x17001283 RID: 4739
	// (get) Token: 0x06007D41 RID: 32065 RVA: 0x001CBA0A File Offset: 0x001C9C0A
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.UnlockItemPassiveCreation;
		}
	}

	// Token: 0x06007D42 RID: 32066 RVA: 0x001CBA0E File Offset: 0x001C9C0E
	public GClass1845(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
