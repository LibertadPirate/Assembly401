using System;
using EFT;
using UnityEngine;

// Token: 0x020002BA RID: 698
public class BotTilt : GClass429
{
	// Token: 0x06001370 RID: 4976 RVA: 0x00182CDE File Offset: 0x00180EDE
	public BotTilt(BotOwner owner) : base(owner)
	{
		this.CanITilt = GClass856.IsTrue100(LocalBotSettingsProviderClass.Core.TILT_CHANCE);
	}

	// Token: 0x06001371 RID: 4977 RVA: 0x00182CFC File Offset: 0x00180EFC
	public void ManualUpdate()
	{
		if (this.CoreTilt && this.TiltOff < Time.time)
		{
			this.Stop();
		}
	}

	// Token: 0x06001372 RID: 4978 RVA: 0x00182D19 File Offset: 0x00180F19
	public void Stop()
	{
		this.BotOwner_0.GetPlayer.MovementContext.SetTilt(0f, false);
		this.CoreTilt = false;
	}

	// Token: 0x06001373 RID: 4979 RVA: 0x002B7C24 File Offset: 0x002B5E24
	public void Set(BotTiltType tiltSide)
	{
		if (!this.CanITilt)
		{
			return;
		}
		if (LocalBotSettingsProviderClass.Core.CAN_TILT)
		{
			this.TiltOff = Time.time + 1.5f;
			this.CurTilt = ((tiltSide == BotTiltType.left) ? -5f : 5f);
			this.BotOwner_0.GetPlayer.MovementContext.SetTilt(this.CurTilt, false);
			this.CoreTilt = true;
		}
	}

	// Token: 0x04000EFC RID: 3836
	[NonSerialized]
	public bool CoreTilt;

	// Token: 0x04000EFD RID: 3837
	[NonSerialized]
	public bool CanITilt;

	// Token: 0x04000EFE RID: 3838
	[NonSerialized]
	public float TiltOff;

	// Token: 0x04000EFF RID: 3839
	[NonSerialized]
	public float CurTilt;

	// Token: 0x04000F00 RID: 3840
	[NonSerialized]
	public BotTiltType BotTiltType;
}
