using System;
using EFT;

// Token: 0x02000FBC RID: 4028
public class GClass1843 : GClass1839
{
	// Token: 0x1700127F RID: 4735
	// (get) Token: 0x06007D39 RID: 32057 RVA: 0x001CB9D8 File Offset: 0x001C9BD8
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.UnlockUniqueId;
		}
	}

	// Token: 0x06007D3A RID: 32058 RVA: 0x001CB9DC File Offset: 0x001C9BDC
	public GClass1843(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
