using System;
using EFT;

// Token: 0x02000FC6 RID: 4038
public class GClass1831 : GClass1817
{
	// Token: 0x1700128E RID: 4750
	// (get) Token: 0x06007D59 RID: 32089 RVA: 0x001CBB3D File Offset: 0x001C9D3D
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.RepairWeaponBonus;
		}
	}

	// Token: 0x06007D5A RID: 32090 RVA: 0x001CBB41 File Offset: 0x001C9D41
	public GClass1831(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
