using System;
using EFT;

// Token: 0x02000FC7 RID: 4039
public class GClass1832 : GClass1817
{
	// Token: 0x1700128F RID: 4751
	// (get) Token: 0x06007D5B RID: 32091 RVA: 0x001CBB4A File Offset: 0x001C9D4A
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.RepairArmorBonus;
		}
	}

	// Token: 0x06007D5C RID: 32092 RVA: 0x001CBB4E File Offset: 0x001C9D4E
	public GClass1832(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
