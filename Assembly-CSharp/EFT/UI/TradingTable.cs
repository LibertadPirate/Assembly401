using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001F21 RID: 7969
	public class TradingTable : UIElement
	{
		// Token: 0x0600F57E RID: 62846 RVA: 0x0021D4EF File Offset: 0x0021B6EF
		public void Awake()
		{
			this._clearTableButton.OnClick.AddListener(new UnityAction(this.method_0));
		}

		// Token: 0x0600F57F RID: 62847 RVA: 0x005E8980 File Offset: 0x005E6B80
		public void Show(TraderAssortmentControllerClass assortment, InventoryController inventoryController, ItemUiContext itemUiContext)
		{
			this.traderAssortmentControllerClass = assortment;
			this.UI.BindEvent(this.traderAssortmentControllerClass.TransactionChanged, new Action(this.method_1));
			base.ShowGameObject();
			this._tableGridView.Show(assortment.SellingTableGrid, assortment, inventoryController, itemUiContext);
			this._clearTableButton.Interactable = true;
		}

		// Token: 0x0600F580 RID: 62848 RVA: 0x0021D50D File Offset: 0x0021B70D
		public override void Close()
		{
			this._tableGridView.Close();
			this._clearTableButton.Interactable = false;
			TraderAssortmentControllerClass traderAssortmentControllerClass = this.traderAssortmentControllerClass;
			if (traderAssortmentControllerClass != null)
			{
				traderAssortmentControllerClass.ClearPreparedItems();
			}
			base.Close();
		}

		// Token: 0x0600F582 RID: 62850 RVA: 0x0021D545 File Offset: 0x0021B745
		[CompilerGenerated]
		public void method_0()
		{
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.ButtonBottomBarClick);
			this.traderAssortmentControllerClass.ClearSellItems();
		}

		// Token: 0x0600F583 RID: 62851 RVA: 0x005E89DC File Offset: 0x005E6BDC
		[CompilerGenerated]
		public void method_1()
		{
			bool transactionInProgress = this.traderAssortmentControllerClass.TransactionInProgress;
			this._canvasGroup.interactable = !transactionInProgress;
			this._canvasGroup.alpha = (transactionInProgress ? 0.3f : 1f);
			this._canvasGroup.blocksRaycasts = !transactionInProgress;
		}

		// Token: 0x0400BC62 RID: 48226
		[SerializeField]
		private TradingTableGridView _tableGridView;

		// Token: 0x0400BC63 RID: 48227
		[SerializeField]
		private DefaultUIButton _clearTableButton;

		// Token: 0x0400BC64 RID: 48228
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400BC65 RID: 48229
		private TraderAssortmentControllerClass traderAssortmentControllerClass;
	}
}
