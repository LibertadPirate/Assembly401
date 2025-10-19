using System;
using EFT.InventoryLogic;

// Token: 0x020019B7 RID: 6583
public class LightLaserItemClass : FunctionalModItemClass
{
	// Token: 0x1700219C RID: 8604
	// (get) Token: 0x0600CA78 RID: 51832 RVA: 0x001FDB04 File Offset: 0x001FBD04
	public override bool HasLightComponent
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600CA79 RID: 51833 RVA: 0x005588C4 File Offset: 0x00556AC4
	public LightLaserItemClass(string id, LightLaserTemplateClass template) : base(id, template)
	{
		this.Components.Add(this.Light = new LightComponent(this, template));
	}

	// Token: 0x04009E5F RID: 40543
	[GAttribute26]
	public readonly LightComponent Light;
}
