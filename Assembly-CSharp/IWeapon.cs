using System;
using EFT.InventoryLogic;

// Token: 0x02001A78 RID: 6776
public interface IWeapon
{
	// Token: 0x17002315 RID: 8981
	// (get) Token: 0x0600CE79 RID: 52857
	float TotalWeight { get; }

	// Token: 0x17002316 RID: 8982
	// (get) Token: 0x0600CE7A RID: 52858
	float RecoilForceBack { get; }

	// Token: 0x17002317 RID: 8983
	// (get) Token: 0x0600CE7B RID: 52859
	float RecoilBase { get; }

	// Token: 0x17002318 RID: 8984
	// (get) Token: 0x0600CE7C RID: 52860
	float SpeedFactor { get; }

	// Token: 0x17002319 RID: 8985
	// (get) Token: 0x0600CE7D RID: 52861
	bool IsUnderbarrelWeapon { get; }

	// Token: 0x1700231A RID: 8986
	// (get) Token: 0x0600CE7E RID: 52862
	float RecoilDelta { get; }

	// Token: 0x1700231B RID: 8987
	// (get) Token: 0x0600CE7F RID: 52863
	Weapon.WeaponMalfunctionStateClass MalfState { get; }

	// Token: 0x0600CE80 RID: 52864
	int GetCurrentMagazineCount();

	// Token: 0x1700231C RID: 8988
	// (get) Token: 0x0600CE81 RID: 52865
	Item Item { get; }

	// Token: 0x1700231D RID: 8989
	// (get) Token: 0x0600CE82 RID: 52866
	WeaponTemplate WeaponTemplate { get; }

	// Token: 0x1700231E RID: 8990
	// (get) Token: 0x0600CE83 RID: 52867
	Slot[] Chambers { get; }
}
