using System;

// Token: 0x0200176F RID: 5999
public class GClass2162 : GClass2146
{
	// Token: 0x0600BC98 RID: 48280 RVA: 0x001F4EDF File Offset: 0x001F30DF
	public GClass2162(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600BC99 RID: 48281 RVA: 0x001F4EE8 File Offset: 0x001F30E8
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.Ginterface319_0.ObservedSetAnimatorLeftStanceToCacheValue();
		this.DefaultUpdateBodyRotation();
	}

	// Token: 0x0600BC9A RID: 48282 RVA: 0x001F4F02 File Offset: 0x001F3102
	public override void OnStateMove(float stateInfoNormalizedTime)
	{
		if (this.Ginterface319_0.IsInMountedState)
		{
			return;
		}
		base.OnStateMove(stateInfoNormalizedTime);
	}

	// Token: 0x0600BC9B RID: 48283 RVA: 0x0052F43C File Offset: 0x0052D63C
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		if (command == EPlayerState.Prone2Stand || (command != EPlayerState.ProneIdle && command != EPlayerState.ProneMove && command != EPlayerState.Transit2Prone && command != EPlayerState.Roll && command != EPlayerState.Pickup && command != EPlayerState.Plant))
		{
			model.EnableProneReload(false);
			model.EnableProne(false);
		}
		if (command == EPlayerState.ProneMove)
		{
			model.EnableInert(true);
			model.EnableProneReload(false);
		}
		if (command == EPlayerState.ProneMove || command == EPlayerState.Roll)
		{
			this.Ginterface319_0.ObservedDisableLeftStanceAnim();
		}
		return model;
	}
}
