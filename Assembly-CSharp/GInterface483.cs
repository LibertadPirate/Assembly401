using System;
using EFT.UI;

// Token: 0x02001E67 RID: 7783
public interface GInterface483
{
	// Token: 0x0600F001 RID: 61441
	BaseNotificationView CreateNotificationView<TNotification>(TNotification notification) where TNotification : NotificationAbstractClass;

	// Token: 0x0600F002 RID: 61442
	BaseNotificationView CreateDefaultView(NotificationAbstractClass notification);
}
