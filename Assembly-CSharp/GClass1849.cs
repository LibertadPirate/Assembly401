using System;
using EFT;

// Token: 0x02000FC9 RID: 4041
public class GClass1849 : GClass1839
{
	// Token: 0x17001292 RID: 4754
	// (get) Token: 0x06007D60 RID: 32096 RVA: 0x001CBB6B File Offset: 0x001C9D6B
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.UnlockArmorRepair;
		}
	}

	// Token: 0x17001293 RID: 4755
	// (get) Token: 0x06007D61 RID: 32097 RVA: 0x001CBB6F File Offset: 0x001C9D6F
	public override string ValueFormat
	{
		get
		{
			return "";
		}
	}

	// Token: 0x06007D62 RID: 32098 RVA: 0x001CBB76 File Offset: 0x001C9D76
	public GClass1849(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
