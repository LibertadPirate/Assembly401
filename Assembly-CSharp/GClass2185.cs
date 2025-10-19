using System;
using System.Linq;
using EFT;
using Newtonsoft.Json;

// Token: 0x0200117B RID: 4475
[GAttribute29]
public class GClass2185
{
	// Token: 0x06008D8F RID: 36239 RVA: 0x001D6E9A File Offset: 0x001D509A
	public GClass2185()
	{
	}

	// Token: 0x06008D90 RID: 36240 RVA: 0x001D6EA2 File Offset: 0x001D50A2
	public GClass2185(string questId, string itemId, string zoneId)
	{
		this.QuestId = questId;
		this.ItemId = itemId;
		this.ZoneId = zoneId;
	}

	// Token: 0x06008D91 RID: 36241 RVA: 0x001D6EC9 File Offset: 0x001D50C9
	public bool Equals(string[] itemIds, string zoneId)
	{
		return itemIds.Contains(this.ItemId.ToString(), StringComparer.InvariantCultureIgnoreCase) && this.ZoneId == zoneId;
	}

	// Token: 0x040074C3 RID: 29891
	[JsonProperty("QuestId")]
	public MongoID QuestId;

	// Token: 0x040074C4 RID: 29892
	[JsonProperty("ItemId")]
	public MongoID ItemId;

	// Token: 0x040074C5 RID: 29893
	[JsonProperty("ZoneId")]
	public string ZoneId;
}
