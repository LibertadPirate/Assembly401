using System;
using EFT.InventoryLogic;

// Token: 0x0200198D RID: 6541
public class FlashlightItemClass : FunctionalModItemClass
{
	// Token: 0x1700210E RID: 8462
	// (get) Token: 0x0600C97D RID: 51581 RVA: 0x001FD067 File Offset: 0x001FB267
	public override bool HasLightComponent
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600C97E RID: 51582 RVA: 0x00554EE8 File Offset: 0x005530E8
	public FlashlightItemClass(string id, FlashlightTemplateClass template) : base(id, template)
	{
		this.Components.Add(this.Light = new LightComponent(this, template));
	}

	// Token: 0x04009DAC RID: 40364
	[GAttribute26]
	public readonly LightComponent Light;
}
