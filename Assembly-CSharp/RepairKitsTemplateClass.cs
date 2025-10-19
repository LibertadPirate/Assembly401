using System;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x020019F5 RID: 6645
public class RepairKitsTemplateClass : ItemTemplate
{
	// Token: 0x04009EBA RID: 40634
	[JsonProperty("MaxRepairResource")]
	public int MaxRepairResource;

	// Token: 0x04009EBB RID: 40635
	[JsonProperty("TargetItemFilter")]
	public MongoID[] TargetItemFilter;

	// Token: 0x04009EBC RID: 40636
	[JsonProperty("RepairQuality")]
	public float RepairQuality;

	// Token: 0x04009EBD RID: 40637
	[JsonProperty("RepairStrategyTypes")]
	public ERepairStrategyType[] RepairStrategyTypes;
}
