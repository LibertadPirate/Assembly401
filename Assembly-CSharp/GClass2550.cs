using System;
using EFT.Communications;

// Token: 0x020014FF RID: 5375
public class GClass2550 : NotificationAbstractClass
{
	// Token: 0x170019D7 RID: 6615
	// (get) Token: 0x0600AAE8 RID: 43752 RVA: 0x001E9C0B File Offset: 0x001E7E0B
	public override string Description
	{
		get
		{
			return "Notification/SniperFlareZone".Localized(null);
		}
	}

	// Token: 0x170019D8 RID: 6616
	// (get) Token: 0x0600AAE9 RID: 43753 RVA: 0x001E9C18 File Offset: 0x001E7E18
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Alert;
		}
	}

	// Token: 0x0600AAEA RID: 43754 RVA: 0x001E9C1B File Offset: 0x001E7E1B
	public GClass2550()
	{
		this.Duration = ENotificationDurationType.Default;
	}
}
