using System;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x020019AE RID: 6574
public class KeyItemClass : Item
{
	// Token: 0x0600CA27 RID: 51751 RVA: 0x0055847C File Offset: 0x0055667C
	public KeyItemClass(string id, KeyTemplateClass template) : base(id, template)
	{
		this.Components.Add(this.KeyComponent = new KeyComponent(this, template));
	}

	// Token: 0x04009E2A RID: 40490
	[JsonProperty("Key")]
	[GAttribute26]
	public KeyComponent KeyComponent;
}
