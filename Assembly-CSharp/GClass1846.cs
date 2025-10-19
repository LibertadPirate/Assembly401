using System;
using EFT;

// Token: 0x02000FC1 RID: 4033
public class GClass1846 : GClass1839
{
	// Token: 0x17001284 RID: 4740
	// (get) Token: 0x06007D43 RID: 32067 RVA: 0x001CBA17 File Offset: 0x001C9C17
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.UnlockRandomItemCreation;
		}
	}

	// Token: 0x06007D44 RID: 32068 RVA: 0x001CBA1B File Offset: 0x001C9C1B
	public GClass1846(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
