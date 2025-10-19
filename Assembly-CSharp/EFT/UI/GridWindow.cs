using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E32 RID: 7730
	public class GridWindow : Window<GClass3831>, IOnItemRemoved, GInterface179
	{
		// Token: 0x0600ED1A RID: 60698 RVA: 0x005C392C File Offset: 0x005C1B2C
		public GClass3831 Show(CompoundItem compoundItem, ItemContextAbstractClass itemContext, TraderControllerClass itemController, ItemUiContext itemUiContext, GClass1085.EPriorityWindowMode priorityWindowMode)
		{
			base.Show();
			this.compoundItem_0 = compoundItem;
			this.itemContextAbstractClass = itemContext.CreateChild(compoundItem);
			this.UI.AddDisposable<ItemContextAbstractClass>(this.itemContextAbstractClass);
			base.Caption.text = this.compoundItem_0.ShortName.Localized(null);
			this._icon.color = this._iconColorIdle;
			this._headerBackground.color = this._headerBackgroundIdle;
			this.traderControllerClass = itemController;
			this.itemUiContext_0 = itemUiContext;
			this.epriorityWindowMode_0 = priorityWindowMode;
			this.iitemOwner_0 = this.compoundItem_0.Parent.GetOwner();
			this.iitemOwner_0.RegisterView(this);
			this.item_0 = this.compoundItem_0.GetAllParentItemsAndSelf(false).ToArray<Item>();
			this.containedGridsView_0 = ContainedGridsView.CreateGrids(this.compoundItem_0, this._containedGridsTemplate);
			this.containedGridsView_0.transform.SetParent(base.transform, false);
			SearchableItemItemClass searchableItemItemClass = this.compoundItem_0 as SearchableItemItemClass;
			if (searchableItemItemClass != null && this._searchableView != null)
			{
				this.UI.SubscribeEvent(this._searchableView.OnShowGrids, new Action(this.method_5));
				this._searchableView.Show(searchableItemItemClass, this.traderControllerClass.SearchController as IPlayerSearchController);
			}
			this.method_4();
			this.method_6();
			if (this._sortPanel != null)
			{
				InventoryController inventoryController = itemController as InventoryController;
				if (inventoryController != null)
				{
					if (inventoryController.IsAllowedToSort(this.compoundItem_0) && this.compoundItem_0.IsAllowedToSort && itemUiContext.SortAvailable)
					{
						this._sortPanel.gameObject.SetActive(true);
						this._sortPanel.Show(inventoryController, this.compoundItem_0);
					}
					else
					{
						this._sortPanel.gameObject.SetActive(false);
					}
				}
			}
			bool active;
			if (active = (this.epriorityWindowMode_0 == GClass1085.EPriorityWindowMode.Manual && GClass3831.CanSelectGridWindow(this.itemContextAbstractClass)))
			{
				this.UI.SubscribeEvent<bool>(this._priorityWindowToggle.OnToggle, new Action<bool>(this.method_2));
			}
			this._priorityWindowToggle.SetValueSilently(false);
			this._priorityWindowToggle.gameObject.SetActive(active);
			this.itemContextAbstractClass.OnCloseDependentWindow += this.Close;
			base.WindowContext.OnSelectedAsTarget += this.SetSelectedAsTargetVisual;
			this.UI.AddDisposable(new Action(this.method_7));
			if (priorityWindowMode == GClass1085.EPriorityWindowMode.Auto)
			{
				this.method_2(true);
			}
			return base.WindowContext;
		}

		// Token: 0x0600ED1B RID: 60699 RVA: 0x00216C5E File Offset: 0x00214E5E
		public void method_2(bool active)
		{
			this.itemUiContext_0.SetGridWindowSelectedAsTarget(base.WindowContext, this.itemContextAbstractClass, active);
		}

		// Token: 0x0600ED1C RID: 60700 RVA: 0x005C3BB0 File Offset: 0x005C1DB0
		public void SetSelectedAsTargetVisual(bool selected)
		{
			this._priorityWindowToggle.SetValueSilently(selected);
			this._icon.color = (selected ? this._iconColorSelected : this._iconColorIdle);
			this._headerBackground.color = (selected ? this._headerBackgroundSelected : this._headerBackgroundIdle);
		}

		// Token: 0x0600ED1D RID: 60701 RVA: 0x005C3C04 File Offset: 0x005C1E04
		public void method_3()
		{
			base.CorrectPosition(default(MarginsStruct));
		}

		// Token: 0x0600ED1E RID: 60702 RVA: 0x00216C78 File Offset: 0x00214E78
		public void method_4()
		{
			if (this.compoundItem_0 is SearchableItemItemClass)
			{
				this._searchableView.ShowContents();
			}
			else
			{
				this.method_5();
			}
			this.UI.AddDisposable<ContainedGridsView>(this.containedGridsView_0);
		}

		// Token: 0x0600ED1F RID: 60703 RVA: 0x00216CAC File Offset: 0x00214EAC
		public void method_5()
		{
			if (this.containedGridsView_0.gameObject.activeSelf)
			{
				return;
			}
			this.containedGridsView_0.Show(this.compoundItem_0, this.itemContextAbstractClass, this.traderControllerClass, null, this.itemUiContext_0, false);
		}

		// Token: 0x0600ED20 RID: 60704 RVA: 0x005C3C20 File Offset: 0x005C1E20
		public void method_6()
		{
			if (this._tagName == null)
			{
				return;
			}
			TagComponent itemComponent = this.compoundItem_0.GetItemComponent<TagComponent>();
			if (itemComponent != null && !string.IsNullOrEmpty(itemComponent.Name) && this.traderControllerClass is InventoryController)
			{
				StashGridClass[] grids = this.compoundItem_0.Grids;
				bool flag = grids != null && grids.Length != 0 && this.compoundItem_0.CurrentAddress != null && this.compoundItem_0.TotalGridWidth > 2;
				this._tagName.gameObject.SetActive(flag);
				if (flag)
				{
					this._tagName.text = itemComponent.Name;
				}
				return;
			}
			this._tagName.gameObject.SetActive(false);
		}

		// Token: 0x0600ED21 RID: 60705 RVA: 0x00216CE6 File Offset: 0x00214EE6
		public void OnItemRemoved(GEventArgs3 removeItemEventArgs)
		{
			if (removeItemEventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			if (this.item_0.Contains(removeItemEventArgs.Item))
			{
				this.Close();
			}
		}

		// Token: 0x0600ED22 RID: 60706 RVA: 0x005C3CDC File Offset: 0x005C1EDC
		public override void Close()
		{
			base.WindowContext.OnSelectedAsTarget -= this.SetSelectedAsTargetVisual;
			this.iitemOwner_0.UnregisterView(this);
			if (this.compoundItem_0 is SearchableItemItemClass && this._searchableView != null)
			{
				this._searchableView.Close();
			}
			if (this.epriorityWindowMode_0 == GClass1085.EPriorityWindowMode.Manual || this.epriorityWindowMode_0 == GClass1085.EPriorityWindowMode.Auto)
			{
				IBindable<GClass3831> currentPriorityGridWindowContext = this.itemUiContext_0.CurrentPriorityGridWindowContext;
				if (((currentPriorityGridWindowContext != null) ? currentPriorityGridWindowContext.Value : null) == base.WindowContext)
				{
					this.method_2(false);
				}
			}
			base.Close();
			if (this.containedGridsView_0 != null)
			{
				UnityEngine.Object.DestroyImmediate(this.containedGridsView_0.gameObject);
			}
		}

		// Token: 0x0600ED24 RID: 60708 RVA: 0x00216D3F File Offset: 0x00214F3F
		[CompilerGenerated]
		public void method_7()
		{
			this.itemContextAbstractClass.OnCloseDependentWindow -= this.Close;
		}

		// Token: 0x0400B40B RID: 46091
		[SerializeField]
		private SearchableView _searchableView;

		// Token: 0x0400B40C RID: 46092
		[SerializeField]
		private ContainedGridsView _containedGridsTemplate;

		// Token: 0x0400B40D RID: 46093
		[SerializeField]
		private Image _icon;

		// Token: 0x0400B40E RID: 46094
		[SerializeField]
		private Color _iconColorIdle = Color.white;

		// Token: 0x0400B40F RID: 46095
		[SerializeField]
		private Color _iconColorSelected = Color.yellow;

		// Token: 0x0400B410 RID: 46096
		[SerializeField]
		private Image _headerBackground;

		// Token: 0x0400B411 RID: 46097
		[SerializeField]
		private Color _headerBackgroundIdle = Color.white;

		// Token: 0x0400B412 RID: 46098
		[SerializeField]
		private Color _headerBackgroundSelected = Color.grey;

		// Token: 0x0400B413 RID: 46099
		[SerializeField]
		private ToggleButton _priorityWindowToggle;

		// Token: 0x0400B414 RID: 46100
		[SerializeField]
		private TextMeshProUGUI _tagName;

		// Token: 0x0400B415 RID: 46101
		[SerializeField]
		private GridSortPanel _sortPanel;

		// Token: 0x0400B416 RID: 46102
		private ContainedGridsView containedGridsView_0;

		// Token: 0x0400B417 RID: 46103
		private TraderControllerClass traderControllerClass;

		// Token: 0x0400B418 RID: 46104
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400B419 RID: 46105
		private CompoundItem compoundItem_0;

		// Token: 0x0400B41A RID: 46106
		private IItemOwner iitemOwner_0;

		// Token: 0x0400B41B RID: 46107
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400B41C RID: 46108
		private Item[] item_0;

		// Token: 0x0400B41D RID: 46109
		private GClass1085.EPriorityWindowMode epriorityWindowMode_0;
	}
}
