using System;
using Newtonsoft.Json;

// Token: 0x020014CD RID: 5325
public class GClass2502 : NotificationAbstractClass
{
	// Token: 0x17001982 RID: 6530
	// (get) Token: 0x0600AA58 RID: 43608 RVA: 0x001E956F File Offset: 0x001E776F
	public override bool ShowNotification
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17001983 RID: 6531
	// (get) Token: 0x0600AA59 RID: 43609 RVA: 0x001E9572 File Offset: 0x001E7772
	public override string Description
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x04008975 RID: 35189
	[JsonProperty("groupId")]
	public string GroupId;

	// Token: 0x04008976 RID: 35190
	[JsonProperty("uid")]
	public string PlayerId;

	// Token: 0x04008977 RID: 35191
	[JsonProperty("Nickname")]
	public string Name;
}
