using System;

namespace EFT
{
	// Token: 0x020011F6 RID: 4598
	[Flags]
	public enum ResourceType
	{
		// Token: 0x04007911 RID: 30993
		Ammo = 1,
		// Token: 0x04007912 RID: 30994
		Weapon = 2,
		// Token: 0x04007913 RID: 30995
		Magazine = 4,
		// Token: 0x04007914 RID: 30996
		Item = 8,
		// Token: 0x04007915 RID: 30997
		UsablePrefab = 16,
		// Token: 0x04007916 RID: 30998
		Player = 32,
		// Token: 0x04007917 RID: 30999
		WeaponModItem = 64,
		// Token: 0x04007918 RID: 31000
		SynchronizableObject = 128,
		// Token: 0x04007919 RID: 31001
		StationaryWeaponMagazine = 256,
		// Token: 0x0400791A RID: 31002
		Other = 512
	}
}
