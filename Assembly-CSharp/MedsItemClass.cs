using System;
using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x020019CD RID: 6605
public class MedsItemClass : Item
{
	// Token: 0x0600CAD7 RID: 51927 RVA: 0x00559378 File Offset: 0x00557578
	public MedsItemClass(string id, MedsTemplateClass template) : base(id, template)
	{
		if (template.MaxHpResource > 0)
		{
			this.Components.Add(this.MedKitComponent = new MedKitComponent(this, template));
		}
		this.Components.Add(this.HealthEffectsComponent = new HealthEffectsComponent(this, template));
	}

	// Token: 0x0600CAD8 RID: 51928 RVA: 0x001FDE98 File Offset: 0x001FC098
	public override bool Compare(Item item)
	{
		return base.Compare(item) && item is MedsItemClass;
	}

	// Token: 0x170021C2 RID: 8642
	// (get) Token: 0x0600CAD9 RID: 51929 RVA: 0x001FDEB0 File Offset: 0x001FC0B0
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			return base.ItemInteractionButtons.Append(EItemInfoButton.Use);
		}
	}

	// Token: 0x04009E87 RID: 40583
	[JsonProperty("HealthEffects")]
	[GAttribute26]
	public readonly HealthEffectsComponent HealthEffectsComponent;

	// Token: 0x04009E88 RID: 40584
	[JsonProperty("MedKit")]
	[GAttribute26]
	public readonly MedKitComponent MedKitComponent;
}
