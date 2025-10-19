using System;
using EFT.InventoryLogic;

// Token: 0x02001A36 RID: 6710
public interface GInterface415
{
	// Token: 0x14000368 RID: 872
	// (add) Token: 0x0600CD2B RID: 52523
	// (remove) Token: 0x0600CD2C RID: 52524
	event Action<Weapon> ExamineMalfunctionEvent;

	// Token: 0x0600CD2D RID: 52525
	void ExamineMalfunction(Weapon weapon, bool clearRest = false);

	// Token: 0x0600CD2E RID: 52526
	void ExamineMalfunctionType(Weapon weapon);

	// Token: 0x0600CD2F RID: 52527
	void CallUnknownMalfunctionStartRepair(Weapon weapon);

	// Token: 0x0600CD30 RID: 52528
	void CallMalfunctionRepaired(Weapon weapon);

	// Token: 0x0600CD31 RID: 52529
	bool HasKnownMalfunction(Weapon weapon);

	// Token: 0x0600CD32 RID: 52530
	bool HasKnownMalfType(Weapon weapon);
}
