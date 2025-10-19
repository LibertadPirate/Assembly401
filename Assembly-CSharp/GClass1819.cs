using System;
using EFT;

// Token: 0x02000FAB RID: 4011
public class GClass1819 : GClass1818
{
	// Token: 0x1700125F RID: 4703
	// (get) Token: 0x06007D04 RID: 32004 RVA: 0x001CB7A2 File Offset: 0x001C99A2
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.EnergyRegeneration;
		}
	}

	// Token: 0x17001260 RID: 4704
	// (get) Token: 0x06007D05 RID: 32005 RVA: 0x001CB7A5 File Offset: 0x001C99A5
	public override string BaseValueFormat
	{
		get
		{
			return "{0} ep/hr ({1} ep/hr in total)";
		}
	}

	// Token: 0x06007D06 RID: 32006 RVA: 0x001CB7AC File Offset: 0x001C99AC
	public GClass1819(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
