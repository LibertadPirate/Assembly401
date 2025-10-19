using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001F23 RID: 7971
	[UsedImplicitly]
	public class TransferItemsPanel : UIElement
	{
		// Token: 0x1700293B RID: 10555
		// (get) Token: 0x0600F58D RID: 62861 RVA: 0x0021D5FA File Offset: 0x0021B7FA
		public IBindableEvent OnApplyTransfer
		{
			get
			{
				return this.bindableEvent_0;
			}
		}

		// Token: 0x1700293C RID: 10556
		// (get) Token: 0x0600F58E RID: 62862 RVA: 0x0021D602 File Offset: 0x0021B802
		// (set) Token: 0x0600F58F RID: 62863 RVA: 0x0021D60A File Offset: 0x0021B80A
		public ItemContextAbstractClass ItemContextAbstractClass { get; set; }

		// Token: 0x1700293D RID: 10557
		// (get) Token: 0x0600F590 RID: 62864 RVA: 0x0021D613 File Offset: 0x0021B813
		// (set) Token: 0x0600F591 RID: 62865 RVA: 0x0021D61B File Offset: 0x0021B81B
		public ItemUiContext ItemUiContext_0 { get; set; }

		// Token: 0x1700293E RID: 10558
		// (get) Token: 0x0600F592 RID: 62866 RVA: 0x0021D624 File Offset: 0x0021B824
		// (set) Token: 0x0600F593 RID: 62867 RVA: 0x0021D62C File Offset: 0x0021B82C
		public int SumItemsPrice { get; set; }

		// Token: 0x0600F594 RID: 62868 RVA: 0x005E8CFC File Offset: 0x005E6EFC
		public void Awake()
		{
			this._containerName.text = "TransferItemsScreen/BtrContainerName".Localized(null);
			this._transferButton.OnClick.AddListener(new UnityAction(this.method_0));
			this._cancelButton.OnClick.AddListener(new UnityAction(this.method_3));
		}

		// Token: 0x0600F595 RID: 62869 RVA: 0x0021D635 File Offset: 0x0021B835
		public void method_0()
		{
			this._transferButton.Interactable = false;
			this._transferButton.SetDisabledTooltip(string.Empty, false);
			this.bindableEvent_0.Invoke();
		}

		// Token: 0x0600F596 RID: 62870 RVA: 0x005E8D58 File Offset: 0x005E6F58
		public Task<GStruct155> TryToRemoveAllFromCurrentItem(bool force = false)
		{
			TransferItemsPanel.Struct1149 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct155>.Create();
			@struct.transferItemsPanel_0 = this;
			@struct.force = force;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TransferItemsPanel.Struct1149>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F597 RID: 62871 RVA: 0x005E8DA4 File Offset: 0x005E6FA4
		public void Show(StashItemClass item, ItemContextAbstractClass itemContext, InventoryController inventoryController, TransferItemsControllerAbstractClass transferItemsController)
		{
			TransferItemsPanel.Class3126 @class = new TransferItemsPanel.Class3126();
			@class.transferItemsPanel_0 = this;
			this.transferItemsControllerAbstractClass = transferItemsController;
			base.ShowGameObject();
			this.ItemContextAbstractClass = itemContext;
			this.ItemUiContext_0 = ItemUiContext.Instance;
			this.inventoryController_0 = inventoryController;
			this.stashItemClass = item;
			this._itemsToHandover.Show(this.stashItemClass.Grid, this.ItemContextAbstractClass, this.inventoryController_0, this.ItemUiContext_0, null, false);
			this._transferButton.Interactable = true;
			@class.itemOwner = this.inventoryController_0;
			@class.rightController = this.stashItemClass.Owner;
			@class.itemOwner.RefreshItemEvent += new Action<GEventArgs18>(this.method_2);
			@class.itemOwner.AddItemEvent += new Action<GEventArgs2>(this.method_2);
			@class.itemOwner.RemoveItemEvent += new Action<GEventArgs3>(this.method_2);
			@class.rightController.RefreshItemEvent += new Action<GEventArgs18>(this.method_2);
			@class.rightController.AddItemEvent += new Action<GEventArgs2>(this.method_2);
			@class.rightController.RemoveItemEvent += new Action<GEventArgs3>(this.method_2);
			this.method_1();
			this.UI.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x0600F598 RID: 62872 RVA: 0x0021D65F File Offset: 0x0021B85F
		public void Update()
		{
			if (this.bool_0)
			{
				this.method_1();
			}
		}

		// Token: 0x0600F599 RID: 62873 RVA: 0x005E8EE8 File Offset: 0x005E70E8
		public void method_1()
		{
			GClass3120 itemCollection = this.stashItemClass.Grid.ItemCollection;
			this.SumItemsPrice = this.transferItemsControllerAbstractClass.GetGridItemsPrice(this.stashItemClass);
			bool flag;
			string text = (flag = (GClass3373.GetMoneySums(this.inventoryController_0.Inventory.Equipment.ToEnumerable<InventoryEquipment>())[ECurrencyType.RUB] >= this.SumItemsPrice)) ? "yellow" : "red";
			this._totalPrice.SetText(string.Concat(new string[]
			{
				"TransferScreen/PriceMessage".Localized(null),
				" <color=",
				text,
				">",
				this.SumItemsPrice.FormatSeparate(" "),
				GClass3130.GetCurrencyChar(ECurrencyType.RUB),
				"</color>"
			}), true);
			bool flag2 = itemCollection.Any<KeyValuePair<Item, LocationInGrid>>();
			this._cancelButton.Interactable = flag2;
			this._transferButton.Interactable = (flag2 && flag);
			if (!flag)
			{
				this._transferButton.SetDisabledTooltip("TransferScreen/NotEnoughMoney".Localized(null), false);
			}
			if (!flag2)
			{
				this._transferButton.SetDisabledTooltip("TransferScreen/NothingToTransfer".Localized(null), false);
				this._cancelButton.SetDisabledTooltip("TransferScreen/NothingToRemove".Localized(null), false);
			}
			this.bool_0 = false;
		}

		// Token: 0x0600F59A RID: 62874 RVA: 0x0021D66F File Offset: 0x0021B86F
		public void method_2(EventArgs _)
		{
			this.bool_0 = true;
		}

		// Token: 0x0600F59B RID: 62875 RVA: 0x005E902C File Offset: 0x005E722C
		public override void Close()
		{
			base.Close();
			if (this.ItemContextAbstractClass != null)
			{
				this.ItemContextAbstractClass.CloseDependentWindows();
				this.ItemContextAbstractClass.Dispose();
				this.ItemContextAbstractClass = null;
			}
			this._simplePanel.Close();
			this._itemsToHandover.Close();
		}

		// Token: 0x0600F59D RID: 62877 RVA: 0x0021D68B File Offset: 0x0021B88B
		[CompilerGenerated]
		public void method_3()
		{
			this.TryToRemoveAllFromCurrentItem(false).HandleExceptions();
		}

		// Token: 0x0400BC77 RID: 48247
		private const string string_0 = "TransferItemsScreen/BtrContainerName";

		// Token: 0x0400BC78 RID: 48248
		private const string string_1 = "TransferScreen/ErrorMovingNotification";

		// Token: 0x0400BC79 RID: 48249
		private const string string_2 = "TransferScreen/PriceMessage";

		// Token: 0x0400BC7A RID: 48250
		private const string string_3 = "TransferScreen/NotEnoughMoney";

		// Token: 0x0400BC7B RID: 48251
		private const string string_4 = "TransferScreen/NothingToTransfer";

		// Token: 0x0400BC7C RID: 48252
		private const string string_5 = "TransferScreen/NothingToRemove";

		// Token: 0x0400BC7D RID: 48253
		[SerializeField]
		private TextMeshProUGUI _containerName;

		// Token: 0x0400BC7E RID: 48254
		[SerializeField]
		private TextMeshProUGUI _totalPrice;

		// Token: 0x0400BC7F RID: 48255
		[SerializeField]
		private SearchableItemView _simplePanel;

		// Token: 0x0400BC80 RID: 48256
		[SerializeField]
		private GridView _itemsToHandover;

		// Token: 0x0400BC81 RID: 48257
		[SerializeField]
		private DefaultUIButton _transferButton;

		// Token: 0x0400BC82 RID: 48258
		[SerializeField]
		private DefaultUIButton _cancelButton;

		// Token: 0x0400BC83 RID: 48259
		private InventoryController inventoryController_0;

		// Token: 0x0400BC84 RID: 48260
		private StashItemClass stashItemClass;

		// Token: 0x0400BC85 RID: 48261
		private bool bool_0;

		// Token: 0x0400BC86 RID: 48262
		private Task<GStruct155> task_0;

		// Token: 0x0400BC87 RID: 48263
		private TransferItemsControllerAbstractClass transferItemsControllerAbstractClass;

		// Token: 0x0400BC88 RID: 48264
		private readonly BindableEvent bindableEvent_0 = new BindableEvent();

		// Token: 0x0400BC89 RID: 48265
		[CompilerGenerated]
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400BC8A RID: 48266
		[CompilerGenerated]
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400BC8B RID: 48267
		[CompilerGenerated]
		private int int_0;

		// Token: 0x02003630 RID: 13872
		[CompilerGenerated]
		public class Class3126
		{
			// Token: 0x060150AB RID: 86187 RVA: 0x0070850C File Offset: 0x0070670C
			public void method_0()
			{
				this.itemOwner.RefreshItemEvent -= new Action<GEventArgs18>(this.transferItemsPanel_0.method_2);
				this.itemOwner.AddItemEvent -= new Action<GEventArgs2>(this.transferItemsPanel_0.method_2);
				this.itemOwner.RemoveItemEvent -= new Action<GEventArgs3>(this.transferItemsPanel_0.method_2);
				this.rightController.RefreshItemEvent -= new Action<GEventArgs18>(this.transferItemsPanel_0.method_2);
				this.rightController.AddItemEvent -= new Action<GEventArgs2>(this.transferItemsPanel_0.method_2);
				this.rightController.RemoveItemEvent -= new Action<GEventArgs3>(this.transferItemsPanel_0.method_2);
			}

			// Token: 0x04011C73 RID: 72819
			public InventoryController itemOwner;

			// Token: 0x04011C74 RID: 72820
			public TransferItemsPanel transferItemsPanel_0;

			// Token: 0x04011C75 RID: 72821
			public IItemOwner rightController;
		}
	}
}
