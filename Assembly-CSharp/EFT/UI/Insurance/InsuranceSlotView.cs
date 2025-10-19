using System;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;

namespace EFT.UI.Insurance
{
	// Token: 0x020020B2 RID: 8370
	public class InsuranceSlotView : SlotView
	{
		// Token: 0x06010586 RID: 66950 RVA: 0x00229D04 File Offset: 0x00227F04
		public override ItemView CreateItemViewKernel(Item item, IItemOwner itemOwner)
		{
			return InsuranceSlotItemView.Create(item, base.ParentItemContext, this.ItemController, itemOwner ?? this.ItemOwner, this.ItemUiContext, this.Skills, this.InsuranceCompany);
		}
	}
}
