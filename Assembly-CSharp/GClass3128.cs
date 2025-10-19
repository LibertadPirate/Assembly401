using System;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x0200192F RID: 6447
public class GClass3128 : ISerializer<StackSlot>
{
	// Token: 0x0600C843 RID: 51267 RVA: 0x001FC124 File Offset: 0x001FA324
	public StackSlot Deserialize()
	{
		return new StackSlot(this.Name, this.MaxCount, this.Props.Filters);
	}

	// Token: 0x0600C844 RID: 51268 RVA: 0x001FC142 File Offset: 0x001FA342
	public object Serialize(StackSlot t)
	{
		return this;
	}

	// Token: 0x04009CD0 RID: 40144
	[JsonProperty("_name")]
	public string Name;

	// Token: 0x04009CD1 RID: 40145
	[JsonProperty("_max_count")]
	public int MaxCount;

	// Token: 0x04009CD2 RID: 40146
	[JsonProperty("_props")]
	public GClass3128.StackSlotProps Props;

	// Token: 0x0200311F RID: 12575
	[Serializable]
	public class StackSlotProps
	{
		// Token: 0x040109F9 RID: 68089
		[JsonProperty("filters")]
		public ItemFilter[] Filters;
	}
}
