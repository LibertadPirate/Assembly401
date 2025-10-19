using System;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x0200115E RID: 4446
public class ClimbUpStateClass : GClass2137
{
	// Token: 0x06008C9B RID: 35995 RVA: 0x001D6197 File Offset: 0x001D4397
	public ClimbUpStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x06008C9C RID: 35996 RVA: 0x004A0670 File Offset: 0x0049E870
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.MovementContext.OnClimb();
		if (this.MovementContext.PlayerAnimator.GetVaultingHeight() >= Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.ClimbSettings.MaxWithoutHandHeight)
		{
			this.MovementContext.LeftStanceController.DisableLeftStanceAnimFromBodyAction();
			this.MovementContext.RotationAction = new Action<Player>(this.RotateAction);
			this.MovementContext.ToggleFirearmAimByBodyAction();
		}
	}

	// Token: 0x06008C9D RID: 35997 RVA: 0x001D61A0 File Offset: 0x001D43A0
	public override void Exit(bool toSameState)
	{
		this.MovementContext.PlayerAnimatorSetDoClimb(false);
		this.MovementContext.PlayerAnimator.SetIsVaulting(false);
		base.Exit(toSameState);
		base.method_2();
	}

	// Token: 0x06008C9E RID: 35998 RVA: 0x004A06F0 File Offset: 0x0049E8F0
	public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
	{
		float maxWithoutHandHeight = Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.ClimbSettings.MaxWithoutHandHeight;
		if (base.Single_0 >= maxWithoutHandHeight)
		{
			return;
		}
		base.Rotate(deltaRotation, ignoreClamp);
	}

	// Token: 0x06008C9F RID: 35999 RVA: 0x004A072C File Offset: 0x0049E92C
	public override void RecalculateCapsuleColliderSize()
	{
		if (base.Nullable_0.Value.y <= 0f)
		{
			return;
		}
		float num = this.MovementContext.CharacterController.height - base.Nullable_0.Value.y;
		float height = this.MovementContext.CharacterController.height;
		float num2 = num - height;
		float num3 = -num2 / 2f;
		this.MovementContext.CharacterController.height += num2;
		this.MovementContext.CharacterController.center = new Vector3(this.MovementContext.CharacterController.center.x, this.MovementContext.CharacterController.center.y + num3, this.MovementContext.CharacterController.center.z);
	}

	// Token: 0x06008CA0 RID: 36000 RVA: 0x001D61CC File Offset: 0x001D43CC
	public override void ProcessAnimatorMovement(float deltaTime)
	{
		base.ProcessAnimatorMovement(deltaTime);
		this.RecalculateCapsuleColliderSize();
	}
}
