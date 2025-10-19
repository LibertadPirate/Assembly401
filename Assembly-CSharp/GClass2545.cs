using System;
using EFT.Communications;

// Token: 0x020014FA RID: 5370
public class GClass2545 : NotificationAbstractClass
{
	// Token: 0x170019CD RID: 6605
	// (get) Token: 0x0600AAD9 RID: 43737 RVA: 0x001E9B84 File Offset: 0x001E7D84
	public override string Description
	{
		get
		{
			return "Notification/BufferZoneAccessDenied".Localized(null);
		}
	}

	// Token: 0x170019CE RID: 6606
	// (get) Token: 0x0600AADA RID: 43738 RVA: 0x001E9B91 File Offset: 0x001E7D91
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Alert;
		}
	}

	// Token: 0x0600AADB RID: 43739 RVA: 0x001E9B94 File Offset: 0x001E7D94
	public GClass2545()
	{
		this.Duration = ENotificationDurationType.Default;
	}
}
