using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200203B RID: 8251
	[UsedImplicitly]
	public class SearchableView : UIElement
	{
		// Token: 0x17002A90 RID: 10896
		// (get) Token: 0x060100B5 RID: 65717 RVA: 0x0022606C File Offset: 0x0022426C
		public IBindableEvent OnShowGrids
		{
			get
			{
				return this.bindableEvent_0;
			}
		}

		// Token: 0x060100B6 RID: 65718 RVA: 0x00226074 File Offset: 0x00224274
		[UsedImplicitly]
		public void Start()
		{
			this._unsearchedPanel.onClick.AddListener(new UnityAction(this.method_3));
		}

		// Token: 0x060100B7 RID: 65719 RVA: 0x0060FD44 File Offset: 0x0060DF44
		public void Show(SearchableItemItemClass item, [CanBeNull] IPlayerSearchController searchController)
		{
			this.searchableItemItemClass = item;
			this.iplayerSearchController_0 = searchController;
			IPlayerSearchController playerSearchController = this.iplayerSearchController_0;
			if (playerSearchController != null && playerSearchController.CanSearch)
			{
				SearchableView.Class3362 @class = new SearchableView.Class3362();
				@class.searchableView_0 = this;
				@class.owner = item.Owner;
				@class.owner.AddItemEvent += new Action<GEventArgs2>(this.method_0);
				@class.owner.RemoveItemEvent += new Action<GEventArgs3>(this.method_0);
				this.UI.AddDisposable(new Action(@class.method_0));
				this.UI.SubscribeEvent(this.iplayerSearchController_0.SearchOperations.ItemsChanged, new Action(this.method_2));
				this.iplayerSearchController_0.OnItemSearched += this.method_1;
				this.UI.AddDisposable(new Action(this.method_4));
				this._searchButton.Show();
				this.UI.SubscribeEvent<bool>(this._searchButton.OnSearchStatusChanged, new Action<bool>(this.method_5));
				this.method_2();
			}
			else
			{
				this._searchButton.gameObject.SetActive(false);
				this._unsearchedPanel.gameObject.SetActive(false);
				if (this._searchTimer != null)
				{
					this._searchTimer.gameObject.SetActive(false);
				}
			}
			base.ShowGameObject();
		}

		// Token: 0x060100B8 RID: 65720 RVA: 0x00226092 File Offset: 0x00224292
		public void method_0(GEventArgs1 args)
		{
			if (args.Status != CommandStatus.Succeed)
			{
				return;
			}
			ItemAddress location = args.Location;
			if (((location != null) ? location.Container.ParentItem : null) != this.searchableItemItemClass)
			{
				return;
			}
			this.method_2();
		}

		// Token: 0x060100B9 RID: 65721 RVA: 0x002260C4 File Offset: 0x002242C4
		public void method_1(SearchableItemItemClass item)
		{
			if (item != this.searchableItemItemClass)
			{
				return;
			}
			this.method_2();
		}

		// Token: 0x060100BA RID: 65722 RVA: 0x0060FEA8 File Offset: 0x0060E0A8
		public void method_2()
		{
			IPlayerSearchController playerSearchController = this.iplayerSearchController_0;
			bool flag = playerSearchController == null || playerSearchController.IsSearched(this.searchableItemItemClass);
			IPlayerSearchController playerSearchController2 = this.iplayerSearchController_0;
			SearchContentOperation searchContentOperation = (playerSearchController2 != null) ? playerSearchController2.SearchOperations.FirstOrDefault(new Func<SearchContentOperation, bool>(this.method_6)) : null;
			bool flag2 = searchContentOperation != null && searchContentOperation.Item == this.searchableItemItemClass;
			IPlayerSearchController playerSearchController3 = this.iplayerSearchController_0;
			bool flag3 = playerSearchController3 != null && playerSearchController3.CanStartNewSearchOperation();
			IPlayerSearchController playerSearchController4 = this.iplayerSearchController_0;
			bool flag4 = playerSearchController4 != null && playerSearchController4.ContainsUnknownItems(this.searchableItemItemClass);
			this._searchButton.SetEnabled(flag2 || flag3);
			this._searchButton.gameObject.SetActive(!flag || flag2 || flag4);
			this._searchButton.SetSearchStatus(flag2, true);
			this._unsearchedPanel.enabled = (!flag2 && flag3);
			this._unsearchedPanel.interactable = (!flag2 && flag3);
			this._unsearchedPanel.gameObject.SetActive(!flag);
			if (flag)
			{
				BindableEvent bindableEvent = this.bindableEvent_0;
				if (bindableEvent != null)
				{
					bindableEvent.Invoke();
				}
			}
			if (this._searchTimer != null)
			{
				if (flag2)
				{
					this._searchTimer.Show(searchContentOperation.StartTime);
				}
				else
				{
					this._searchTimer.Hide();
				}
			}
			this._unsearchedButtonLoader.SetActive(flag2 && !flag);
		}

		// Token: 0x060100BB RID: 65723 RVA: 0x002260D6 File Offset: 0x002242D6
		public void ShowContents()
		{
			IPlayerSearchController playerSearchController = this.iplayerSearchController_0;
			if (playerSearchController == null || playerSearchController.IsSearched(this.searchableItemItemClass))
			{
				BindableEvent bindableEvent = this.bindableEvent_0;
				if (bindableEvent == null)
				{
					return;
				}
				bindableEvent.Invoke();
			}
		}

		// Token: 0x060100BC RID: 65724 RVA: 0x0060FFF8 File Offset: 0x0060E1F8
		public override void Close()
		{
			base.Close();
			this._unsearchedPanel.gameObject.SetActive(false);
			this._searchButton.Close();
			if (this._searchTimer != null)
			{
				this._searchTimer.gameObject.SetActive(false);
			}
			IPlayerSearchController playerSearchController = this.iplayerSearchController_0;
			if (playerSearchController != null)
			{
				playerSearchController.StopSearching(this.searchableItemItemClass.Id);
			}
			this.iplayerSearchController_0 = null;
			this.searchableItemItemClass = null;
		}

		// Token: 0x060100BE RID: 65726 RVA: 0x00226115 File Offset: 0x00224315
		[CompilerGenerated]
		public void method_3()
		{
			this.iplayerSearchController_0.SearchContents(this.searchableItemItemClass);
		}

		// Token: 0x060100BF RID: 65727 RVA: 0x00226128 File Offset: 0x00224328
		[CompilerGenerated]
		public void method_4()
		{
			this.iplayerSearchController_0.OnItemSearched -= this.method_1;
		}

		// Token: 0x060100C0 RID: 65728 RVA: 0x00226141 File Offset: 0x00224341
		[CompilerGenerated]
		public void method_5(bool search)
		{
			if (search)
			{
				this.iplayerSearchController_0.SearchContents(this.searchableItemItemClass);
				return;
			}
			this.iplayerSearchController_0.StopSearching(this.searchableItemItemClass.Id);
		}

		// Token: 0x060100C1 RID: 65729 RVA: 0x00226173 File Offset: 0x00224373
		[CompilerGenerated]
		public bool method_6(SearchContentOperation x)
		{
			return x.Item == this.searchableItemItemClass;
		}

		// Token: 0x0400C490 RID: 50320
		[SerializeField]
		private SearchButton _searchButton;

		// Token: 0x0400C491 RID: 50321
		[SerializeField]
		private TimerText _searchTimer;

		// Token: 0x0400C492 RID: 50322
		[SerializeField]
		private Button _unsearchedPanel;

		// Token: 0x0400C493 RID: 50323
		[SerializeField]
		private GameObject _unsearchedButtonLoader;

		// Token: 0x0400C494 RID: 50324
		[CanBeNull]
		private IPlayerSearchController iplayerSearchController_0;

		// Token: 0x0400C495 RID: 50325
		private SearchableItemItemClass searchableItemItemClass;

		// Token: 0x0400C496 RID: 50326
		private readonly BindableEvent bindableEvent_0 = new BindableEvent();

		// Token: 0x02003787 RID: 14215
		[CompilerGenerated]
		public class Class3362
		{
			// Token: 0x06015527 RID: 87335 RVA: 0x0025FE9D File Offset: 0x0025E09D
			public void method_0()
			{
				this.owner.AddItemEvent -= new Action<GEventArgs2>(this.searchableView_0.method_0);
				this.owner.RemoveItemEvent -= new Action<GEventArgs3>(this.searchableView_0.method_0);
			}

			// Token: 0x040120EA RID: 73962
			public IItemOwner owner;

			// Token: 0x040120EB RID: 73963
			public SearchableView searchableView_0;
		}
	}
}
