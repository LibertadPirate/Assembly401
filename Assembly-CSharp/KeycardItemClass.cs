using System;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x020019B0 RID: 6576
public class KeycardItemClass : KeyItemClass
{
	// Token: 0x0600CA29 RID: 51753 RVA: 0x005584AC File Offset: 0x005566AC
	public KeycardItemClass(string id, KeycardTemplateClass template) : base(id, template)
	{
		this.Components.Add(this.KeycardComponent = new KeycardComponent(this, template));
	}

	// Token: 0x04009E2B RID: 40491
	[JsonProperty("Keycard")]
	[GAttribute26]
	public KeycardComponent KeycardComponent;
}
