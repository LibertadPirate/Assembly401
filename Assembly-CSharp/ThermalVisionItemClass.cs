using System;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001A29 RID: 6697
public class ThermalVisionItemClass : SpecialScopeItemClass
{
	// Token: 0x0600CBFA RID: 52218 RVA: 0x0055A514 File Offset: 0x00558714
	public ThermalVisionItemClass(string id, ThermalVisionTemplateClass template) : base(id, template)
	{
		this.Components.Add(this.TogglableComponent = new TogglableComponent(this));
		this.Components.Add(new ThermalVisionComponent(this, template, this.TogglableComponent));
	}

	// Token: 0x04009F0E RID: 40718
	[JsonProperty("Togglable")]
	[GAttribute26]
	public readonly TogglableComponent TogglableComponent;
}
