using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI.Ragfair;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001E6B RID: 7787
	public abstract class PaginationWindow : HandoverItemsWindow
	{
		// Token: 0x170028E1 RID: 10465
		// (get) Token: 0x0600F028 RID: 61480 RVA: 0x00219160 File Offset: 0x00217360
		// (set) Token: 0x0600F029 RID: 61481 RVA: 0x00219168 File Offset: 0x00217368
		public virtual bool ItemsUpdateRequired { get; set; }

		// Token: 0x170028E2 RID: 10466
		// (get) Token: 0x0600F02A RID: 61482 RVA: 0x00219171 File Offset: 0x00217371
		public override bool CanStretchVertically
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170028E3 RID: 10467
		// (get) Token: 0x0600F02B RID: 61483 RVA: 0x00219174 File Offset: 0x00217374
		public override bool CanStretchHorizontally
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170028E4 RID: 10468
		// (get) Token: 0x0600F02C RID: 61484 RVA: 0x00219177 File Offset: 0x00217377
		public int Int32_0
		{
			get
			{
				return this._stashUpdate.Grids.Length;
			}
		}

		// Token: 0x0600F02D RID: 61485 RVA: 0x00219186 File Offset: 0x00217386
		public override void Update()
		{
			base.Update();
			if (this.ItemsUpdateRequired)
			{
				this.UpdateItems(this.GetItemsToHandover());
			}
		}

		// Token: 0x0600F02E RID: 61486 RVA: 0x005D2690 File Offset: 0x005D0890
		public new GClass3834 Show(string title, string message, IInventoryProfileInfo profile, TraderControllerClass itemController, ItemContextAbstractClass itemContext, bool canShowCancelButton)
		{
			this.method_3();
			GClass3834 result = base.Show(title, message, profile, itemController, itemContext, canShowCancelButton);
			this.SetItemOwner(itemController);
			this.UI.AddDisposable<CompositeDisposableClass>(this.compositeDisposableClass);
			this.UI.SubscribeEvent(this._paginationPanel.FirstPageButton.onClick, new UnityAction(this.method_13));
			this.UI.SubscribeEvent(this._paginationPanel.LastPageButton.onClick, new UnityAction(this.method_14));
			this.UI.SubscribeEvent(this._paginationPanel.PreviousPageButton.onClick, new UnityAction(this.method_15));
			this.UI.SubscribeEvent(this._paginationPanel.NextPageButton.onClick, new UnityAction(this.method_16));
			return result;
		}

		// Token: 0x0600F02F RID: 61487 RVA: 0x005D2768 File Offset: 0x005D0968
		public void SetItemOwner(IItemOwner owner)
		{
			PaginationWindow.Class2986 @class = new PaginationWindow.Class2986();
			@class.owner = owner;
			@class.paginationWindow_0 = this;
			this.compositeDisposableClass.Dispose();
			@class.owner.AddItemEvent += this.method_10;
			@class.owner.RemoveItemEvent += this.method_11;
			@class.owner.RefreshItemEvent += this.method_12;
			this.compositeDisposableClass.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x0600F030 RID: 61488 RVA: 0x005D27F0 File Offset: 0x005D09F0
		public void method_3()
		{
			if (this.list_1.IsNullOrEmpty<PageButton>())
			{
				this.list_1 = new List<PageButton>();
			}
			else if (this._paginationPanel.PageButtonsCount != this.list_1.Count)
			{
				foreach (PageButton pageButton in this.list_1)
				{
					UnityEngine.Object.Destroy(pageButton.gameObject);
				}
				this.list_1.Clear();
			}
			if (this.list_1.Count == 0)
			{
				for (int i = 0; i < this._paginationPanel.PageButtonsCount; i++)
				{
					this.list_1.Add(UnityEngine.Object.Instantiate<PageButton>(this._paginationPanel.PageButtonTemplate, this._paginationPanel.PageButtonsRoot));
				}
			}
			this.int_4 = 0;
		}

		// Token: 0x0600F031 RID: 61489 RVA: 0x002191A2 File Offset: 0x002173A2
		public override void UpdateItems(IEnumerable<Item> items)
		{
			this.ItemsUpdateRequired = false;
			this.method_9();
			this.method_4(items);
			this.method_5(this.int_4);
		}

		// Token: 0x0600F032 RID: 61490 RVA: 0x005D28D4 File Offset: 0x005D0AD4
		public void method_4(IEnumerable<Item> items)
		{
			foreach (Item item in items)
			{
				GStruct154<GClass3415> gstruct = this._stashUpdate.Grids[this.int_3].AddAnywhere(item, EErrorHandlingType.Ignore);
				bool flag = this._stashUpdate.Grids.All(new Func<StashGridClass, bool>(PaginationWindow.Class2985.class2985_0.method_0));
				if (gstruct.Error is StashGridClass.GClass1544 && flag)
				{
					StashGridClass[] array = new StashGridClass[this._stashUpdate.Grids.Length + 1];
					this._stashUpdate.Grids.CopyTo(array, 0);
					this._stashUpdate.Grids = array;
					this.int_3++;
					this._stashUpdate.Grids[this.int_3] = new GClass3116("hideout", this.GridWidth, this.GridHeight, this.CanStretchVertically, this.CanStretchHorizontally, Array.Empty<ItemFilter>(), this._stashUpdate, false);
					gstruct = this._stashUpdate.Grids[this.int_3].AddAnywhere(item, EErrorHandlingType.Ignore);
				}
				if (gstruct.Failed)
				{
					Debug.LogError(gstruct.Error);
				}
			}
		}

		// Token: 0x0600F033 RID: 61491 RVA: 0x005D2A3C File Offset: 0x005D0C3C
		public void method_5(int page)
		{
			this.int_4 = Mathf.Clamp(page, 0, this.Int32_0 - 1);
			if (this._itemsToHandover.gameObject.activeSelf)
			{
				this._itemsToHandover.Close();
			}
			this._itemsToHandover.Show(this._stashUpdate.Grids[this.int_4], base.ItemContext, this._itemController, base.ItemUiContext, null, false);
			this.method_6();
		}

		// Token: 0x0600F034 RID: 61492 RVA: 0x002191C4 File Offset: 0x002173C4
		public void method_6()
		{
			this.method_7();
			this.method_8();
		}

		// Token: 0x0600F035 RID: 61493 RVA: 0x005D2AB4 File Offset: 0x005D0CB4
		public void method_7()
		{
			int value = (int)Mathf.Floor((float)this.int_4 - ((float)this._paginationPanel.PageButtonsCount - 1f) / 2f);
			int max = Mathf.Clamp(this.Int32_0 - this._paginationPanel.PageButtonsCount, 0, this.Int32_0);
			int num = Mathf.Clamp(value, 0, max);
			foreach (PageButton pageButton in this.list_1)
			{
				if (num > this.Int32_0 - 1)
				{
					pageButton.Close();
				}
				else
				{
					bool pageSelected = num == this.int_4;
					pageButton.Show(pageSelected, num, new Action<int>(this.method_5));
					num++;
				}
			}
		}

		// Token: 0x0600F036 RID: 61494 RVA: 0x005D2B88 File Offset: 0x005D0D88
		public void method_8()
		{
			this._paginationPanel.PreviousPageButton.interactable = (this.int_4 > 0);
			this._paginationPanel.NextPageButton.interactable = (this.int_4 < this.Int32_0 - 1);
			this._paginationPanel.FirstPageButton.interactable = this._paginationPanel.PreviousPageButton.interactable;
			this._paginationPanel.LastPageButton.interactable = this._paginationPanel.NextPageButton.interactable;
		}

		// Token: 0x0600F037 RID: 61495 RVA: 0x005D2C10 File Offset: 0x005D0E10
		public void method_9()
		{
			StashGridClass[] grids = this._stashUpdate.Grids;
			for (int i = 0; i < grids.Length; i++)
			{
				grids[i].RemoveAll();
			}
			this._stashUpdate.Grids = new StashGridClass[1];
			this._stashUpdate.Grids[0] = new GClass3116("hideout", this.GridWidth, this.GridHeight, this.CanStretchVertically, this.CanStretchHorizontally, Array.Empty<ItemFilter>(), this._stashUpdate, false);
			this.int_3 = 0;
		}

		// Token: 0x0600F038 RID: 61496 RVA: 0x002191D2 File Offset: 0x002173D2
		public void method_10(GEventArgs2 args)
		{
			if (args.Status == CommandStatus.Succeed && this.CheckForUpdateItemsRequirement(args.Item, args.To))
			{
				this.ItemsUpdateRequired = true;
			}
		}

		// Token: 0x0600F039 RID: 61497 RVA: 0x002191F8 File Offset: 0x002173F8
		public void method_11(GEventArgs3 args)
		{
			if (args.Status == CommandStatus.Succeed && this.CheckForUpdateItemsRequirement(args.Item, args.From))
			{
				this.ItemsUpdateRequired = true;
			}
		}

		// Token: 0x0600F03A RID: 61498 RVA: 0x0021921E File Offset: 0x0021741E
		public void method_12(GEventArgs18 args)
		{
			if (this.CheckForUpdateItemsRequirement(args.Item, args.Item.CurrentAddress))
			{
				this.ItemsUpdateRequired = true;
			}
		}

		// Token: 0x0600F03B RID: 61499
		public abstract IEnumerable<Item> GetItemsToHandover();

		// Token: 0x0600F03C RID: 61500
		public abstract bool CheckForUpdateItemsRequirement(Item item, ItemAddress itemAddress);

		// Token: 0x0600F03D RID: 61501 RVA: 0x00219240 File Offset: 0x00217440
		public PaginationWindow()
		{
		}

		// Token: 0x0600F03E RID: 61502 RVA: 0x00219253 File Offset: 0x00217453
		[CompilerGenerated]
		public void method_13()
		{
			this.method_5(0);
		}

		// Token: 0x0600F03F RID: 61503 RVA: 0x0021925C File Offset: 0x0021745C
		[CompilerGenerated]
		public void method_14()
		{
			this.method_5(this.Int32_0 - 1);
		}

		// Token: 0x0600F040 RID: 61504 RVA: 0x0021926C File Offset: 0x0021746C
		[CompilerGenerated]
		public void method_15()
		{
			this.method_5(this.int_4 - 1);
		}

		// Token: 0x0600F041 RID: 61505 RVA: 0x0021927C File Offset: 0x0021747C
		[CompilerGenerated]
		public void method_16()
		{
			this.method_5(this.int_4 + 1);
		}

		// Token: 0x0400B702 RID: 46850
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private PaginationPanel _paginationPanel;

		// Token: 0x0400B703 RID: 46851
		private List<PageButton> list_1;

		// Token: 0x0400B704 RID: 46852
		private int int_3;

		// Token: 0x0400B705 RID: 46853
		private int int_4;

		// Token: 0x0400B706 RID: 46854
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x0400B707 RID: 46855
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x0200354C RID: 13644
		[CompilerGenerated]
		[Serializable]
		public class Class2985
		{
			// Token: 0x06014E48 RID: 85576 RVA: 0x0025AE49 File Offset: 0x00259049
			public bool method_0(StashGridClass grid)
			{
				return grid.Items.Any<Item>();
			}

			// Token: 0x0401196E RID: 72046
			public static readonly PaginationWindow.Class2985 class2985_0 = new PaginationWindow.Class2985();

			// Token: 0x0401196F RID: 72047
			public static Func<StashGridClass, bool> func_0;
		}

		// Token: 0x0200354D RID: 13645
		[CompilerGenerated]
		public class Class2986
		{
			// Token: 0x06014E4A RID: 85578 RVA: 0x0070085C File Offset: 0x006FEA5C
			public void method_0()
			{
				this.owner.AddItemEvent -= this.paginationWindow_0.method_10;
				this.owner.RemoveItemEvent -= this.paginationWindow_0.method_11;
				this.owner.RefreshItemEvent -= this.paginationWindow_0.method_12;
			}

			// Token: 0x04011970 RID: 72048
			public IItemOwner owner;

			// Token: 0x04011971 RID: 72049
			public PaginationWindow paginationWindow_0;
		}
	}
}
