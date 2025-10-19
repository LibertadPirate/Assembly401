using System;
using EFT;

// Token: 0x02000FB3 RID: 4019
public class GClass1826 : GClass1817
{
	// Token: 0x1700126E RID: 4718
	// (get) Token: 0x06007D1B RID: 32027 RVA: 0x001CB852 File Offset: 0x001C9A52
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.RagfairCommission;
		}
	}

	// Token: 0x1700126F RID: 4719
	// (get) Token: 0x06007D1C RID: 32028 RVA: 0x001CB856 File Offset: 0x001C9A56
	public override bool IsPositive
	{
		get
		{
			return !base.IsPositive;
		}
	}

	// Token: 0x06007D1D RID: 32029 RVA: 0x001CB861 File Offset: 0x001C9A61
	public GClass1826(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
