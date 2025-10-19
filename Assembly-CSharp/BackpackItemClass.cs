using System;
using EFT.InventoryLogic;

// Token: 0x02001954 RID: 6484
public class BackpackItemClass : SearchableItemItemClass
{
	// Token: 0x0600C90C RID: 51468 RVA: 0x0055430C File Offset: 0x0055250C
	public BackpackItemClass(string id, BackpackTemplateClass template) : base(id, template)
	{
		if (!string.IsNullOrEmpty(template.GridLayoutName))
		{
			this.Components.Add(new GridLayoutComponent(this, template));
		}
		if (template.speedPenaltyPercent != 0f || template.mousePenalty != 0f || template.weaponErgonomicPenalty != 0f)
		{
			this.Components.Add(new EquipmentPenaltyComponent(this, template, false));
		}
	}
}
