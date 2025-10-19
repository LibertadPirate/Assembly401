using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E00 RID: 7680
	public abstract class HandoverItemsWindow : BaseMessageWindow
	{
		// Token: 0x17002838 RID: 10296
		// (get) Token: 0x0600EB6F RID: 60271 RVA: 0x00215566 File Offset: 0x00213766
		// (set) Token: 0x0600EB70 RID: 60272 RVA: 0x0021556E File Offset: 0x0021376E
		public ItemContextAbstractClass ItemContext { get; set; }

		// Token: 0x17002839 RID: 10297
		// (get) Token: 0x0600EB71 RID: 60273 RVA: 0x00215577 File Offset: 0x00213777
		// (set) Token: 0x0600EB72 RID: 60274 RVA: 0x0021557F File Offset: 0x0021377F
		public ItemUiContext ItemUiContext { get; set; }

		// Token: 0x1700283A RID: 10298
		// (get) Token: 0x0600EB73 RID: 60275 RVA: 0x00215588 File Offset: 0x00213788
		public Item[] ItemsToHandover
		{
			get
			{
				return this.ItemsList.ToArray();
			}
		}

		// Token: 0x1700283B RID: 10299
		// (get) Token: 0x0600EB74 RID: 60276 RVA: 0x00215595 File Offset: 0x00213795
		public GridView GridView
		{
			get
			{
				return this._itemsToHandover;
			}
		}

		// Token: 0x1700283C RID: 10300
		// (get) Token: 0x0600EB75 RID: 60277 RVA: 0x0021559D File Offset: 0x0021379D
		public virtual int GridWidth
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x1700283D RID: 10301
		// (get) Token: 0x0600EB76 RID: 60278 RVA: 0x002155A1 File Offset: 0x002137A1
		public virtual int GridHeight
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x1700283E RID: 10302
		// (get) Token: 0x0600EB77 RID: 60279 RVA: 0x002155A5 File Offset: 0x002137A5
		public virtual bool CanStretchVertically
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700283F RID: 10303
		// (get) Token: 0x0600EB78 RID: 60280 RVA: 0x002155A8 File Offset: 0x002137A8
		public virtual bool CanStretchHorizontally
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600EB79 RID: 60281 RVA: 0x005BE6D8 File Offset: 0x005BC8D8
		public override void Awake()
		{
			base.Awake();
			this._stashUpdate = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(null);
		}

		// Token: 0x0600EB7A RID: 60282 RVA: 0x005BE704 File Offset: 0x005BC904
		public GClass3834 Show(string title, string message, IInventoryProfileInfo profile, TraderControllerClass itemController, ItemContextAbstractClass itemContext, bool canShowCloseButton)
		{
			base.Show(title, message, canShowCloseButton, 0f);
			this.ItemContext = itemContext;
			this.ItemContext.OnCloseDependentWindow += this.Close;
			this.ItemUiContext = ItemUiContext.Instance;
			this._itemController = itemController;
			new TraderControllerClass(this._stashUpdate, profile.ProfileId, profile.Nickname, true, EOwnerType.Mail);
			this.UI.AddDisposable(new Action(this.Clear));
			return base.WindowContext;
		}

		// Token: 0x0600EB7B RID: 60283 RVA: 0x005BE78C File Offset: 0x005BC98C
		public virtual void UpdateItems(IEnumerable<Item> items)
		{
			if (this._itemsToHandover.gameObject.activeSelf)
			{
				this._itemsToHandover.Close();
			}
			StashGridClass stashGridClass = this._stashUpdate.Grids[0];
			if (stashGridClass != null)
			{
				stashGridClass.RemoveAll();
			}
			this._stashUpdate.Grids[0] = new GClass3116("hideout", this.GridWidth, this.GridHeight, this.CanStretchVertically, this.CanStretchHorizontally, Array.Empty<ItemFilter>(), this._stashUpdate, false);
			foreach (Item item in items)
			{
				this._stashUpdate.Grid.AddAnywhere(item, EErrorHandlingType.Log);
			}
			this._itemsToHandover.Show(this._stashUpdate.Grid, this.ItemContext, this._itemController, this.ItemUiContext, null, false);
		}

		// Token: 0x0600EB7C RID: 60284 RVA: 0x005BE87C File Offset: 0x005BCA7C
		public virtual void Clear()
		{
			if (this.ItemContext != null)
			{
				this.ItemContext.OnCloseDependentWindow -= this.Close;
				this.ItemContext.CloseDependentWindows();
				this.ItemContext.Dispose();
				this.ItemContext = null;
			}
			this._itemsToHandover.Close();
			StashItemClass stashUpdate = this._stashUpdate;
			if (stashUpdate == null)
			{
				return;
			}
			StashGridClass grid = stashUpdate.Grid;
			if (grid == null)
			{
				return;
			}
			grid.RemoveAll();
		}

		// Token: 0x0600EB7D RID: 60285 RVA: 0x002155AB File Offset: 0x002137AB
		public HandoverItemsWindow()
		{
		}

		// Token: 0x0400B33A RID: 45882
		[SerializeField]
		protected GridView _itemsToHandover;

		// Token: 0x0400B33B RID: 45883
		protected StashItemClass _stashUpdate;

		// Token: 0x0400B33C RID: 45884
		protected TraderControllerClass _itemController;

		// Token: 0x0400B33D RID: 45885
		[CompilerGenerated]
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400B33E RID: 45886
		[CompilerGenerated]
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400B33F RID: 45887
		protected readonly List<Item> ItemsList = new List<Item>();
	}
}
