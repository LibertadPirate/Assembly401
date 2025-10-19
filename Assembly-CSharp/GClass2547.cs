using System;
using EFT.Communications;

// Token: 0x020014FC RID: 5372
public class GClass2547 : NotificationAbstractClass
{
	// Token: 0x170019D1 RID: 6609
	// (get) Token: 0x0600AADF RID: 43743 RVA: 0x001E9BC2 File Offset: 0x001E7DC2
	public override string Description
	{
		get
		{
			return "Notification/BufferZoneTimerReminder".Localized(null);
		}
	}

	// Token: 0x170019D2 RID: 6610
	// (get) Token: 0x0600AAE0 RID: 43744 RVA: 0x001E9BCF File Offset: 0x001E7DCF
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Alert;
		}
	}

	// Token: 0x0600AAE1 RID: 43745 RVA: 0x001E9BD2 File Offset: 0x001E7DD2
	public GClass2547()
	{
		this.Duration = ENotificationDurationType.Default;
	}
}
