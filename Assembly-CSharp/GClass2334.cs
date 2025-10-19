using System;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001273 RID: 4723
public class GClass2334
{
	// Token: 0x0600967E RID: 38526 RVA: 0x001DBFB1 File Offset: 0x001DA1B1
	public GClass2334(Item item)
	{
		this.Id = item.Id;
		this.TemplateId = item.TemplateId;
		this.Count = item.StackObjectsCount;
	}

	// Token: 0x04007C04 RID: 31748
	[JsonProperty("Id")]
	public string Id;

	// Token: 0x04007C05 RID: 31749
	[JsonProperty("TemplateId")]
	public string TemplateId;

	// Token: 0x04007C06 RID: 31750
	[JsonProperty("Count")]
	public int Count;
}
