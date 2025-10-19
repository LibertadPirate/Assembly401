using System;
using Newtonsoft.Json;

// Token: 0x020014D1 RID: 5329
public class GClass2506 : NotificationAbstractClass
{
	// Token: 0x1700198C RID: 6540
	// (get) Token: 0x0600AA66 RID: 43622 RVA: 0x001E95E9 File Offset: 0x001E77E9
	public override string Description
	{
		get
		{
			return string.Format("{0} has restocked".Localized(null), (this.TraderId + " Nickname").Localized(null));
		}
	}

	// Token: 0x0400897C RID: 35196
	[JsonProperty("tid")]
	public string TraderId;
}
