using System;
using Comfort.Common;
using EFT.InventoryLogic;

// Token: 0x020010C0 RID: 4288
public interface IHandsController
{
	// Token: 0x17001474 RID: 5236
	// (get) Token: 0x06008629 RID: 34345
	Item Item { get; }

	// Token: 0x17001475 RID: 5237
	// (get) Token: 0x0600862A RID: 34346
	bool Destroyed { get; }

	// Token: 0x17001476 RID: 5238
	// (get) Token: 0x0600862B RID: 34347
	bool IsAiming { get; }

	// Token: 0x17001477 RID: 5239
	// (get) Token: 0x0600862C RID: 34348
	float AimingSensitivity { get; }

	// Token: 0x17001478 RID: 5240
	// (get) Token: 0x0600862D RID: 34349
	TransformLinks HandsHierarchy { get; }

	// Token: 0x17001479 RID: 5241
	// (get) Token: 0x0600862E RID: 34350
	FirearmsAnimator FirearmsAnimator { get; }

	// Token: 0x0600862F RID: 34351
	bool CanExecute(GInterface438 operation);

	// Token: 0x06008630 RID: 34352
	void Execute(GInterface438 operation, Callback callback);

	// Token: 0x06008631 RID: 34353
	void Pickup(bool p);

	// Token: 0x06008632 RID: 34354
	bool SupportPickup();

	// Token: 0x06008633 RID: 34355
	void Interact(bool isInteracting, int actionIndex);

	// Token: 0x06008634 RID: 34356
	void Loot(bool b);

	// Token: 0x06008635 RID: 34357
	bool CanRemove();

	// Token: 0x06008636 RID: 34358
	bool IsHandsProcessing();

	// Token: 0x06008637 RID: 34359
	bool IsPlacingBeacon();

	// Token: 0x06008638 RID: 34360
	bool CanInteract();

	// Token: 0x06008639 RID: 34361
	bool IsInInteraction();

	// Token: 0x0600863A RID: 34362
	bool IsInInteractionStrictCheck();

	// Token: 0x0600863B RID: 34363
	float GetAnimatorFloatParam(int hash);

	// Token: 0x0600863C RID: 34364
	void ManualLateUpdate(float deltaTime);

	// Token: 0x0600863D RID: 34365
	void SetInventoryOpened(bool opened);

	// Token: 0x0600863E RID: 34366
	void OnPlayerDead();

	// Token: 0x0600863F RID: 34367
	void OnGameSessionEnd();

	// Token: 0x06008640 RID: 34368
	void Destroy();

	// Token: 0x06008641 RID: 34369
	void ShowGesture(EInteraction gesture);

	// Token: 0x06008642 RID: 34370
	void BlindFire(int b);

	// Token: 0x06008643 RID: 34371
	bool InCanNotBeInterruptedOperation();
}
