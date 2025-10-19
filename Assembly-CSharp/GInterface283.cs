using System;
using UnityEngine;

// Token: 0x020015FE RID: 5630
public interface GInterface283
{
	// Token: 0x17001BAD RID: 7085
	// (get) Token: 0x0600B23E RID: 45630
	bool IsGrounded { get; }

	// Token: 0x17001BAE RID: 7086
	// (get) Token: 0x0600B23F RID: 45631
	bool IsSprintEnabled { get; }

	// Token: 0x17001BAF RID: 7087
	// (get) Token: 0x0600B240 RID: 45632
	Vector3 MovementDirection { get; }

	// Token: 0x17001BB0 RID: 7088
	// (get) Token: 0x0600B241 RID: 45633
	Vector3 PlayerRealForward { get; }

	// Token: 0x17001BB1 RID: 7089
	// (get) Token: 0x0600B242 RID: 45634
	Transform VaultingGridRoot { get; }

	// Token: 0x0600B243 RID: 45635
	Vector3 VelocityProjectionOnRealForward();

	// Token: 0x0600B244 RID: 45636
	void PlayerAnimatorSetObstacleLength(float length);

	// Token: 0x0600B245 RID: 45637
	void PlayerAnimatorSetObstacleHeight(float height);

	// Token: 0x0600B246 RID: 45638
	float PlayerAnimatorGetObstacleLength();

	// Token: 0x0600B247 RID: 45639
	float PlayerAnimatorGetObstacleHeight();

	// Token: 0x0600B248 RID: 45640
	void PlayerAnimatorSetIsVaulting(bool isVaulting);

	// Token: 0x0600B249 RID: 45641
	bool PlayerAnimatorGetIsVaulting();

	// Token: 0x0600B24A RID: 45642
	void PlayerAnimatorSetDoVault(bool doVault);

	// Token: 0x0600B24B RID: 45643
	void PlayerAnimatorSetDoClimb(bool doClimb);

	// Token: 0x0600B24C RID: 45644
	void PlayerAnimatorSetBehindObstacleRatio(float height);

	// Token: 0x0600B24D RID: 45645
	void PlayerAnimatorSetAbsoluteForwardVelocity(float absoluteForwardVelocity);

	// Token: 0x0600B24E RID: 45646
	bool IsAnimatorInTransitionState(int layer);

	// Token: 0x0600B24F RID: 45647
	bool PlayerAnimatorIsJumpSetted();

	// Token: 0x0600B250 RID: 45648
	void UpdateVaultingSpeedLimit();
}
