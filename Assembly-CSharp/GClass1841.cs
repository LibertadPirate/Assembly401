using System;
using EFT;

// Token: 0x02000FB9 RID: 4025
public class GClass1841 : GClass1839
{
	// Token: 0x1700127C RID: 4732
	// (get) Token: 0x06007D33 RID: 32051 RVA: 0x001CB9B1 File Offset: 0x001C9BB1
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.UnlockWeaponModification;
		}
	}

	// Token: 0x06007D34 RID: 32052 RVA: 0x001CB9B5 File Offset: 0x001C9BB5
	public GClass1841(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
