using System;
using EFT.Communications;

// Token: 0x020014F8 RID: 5368
public class GClass2543 : NotificationAbstractClass
{
	// Token: 0x170019C9 RID: 6601
	// (get) Token: 0x0600AAD3 RID: 43731 RVA: 0x001E9B46 File Offset: 0x001E7D46
	public override string Description
	{
		get
		{
			return "Notification/BufferZoneAlreadyHaveCustomer".Localized(null);
		}
	}

	// Token: 0x170019CA RID: 6602
	// (get) Token: 0x0600AAD4 RID: 43732 RVA: 0x001E9B53 File Offset: 0x001E7D53
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Alert;
		}
	}

	// Token: 0x0600AAD5 RID: 43733 RVA: 0x001E9B56 File Offset: 0x001E7D56
	public GClass2543()
	{
		this.Duration = ENotificationDurationType.Default;
	}
}
