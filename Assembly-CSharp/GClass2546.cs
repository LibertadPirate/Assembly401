using System;
using EFT.Communications;

// Token: 0x020014FB RID: 5371
public class GClass2546 : NotificationAbstractClass
{
	// Token: 0x170019CF RID: 6607
	// (get) Token: 0x0600AADC RID: 43740 RVA: 0x001E9BA3 File Offset: 0x001E7DA3
	public override string Description
	{
		get
		{
			return "Notification/BufferZoneUsageTimeEnded".Localized(null);
		}
	}

	// Token: 0x170019D0 RID: 6608
	// (get) Token: 0x0600AADD RID: 43741 RVA: 0x001E9BB0 File Offset: 0x001E7DB0
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Alert;
		}
	}

	// Token: 0x0600AADE RID: 43742 RVA: 0x001E9BB3 File Offset: 0x001E7DB3
	public GClass2546()
	{
		this.Duration = ENotificationDurationType.Default;
	}
}
