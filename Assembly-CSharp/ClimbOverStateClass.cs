using System;
using Comfort.Common;
using EFT;
using EFT.Vaulting;
using UnityEngine;

// Token: 0x02001161 RID: 4449
public class ClimbOverStateClass : GClass2137
{
	// Token: 0x06008CB4 RID: 36020 RVA: 0x001D628F File Offset: 0x001D448F
	public ClimbOverStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x06008CB5 RID: 36021 RVA: 0x004A0B68 File Offset: 0x0049ED68
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.RecalculateCapsuleColliderSize();
		this.Bool_0 = (this.MovementContext.PreviousState.Name == EPlayerState.Sprint);
		if (this.Bool_0)
		{
			this.MovementContext.PlayerAnimatorEnableSprint(this.MovementContext.IsSprintEnabled, true);
			this.MovementContext.PlayerAnimatorEnableInert(true);
		}
		this.MovementContext.ApplyDamageByVaulting(base.Single_0, EVaultingStrategy.Vault);
		this.MovementContext.OnVault();
		if (this.MovementContext.PlayerAnimator.GetVaultingHeight() > Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.VaultSettings.MaxWithoutHandHeight)
		{
			this.MovementContext.LeftStanceController.DisableLeftStanceAnimFromBodyAction();
			this.MovementContext.RotationAction = new Action<Player>(this.RotateAction);
			this.MovementContext.ToggleFirearmAimByBodyAction();
		}
	}

	// Token: 0x06008CB6 RID: 36022 RVA: 0x004A0C44 File Offset: 0x0049EE44
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		this.MovementContext.PlayerAnimator.SetDoVault(false);
		base.method_2();
		if (this.Bool_0 && this.MovementContext.CanWalk)
		{
			this.MovementContext.EnableSprint(this.Bool_0);
			this.MovementContext.PlayerAnimatorSetIsVaulting(false);
		}
	}

	// Token: 0x06008CB7 RID: 36023 RVA: 0x004A0CA4 File Offset: 0x0049EEA4
	public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
	{
		float maxWithoutHandHeight = Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.VaultSettings.MaxWithoutHandHeight;
		if (base.Single_0 >= maxWithoutHandHeight)
		{
			return;
		}
		base.Rotate(deltaRotation, ignoreClamp);
	}

	// Token: 0x06008CB8 RID: 36024 RVA: 0x004A0CE0 File Offset: 0x0049EEE0
	public override void RecalculateCapsuleColliderSize()
	{
		float num = base.Single_0;
		float y = num + (this.MovementContext.CharacterController.height - num) / 1.5f;
		this.MovementContext.CharacterController.height = this.MovementContext.CharacterController.height - num * 1.1f;
		this.MovementContext.CharacterController.center = new Vector3(this.MovementContext.CharacterController.center.x, y, this.MovementContext.CharacterController.center.z);
	}

	// Token: 0x06008CB9 RID: 36025 RVA: 0x001D6298 File Offset: 0x001D4498
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		base.ManualAnimatorMoveUpdate(deltaTime);
	}

	// Token: 0x04007413 RID: 29715
	[NonSerialized]
	public bool Bool_0;
}
