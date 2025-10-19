using System;
using Newtonsoft.Json;

// Token: 0x020014D0 RID: 5328
public class GClass2505 : NotificationAbstractClass
{
	// Token: 0x1700198A RID: 6538
	// (get) Token: 0x0600AA63 RID: 43619 RVA: 0x001E95D6 File Offset: 0x001E77D6
	public override bool ShowNotification
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700198B RID: 6539
	// (get) Token: 0x0600AA64 RID: 43620 RVA: 0x001E95D9 File Offset: 0x001E77D9
	public override string Description
	{
		get
		{
			return this.Message;
		}
	}

	// Token: 0x0400897B RID: 35195
	[JsonProperty("message")]
	public string Message;
}
