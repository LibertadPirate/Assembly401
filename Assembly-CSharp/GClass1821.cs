using System;
using EFT;

// Token: 0x02000FAD RID: 4013
public class GClass1821 : GClass1818
{
	// Token: 0x17001263 RID: 4707
	// (get) Token: 0x06007D0A RID: 32010 RVA: 0x001CB7C8 File Offset: 0x001C99C8
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.HealthRegeneration;
		}
	}

	// Token: 0x17001264 RID: 4708
	// (get) Token: 0x06007D0B RID: 32011 RVA: 0x001CB7CB File Offset: 0x001C99CB
	public override string BaseValueFormat
	{
		get
		{
			return "{0} hp/hr ({1} hp/hr in total)";
		}
	}

	// Token: 0x06007D0C RID: 32012 RVA: 0x001CB7D2 File Offset: 0x001C99D2
	public GClass1821(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
