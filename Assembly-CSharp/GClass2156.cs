using System;
using UnityEngine;

// Token: 0x0200176A RID: 5994
public class GClass2156 : GClass2146
{
	// Token: 0x0600BC89 RID: 48265 RVA: 0x001F4DE1 File Offset: 0x001F2FE1
	public GClass2156(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600BC8A RID: 48266 RVA: 0x0052F264 File Offset: 0x0052D464
	public override void OnStateMove(float stateInfoNormalizedTime)
	{
		base.OnStateMove(stateInfoNormalizedTime);
		if (!(this.AnimatorStateName == "Base Layer.Stand.Turn_Right_90_Aim") && !(this.AnimatorStateName == "Base Layer.Stand.Turn_Left_90_Aim"))
		{
			if (this.Bool_0)
			{
				this.Bool_0 = false;
			}
			return;
		}
		this.Ginterface319_0.SetRotation(this.Ginterface319_0.BodyRotation * this.Ginterface319_0.PlayerAnimator.Animator.deltaRotation);
	}

	// Token: 0x0600BC8B RID: 48267 RVA: 0x001F4DEA File Offset: 0x001F2FEA
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.Float_1 = Time.time;
		this.Ginterface319_0.ObservedSetAnimatorLeftStanceToCacheValue();
	}

	// Token: 0x0600BC8C RID: 48268 RVA: 0x001F4E09 File Offset: 0x001F3009
	public override void DefaultUpdateBodyRotation()
	{
	}

	// Token: 0x0600BC8D RID: 48269 RVA: 0x0052F2DC File Offset: 0x0052D4DC
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		float num = Time.time - this.Float_1;
		model.EnableJump(false);
		model.EnableLanding(false);
		model.EnableVault(false);
		model.EnableClimb(false);
		if (command == EPlayerState.Jump)
		{
			model.EnableJump(true);
		}
		else
		{
			if (command != EPlayerState.Transit2Prone && command != EPlayerState.ProneIdle && command != EPlayerState.ProneMove)
			{
				if (command != EPlayerState.Roll)
				{
					if (command == EPlayerState.Sprint)
					{
						model.EnableSprint(true);
						goto IL_9D;
					}
					if (command == EPlayerState.ClimbOver && num > EFTHardSettings.Instance.VaultingClimbOverTimeDescendingForStateEnter)
					{
						model.EnableVault(true);
						goto IL_9D;
					}
					if (command == EPlayerState.ClimbUp && num > EFTHardSettings.Instance.VaultingClimbUpTimeDescendingForStateEnter)
					{
						model.EnableClimb(true);
						goto IL_9D;
					}
					goto IL_9D;
				}
			}
			model.EnableProne(true);
		}
		IL_9D:
		if (command != EPlayerState.Run)
		{
			if (command != EPlayerState.Sprint)
			{
				if (command == EPlayerState.Sidestep)
				{
					model.EnableInert(false);
					goto IL_BE;
				}
				goto IL_BE;
			}
		}
		model.EnableInert(true);
		IL_BE:
		if (command == EPlayerState.Idle)
		{
			this.method_0();
		}
		if (command != EPlayerState.BlindFire)
		{
			model.SetBlindFireFloat(0f);
		}
		return model;
	}

	// Token: 0x0600BC8E RID: 48270 RVA: 0x001F4E0B File Offset: 0x001F300B
	public void method_0()
	{
		this.Ginterface319_0.EnableKick(false);
		this.Ginterface319_0.EnableKickSucceed(false);
	}

	// Token: 0x040096B1 RID: 38577
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040096B2 RID: 38578
	[NonSerialized]
	public float Float_1;
}
