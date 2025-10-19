using System;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x020019C1 RID: 6593
public class MapItemClass : Item
{
	// Token: 0x0600CABE RID: 51902 RVA: 0x00559348 File Offset: 0x00557548
	public MapItemClass(string id, MapTemplateClass template) : base(id, template)
	{
		this.Components.Add(this.MapComponent = new MapComponent(this, template));
	}

	// Token: 0x04009E7A RID: 40570
	[JsonProperty("Map")]
	[GAttribute26]
	public readonly MapComponent MapComponent;
}
