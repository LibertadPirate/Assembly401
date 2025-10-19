using System;
using EFT.InventoryLogic;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001981 RID: 6529
public class CultistAmuletItemClass : Item
{
	// Token: 0x0600C968 RID: 51560 RVA: 0x00554E20 File Offset: 0x00553020
	public CultistAmuletItemClass(string id, CultistAmuletTemplateClass template) : base(id, template)
	{
		this.CultistAmuletTemplateClass = template;
		if (this.CultistAmuletTemplateClass.MaxUsages > 0)
		{
			this.Components.Add(this.CultistAmuletComponent = new CultistAmuletComponent(this, this.CultistAmuletTemplateClass));
			return;
		}
		Debug.LogError(string.Format("Zero charges in template : {0}", this.CultistAmuletTemplateClass._id));
	}

	// Token: 0x0600C969 RID: 51561 RVA: 0x001FCF74 File Offset: 0x001FB174
	public bool TryExpendCharge()
	{
		if (this.CultistAmuletComponent.NumberOfUsages > 1)
		{
			this.CultistAmuletComponent.NumberOfUsages--;
			return true;
		}
		return false;
	}

	// Token: 0x04009DA4 RID: 40356
	[JsonProperty("CultistAmulet")]
	[GAttribute26]
	public readonly CultistAmuletComponent CultistAmuletComponent;

	// Token: 0x04009DA5 RID: 40357
	[NonSerialized]
	public CultistAmuletTemplateClass CultistAmuletTemplateClass;
}
