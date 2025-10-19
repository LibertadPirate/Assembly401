using System;
using System.Collections.Generic;

// Token: 0x02001363 RID: 4963
public class GClass2399
{
	// Token: 0x17001771 RID: 6001
	// (get) Token: 0x06009F09 RID: 40713 RVA: 0x001E1AA6 File Offset: 0x001DFCA6
	public static GClass2399 Instance
	{
		get
		{
			if (GClass2399.Gclass2399_0 == null)
			{
				GClass2399.Gclass2399_0 = new GClass2399();
			}
			return GClass2399.Gclass2399_0;
		}
	}

	// Token: 0x06009F0A RID: 40714 RVA: 0x004DE094 File Offset: 0x004DC294
	public Action<string> GetActionOnEndFeedback(int eventID)
	{
		Action<string> result;
		if (this.Dictionary_0.TryGetValue(eventID, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x06009F0B RID: 40715 RVA: 0x004DE0B4 File Offset: 0x004DC2B4
	public T CreateEventWithActionOnEndFeedback<T>(Action<string> actionOnEndFeedback) where T : GClass3542
	{
		T t = GlobalEventHandlerClass.Instance.CreateCommonEvent<T>();
		if (actionOnEndFeedback != null)
		{
			this.Dictionary_0[t.ID] = actionOnEndFeedback;
		}
		return t;
	}

	// Token: 0x040080FF RID: 33023
	[NonSerialized]
	public static GClass2399 Gclass2399_0;

	// Token: 0x04008100 RID: 33024
	[NonSerialized]
	public Dictionary<int, Action<string>> Dictionary_0 = new Dictionary<int, Action<string>>();
}
