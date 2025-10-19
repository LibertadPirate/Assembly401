using System;
using Newtonsoft.Json;

// Token: 0x02000A07 RID: 2567
public class ChatServerClass
{
	// Token: 0x04004A0B RID: 18955
	[JsonProperty("_id")]
	public string ServerId;

	// Token: 0x04004A0C RID: 18956
	public int RegistrationId;

	// Token: 0x04004A0D RID: 18957
	public string VersionId;

	// Token: 0x04004A0E RID: 18958
	public string Ip;

	// Token: 0x04004A0F RID: 18959
	public int Port;

	// Token: 0x04004A10 RID: 18960
	public DateTime DateTime;

	// Token: 0x04004A11 RID: 18961
	public GClass1051[] Chats;

	// Token: 0x04004A12 RID: 18962
	public string[] Regions;
}
