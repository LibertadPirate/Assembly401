using System;
using JetBrains.Annotations;
using Newtonsoft.Json;

// Token: 0x020014D5 RID: 5333
public class GClass2510 : NotificationAbstractClass
{
	// Token: 0x17001991 RID: 6545
	// (get) Token: 0x0600AA6F RID: 43631 RVA: 0x001E966B File Offset: 0x001E786B
	public override string Description
	{
		get
		{
			return string.Format("Player {0} accepted your invitation".Localized(null), this.Info.Nickname);
		}
	}

	// Token: 0x04008984 RID: 35204
	[JsonProperty("aid")]
	public string AccountId;

	// Token: 0x04008985 RID: 35205
	[JsonProperty("_id")]
	public string PlayerId;

	// Token: 0x04008986 RID: 35206
	[JsonProperty("Info")]
	public GClass1410 Info;

	// Token: 0x04008987 RID: 35207
	[JsonProperty("IsReady")]
	public bool IsReady;

	// Token: 0x04008988 RID: 35208
	[JsonProperty("PlayerVisualRepresentation")]
	[CanBeNull]
	public GClass2214 PlayerVisualRepresentation;
}
