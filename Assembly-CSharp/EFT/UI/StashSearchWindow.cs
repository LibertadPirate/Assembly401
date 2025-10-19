using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using Sirenix.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F6F RID: 8047
	[UsedImplicitly]
	public class StashSearchWindow : PaginationWindow
	{
		// Token: 0x17002989 RID: 10633
		// (get) Token: 0x0600F81A RID: 63514 RVA: 0x0021F60F File Offset: 0x0021D80F
		public override bool DragEnabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700298A RID: 10634
		// (get) Token: 0x0600F81B RID: 63515 RVA: 0x0021F612 File Offset: 0x0021D812
		public override bool ShowInCenter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700298B RID: 10635
		// (get) Token: 0x0600F81C RID: 63516 RVA: 0x0021F615 File Offset: 0x0021D815
		public override int GridWidth
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x1700298C RID: 10636
		// (get) Token: 0x0600F81D RID: 63517 RVA: 0x0021F619 File Offset: 0x0021D819
		public override int GridHeight
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x1700298D RID: 10637
		// (get) Token: 0x0600F81E RID: 63518 RVA: 0x0021F61D File Offset: 0x0021D81D
		// (set) Token: 0x0600F81F RID: 63519 RVA: 0x0021F625 File Offset: 0x0021D825
		public override bool ItemsUpdateRequired
		{
			get
			{
				return base.ItemsUpdateRequired;
			}
			set
			{
				if (base.ItemsUpdateRequired == value)
				{
					return;
				}
				base.ItemsUpdateRequired = value;
				if (value)
				{
					this.bool_7 = true;
				}
			}
		}

		// Token: 0x0600F820 RID: 63520 RVA: 0x005EF5D0 File Offset: 0x005ED7D0
		public GClass3834 Show(CompoundItem container, InventoryEquipment equipment, IInventoryProfileInfo profile, TraderControllerClass itemController, ItemContextAbstractClass itemContext)
		{
			this.UI.Dispose();
			this.compoundItem_0 = container;
			this.compoundItem_1 = equipment;
			this._filterPanel.RememberChoice = false;
			this._filterPanel.ClearChoice();
			this._filterPanel.Show();
			this._filterPanel.RememberChoice = true;
			this._nestedSearchToggle.Show(this.bool_3 ? ToggleEFT.EToggleState.On : ToggleEFT.EToggleState.Off);
			this._searchInLockedToggle.Show(this.bool_4 ? ToggleEFT.EToggleState.Off : ToggleEFT.EToggleState.On);
			this._searchComponentsToggle.Show(this.bool_5 ? ToggleEFT.EToggleState.On : ToggleEFT.EToggleState.Off);
			this._searchForSpawnedInSessionToggle.Show(this.bool_6 ? ToggleEFT.EToggleState.On : ToggleEFT.EToggleState.Off);
			this._searchStashToggle.Show(ToggleEFT.EToggleState.On);
			this.method_19(this.compoundItem_0);
			this.method_20(this.bool_3);
			this.method_22(!this.bool_4);
			this.method_23(this.bool_5);
			this.method_24(this.bool_6);
			this.method_21(this.bool_2);
			this._searchField.text = string.Empty;
			this.method_25(this._searchField.text);
			GClass3834 result = base.Show(null, null, profile, itemController, itemContext, true);
			base.SetItemOwner(this.compoundItem_2.Owner);
			if (this.compoundItem_1 != null)
			{
				this.UI.SubscribeEvent<bool>(this._searchEquipmentToggle.OnStateChange, new Action<bool>(this.method_17));
				this.UI.SubscribeEvent<bool>(this._searchStashToggle.OnStateChange, new Action<bool>(this.method_18));
				this._searchEquipmentToggle.Show(ToggleEFT.EToggleState.Off);
			}
			else
			{
				this._searchEquipmentToggle.Show(ToggleEFT.EToggleState.Disabled);
			}
			this._filterPanel.CurrentFilterChanged += this.method_26;
			this.UI.AddDisposable(new Action(this.method_31));
			this.UI.AddDisposable<FilterPanel>(this._filterPanel);
			this.UI.AddDisposable(new Action(this.method_32));
			this.UI.SubscribeEvent<bool>(this._nestedSearchToggle.OnStateChange, new Action<bool>(this.method_20));
			this.UI.SubscribeEvent<bool>(this._searchInLockedToggle.OnStateChange, new Action<bool>(this.method_22));
			this.UI.SubscribeEvent<bool>(this._searchComponentsToggle.OnStateChange, new Action<bool>(this.method_23));
			this.UI.SubscribeEvent<bool>(this._searchForSpawnedInSessionToggle.OnStateChange, new Action<bool>(this.method_24));
			this.UI.SubscribeEvent<string>(this._searchField.onValueChanged, new UnityAction<string>(this.method_25));
			LayoutElement orAddComponent = base.GridView.gameObject.GetOrAddComponent<LayoutElement>();
			XYCellSizeStruct cellPixelSize = ItemViewFactory.GetCellPixelSize(new XYCellSizeStruct(this.GridWidth, this.GridHeight));
			orAddComponent.preferredWidth = (float)cellPixelSize.X;
			orAddComponent.preferredHeight = (float)cellPixelSize.Y;
			this.UpdateItems(this.GetItemsToHandover());
			return result;
		}

		// Token: 0x0600F821 RID: 63521 RVA: 0x005EF8CC File Offset: 0x005EDACC
		public override void Update()
		{
			base.Update();
			if (!this.bool_7)
			{
				return;
			}
			this.bool_7 = false;
			this._filterPanel.ClearItems();
			this._filterPanel.Show();
			foreach (Item item in this.method_28(false))
			{
				this._filterPanel.RegisterItem(item);
			}
		}

		// Token: 0x0600F822 RID: 63522 RVA: 0x0021F642 File Offset: 0x0021D842
		public void method_17(bool active)
		{
			if (active)
			{
				this.method_19(this.compoundItem_1);
			}
		}

		// Token: 0x0600F823 RID: 63523 RVA: 0x0021F653 File Offset: 0x0021D853
		public void method_18(bool active)
		{
			if (active)
			{
				this.method_19(this.compoundItem_0);
			}
		}

		// Token: 0x0600F824 RID: 63524 RVA: 0x0021F664 File Offset: 0x0021D864
		public void method_19(CompoundItem container)
		{
			this.compoundItem_2 = container;
			base.SetItemOwner(this.compoundItem_2.Owner);
			this.ItemsUpdateRequired = true;
		}

		// Token: 0x0600F825 RID: 63525 RVA: 0x0021F685 File Offset: 0x0021D885
		public void method_20(bool active)
		{
			this.bool_3 = active;
			this.ItemsUpdateRequired = true;
		}

		// Token: 0x0600F826 RID: 63526 RVA: 0x0021F695 File Offset: 0x0021D895
		public void method_21(bool active)
		{
			this.bool_2 = active;
			this.ItemsUpdateRequired = true;
		}

		// Token: 0x0600F827 RID: 63527 RVA: 0x0021F6A5 File Offset: 0x0021D8A5
		public void method_22(bool active)
		{
			this.bool_4 = !active;
			this.ItemsUpdateRequired = true;
		}

		// Token: 0x0600F828 RID: 63528 RVA: 0x0021F6B8 File Offset: 0x0021D8B8
		public void method_23(bool active)
		{
			this.bool_5 = active;
			this.ItemsUpdateRequired = true;
		}

		// Token: 0x0600F829 RID: 63529 RVA: 0x0021F6C8 File Offset: 0x0021D8C8
		public void method_24(bool active)
		{
			this.bool_6 = active;
			this.ItemsUpdateRequired = true;
		}

		// Token: 0x0600F82A RID: 63530 RVA: 0x005EF94C File Offset: 0x005EDB4C
		public void method_25(string text)
		{
			this.list_2.Clear();
			this.string_3 = text.ToLower();
			if (!this.string_3.IsNullOrEmpty())
			{
				foreach (KeyValuePair<MongoID, ItemTemplate> keyValuePair in Singleton<ItemFactoryClass>.Instance.ItemTemplates)
				{
					MongoID mongoID;
					ItemTemplate itemTemplate;
					keyValuePair.Deconstruct(out mongoID, out itemTemplate);
					MongoID mongoID2 = mongoID;
					ItemTemplate itemTemplate2 = itemTemplate;
					if (itemTemplate2.NameLocalizationKey.Localized(EStringCase.Lower).Contains(this.string_3) || itemTemplate2.ShortNameLocalizationKey.Localized(EStringCase.Lower).Contains(this.string_3) || mongoID2.ToString().ToLower() == this.string_3)
					{
						this.list_2.Add(itemTemplate2._id);
					}
				}
			}
			this.ItemsUpdateRequired = true;
		}

		// Token: 0x0600F82B RID: 63531 RVA: 0x0021F6D8 File Offset: 0x0021D8D8
		public void method_26()
		{
			this.ItemsUpdateRequired = true;
			this.bool_7 = false;
		}

		// Token: 0x0600F82C RID: 63532 RVA: 0x005EFA44 File Offset: 0x005EDC44
		public bool method_27(Item item, bool useFilter)
		{
			if (!item.ShownInSlot)
			{
				return false;
			}
			if (item == this.compoundItem_2)
			{
				return false;
			}
			if (this.bool_6 && !item.SpawnedInSession)
			{
				return false;
			}
			if (useFilter && !this._filterPanel.IsFilteredSingleItem(item))
			{
				return false;
			}
			if (!this.string_3.IsNullOrEmpty() && !this.list_2.Contains(item.TemplateId))
			{
				return false;
			}
			ItemAddress currentAddress = item.CurrentAddress;
			Slot slot = ((currentAddress != null) ? currentAddress.Container : null) as Slot;
			DogtagComponent dogtagComponent;
			return slot == null || !item.TryGetItemComponent<DogtagComponent>(out dogtagComponent) || !(slot.ID == EquipmentSlot.Dogtag.ToString());
		}

		// Token: 0x0600F82D RID: 63533 RVA: 0x005EFAF4 File Offset: 0x005EDCF4
		public override bool CheckForUpdateItemsRequirement(Item item, ItemAddress itemAddress)
		{
			if (!itemAddress.IsChildOf(this.compoundItem_2, false))
			{
				return false;
			}
			foreach (Item item2 in item.GetAllItems())
			{
				if (this.method_27(item2, true))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600F82E RID: 63534 RVA: 0x005EFB60 File Offset: 0x005EDD60
		public IEnumerable<Item> method_28(bool useFilter)
		{
			StashSearchWindow.Class3164 @class = new StashSearchWindow.Class3164();
			@class.stashSearchWindow_0 = this;
			@class.useFilter = useFilter;
			IEnumerable<Item> enumerable = this.compoundItem_2.GetAllItems(new Predicate<GClass3248>(@class.method_3), new Predicate<EFT.InventoryLogic.IContainer>(@class.method_2)).Where(new Func<Item, bool>(@class.method_1));
			if (this.bool_5)
			{
				enumerable = enumerable.Select(new Func<Item, Item>(this.method_29)).Where(new Func<Item, bool>(@class.method_0));
			}
			enumerable = enumerable.OrderBy(new Func<Item, MongoID>(StashSearchWindow.smethod_0)).ThenBy(new Func<Item, string>(StashSearchWindow.Class3163.class3163_0.method_0));
			this.hashSet_1.Clear();
			this.hashSet_1.AddRange(enumerable);
			return this.hashSet_1;
		}

		// Token: 0x0600F82F RID: 63535 RVA: 0x005EFC38 File Offset: 0x005EDE38
		public Item method_29(Item item)
		{
			if (item is AmmoItemClass && item.Parent.Container is Slot)
			{
				item = item.Parent.Container.ParentItem;
			}
			if (item.Parent.Container.ParentItem is InventoryEquipment)
			{
				return item;
			}
			return item.GetRootItem();
		}

		// Token: 0x0600F830 RID: 63536 RVA: 0x0021F6E8 File Offset: 0x0021D8E8
		public IEnumerable<Item> method_30()
		{
			StashSearchWindow.Class3165 @class = new StashSearchWindow.Class3165(-2);
			@class.stashSearchWindow_0 = this;
			return @class;
		}

		// Token: 0x0600F831 RID: 63537 RVA: 0x0021F6F8 File Offset: 0x0021D8F8
		public override IEnumerable<Item> GetItemsToHandover()
		{
			if (!this.bool_2)
			{
				return this.method_28(true);
			}
			return this.method_30();
		}

		// Token: 0x0600F832 RID: 63538 RVA: 0x0021F710 File Offset: 0x0021D910
		public static MongoID smethod_0(Item item)
		{
			return item.TemplateId;
		}

		// Token: 0x0600F833 RID: 63539 RVA: 0x0021F718 File Offset: 0x0021D918
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				this.Decline();
				return InputNode.ETranslateResult.Block;
			}
			if (!this._searchField.isFocused)
			{
				return InputNode.ETranslateResult.Ignore;
			}
			return InputNode.ETranslateResult.BlockAll;
		}

		// Token: 0x0600F835 RID: 63541 RVA: 0x0021F776 File Offset: 0x0021D976
		[CompilerGenerated]
		public void method_31()
		{
			this._filterPanel.CurrentFilterChanged -= this.method_26;
		}

		// Token: 0x0600F836 RID: 63542 RVA: 0x0021F78F File Offset: 0x0021D98F
		[CompilerGenerated]
		public void method_32()
		{
			this.bool_7 = false;
		}

		// Token: 0x0400BE26 RID: 48678
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private ToggleEFT _searchEquipmentToggle;

		// Token: 0x0400BE27 RID: 48679
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private ToggleEFT _searchStashToggle;

		// Token: 0x0400BE28 RID: 48680
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private TMP_InputField _searchField;

		// Token: 0x0400BE29 RID: 48681
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private ToggleEFT _nestedSearchToggle;

		// Token: 0x0400BE2A RID: 48682
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private ToggleEFT _searchInLockedToggle;

		// Token: 0x0400BE2B RID: 48683
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private ToggleEFT _searchComponentsToggle;

		// Token: 0x0400BE2C RID: 48684
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private ToggleEFT _searchForSpawnedInSessionToggle;

		// Token: 0x0400BE2D RID: 48685
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private FilterPanel _filterPanel;

		// Token: 0x0400BE2E RID: 48686
		private CompoundItem compoundItem_0;

		// Token: 0x0400BE2F RID: 48687
		private CompoundItem compoundItem_1;

		// Token: 0x0400BE30 RID: 48688
		private CompoundItem compoundItem_2;

		// Token: 0x0400BE31 RID: 48689
		private bool bool_2;

		// Token: 0x0400BE32 RID: 48690
		private bool bool_3 = true;

		// Token: 0x0400BE33 RID: 48691
		private bool bool_4;

		// Token: 0x0400BE34 RID: 48692
		private bool bool_5;

		// Token: 0x0400BE35 RID: 48693
		private bool bool_6;

		// Token: 0x0400BE36 RID: 48694
		private string string_3;

		// Token: 0x0400BE37 RID: 48695
		private bool bool_7;

		// Token: 0x0400BE38 RID: 48696
		private readonly List<MongoID> list_2 = new List<MongoID>(1000);

		// Token: 0x0400BE39 RID: 48697
		private readonly Dictionary<ItemTemplate, List<Item>> dictionary_0 = new Dictionary<ItemTemplate, List<Item>>(1000);

		// Token: 0x0400BE3A RID: 48698
		private const int int_5 = 12;

		// Token: 0x0400BE3B RID: 48699
		private const int int_6 = 12;

		// Token: 0x0400BE3C RID: 48700
		private readonly HashSet<Item> hashSet_1 = new HashSet<Item>();

		// Token: 0x02003674 RID: 13940
		[CompilerGenerated]
		[Serializable]
		public class Class3163
		{
			// Token: 0x06015154 RID: 86356 RVA: 0x0025D142 File Offset: 0x0025B342
			public string method_0(Item item)
			{
				return item.Id;
			}

			// Token: 0x04011D65 RID: 73061
			public static readonly StashSearchWindow.Class3163 class3163_0 = new StashSearchWindow.Class3163();

			// Token: 0x04011D66 RID: 73062
			public static Func<Item, string> func_0;
		}

		// Token: 0x02003675 RID: 13941
		[CompilerGenerated]
		public class Class3164
		{
			// Token: 0x06015156 RID: 86358 RVA: 0x0025D152 File Offset: 0x0025B352
			public bool method_0(Item item)
			{
				return item != this.stashSearchWindow_0.compoundItem_2;
			}

			// Token: 0x06015157 RID: 86359 RVA: 0x0025D165 File Offset: 0x0025B365
			public bool method_1(Item item)
			{
				return this.stashSearchWindow_0.method_27(item, this.useFilter);
			}

			// Token: 0x06015158 RID: 86360 RVA: 0x0070AAAC File Offset: 0x00708CAC
			public bool method_2(EFT.InventoryLogic.IContainer container)
			{
				if (container.ParentItem == this.stashSearchWindow_0.compoundItem_2)
				{
					return true;
				}
				Item parentItem = container.ParentItem;
				if (!parentItem.ShownInSlot && parentItem.Parent.Container is Slot)
				{
					return true;
				}
				if (!(container is StashGridClass))
				{
					return this.stashSearchWindow_0.bool_5;
				}
				return this.stashSearchWindow_0.bool_3;
			}

			// Token: 0x06015159 RID: 86361 RVA: 0x0070AB10 File Offset: 0x00708D10
			public bool method_3(Item item)
			{
				return (item.PinLockState != EItemPinLockState.Locked || !this.stashSearchWindow_0.bool_4) && ((!item.ShownInSlot && item.Parent.Container is Slot) || this.stashSearchWindow_0.bool_3 || this.stashSearchWindow_0.bool_5 || item == this.stashSearchWindow_0.compoundItem_2);
			}

			// Token: 0x04011D67 RID: 73063
			public StashSearchWindow stashSearchWindow_0;

			// Token: 0x04011D68 RID: 73064
			public bool useFilter;
		}
	}
}
