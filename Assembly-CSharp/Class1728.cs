using System;
using EFT;
using EFT.InputSystem;
using UnityEngine;

// Token: 0x020012BD RID: 4797
public class Class1728
{
	// Token: 0x17001703 RID: 5891
	// (set) Token: 0x06009A94 RID: 39572 RVA: 0x001DEA8B File Offset: 0x001DCC8B
	public bool InvertX
	{
		set
		{
			this.Int_0 = (value ? -1 : 1);
		}
	}

	// Token: 0x17001704 RID: 5892
	// (set) Token: 0x06009A95 RID: 39573 RVA: 0x001DEA9A File Offset: 0x001DCC9A
	public bool InvertY
	{
		set
		{
			this.Int_1 = (value ? -1 : 1);
		}
	}

	// Token: 0x06009A96 RID: 39574 RVA: 0x001DEAA9 File Offset: 0x001DCCA9
	public Class1728(Player controller)
	{
		this.Player_0 = controller;
	}

	// Token: 0x06009A97 RID: 39575 RVA: 0x004CC598 File Offset: 0x004CA798
	public void TranslateAxes(ref float[] axes)
	{
		this.Player_0.Look((float)this.Int_0 * axes[4], (float)this.Int_1 * axes[5], true);
		if (this.Player_0.MovementContext.IsAxesIgnored)
		{
			return;
		}
		if (this.Player_0.MovementContext.BlindFire == 0)
		{
			this.Player_0.Move(new Vector2(axes[0], axes[1]));
		}
		this.Player_0.Rotate(new Vector2((float)this.Int_0 * axes[2], (float)this.Int_1 * axes[3]), false);
		this.Player_0.SlowLean(axes[6]);
	}

	// Token: 0x06009A98 RID: 39576 RVA: 0x004CC640 File Offset: 0x004CA840
	public InputNode.ETranslateResult TranslateCommand(ECommand command)
	{
		if (command <= ECommand.RestorePose)
		{
			switch (command)
			{
			case ECommand.BeginInteracting:
				this.Player_0.CurrentManagedState.OnInteraction();
				break;
			case ECommand.EndInteracting:
				this.Player_0.CurrentManagedState.Cancel();
				break;
			case ECommand.BeginSpecialInteracting:
			case ECommand.EndSpecialInteracting:
			case ECommand.ThrowGrenade:
			case ECommand.PressThrowGrenade:
			case ECommand.NextGrenadeStage:
			case ECommand.ReloadWeapon:
			case ECommand.NextMagazine:
			case ECommand.PreviousMagazine:
			case ECommand.QuickReloadWeapon:
			case ECommand.ChangeWeaponMode:
			case ECommand.ForceAutoWeaponMode:
			case ECommand.ExamineWeapon:
			case ECommand.SelectKnife:
			case ECommand.ToggleTacticalDevice:
				break;
			case ECommand.ToggleDuck:
				this.Player_0.method_7();
				break;
			case ECommand.ToggleSprinting:
				this.Player_0.ToggleSprint();
				break;
			case ECommand.EndSprinting:
				this.Player_0.EnableSprint(false);
				break;
			case ECommand.ToggleBreathing:
				this.Player_0.ToggleHoldingBreath();
				break;
			case ECommand.EndBreathing:
				this.Player_0.StopHoldingBreath();
				break;
			case ECommand.ToggleProne:
				this.Player_0.ToggleProne();
				break;
			case ECommand.ResetLookDirection:
				this.Player_0.ResetLookDirection();
				break;
			case ECommand.NextWalkPose:
				this.Player_0.ChangePose(EFTHardSettings.Instance.DELTA_LEVEL);
				break;
			case ECommand.PreviousWalkPose:
				this.Player_0.ChangePose(-EFTHardSettings.Instance.DELTA_LEVEL);
				break;
			case ECommand.ToggleStepLeft:
				this.Player_0.ToggleStep(-1);
				break;
			case ECommand.ToggleStepRight:
				this.Player_0.ToggleStep(1);
				break;
			case ECommand.ReturnFromLeftStep:
				this.Player_0.ReturnFromStep(-1);
				break;
			case ECommand.ReturnFromRightStep:
				this.Player_0.ReturnFromStep(1);
				break;
			case ECommand.ToggleInventory:
				this.Player_0.CurrentManagedState.Cancel();
				break;
			case ECommand.Jump:
				this.Player_0.Jump();
				break;
			default:
				switch (command)
				{
				case ECommand.ToggleGoggles:
					this.Player_0.method_15();
					break;
				case ECommand.ToggleLeanRight:
					this.Player_0.method_3(1f);
					break;
				case ECommand.ToggleLeanLeft:
					this.Player_0.method_3(-1f);
					break;
				case ECommand.BlindShootEnd:
					this.Player_0.StopBlindFire();
					break;
				case ECommand.ScrollNext:
					this.Player_0.ChangeSpeed(EFTHardSettings.Instance.DELTA_SPEED);
					break;
				case ECommand.ScrollPrevious:
					this.Player_0.ChangeSpeed(-EFTHardSettings.Instance.DELTA_SPEED);
					break;
				case ECommand.ToggleWalk:
					this.Player_0.method_9();
					break;
				case ECommand.EndWalk:
					this.Player_0.method_8();
					break;
				case ECommand.EndLeanLeft:
					this.Player_0.method_4(-1f);
					break;
				case ECommand.EndLeanRight:
					this.Player_0.method_4(1f);
					break;
				case ECommand.RestorePose:
					this.Player_0.method_6();
					break;
				}
				break;
			}
		}
		else if (command != ECommand.Vaulting)
		{
			if (command != ECommand.VaultingEnd)
			{
				switch (command)
				{
				case ECommand.ToggleHeadLight:
					this.Player_0.SwitchHeadLights(true, false);
					break;
				case ECommand.SwitchHeadLight:
					this.Player_0.SwitchHeadLights(false, true);
					break;
				case ECommand.ToggleBlindAbove:
					this.Player_0.ToggleBlindFire(1f);
					break;
				case ECommand.ToggleBlindRight:
					this.Player_0.ToggleBlindFire(-1f);
					break;
				case ECommand.WeaponMounting:
					this.Player_0.TryMountWeapon();
					break;
				}
			}
			else
			{
				this.Player_0.Vaulting();
			}
		}
		else
		{
			this.Player_0.Vaulting();
		}
		return InputNode.ETranslateResult.Ignore;
	}

	// Token: 0x04007DAC RID: 32172
	[NonSerialized]
	public Player Player_0;

	// Token: 0x04007DAD RID: 32173
	[NonSerialized]
	public int Int_0 = 1;

	// Token: 0x04007DAE RID: 32174
	[NonSerialized]
	public int Int_1 = 1;
}
