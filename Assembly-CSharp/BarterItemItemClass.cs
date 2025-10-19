using System;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001958 RID: 6488
public class BarterItemItemClass : Item
{
	// Token: 0x0600C91C RID: 51484 RVA: 0x0055448C File Offset: 0x0055268C
	public BarterItemItemClass(string id, BarterItemTemplateClass template) : base(id, template)
	{
		this.Components.Add(this.ResourceHolderComponent = new ResourceComponent(this, template));
	}

	// Token: 0x04009D8D RID: 40333
	[GAttribute26]
	[JsonProperty("Resource")]
	public readonly ResourceComponent ResourceHolderComponent;
}
