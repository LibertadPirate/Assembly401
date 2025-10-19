using System;
using EFT;

// Token: 0x02000FAF RID: 4015
public class GClass1834 : GClass1833
{
	// Token: 0x17001267 RID: 4711
	// (get) Token: 0x06007D10 RID: 32016 RVA: 0x001CB7F3 File Offset: 0x001C99F3
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.MaximumEnergyReserve;
		}
	}

	// Token: 0x17001268 RID: 4712
	// (get) Token: 0x06007D11 RID: 32017 RVA: 0x001CB7F6 File Offset: 0x001C99F6
	public override string ValueFormat
	{
		get
		{
			return (base.ValueFormat + " point(s)").Localized(null);
		}
	}

	// Token: 0x06007D12 RID: 32018 RVA: 0x001CB80E File Offset: 0x001C9A0E
	public GClass1834(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
