using System;
using EFT.InventoryLogic;

// Token: 0x02001A27 RID: 6695
public class TacticalComboItemClass : FunctionalModItemClass
{
	// Token: 0x1700223E RID: 8766
	// (get) Token: 0x0600CBE7 RID: 52199 RVA: 0x001FE8DF File Offset: 0x001FCADF
	public override bool HasLightComponent
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600CBE8 RID: 52200 RVA: 0x0055A4E4 File Offset: 0x005586E4
	public TacticalComboItemClass(string id, TacticalComboTemplateClass template) : base(id, template)
	{
		this.Components.Add(this.Light = new LightComponent(this, template));
	}

	// Token: 0x04009EFD RID: 40701
	[GAttribute26]
	public readonly LightComponent Light;
}
