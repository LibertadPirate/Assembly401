using System;
using EFT;

// Token: 0x02000FC8 RID: 4040
public class GClass1848 : GClass1839
{
	// Token: 0x17001290 RID: 4752
	// (get) Token: 0x06007D5D RID: 32093 RVA: 0x001CBB57 File Offset: 0x001C9D57
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.UnlockWeaponRepair;
		}
	}

	// Token: 0x17001291 RID: 4753
	// (get) Token: 0x06007D5E RID: 32094 RVA: 0x001CBB5B File Offset: 0x001C9D5B
	public override string ValueFormat
	{
		get
		{
			return "";
		}
	}

	// Token: 0x06007D5F RID: 32095 RVA: 0x001CBB62 File Offset: 0x001C9D62
	public GClass1848(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
