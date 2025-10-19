using System;
using EFT.InventoryLogic;

// Token: 0x02001A0E RID: 6670
public class SilencerItemClass : MuzzleItemClass
{
	// Token: 0x0600CBB9 RID: 52153 RVA: 0x001FE6B6 File Offset: 0x001FC8B6
	public SilencerItemClass(string id, SilencerTemplateClass template) : base(id, template)
	{
		this.Components.Add(new SilencerComponent(this));
	}
}
