using System;
using Newtonsoft.Json;

// Token: 0x020014F1 RID: 5361
public class GClass2533 : GClass2531
{
	// Token: 0x170019BC RID: 6588
	// (get) Token: 0x0600AABB RID: 43707 RVA: 0x001E99EB File Offset: 0x001E7BEB
	public override string Description
	{
		get
		{
			return "Your offer was sold. Check your messages!".Localized(null);
		}
	}

	// Token: 0x040089A9 RID: 35241
	[JsonProperty("offerId")]
	public string OfferId;

	// Token: 0x040089AA RID: 35242
	[JsonProperty("count")]
	public int Count;

	// Token: 0x040089AB RID: 35243
	[JsonProperty("handbookId")]
	public string HandbookId;
}
