using System;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

namespace EFT.HandBook
{
	// Token: 0x02001B52 RID: 6994
	public class HandbookItemPreview : UIElement
	{
		// Token: 0x0600D42B RID: 54315 RVA: 0x00204689 File Offset: 0x00202889
		public void Show(ItemUiContext itemUiContext)
		{
			this.itemUiContext_0 = itemUiContext;
		}

		// Token: 0x0600D42C RID: 54316 RVA: 0x00570A6C File Offset: 0x0056EC6C
		public void ChooseEntity(Item item)
		{
			if (this._itemSpecificationPanel.gameObject.activeSelf)
			{
				this._itemSpecificationPanel.Close();
			}
			this.UI.AddDisposable(new Action(this._itemSpecificationPanel.Close));
			base.ShowGameObject();
			GClass3453 itemContext = new GClass3453(item, EItemViewType.Handbook);
			this.itemUiContext_0.InitSpecificationPanel(this._itemSpecificationPanel, itemContext, new GClass3755(itemContext, this.itemUiContext_0));
		}

		// Token: 0x0600D42D RID: 54317 RVA: 0x00204692 File Offset: 0x00202892
		public void ClearEntity()
		{
			if (this._itemSpecificationPanel != null)
			{
				this._itemSpecificationPanel.Close();
			}
			base.HideGameObject();
		}

		// Token: 0x0400A3CD RID: 41933
		[SerializeField]
		private ItemSpecificationPanel _itemSpecificationPanel;

		// Token: 0x0400A3CE RID: 41934
		private ItemUiContext itemUiContext_0;
	}
}
