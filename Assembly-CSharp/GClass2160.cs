using System;
using UnityEngine;

// Token: 0x0200176D RID: 5997
public class GClass2160 : GClass2146
{
	// Token: 0x0600BC93 RID: 48275 RVA: 0x001F4E7C File Offset: 0x001F307C
	public GClass2160(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600BC94 RID: 48276 RVA: 0x001F4E85 File Offset: 0x001F3085
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.Float_1 = Time.time;
	}

	// Token: 0x0600BC95 RID: 48277 RVA: 0x0052F3C4 File Offset: 0x0052D5C4
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		if (command == EPlayerState.Jump)
		{
			model.EnableLanding(false);
		}
		float num = Time.time - this.Float_1;
		bool flag = this.Ginterface319_0.IsGrounded && num > EFTHardSettings.Instance.ObservedJumpTimeDescendingForStateExit && !model.IsSprint;
		if (command == EPlayerState.Idle || command == EPlayerState.Run || command == EPlayerState.JumpLanding || command == EPlayerState.Sprint || flag)
		{
			model.EnableLanding(true);
			model.EnableJump(false);
		}
		return model;
	}

	// Token: 0x040096B3 RID: 38579
	[NonSerialized]
	public float Float_1;
}
