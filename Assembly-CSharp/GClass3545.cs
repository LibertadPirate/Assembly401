using System;

// Token: 0x02001B8A RID: 7050
public class GClass3545 : GClass3542
{
	// Token: 0x17002487 RID: 9351
	// (get) Token: 0x0600D64A RID: 54858 RVA: 0x00205DBE File Offset: 0x00203FBE
	public GClass3545.EZoneState ZoneState
	{
		get
		{
			return this.EzoneState_0;
		}
	}

	// Token: 0x0600D64B RID: 54859 RVA: 0x00205DC6 File Offset: 0x00203FC6
	public void Invoke(GClass3545.EZoneState zoneState)
	{
		this.EzoneState_0 = zoneState;
		base.Invoke();
	}

	// Token: 0x0600D64C RID: 54860 RVA: 0x00205DD5 File Offset: 0x00203FD5
	public override void Reset()
	{
		this.EzoneState_0 = GClass3545.EZoneState.None;
	}

	// Token: 0x0400A526 RID: 42278
	[NonSerialized]
	public GClass3545.EZoneState EzoneState_0;

	// Token: 0x0200326D RID: 12909
	public enum EZoneState
	{
		// Token: 0x04010F0D RID: 69389
		None,
		// Token: 0x04010F0E RID: 69390
		Common,
		// Token: 0x04010F0F RID: 69391
		KickSoon,
		// Token: 0x04010F10 RID: 69392
		DisabledAfterZryachiyKilled,
		// Token: 0x04010F11 RID: 69393
		DisabledAfterPlayerKilled,
		// Token: 0x04010F12 RID: 69394
		TimeEndingWarning,
		// Token: 0x04010F13 RID: 69395
		CantShowTimeEndingWarning
	}
}
