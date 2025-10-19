using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020014B5 RID: 5301
public class GClass2567 : ISerializer<NotificationManagerClass>
{
	// Token: 0x0600AA19 RID: 43545 RVA: 0x004FD410 File Offset: 0x004FB610
	public NotificationManagerClass Deserialize()
	{
		NotificationManagerClass notificationManagerClass = new NotificationManagerClass();
		foreach (string text in this.List_0)
		{
			GClass2479 gclass = text.ParseJsonTo(Array.Empty<JsonConverter>());
			GClass846 data = text.ParseJsonTo(Array.Empty<JsonConverter>());
			NotificationAbstractClass item;
			try
			{
				item = GClass2568.ParseNotificationByType(gclass.Type, data);
			}
			catch (Exception ex)
			{
				Debug.LogErrorFormat("cant read notification from save: {0}\nsave:\n{1}", new object[]
				{
					ex,
					text
				});
				continue;
			}
			notificationManagerClass.Notifications.Add(item);
		}
		return notificationManagerClass;
	}

	// Token: 0x0600AA1A RID: 43546 RVA: 0x004FD4C4 File Offset: 0x004FB6C4
	public object Serialize(NotificationManagerClass notificationManager)
	{
		this.List_0.Clear();
		foreach (string item in notificationManager.Notifications.Select(new Func<NotificationAbstractClass, string>(GClass2567.Class2052.class2052_0.method_0)))
		{
			this.List_0.Add(item);
		}
		return this;
	}

	// Token: 0x0400896E RID: 35182
	[NonSerialized]
	public List<string> List_0 = new List<string>();

	// Token: 0x02002E9C RID: 11932
	[CompilerGenerated]
	[Serializable]
	public class Class2052
	{
		// Token: 0x060136B6 RID: 79542 RVA: 0x0024ADDE File Offset: 0x00248FDE
		public string method_0(NotificationAbstractClass notification)
		{
			return notification.ToJson(Array.Empty<JsonConverter>());
		}

		// Token: 0x0401027B RID: 66171
		public static readonly GClass2567.Class2052 class2052_0 = new GClass2567.Class2052();

		// Token: 0x0401027C RID: 66172
		public static Func<NotificationAbstractClass, string> func_0;
	}
}
