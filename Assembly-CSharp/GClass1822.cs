using System;
using EFT;

// Token: 0x02000FAE RID: 4014
public class GClass1822 : GClass1817
{
	// Token: 0x17001265 RID: 4709
	// (get) Token: 0x06007D0D RID: 32013 RVA: 0x001CB7DB File Offset: 0x001C99DB
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.DebuffEndDelay;
		}
	}

	// Token: 0x17001266 RID: 4710
	// (get) Token: 0x06007D0E RID: 32014 RVA: 0x001CB7DF File Offset: 0x001C99DF
	public override bool IsPositive
	{
		get
		{
			return !base.IsPositive;
		}
	}

	// Token: 0x06007D0F RID: 32015 RVA: 0x001CB7EA File Offset: 0x001C99EA
	public GClass1822(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
