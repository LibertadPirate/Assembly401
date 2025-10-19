using System;
using System.Runtime.CompilerServices;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using UnityEngine;

namespace UI.Hideout
{
	// Token: 0x020009D4 RID: 2516
	public abstract class AbstractHideoutAreaTransferItemsScreen<TController, TScreen> : BaseHideoutAreaTransferItemsScreen<TController, TScreen> where TController : BaseHideoutAreaTransferItemsScreen<TController, TScreen>.GClass3901 where TScreen : BaseHideoutAreaTransferItemsScreen<TController, TScreen>
	{
		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x06005254 RID: 21076 RVA: 0x001AEE66 File Offset: 0x001AD066
		public override bool SetAsLastSiblingTabGroup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06005255 RID: 21077 RVA: 0x003D427C File Offset: 0x003D247C
		public void Show(AreaData areaData, InventoryController controller, bool canAddToFavorites, ISession session)
		{
			this._backEndSession = session;
			this._mainAreaData = areaData;
			this._inventoryController = controller;
			this._playerStash = this._inventoryController.Inventory.Stash;
			this._itemUiContext = ItemUiContext.Instance;
			this.bool_1 = canAddToFavorites;
			this._inventoryItemContext = new GClass3459(this._playerStash, GClass3459.EItemType.Inventory, this._inventoryController.Inventory.FavoriteItemsStorage, this.bool_1);
			base.Show(this._inventoryController.Inventory.HideoutAreaStashes[this._mainAreaData.Template.Type], 0);
		}

		// Token: 0x06005256 RID: 21078 RVA: 0x003D431C File Offset: 0x003D251C
		public override void UpdateTabGroup(int selectedTabIndex)
		{
			GClass3808 tabGroup = this._tabGroup;
			if (tabGroup != null)
			{
				tabGroup.Close();
			}
			if (this._linkedAreaDatas.Count <= 1)
			{
				Tab[] tabs = this._tabs;
				for (int i = 0; i < tabs.Length; i++)
				{
					tabs[i].gameObject.SetActive(false);
				}
				return;
			}
			Tab selectedTab = null;
			for (int j = 0; j < this._linkedAreaDatas.Count; j++)
			{
				Tab tab = this._tabs[j];
				TemplatedGridsView templatedGridsView = this._containedGridsView as TemplatedGridsView;
				if (templatedGridsView != null)
				{
					tab.transform.SetParent(templatedGridsView.SwitchZoneTabsPosition);
				}
				tab.Init(new BaseHideoutAreaTransferItemsScreen<TController, TScreen>.TransferScreenSwitcherTabController(this._linkedAreaDatas[j], this._inventoryController.Inventory.HideoutAreaStashes[this._linkedAreaDatas[j].Template.Type], this));
				tab.gameObject.SetActive(true);
				if (this._linkedAreaDatas[j] == this._selectedAreaData)
				{
					selectedTab = tab;
				}
			}
			base.CreateTabGroupAndShow(selectedTab);
		}

		// Token: 0x06005257 RID: 21079 RVA: 0x003D4428 File Offset: 0x003D2628
		public override void UpdateAreaStashView(AreaData areaData, CompoundItem stash)
		{
			AbstractHideoutAreaTransferItemsScreen<TController, TScreen>.Class725 @class = new AbstractHideoutAreaTransferItemsScreen<TController, TScreen>.Class725();
			@class.abstractHideoutAreaTransferItemsScreen_0 = this;
			this.method_9();
			this._areaStash = stash;
			this._selectedAreaData = areaData;
			this._containedGridsView = ContainedGridsView.CreateGrids(this._areaStash, null);
			this._containedGridsView.transform.SetParent(this._parent, false);
			this._containedGridsView.RectTransform().anchoredPosition = Vector2.zero;
			this._containedGridsView.Show(this._areaStash, new GClass3459(this._areaStash, GClass3459.EItemType.AreaStash, this._inventoryController.Inventory.FavoriteItemsStorage, this.bool_1), this._inventoryController, null, this._itemUiContext, false);
			ContainedGridsView containedGridsView = this._containedGridsView;
			@class.templatedGridsView = (containedGridsView as TemplatedGridsView);
			if (@class.templatedGridsView != null)
			{
				@class.templatedGridsView.OnItemFilter += this.method_7;
				@class.templatedGridsView.OnAllItemFilter += this.method_8;
				this.UI.AddDisposable(new Action(@class.method_0));
			}
			this._itemUiContext.Configure(this._inventoryController, this._backEndSession.Profile, this._backEndSession, this._backEndSession.InsuranceCompany, null, null, new CompoundItem[]
			{
				this._playerStash
			}, EItemUiContextType.TransferItemsScreen, ECursorResult.ShowCursor, this._areaStash, this._inventoryController.Inventory.Equipment, null);
			this.UpdateTabGroup(0);
		}

		// Token: 0x06005258 RID: 21080 RVA: 0x003D4594 File Offset: 0x003D2794
		public void method_7(EFT.InventoryLogic.IContainer container, string localizationKey)
		{
			if (!this._handoverItemsWindow.isActiveAndEnabled || this._handoverItemsWindow.Container != container)
			{
				GClass3829 gclass = this.gclass3829_0;
				if (gclass != null)
				{
					gclass.Close();
				}
				this.gclass3829_0 = this._handoverItemsWindow.Show(container, this._inventoryController, localizationKey);
				return;
			}
			GClass3829 gclass2 = this.gclass3829_0;
			if (gclass2 == null)
			{
				return;
			}
			gclass2.Close();
		}

		// Token: 0x06005259 RID: 21081 RVA: 0x001AEE69 File Offset: 0x001AD069
		public void method_8(string localizationKey)
		{
			this.gclass3129_0 = (this.gclass3129_0 ?? new GClass3129(this._areaStash, this._areaStash.Containers, "virtual container"));
			this.method_7(this.gclass3129_0, localizationKey);
		}

		// Token: 0x0600525A RID: 21082 RVA: 0x003D45F8 File Offset: 0x003D27F8
		public void method_9()
		{
			if (this._containedGridsView == null)
			{
				return;
			}
			Tab[] tabs = this._tabs;
			for (int i = 0; i < tabs.Length; i++)
			{
				tabs[i].transform.SetParent(this._tabsRoot);
			}
			this._containedGridsView.Dispose();
			UnityEngine.Object.Destroy(this._containedGridsView.gameObject);
		}

		// Token: 0x0600525B RID: 21083 RVA: 0x003D4658 File Offset: 0x003D2858
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command != ECommand.Escape)
			{
				return InputNode.GetDefaultBlockResult(command);
			}
			if (this._handoverItemsWindow != null && this._handoverItemsWindow.isActiveAndEnabled)
			{
				this.gclass3829_0.Close();
				return InputNode.ETranslateResult.Block;
			}
			this.ScreenController.CloseScreen();
			return InputNode.ETranslateResult.Block;
		}

		// Token: 0x0600525C RID: 21084 RVA: 0x003D46AC File Offset: 0x003D28AC
		public override void Close()
		{
			this.ScreenController.Session.SetFavoriteItems(this._inventoryController.Inventory.FavoriteItemsStorage, null);
			this.ScreenController.Session.FlushOperationQueue();
			GClass3829 gclass = this.gclass3829_0;
			if (gclass != null)
			{
				gclass.Close();
			}
			this.method_9();
			this.gclass3129_0 = null;
			base.Close();
		}

		// Token: 0x0600525D RID: 21085 RVA: 0x001AEEA3 File Offset: 0x001AD0A3
		public AbstractHideoutAreaTransferItemsScreen()
		{
		}

		// Token: 0x040048CA RID: 18634
		[SerializeField]
		protected Transform _parent;

		// Token: 0x040048CB RID: 18635
		[SerializeField]
		private HandoverHideoutAreaStashItemsWindow _handoverItemsWindow;

		// Token: 0x040048CC RID: 18636
		protected ContainedGridsView _containedGridsView;

		// Token: 0x040048CD RID: 18637
		private GClass3829 gclass3829_0;

		// Token: 0x040048CE RID: 18638
		private bool bool_1;

		// Token: 0x040048CF RID: 18639
		private GClass3129 gclass3129_0;

		// Token: 0x02002622 RID: 9762
		[CompilerGenerated]
		public class Class725
		{
			// Token: 0x060118BF RID: 71871 RVA: 0x006679C4 File Offset: 0x00665BC4
			public void method_0()
			{
				if (this.templatedGridsView != null)
				{
					this.templatedGridsView.OnItemFilter -= this.abstractHideoutAreaTransferItemsScreen_0.method_7;
					this.templatedGridsView.OnAllItemFilter -= this.abstractHideoutAreaTransferItemsScreen_0.method_8;
				}
			}

			// Token: 0x0400DF83 RID: 57219
			public TemplatedGridsView templatedGridsView;

			// Token: 0x0400DF84 RID: 57220
			public AbstractHideoutAreaTransferItemsScreen<T, U> abstractHideoutAreaTransferItemsScreen_0;
		}
	}
}
