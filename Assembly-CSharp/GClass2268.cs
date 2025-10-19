using System;
using EFT;

// Token: 0x020011E4 RID: 4580
public class GClass2268 : LocationStatisticsCollectorAbstractClass
{
	// Token: 0x06008FE4 RID: 36836 RVA: 0x001D850B File Offset: 0x001D670B
	public override void ShowStatNotification(LocalizationKey localizationKey1, LocalizationKey localizationKey2, int value)
	{
		if (value > 0)
		{
			NotificationManagerClass.DisplayNotification(new StatNotificationClass(localizationKey1, localizationKey2, value));
		}
	}
}
