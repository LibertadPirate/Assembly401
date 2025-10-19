using System;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x020019DD RID: 6621
public class NightVisionItemClass : SpecialScopeItemClass
{
	// Token: 0x0600CB2A RID: 52010 RVA: 0x00559C98 File Offset: 0x00557E98
	public NightVisionItemClass(string id, NightVisionTemplateClass template) : base(id, template)
	{
		this.Components.Add(this.TogglableComponent = new TogglableComponent(this));
		this.Components.Add(new NightVisionComponent(this, template, this.TogglableComponent));
	}

	// Token: 0x04009EB3 RID: 40627
	[JsonProperty("Togglable")]
	[GAttribute26]
	public readonly TogglableComponent TogglableComponent;
}
