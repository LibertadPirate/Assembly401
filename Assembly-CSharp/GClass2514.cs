using System;
using Newtonsoft.Json;

// Token: 0x020014D9 RID: 5337
public class GClass2514 : NotificationAbstractClass
{
	// Token: 0x17001995 RID: 6549
	// (get) Token: 0x0600AA77 RID: 43639 RVA: 0x001E96FE File Offset: 0x001E78FE
	public override bool ShowNotification
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17001996 RID: 6550
	// (get) Token: 0x0600AA78 RID: 43640 RVA: 0x001E9701 File Offset: 0x001E7901
	public override string Description
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x0400898D RID: 35213
	[JsonProperty("dialogId")]
	public string DialogueId;

	// Token: 0x0400898E RID: 35214
	[JsonProperty("message")]
	public ChatMessageClass Message;

	// Token: 0x0400898F RID: 35215
	[JsonProperty("EventId")]
	public string EventId;
}
