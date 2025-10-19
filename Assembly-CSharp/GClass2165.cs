using System;
using UnityEngine;

// Token: 0x02001772 RID: 6002
public class GClass2165 : GClass2164
{
	// Token: 0x0600BCA1 RID: 48289 RVA: 0x001F4F5A File Offset: 0x001F315A
	public GClass2165(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600BCA2 RID: 48290 RVA: 0x0052F570 File Offset: 0x0052D770
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		float num = Time.time - this.Float_2;
		model = base.ProcessCommand(model, command);
		if ((command == EPlayerState.Transition || command != EPlayerState.Sprint) && command != EPlayerState.ClimbOver)
		{
			model.EnableSprint(false);
		}
		if (command == EPlayerState.ClimbOver && num > EFTHardSettings.Instance.VaultingClimbOverTimeDescendingForStateEnter)
		{
			model.EnableVault(true);
		}
		if (command == EPlayerState.Jump)
		{
			model.EnableJump(true);
		}
		else
		{
			if (command != EPlayerState.Transition)
			{
				if (command != EPlayerState.Idle)
				{
					if (command == EPlayerState.ProneIdle || command == EPlayerState.Transit2Prone || command == EPlayerState.ProneMove)
					{
						model.EnableProne(true);
						this.Ginterface319_0.ObservedDisableLeftStanceAnim();
						return model;
					}
					return model;
				}
			}
			model.EnableInert(false);
			model.EnableSprint(false);
			this.Ginterface319_0.ObservedSetAnimatorLeftStanceToCacheValue();
		}
		return model;
	}

	// Token: 0x0600BCA3 RID: 48291 RVA: 0x001F4F63 File Offset: 0x001F3163
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.Float_2 = Time.time;
		this.Ginterface319_0.ObservedDisableLeftStanceAnim();
		this.Ginterface319_0.PlayerAnimator.SetIsVaulting(false);
	}

	// Token: 0x040096B5 RID: 38581
	[NonSerialized]
	public float Float_2;
}
