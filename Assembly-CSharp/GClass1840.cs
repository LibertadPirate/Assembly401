using System;
using EFT;

// Token: 0x02000FB8 RID: 4024
public class GClass1840 : GClass1839
{
	// Token: 0x1700127B RID: 4731
	// (get) Token: 0x06007D31 RID: 32049 RVA: 0x001CB9A4 File Offset: 0x001C9BA4
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.UnlockScavPlay;
		}
	}

	// Token: 0x06007D32 RID: 32050 RVA: 0x001CB9A8 File Offset: 0x001C9BA8
	public GClass1840(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
