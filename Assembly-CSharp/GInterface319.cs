using System;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001763 RID: 5987
public interface GInterface319
{
	// Token: 0x17001DFB RID: 7675
	// (get) Token: 0x0600BC47 RID: 48199
	ICharacterController CharacterController { get; }

	// Token: 0x0600BC48 RID: 48200
	void OnStateEnter(BaseMovementState nextState);

	// Token: 0x0600BC49 RID: 48201
	void OnStateExit(BaseMovementState state);

	// Token: 0x0600BC4A RID: 48202
	void OnStateMove(BaseMovementState state);

	// Token: 0x17001DFC RID: 7676
	// (get) Token: 0x0600BC4B RID: 48203
	Quaternion TargetBodyRotation { get; }

	// Token: 0x17001DFD RID: 7677
	// (get) Token: 0x0600BC4C RID: 48204
	Vector3 BodyPosition { get; }

	// Token: 0x17001DFE RID: 7678
	// (get) Token: 0x0600BC4D RID: 48205
	Quaternion BodyRotation { get; }

	// Token: 0x17001DFF RID: 7679
	// (get) Token: 0x0600BC4E RID: 48206
	bool IsGrounded { get; }

	// Token: 0x17001E00 RID: 7680
	// (get) Token: 0x0600BC4F RID: 48207
	bool IsInMountedState { get; }

	// Token: 0x0600BC50 RID: 48208
	void SetRotation(Quaternion value);

	// Token: 0x0600BC51 RID: 48209
	void EnableApproached(bool value);

	// Token: 0x0600BC52 RID: 48210
	void EnableKick(bool value);

	// Token: 0x0600BC53 RID: 48211
	void EnableKickSucceed(bool value);

	// Token: 0x17001E01 RID: 7681
	// (get) Token: 0x0600BC54 RID: 48212
	WorldInteractiveObject InteractionDoor { get; }

	// Token: 0x17001E02 RID: 7682
	// (get) Token: 0x0600BC55 RID: 48213
	bool InteractionDoorResult { get; }

	// Token: 0x17001E03 RID: 7683
	// (get) Token: 0x0600BC56 RID: 48214
	Item InteractionDoorKey { get; }

	// Token: 0x17001E04 RID: 7684
	// (get) Token: 0x0600BC57 RID: 48215
	PlayerAnimator PlayerAnimator { get; }

	// Token: 0x17001E05 RID: 7685
	// (get) Token: 0x0600BC58 RID: 48216
	FirearmsAnimator FirearmsAnimator { get; }

	// Token: 0x0600BC59 RID: 48217
	void CreateKeyInHand(Item key);

	// Token: 0x0600BC5A RID: 48218
	void DestroyKeyInHand();

	// Token: 0x0600BC5B RID: 48219
	void SetIKInteract(GripPose grip);

	// Token: 0x0600BC5C RID: 48220
	float UpdateIKInteract();

	// Token: 0x0600BC5D RID: 48221
	void ClearIKInteract();

	// Token: 0x0600BC5E RID: 48222
	void EnterStationary();

	// Token: 0x0600BC5F RID: 48223
	void UpdateStationaryWeaponPosition();

	// Token: 0x0600BC60 RID: 48224
	void ExitFromStationary();

	// Token: 0x0600BC61 RID: 48225
	void ObservedSetLeftStanceState(bool value);

	// Token: 0x0600BC62 RID: 48226
	void ObservedSetAnimatorLeftStanceToCacheValue();

	// Token: 0x0600BC63 RID: 48227
	void ObservedDisableLeftStanceAnim();
}
