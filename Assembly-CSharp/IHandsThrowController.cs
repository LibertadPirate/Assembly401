using System;
using Comfort.Common;
using EFT.InventoryLogic;

// Token: 0x020010C6 RID: 4294
public interface IHandsThrowController : GInterface199, IHandsController, GInterface197
{
	// Token: 0x17001483 RID: 5251
	// (get) Token: 0x06008670 RID: 34416
	ThrowWeapItemClass Item { get; }

	// Token: 0x17001484 RID: 5252
	// (get) Token: 0x06008671 RID: 34417
	Weapon.EFireMode CurrentFireMode { get; }

	// Token: 0x06008672 RID: 34418
	void ExamineWeapon();

	// Token: 0x06008673 RID: 34419
	void PullRingForHighThrow();

	// Token: 0x17001485 RID: 5253
	// (get) Token: 0x06008674 RID: 34420
	bool WaitingForHighThrow { get; }

	// Token: 0x06008675 RID: 34421
	void HighThrow();

	// Token: 0x06008676 RID: 34422
	void PullRingForLowThrow();

	// Token: 0x17001486 RID: 5254
	// (get) Token: 0x06008677 RID: 34423
	bool WaitingForLowThrow { get; }

	// Token: 0x06008678 RID: 34424
	void LowThrow();

	// Token: 0x06008679 RID: 34425
	void SetOnUsedCallback(Callback<IHandsThrowController> callback);

	// Token: 0x0600867A RID: 34426
	bool CanThrow();

	// Token: 0x0600867B RID: 34427
	bool CanChangeFireMode(Weapon.EFireMode fireMode);

	// Token: 0x0600867C RID: 34428
	void ChangeFireMode(Weapon.EFireMode fireMode);

	// Token: 0x0600867D RID: 34429
	void HandleFireInput();

	// Token: 0x0600867E RID: 34430
	void HandleAltFireInput();
}
