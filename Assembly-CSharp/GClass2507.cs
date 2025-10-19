using System;
using Newtonsoft.Json;

// Token: 0x020014D2 RID: 5330
public class GClass2507 : NotificationAbstractClass
{
	// Token: 0x1700198D RID: 6541
	// (get) Token: 0x0600AA68 RID: 43624 RVA: 0x001E9619 File Offset: 0x001E7819
	public override bool ShowNotification
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700198E RID: 6542
	// (get) Token: 0x0600AA69 RID: 43625 RVA: 0x001E961C File Offset: 0x001E781C
	public override string Description
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x0400897D RID: 35197
	[JsonProperty("requestId")]
	public string RequestId;

	// Token: 0x0400897E RID: 35198
	[JsonProperty("from")]
	public string Aid;

	// Token: 0x0400897F RID: 35199
	[JsonProperty("members")]
	public GroupPlayerDataClass[] Members;
}
