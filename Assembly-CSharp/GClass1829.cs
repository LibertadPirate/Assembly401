using System;
using EFT;

// Token: 0x02000FBE RID: 4030
public class GClass1829 : GClass1817
{
	// Token: 0x17001281 RID: 4737
	// (get) Token: 0x06007D3D RID: 32061 RVA: 0x001CB9F2 File Offset: 0x001C9BF2
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.ExperienceRate;
		}
	}

	// Token: 0x06007D3E RID: 32062 RVA: 0x001CB9F5 File Offset: 0x001C9BF5
	public GClass1829(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
