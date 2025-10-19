using System;
using EFT;

// Token: 0x02000FB1 RID: 4017
public class GClass1824 : GClass1817
{
	// Token: 0x1700126A RID: 4714
	// (get) Token: 0x06007D15 RID: 32021 RVA: 0x001CB823 File Offset: 0x001C9A23
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.InsuranceReturnTime;
		}
	}

	// Token: 0x1700126B RID: 4715
	// (get) Token: 0x06007D16 RID: 32022 RVA: 0x001CB827 File Offset: 0x001C9A27
	public override bool IsPositive
	{
		get
		{
			return !base.IsPositive;
		}
	}

	// Token: 0x06007D17 RID: 32023 RVA: 0x001CB832 File Offset: 0x001C9A32
	public GClass1824(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
