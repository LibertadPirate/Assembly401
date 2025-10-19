using System;
using EFT.Communications;

// Token: 0x020014F9 RID: 5369
public class GClass2544 : NotificationAbstractClass
{
	// Token: 0x170019CB RID: 6603
	// (get) Token: 0x0600AAD6 RID: 43734 RVA: 0x001E9B65 File Offset: 0x001E7D65
	public override string Description
	{
		get
		{
			return "Notification/BufferGateNotAvailable".Localized(null);
		}
	}

	// Token: 0x170019CC RID: 6604
	// (get) Token: 0x0600AAD7 RID: 43735 RVA: 0x001E9B72 File Offset: 0x001E7D72
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Alert;
		}
	}

	// Token: 0x0600AAD8 RID: 43736 RVA: 0x001E9B75 File Offset: 0x001E7D75
	public GClass2544()
	{
		this.Duration = ENotificationDurationType.Default;
	}
}
