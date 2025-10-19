using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200200E RID: 8206
	[UsedImplicitly]
	public class SearchableItemView : UIElement
	{
		// Token: 0x0600FE70 RID: 65136 RVA: 0x002242B7 File Offset: 0x002224B7
		[UsedImplicitly]
		public void Awake()
		{
			this.bool_0 = (this._viewMagnifier != null);
		}

		// Token: 0x0600FE71 RID: 65137 RVA: 0x00607194 File Offset: 0x00605394
		public void Show(CompoundItem compoundItem, ItemContextAbstractClass itemContext, TraderControllerClass itemController, [CanBeNull] FilterPanel filterPanel, ItemUiContext itemUiContext)
		{
			SearchableItemView.Class3341 @class = new SearchableItemView.Class3341();
			@class.searchableItemView_0 = this;
			this.UI.Dispose();
			base.ShowGameObject();
			this.itemContextAbstractClass = itemContext;
			this.compoundItem_0 = compoundItem;
			this.traderControllerClass = itemController;
			this.filterPanel_0 = filterPanel;
			this.itemUiContext_0 = itemUiContext;
			@class.containedGridsView = ContainedGridsView.CreateGrids(this.compoundItem_0, this._containedGridsTemplate);
			if (@class.containedGridsView == null)
			{
				return;
			}
			this.UI.AddDisposable(new Action(@class.method_0));
			this.containedGridsView_0 = @class.containedGridsView;
			this.containedGridsView_0.transform.SetParent(this._gridsContainer, false);
			SearchableItemItemClass searchableItemItemClass = this.compoundItem_0 as SearchableItemItemClass;
			if (searchableItemItemClass != null)
			{
				this.UI.SubscribeEvent(this._searchableView.OnShowGrids, new Action(this.method_0));
				this._searchableView.Show(searchableItemItemClass, this.traderControllerClass.SearchController as IPlayerSearchController);
				this.UI.AddDisposable<SearchableView>(this._searchableView);
			}
			this.ShowContents();
			if (this._viewMagnifier != null && this.containedGridsView_0.GridViews != null && this.containedGridsView_0.GridViews.Length != 0)
			{
				this._viewMagnifier.InitGridView(this.containedGridsView_0.GridViews[0]);
			}
		}

		// Token: 0x0600FE72 RID: 65138 RVA: 0x002242CB File Offset: 0x002224CB
		public void ShowContents()
		{
			if (this.compoundItem_0 is SearchableItemItemClass)
			{
				this._searchableView.ShowContents();
				return;
			}
			this.method_0();
		}

		// Token: 0x0600FE73 RID: 65139 RVA: 0x006072EC File Offset: 0x006054EC
		public void method_0()
		{
			if (!(this.containedGridsView_0 == null) && !this.containedGridsView_0.gameObject.activeSelf)
			{
				this.containedGridsView_0.Show(this.compoundItem_0, this.itemContextAbstractClass, this.traderControllerClass, this.filterPanel_0, this.itemUiContext_0, this.bool_0);
				return;
			}
		}

		// Token: 0x0600FE74 RID: 65140 RVA: 0x002242EC File Offset: 0x002224EC
		public void HideContents()
		{
			if (this.containedGridsView_0 != null)
			{
				this.containedGridsView_0.Close();
			}
		}

		// Token: 0x0600FE75 RID: 65141 RVA: 0x00224307 File Offset: 0x00222507
		public override void Close()
		{
			base.Close();
			this.compoundItem_0 = null;
			this.traderControllerClass = null;
			this.filterPanel_0 = null;
			this.itemUiContext_0 = null;
			this.itemContextAbstractClass = null;
		}

		// Token: 0x0400C362 RID: 50018
		[SerializeField]
		private SearchableView _searchableView;

		// Token: 0x0400C363 RID: 50019
		[SerializeField]
		private ContainedGridsView _containedGridsTemplate;

		// Token: 0x0400C364 RID: 50020
		[SerializeField]
		private Transform _gridsContainer;

		// Token: 0x0400C365 RID: 50021
		[SerializeField]
		private GridViewMagnifier _viewMagnifier;

		// Token: 0x0400C366 RID: 50022
		private ContainedGridsView containedGridsView_0;

		// Token: 0x0400C367 RID: 50023
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400C368 RID: 50024
		private CompoundItem compoundItem_0;

		// Token: 0x0400C369 RID: 50025
		private TraderControllerClass traderControllerClass;

		// Token: 0x0400C36A RID: 50026
		private FilterPanel filterPanel_0;

		// Token: 0x0400C36B RID: 50027
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400C36C RID: 50028
		private bool bool_0;

		// Token: 0x0200376A RID: 14186
		[CompilerGenerated]
		public class Class3341
		{
			// Token: 0x060154C9 RID: 87241 RVA: 0x0025F986 File Offset: 0x0025DB86
			public void method_0()
			{
				this.containedGridsView.Close();
				UnityEngine.Object.Destroy(this.containedGridsView.gameObject);
				this.searchableItemView_0.containedGridsView_0 = null;
			}

			// Token: 0x0401208E RID: 73870
			public ContainedGridsView containedGridsView;

			// Token: 0x0401208F RID: 73871
			public SearchableItemView searchableItemView_0;
		}
	}
}
