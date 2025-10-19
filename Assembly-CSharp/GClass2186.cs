using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x0200117C RID: 4476
[GAttribute29]
public class GClass2186
{
	// Token: 0x06008D92 RID: 36242 RVA: 0x001D6EF7 File Offset: 0x001D50F7
	public GClass2186()
	{
	}

	// Token: 0x06008D93 RID: 36243 RVA: 0x001D6EFF File Offset: 0x001D50FF
	public GClass2186(string questId, string itemId)
	{
		this.QuestId = questId;
		this.ItemId = itemId;
	}

	// Token: 0x040074C6 RID: 29894
	[JsonProperty("QuestId")]
	public MongoID QuestId;

	// Token: 0x040074C7 RID: 29895
	[JsonProperty("ItemId")]
	public MongoID ItemId;
}
