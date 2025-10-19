using System;
using UnityEngine;

// Token: 0x02001771 RID: 6001
public class GClass2164 : GClass2146
{
	// Token: 0x0600BC9E RID: 48286 RVA: 0x001F4F3D File Offset: 0x001F313D
	public GClass2164(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600BC9F RID: 48287 RVA: 0x001F4F46 File Offset: 0x001F3146
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.Float_1 = Time.time;
	}

	// Token: 0x0600BCA0 RID: 48288 RVA: 0x0052F4A4 File Offset: 0x0052D6A4
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		float num = Time.time - this.Float_1;
		model.EnableJump(false);
		model.EnableLanding(false);
		model.EnableVault(false);
		model.EnableClimb(false);
		if (command == EPlayerState.Jump && num > EFTHardSettings.Instance.JumpTimeDescendingForStateEnter)
		{
			model.EnableJump(true);
		}
		else if (command == EPlayerState.Sprint)
		{
			model.EnableSprint(true);
		}
		else if (command == EPlayerState.Idle)
		{
			model.EnableInert(false);
		}
		else if (command == EPlayerState.ClimbUp && num > EFTHardSettings.Instance.VaultingClimbUpTimeDescendingForStateEnter)
		{
			model.EnableClimb(true);
		}
		else if (command == EPlayerState.ClimbOver && num > EFTHardSettings.Instance.VaultingClimbOverTimeDescendingForStateEnter)
		{
			model.EnableVault(true);
		}
		if (command == EPlayerState.Transit2Prone || command == EPlayerState.ProneIdle || command == EPlayerState.ProneMove)
		{
			model.EnableProne(true);
		}
		if (command == EPlayerState.Sidestep)
		{
			model.EnableInert(false);
		}
		return model;
	}

	// Token: 0x040096B4 RID: 38580
	[NonSerialized]
	public float Float_1;
}
