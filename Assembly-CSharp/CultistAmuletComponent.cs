using System;
using EFT.InventoryLogic;

// Token: 0x020005CA RID: 1482
public class CultistAmuletComponent : GClass3379
{
	// Token: 0x06003084 RID: 12420 RVA: 0x00196CA3 File Offset: 0x00194EA3
	public CultistAmuletComponent(Item item, CultistAmuletTemplateClass template) : base(item)
	{
		this.NumberOfUsages = template.MaxUsages;
	}

	// Token: 0x04002657 RID: 9815
	[GAttribute25]
	public int NumberOfUsages;
}
