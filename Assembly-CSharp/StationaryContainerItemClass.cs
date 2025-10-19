using System;
using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;

// Token: 0x02001A21 RID: 6689
public class StationaryContainerItemClass : CompoundItem
{
	// Token: 0x17002235 RID: 8757
	// (get) Token: 0x0600CBD8 RID: 52184 RVA: 0x001FE83E File Offset: 0x001FCA3E
	public override bool IsContainer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17002236 RID: 8758
	// (get) Token: 0x0600CBD9 RID: 52185 RVA: 0x001FE841 File Offset: 0x001FCA41
	public override bool CanBePickedUp
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600CBDA RID: 52186 RVA: 0x001FE844 File Offset: 0x001FCA44
	public StationaryContainerItemClass(string id, StationaryContainerTemplateClass template) : base(id, template)
	{
	}

	// Token: 0x17002237 RID: 8759
	// (get) Token: 0x0600CBDB RID: 52187 RVA: 0x001FE84E File Offset: 0x001FCA4E
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			return base.ItemInteractionButtons.Append(EItemInfoButton.Open);
		}
	}
}
