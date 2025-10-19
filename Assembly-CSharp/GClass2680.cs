using System;
using Comfort.Common;
using EFT;
using EFT.Vaulting;

// Token: 0x02001601 RID: 5633
public class GClass2680 : IVaultingGameplayRestrictions
{
	// Token: 0x17001BB9 RID: 7097
	// (get) Token: 0x0600B25B RID: 45659 RVA: 0x001EE4C1 File Offset: 0x001EC6C1
	public float Single_0
	{
		get
		{
			return this.IvaultingSettings_0.MovesSettings.VaultSettings.MaxWithoutHandHeight;
		}
	}

	// Token: 0x17001BBA RID: 7098
	// (get) Token: 0x0600B25C RID: 45660 RVA: 0x001EE4D8 File Offset: 0x001EC6D8
	public float Single_1
	{
		get
		{
			return this.IvaultingSettings_0.MovesSettings.ClimbSettings.MaxWithoutHandHeight;
		}
	}

	// Token: 0x0600B25D RID: 45661 RVA: 0x001EE4EF File Offset: 0x001EC6EF
	public GClass2680(Player player, IVaultingParameters parameters)
	{
		this.Player_0 = player;
		this.IvaultingParameters_0 = parameters;
		this.IvaultingSettings_0 = Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings;
	}

	// Token: 0x0600B25E RID: 45662 RVA: 0x00518E34 File Offset: 0x00517034
	public bool CanVaulting()
	{
		this.method_0();
		return this.method_1() && this.method_2() && this.method_3() && this.method_4() && this.method_5() && this.method_6();
	}

	// Token: 0x0600B25F RID: 45663 RVA: 0x00518E84 File Offset: 0x00517084
	public void method_0()
	{
		EVaultingStrategy autoVaultingStrategy = this.IvaultingParameters_0.GetAutoVaultingStrategy();
		this.EvaultingStrategy_0 = ((autoVaultingStrategy != EVaultingStrategy.None) ? autoVaultingStrategy : this.IvaultingParameters_0.GetVaultingStrategy());
	}

	// Token: 0x0600B260 RID: 45664 RVA: 0x00518EB4 File Offset: 0x005170B4
	public bool method_1()
	{
		IMovesSettings movesSettings = this.IvaultingSettings_0.MovesSettings;
		float num = 0f;
		switch (this.EvaultingStrategy_0)
		{
		case EVaultingStrategy.None:
			return true;
		case EVaultingStrategy.Vault:
			num = movesSettings.VaultSettings.MaxWithoutHandHeight;
			break;
		case EVaultingStrategy.Climb:
			num = movesSettings.ClimbSettings.MaxWithoutHandHeight;
			break;
		}
		return !this.Player_0.InventoryController.HasActiveEvents || this.IvaultingParameters_0.VaultingHeight < num;
	}

	// Token: 0x0600B261 RID: 45665 RVA: 0x00518F30 File Offset: 0x00517130
	public bool method_2()
	{
		if (!(this.Player_0.HandsController is GInterface203))
		{
			return true;
		}
		EVaultingStrategy evaultingStrategy_ = this.EvaultingStrategy_0;
		if (evaultingStrategy_ != EVaultingStrategy.Vault)
		{
			return evaultingStrategy_ == EVaultingStrategy.Climb && this.IvaultingParameters_0.VaultingHeight < this.Single_1;
		}
		return this.IvaultingParameters_0.VaultingHeight < this.Single_0;
	}

	// Token: 0x0600B262 RID: 45666 RVA: 0x001EE515 File Offset: 0x001EC715
	public bool method_3()
	{
		return this.Player_0.MovementContext.BlindFire == 0;
	}

	// Token: 0x0600B263 RID: 45667 RVA: 0x001EE52A File Offset: 0x001EC72A
	public bool method_4()
	{
		return this.Player_0.MovementContext.PoseToInt != 0;
	}

	// Token: 0x0600B264 RID: 45668 RVA: 0x00518F8C File Offset: 0x0051718C
	public bool method_5()
	{
		Player.FirearmController firearmController = this.Player_0.HandsController as Player.FirearmController;
		if (firearmController == null)
		{
			return true;
		}
		Player.BaseAnimationOperationClass currentHandsOperation = firearmController.CurrentHandsOperation;
		if (!(currentHandsOperation is Player.FirearmController.GClass2038) && (currentHandsOperation is Player.FirearmController.GClass2037 || currentHandsOperation is Player.FirearmController.GClass2040))
		{
			return true;
		}
		EVaultingStrategy evaultingStrategy_ = this.EvaultingStrategy_0;
		if (evaultingStrategy_ != EVaultingStrategy.Vault)
		{
			return evaultingStrategy_ != EVaultingStrategy.Climb || ((this.IvaultingParameters_0.VaultingHeight <= this.Single_1 || (!(currentHandsOperation is Player.FirearmController.GenericFireOperationClass) && !(currentHandsOperation is Player.FirearmController.GClass2029))) && this.IvaultingParameters_0.VaultingHeight < this.Single_1);
		}
		return (this.IvaultingParameters_0.VaultingHeight <= this.Single_0 || (!(currentHandsOperation is Player.FirearmController.GenericFireOperationClass) && !(currentHandsOperation is Player.FirearmController.GClass2029))) && this.IvaultingParameters_0.VaultingHeight < this.Single_0;
	}

	// Token: 0x0600B265 RID: 45669 RVA: 0x00519054 File Offset: 0x00517254
	public bool method_6()
	{
		Player.GrenadeHandsController grenadeHandsController = this.Player_0.HandsController as Player.GrenadeHandsController;
		if (grenadeHandsController == null)
		{
			return true;
		}
		FirearmsAnimator.EGrenadeFire integer = (FirearmsAnimator.EGrenadeFire)grenadeHandsController.FirearmsAnimator.Animator.GetInteger(WeaponAnimationSpeedControllerClass.INT_GRENADEFIRE);
		if (integer != FirearmsAnimator.EGrenadeFire.Throw)
		{
			if (integer != FirearmsAnimator.EGrenadeFire.Hold)
			{
				return true;
			}
		}
		EVaultingStrategy evaultingStrategy_ = this.EvaultingStrategy_0;
		if (evaultingStrategy_ != EVaultingStrategy.Vault)
		{
			return evaultingStrategy_ == EVaultingStrategy.Climb && this.IvaultingParameters_0.VaultingHeight < this.Single_1;
		}
		return this.IvaultingParameters_0.VaultingHeight < this.Single_0;
	}

	// Token: 0x04008FE2 RID: 36834
	[NonSerialized]
	public Player Player_0;

	// Token: 0x04008FE3 RID: 36835
	[NonSerialized]
	public IVaultingParameters IvaultingParameters_0;

	// Token: 0x04008FE4 RID: 36836
	[NonSerialized]
	public IVaultingSettings IvaultingSettings_0;

	// Token: 0x04008FE5 RID: 36837
	[NonSerialized]
	public EVaultingStrategy EvaultingStrategy_0;
}
