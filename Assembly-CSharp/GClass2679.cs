using System;
using EFT.Vaulting;
using EFT.Vaulting.Controllers;
using EFT.Vaulting.Models;
using UnityEngine;

// Token: 0x020015FD RID: 5629
public class GClass2679 : IVaultingComponent, IVaultingComponentDebug, IVaultingParameters
{
	// Token: 0x17001BA6 RID: 7078
	// (get) Token: 0x0600B224 RID: 45604 RVA: 0x001EE2FE File Offset: 0x001EC4FE
	public IVaultingModelDebug VaultingModelDebug
	{
		get
		{
			return this.Gclass2716_0;
		}
	}

	// Token: 0x17001BA7 RID: 7079
	// (get) Token: 0x0600B225 RID: 45605 RVA: 0x001EE306 File Offset: 0x001EC506
	public VaultingController VaultingController
	{
		get
		{
			return this.VaultingController_0;
		}
	}

	// Token: 0x17001BA8 RID: 7080
	// (get) Token: 0x0600B226 RID: 45606 RVA: 0x001EE30E File Offset: 0x001EC50E
	public float VaultingLength
	{
		get
		{
			return this.Gclass2716_0.ObstacleCalculatorModel.MainObstacleLength;
		}
	}

	// Token: 0x17001BA9 RID: 7081
	// (get) Token: 0x0600B227 RID: 45607 RVA: 0x001EE320 File Offset: 0x001EC520
	public float VaultingHeight
	{
		get
		{
			return this.Gclass2716_0.ObstacleCalculatorModel.MainObstacleHeight;
		}
	}

	// Token: 0x17001BAA RID: 7082
	// (get) Token: 0x0600B228 RID: 45608 RVA: 0x001EE332 File Offset: 0x001EC532
	public float BehindObstacleRatio
	{
		get
		{
			return this.Gclass2716_0.ObstacleCalculatorModel.BehindObstacleRatio;
		}
	}

	// Token: 0x17001BAB RID: 7083
	// (get) Token: 0x0600B229 RID: 45609 RVA: 0x001EE344 File Offset: 0x001EC544
	public float AbsoluteForwardVelocity
	{
		get
		{
			return this.Gclass2716_0.GridRootMoverModel.AbsoluteForwardVelocity;
		}
	}

	// Token: 0x17001BAC RID: 7084
	// (get) Token: 0x0600B22A RID: 45610 RVA: 0x001EE356 File Offset: 0x001EC556
	public Vector3 MaxWeightPointPosition
	{
		get
		{
			return this.Gclass2716_0.WeightCalculatorModel.MaxWeightPoint.WorldPoint;
		}
	}

	// Token: 0x0600B22B RID: 45611 RVA: 0x001EE36D File Offset: 0x001EC56D
	public GClass2679(GInterface283 movementContext, IVaultingSettings settings)
	{
		this.Ginterface283_0 = movementContext;
		this.IvaultingSettings_0 = settings;
		this.method_1();
		this.method_2();
		this.method_6();
	}

	// Token: 0x0600B22C RID: 45612 RVA: 0x001EE395 File Offset: 0x001EC595
	public GClass2679(GInterface283 movementContext, IVaultingSettings settings, Func<bool> isAutoVaultingSettingEnable, Func<bool> canVaultByStaminaGetter, Func<bool> canClimbByStaminaGetter)
	{
		this.Ginterface283_0 = movementContext;
		this.IvaultingSettings_0 = settings;
		this.Func_0 = isAutoVaultingSettingEnable;
		this.Func_1 = canVaultByStaminaGetter;
		this.Func_2 = canClimbByStaminaGetter;
		this.method_1();
		this.method_2();
		this.method_6();
	}

	// Token: 0x0600B22D RID: 45613 RVA: 0x001EE3D4 File Offset: 0x001EC5D4
	public void DoVaultingTick()
	{
		if (this.IsVaulting())
		{
			return;
		}
		if (this.Func_0())
		{
			this.method_3();
			this.method_0();
		}
	}

	// Token: 0x0600B22E RID: 45614 RVA: 0x001EE3F8 File Offset: 0x001EC5F8
	public bool TryVaulting()
	{
		if (!this.Func_0())
		{
			this.method_3();
		}
		return this.method_7(this.GetVaultingStrategy());
	}

	// Token: 0x0600B22F RID: 45615 RVA: 0x001EE419 File Offset: 0x001EC619
	public void method_0()
	{
		this.method_7(this.GetAutoVaultingStrategy());
	}

	// Token: 0x0600B230 RID: 45616 RVA: 0x001EE428 File Offset: 0x001EC628
	public void method_1()
	{
		this.Gclass2716_0 = new GClass2716(this.IvaultingSettings_0, this.Ginterface283_0);
	}

	// Token: 0x0600B231 RID: 45617 RVA: 0x001EE441 File Offset: 0x001EC641
	public void method_2()
	{
		this.VaultingController_0 = new VaultingController(this.Gclass2716_0, this.Gclass2704_0);
	}

	// Token: 0x0600B232 RID: 45618 RVA: 0x00518A58 File Offset: 0x00516C58
	public void method_3()
	{
		GStruct310 data = new GStruct310
		{
			ForwardVelocityProjection = this.Ginterface283_0.VelocityProjectionOnRealForward(),
			PlayerRealForward = this.Ginterface283_0.PlayerRealForward
		};
		this.VaultingController_0.Tick(data);
	}

	// Token: 0x0600B233 RID: 45619 RVA: 0x00518AA0 File Offset: 0x00516CA0
	public bool method_4()
	{
		return this.IvaultingSettings_0.IsActive && !this.IsVaulting() && this.Ginterface283_0.MovementDirection.y >= 0f && this.Ginterface283_0.IsGrounded && !this.Gclass2716_0.ObstacleCalculatorModel.IsTerrain;
	}

	// Token: 0x0600B234 RID: 45620 RVA: 0x00518B04 File Offset: 0x00516D04
	public void method_5()
	{
		float mainObstacleLength = this.Gclass2716_0.ObstacleCalculatorModel.MainObstacleLength;
		float mainObstacleHeight = this.Gclass2716_0.ObstacleCalculatorModel.MainObstacleHeight;
		float behindObstacleRatio = this.Gclass2716_0.ObstacleCalculatorModel.BehindObstacleRatio;
		float absoluteForwardVelocity = this.Gclass2716_0.GridRootMoverModel.AbsoluteForwardVelocity;
		this.Ginterface283_0.PlayerAnimatorSetObstacleLength(mainObstacleLength);
		this.Ginterface283_0.PlayerAnimatorSetObstacleHeight(mainObstacleHeight);
		this.Ginterface283_0.PlayerAnimatorSetBehindObstacleRatio(behindObstacleRatio);
		this.Ginterface283_0.PlayerAnimatorSetAbsoluteForwardVelocity(absoluteForwardVelocity);
	}

	// Token: 0x0600B235 RID: 45621 RVA: 0x001EE45A File Offset: 0x001EC65A
	public void method_6()
	{
	}

	// Token: 0x0600B236 RID: 45622 RVA: 0x001EE45C File Offset: 0x001EC65C
	public bool IsVaulting()
	{
		return this.Ginterface283_0.PlayerAnimatorGetIsVaulting();
	}

	// Token: 0x0600B237 RID: 45623 RVA: 0x00518B88 File Offset: 0x00516D88
	public void SetCurrentMove(Vector3? motion)
	{
		this.Gclass2716_0.VaultingStateModelDebug.CurrentMotion = motion;
		if (motion == null)
		{
			this.Gclass2716_0.VaultingStateModelDebug.VerticalOffset = 0f;
			return;
		}
		this.Gclass2716_0.VaultingStateModelDebug.VerticalOffset += motion.Value.y;
	}

	// Token: 0x0600B238 RID: 45624 RVA: 0x001EE469 File Offset: 0x001EC669
	public bool method_7(EVaultingStrategy strategy)
	{
		if (strategy == EVaultingStrategy.None)
		{
			return false;
		}
		this.method_5();
		if (strategy == EVaultingStrategy.Vault)
		{
			this.Ginterface283_0.PlayerAnimatorSetDoVault(true);
			return true;
		}
		if (strategy != EVaultingStrategy.Climb)
		{
			return false;
		}
		this.Ginterface283_0.PlayerAnimatorSetDoClimb(true);
		return true;
	}

	// Token: 0x0600B239 RID: 45625 RVA: 0x00518BE8 File Offset: 0x00516DE8
	public EVaultingStrategy GetVaultingStrategy()
	{
		if (!this.method_4())
		{
			return EVaultingStrategy.None;
		}
		bool flag = this.Gclass2716_0.StairsCalculatorModel.IsStairsCondition();
		bool flag2 = this.Ginterface283_0.IsSprintEnabled && this.BehindObstacleRatio > -0.5f;
		if (this.Ginterface283_0.IsAnimatorInTransitionState(0) || this.Ginterface283_0.PlayerAnimatorIsJumpSetted())
		{
			return EVaultingStrategy.None;
		}
		if (this.Func_1() && this.Gclass2716_0.VaultingStatesModel.VaultState.CanMove() && !flag2 && !flag)
		{
			return EVaultingStrategy.Vault;
		}
		if (this.Func_2() && this.Gclass2716_0.VaultingStatesModel.ClimbState.CanMove() && !this.Ginterface283_0.IsSprintEnabled && !flag)
		{
			return EVaultingStrategy.Climb;
		}
		return EVaultingStrategy.None;
	}

	// Token: 0x0600B23A RID: 45626 RVA: 0x00518CB0 File Offset: 0x00516EB0
	public EVaultingStrategy GetAutoVaultingStrategy()
	{
		if (!this.method_4())
		{
			return EVaultingStrategy.None;
		}
		if (!this.Func_0())
		{
			return EVaultingStrategy.None;
		}
		if (this.Ginterface283_0.IsAnimatorInTransitionState(0) || this.Ginterface283_0.PlayerAnimatorIsJumpSetted() || this.Gclass2716_0.StairsCalculatorModel.IsStairsCondition())
		{
			return EVaultingStrategy.None;
		}
		if (this.Gclass2716_0.AutomaticVaultingModel.IsEnableAutoVault && this.Func_1() && this.Gclass2716_0.VaultingStatesModel.VaultState.CanMoveAutomaticly())
		{
			return EVaultingStrategy.Vault;
		}
		if (this.Gclass2716_0.AutomaticVaultingModel.IsEnableAutoClimb && this.Func_2() && this.Gclass2716_0.VaultingStatesModel.ClimbState.CanMoveAutomaticly() && !this.Ginterface283_0.IsSprintEnabled)
		{
			return EVaultingStrategy.Climb;
		}
		return EVaultingStrategy.None;
	}

	// Token: 0x0600B23B RID: 45627 RVA: 0x00518D8C File Offset: 0x00516F8C
	public bool CanDamageLegs(EVaultingStrategy strategy)
	{
		return (strategy == EVaultingStrategy.Vault && this.VaultingHeight > this.IvaultingSettings_0.MovesSettings.VaultSettings.MaxWithoutHandHeight) || (strategy == EVaultingStrategy.Climb && this.VaultingHeight > this.IvaultingSettings_0.MovesSettings.ClimbSettings.MaxWithoutHandHeight);
	}

	// Token: 0x0600B23C RID: 45628 RVA: 0x00518DE0 File Offset: 0x00516FE0
	public bool CanDamageLeftHand(EVaultingStrategy strategy)
	{
		return (strategy == EVaultingStrategy.Climb && this.VaultingHeight > this.IvaultingSettings_0.MovesSettings.ClimbSettings.MaxWithoutHandHeight) || (strategy == EVaultingStrategy.Vault && this.VaultingHeight > this.IvaultingSettings_0.MovesSettings.VaultSettings.MaxWithoutHandHeight);
	}

	// Token: 0x0600B23D RID: 45629 RVA: 0x001EE49B File Offset: 0x001EC69B
	public bool CanDamageRightHand(EVaultingStrategy strategy)
	{
		return strategy == EVaultingStrategy.Climb && this.VaultingHeight > this.IvaultingSettings_0.MovesSettings.ClimbSettings.MaxOneHandHeight;
	}

	// Token: 0x04008FDA RID: 36826
	[NonSerialized]
	public GInterface283 Ginterface283_0;

	// Token: 0x04008FDB RID: 36827
	[NonSerialized]
	public IVaultingSettings IvaultingSettings_0;

	// Token: 0x04008FDC RID: 36828
	[NonSerialized]
	public GClass2704 Gclass2704_0;

	// Token: 0x04008FDD RID: 36829
	[NonSerialized]
	public GClass2716 Gclass2716_0;

	// Token: 0x04008FDE RID: 36830
	[NonSerialized]
	public VaultingController VaultingController_0;

	// Token: 0x04008FDF RID: 36831
	[NonSerialized]
	public Func<bool> Func_0;

	// Token: 0x04008FE0 RID: 36832
	[NonSerialized]
	public Func<bool> Func_1;

	// Token: 0x04008FE1 RID: 36833
	[NonSerialized]
	public Func<bool> Func_2;
}
