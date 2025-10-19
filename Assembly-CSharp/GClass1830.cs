using System;
using EFT;

// Token: 0x02000FC4 RID: 4036
public class GClass1830 : GClass1817
{
	// Token: 0x17001288 RID: 4744
	// (get) Token: 0x06007D4E RID: 32078 RVA: 0x001CBA9C File Offset: 0x001C9C9C
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.FuelConsumption;
		}
	}

	// Token: 0x17001289 RID: 4745
	// (get) Token: 0x06007D4F RID: 32079 RVA: 0x001CBAA0 File Offset: 0x001C9CA0
	public override bool IsPositive
	{
		get
		{
			return !base.IsPositive;
		}
	}

	// Token: 0x06007D50 RID: 32080 RVA: 0x001CBAAB File Offset: 0x001C9CAB
	public GClass1830(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
