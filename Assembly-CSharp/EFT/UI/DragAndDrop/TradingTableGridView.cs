using System;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002013 RID: 8211
	public class TradingTableGridView : GridView
	{
		// Token: 0x0600FECC RID: 65228 RVA: 0x002247A6 File Offset: 0x002229A6
		public void Show(StashGridClass grid, TraderAssortmentControllerClass traderAssortment, InventoryController inventoryController, ItemUiContext itemUiContext)
		{
			this.traderAssortmentControllerClass = traderAssortment;
			base.Show(grid, new GClass3453(grid.ParentItem, EItemViewType.TradingSell), inventoryController, itemUiContext, null, false);
		}

		// Token: 0x0600FECD RID: 65229 RVA: 0x00608CF8 File Offset: 0x00606EF8
		public override Task AcceptItem(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext)
		{
			LocationInGrid location = base.CalculateItemLocation(itemContext);
			itemContext.DragCancelled();
			this.traderAssortmentControllerClass.PrepareToSell(itemContext.Item, location);
			itemContext.CloseDependentWindows();
			return Task.CompletedTask;
		}

		// Token: 0x0600FECE RID: 65230 RVA: 0x00608D30 File Offset: 0x00606F30
		public override bool CanAccept(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, out GStruct153 operation)
		{
			if (itemContext != null && this.traderAssortmentControllerClass.CanPrepareItemToSell(itemContext.Item))
			{
				operation = InteractionsHandlerClass.Move(itemContext.Item, this.Grid.CreateItemAddress(base.CalculateItemLocation(itemContext)), this.traderAssortmentControllerClass.TraderController, true);
				return operation.Succeeded;
			}
			operation = default(GStruct153);
			return false;
		}

		// Token: 0x0600FECF RID: 65231 RVA: 0x002247C7 File Offset: 0x002229C7
		public override Color GetHighlightColor(ItemContextClass itemContext, GStruct153 possibleOperation, ItemContextAbstractClass targetItemContext)
		{
			if (targetItemContext == null && this.traderAssortmentControllerClass.CanPrepareItemToSell(itemContext.Item))
			{
				return GridView.ValidMoveColor;
			}
			return GridView.InvalidOperationColor;
		}

		// Token: 0x0400C3A7 RID: 50087
		private TraderAssortmentControllerClass traderAssortmentControllerClass;
	}
}
