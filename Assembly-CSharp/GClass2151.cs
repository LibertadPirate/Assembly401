using System;
using Comfort.Common;
using UnityEngine;

// Token: 0x020016EE RID: 5870
public class GClass2151 : GClass2149
{
	// Token: 0x0600B91D RID: 47389 RVA: 0x001F1B66 File Offset: 0x001EFD66
	public GClass2151(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600B91E RID: 47390 RVA: 0x0052B360 File Offset: 0x00529560
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.method_3();
		this.Ginterface319_0.PlayerAnimator.EnableSprint(false);
		this.Ginterface319_0.PlayerAnimator.EnableInert(true);
		if (this.Ginterface319_0.PlayerAnimator.GetVaultingHeight() > Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.VaultSettings.MaxWithoutHandHeight)
		{
			this.Ginterface319_0.ObservedDisableLeftStanceAnim();
		}
	}

	// Token: 0x0600B91F RID: 47391 RVA: 0x001F1B6F File Offset: 0x001EFD6F
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		base.method_2();
		this.Ginterface319_0.ObservedSetAnimatorLeftStanceToCacheValue();
	}

	// Token: 0x0600B920 RID: 47392 RVA: 0x0052B3D4 File Offset: 0x005295D4
	public void method_3()
	{
		float vaultingHeight = this.Ginterface319_0.PlayerAnimator.GetVaultingHeight();
		float y = vaultingHeight + (this.Ginterface319_0.CharacterController.height - vaultingHeight) / 1.5f;
		this.Ginterface319_0.CharacterController.height = this.Ginterface319_0.CharacterController.height - vaultingHeight * 1.1f;
		this.Ginterface319_0.CharacterController.center = new Vector3(this.Ginterface319_0.CharacterController.center.x, y, this.Ginterface319_0.CharacterController.center.z);
	}

	// Token: 0x0600B921 RID: 47393 RVA: 0x001F1B89 File Offset: 0x001EFD89
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		model.EnableSprint(false);
		if (command == EPlayerState.VaultingFallDown)
		{
			model.EnableJump(true);
		}
		return model;
	}
}
