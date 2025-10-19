using System;

// Token: 0x02001773 RID: 6003
public class GClass2166 : GClass2146
{
	// Token: 0x0600BCA4 RID: 48292 RVA: 0x001F4F93 File Offset: 0x001F3193
	public GClass2166(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600BCA5 RID: 48293 RVA: 0x001F4F9C File Offset: 0x001F319C
	public override void OnStateMove(float stateInfoNormalizedTime)
	{
		this.Ginterface319_0.UpdateStationaryWeaponPosition();
	}

	// Token: 0x0600BCA6 RID: 48294 RVA: 0x0052F61C File Offset: 0x0052D81C
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		if ((this.EplayerState_0 == EPlayerState.Approach && command == EPlayerState.Stationary) || (this.EplayerState_0 == EPlayerState.None && command == EPlayerState.Stationary))
		{
			this.Ginterface319_0.EnterStationary();
		}
		if (command != EPlayerState.Stationary && command != EPlayerState.Approach)
		{
			this.Ginterface319_0.ExitFromStationary();
		}
		this.EplayerState_0 = command;
		return model;
	}

	// Token: 0x040096B6 RID: 38582
	[NonSerialized]
	public EPlayerState EplayerState_0;
}
