using System;
using EFT;

// Token: 0x02000FB7 RID: 4023
public class GClass1835 : GClass1833, GInterface172
{
	// Token: 0x17001279 RID: 4729
	// (get) Token: 0x06007D2E RID: 32046 RVA: 0x001CB994 File Offset: 0x001C9B94
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.StashRows;
		}
	}

	// Token: 0x1700127A RID: 4730
	// (get) Token: 0x06007D2F RID: 32047 RVA: 0x001CB998 File Offset: 0x001C9B98
	public EAreaType AreaType
	{
		get
		{
			return EAreaType.Stash;
		}
	}

	// Token: 0x06007D30 RID: 32048 RVA: 0x001CB99B File Offset: 0x001C9B9B
	public GClass1835(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
