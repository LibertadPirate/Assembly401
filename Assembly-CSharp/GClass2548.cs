using System;
using EFT.Communications;

// Token: 0x020014FD RID: 5373
public class GClass2548 : NotificationAbstractClass
{
	// Token: 0x170019D3 RID: 6611
	// (get) Token: 0x0600AAE2 RID: 43746 RVA: 0x001E9BE1 File Offset: 0x001E7DE1
	public override string Description
	{
		get
		{
			return "Notification/BufferZoneKickAlarm".Localized(null);
		}
	}

	// Token: 0x170019D4 RID: 6612
	// (get) Token: 0x0600AAE3 RID: 43747 RVA: 0x001E9BEE File Offset: 0x001E7DEE
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Alert;
		}
	}

	// Token: 0x0600AAE4 RID: 43748 RVA: 0x001E9BF1 File Offset: 0x001E7DF1
	public GClass2548()
	{
		this.Duration = ENotificationDurationType.Default;
	}
}
