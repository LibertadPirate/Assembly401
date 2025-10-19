using System;
using ChatShared;
using Newtonsoft.Json;

// Token: 0x02000A15 RID: 2581
public class GClass1059
{
	// Token: 0x04004A2B RID: 18987
	[JsonProperty("_id")]
	public string Id;

	// Token: 0x04004A2C RID: 18988
	public float deleteTime;

	// Token: 0x04004A2D RID: 18989
	public int type;

	// Token: 0x04004A2E RID: 18990
	public ChatMessageClass message;

	// Token: 0x04004A2F RID: 18991
	public int @new;

	// Token: 0x04004A30 RID: 18992
	public int attachmentsNew;

	// Token: 0x04004A31 RID: 18993
	public bool pinned;

	// Token: 0x04004A32 RID: 18994
	public string Owner;

	// Token: 0x04004A33 RID: 18995
	public string Name;

	// Token: 0x04004A34 RID: 18996
	public UpdatableChatMember[] Users;
}
