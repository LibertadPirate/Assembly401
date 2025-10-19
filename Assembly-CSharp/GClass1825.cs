using System;
using EFT;

// Token: 0x02000FB2 RID: 4018
public class GClass1825 : GClass1817
{
	// Token: 0x1700126C RID: 4716
	// (get) Token: 0x06007D18 RID: 32024 RVA: 0x001CB83B File Offset: 0x001C9A3B
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.ScavCooldownTimer;
		}
	}

	// Token: 0x1700126D RID: 4717
	// (get) Token: 0x06007D19 RID: 32025 RVA: 0x001CB83E File Offset: 0x001C9A3E
	public override bool IsPositive
	{
		get
		{
			return !base.IsPositive;
		}
	}

	// Token: 0x06007D1A RID: 32026 RVA: 0x001CB849 File Offset: 0x001C9A49
	public GClass1825(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
