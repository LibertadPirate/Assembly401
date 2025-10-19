using System;
using EFT.InventoryLogic;

// Token: 0x0200196C RID: 6508
public class OtherItemClass : BarterItemItemClass
{
	// Token: 0x0600C930 RID: 51504 RVA: 0x005544BC File Offset: 0x005526BC
	public OtherItemClass(string id, OtherTemplateClass template) : base(id, template)
	{
		if (template.DogTagQualities)
		{
			this.Components.Add(this.Dogtag = new DogtagComponent(this));
		}
	}

	// Token: 0x04009D8F RID: 40335
	[GAttribute26]
	public readonly DogtagComponent Dogtag;
}
