using System;

// Token: 0x020017E3 RID: 6115
public class GClass2168 : GClass2146
{
	// Token: 0x0600C192 RID: 49554 RVA: 0x001F859B File Offset: 0x001F679B
	public GClass2168(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600C193 RID: 49555 RVA: 0x001F85A4 File Offset: 0x001F67A4
	public override void OnStateEnter(float normalizedTime)
	{
		base.OnStateEnter(normalizedTime);
		this.Ginterface319_0.FirearmsAnimator.LockInventory();
	}

	// Token: 0x0600C194 RID: 49556 RVA: 0x001F85BD File Offset: 0x001F67BD
	public override void OnStateExit(float normalizedTime)
	{
		this.Ginterface319_0.FirearmsAnimator.UnlockInventory();
		base.OnStateExit(normalizedTime);
	}

	// Token: 0x0600C195 RID: 49557 RVA: 0x001F85D6 File Offset: 0x001F67D6
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		if (command != EPlayerState.DoorInteraction && command != EPlayerState.Approach)
		{
			this.method_0();
		}
		return model;
	}

	// Token: 0x0600C196 RID: 49558 RVA: 0x001F85E9 File Offset: 0x001F67E9
	public void method_0()
	{
		this.Ginterface319_0.PlayerAnimator.SetInteraction(false, false);
		this.Ginterface319_0.PlayerAnimator.SetApproached(false);
	}
}
