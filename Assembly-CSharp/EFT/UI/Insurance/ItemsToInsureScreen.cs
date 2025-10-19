using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Insurance
{
	// Token: 0x020020BC RID: 8380
	[UsedImplicitly]
	public class ItemsToInsureScreen : UIElement, IOnItemAdded, GInterface179, IOnItemRemoved, GInterface186
	{
		// Token: 0x14000454 RID: 1108
		// (add) Token: 0x060105D8 RID: 67032 RVA: 0x00627FD4 File Offset: 0x006261D4
		// (remove) Token: 0x060105D9 RID: 67033 RVA: 0x0062800C File Offset: 0x0062620C
		public event Action<bool> OnInsuranceAvailableChanged
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002B4E RID: 11086
		// (get) Token: 0x060105DA RID: 67034 RVA: 0x0022A236 File Offset: 0x00228436
		public InsuranceCompanyClass.GStruct452 GStruct452_0
		{
			get
			{
				return this.insuranceCompanyClass.OverallPrice;
			}
		}

		// Token: 0x060105DB RID: 67035 RVA: 0x00628044 File Offset: 0x00626244
		[UsedImplicitly]
		public void Awake()
		{
			this._insureAllToggle.onValueChanged.AddListener(new UnityAction<bool>(this.method_1));
			this._insureAllButton.onClick.AddListener(new UnityAction(this.method_3));
			this._insurerParametersPanel.OnInsuranceAvailableChanged += this.method_4;
		}

		// Token: 0x060105DC RID: 67036 RVA: 0x006280A0 File Offset: 0x006262A0
		public void Show(Profile profile, InventoryController controller, InventoryEquipment equipment, InsuranceCompanyClass insurance, ItemUiContext itemUiContext)
		{
			ItemsToInsureScreen.Class3484 @class = new ItemsToInsureScreen.Class3484();
			@class.itemsToInsureScreen_0 = this;
			this.OnTraderChanged = new BindableEvent();
			this.insuranceCompanyClass = insurance;
			this.inventoryController_0 = controller;
			this._itemsPanel.Show(controller, new GClass3451<InventoryEquipment>(equipment, EItemViewType.Insurance), equipment, profile.Skills, this.insuranceCompanyClass, itemUiContext);
			base.ShowGameObject();
			this.inventoryController_0.RegisterView(this);
			@class.allEquipmentItems = controller.Inventory.GetPlayerItems(EPlayerItems.Equipment).Where(new Func<Item, bool>(ItemsToInsureScreen.Class3483.class3483_0.method_0)).Select(new Func<Item, ItemClass>(ItemClass.FindOrCreate)).Reverse<ItemClass>().ToList<ItemClass>();
			this.insuranceCompanyClass.UpdateInsuranceItemsPrices(@class.allEquipmentItems, new Action<ItemClass[]>(@class.method_0));
			this._insurerParametersPanel.Show(controller.Inventory, this.insuranceCompanyClass, new Action(@class.method_1), profile.Skills);
			InsuranceCompanyClass.GStruct452 gstruct452_ = this.GStruct452_0;
			this._insurerParametersPanel.UpdateLabels(gstruct452_.Price, true, true);
			this._insurerParametersPanel.UpdateInsureButtonStatus(gstruct452_.Error);
			this._itemsToInsureCount.text = string.Format("{0} items to insure".Localized(null), this.insuranceCompanyClass.AllItemsToInsure.Count);
			this.UI.AddDisposable(this.insuranceCompanyClass.OnItemUncovered.Subscribe(new Action<ItemClass>(this.method_0)));
			this.gclass3823_0 = this.UI.AddDisposable<GClass3823<ItemClass, ItemToInsurePanel>>(new GClass3823<ItemClass, ItemToInsurePanel>(this.insuranceCompanyClass.ItemsToInsure, this._itemToInsurePanel, this._itemsToInsureContainer, new Action<ItemClass, ItemToInsurePanel>(@class.method_3)));
		}

		// Token: 0x060105DD RID: 67037 RVA: 0x0022A243 File Offset: 0x00228443
		public void OnItemAdded(GEventArgs2 eventArgs)
		{
			this.insuranceCompanyClass.RemoveItemFromInsuranceQueue(eventArgs.Item, true);
		}

		// Token: 0x060105DE RID: 67038 RVA: 0x0022A257 File Offset: 0x00228457
		public void OnItemRemoved(GEventArgs3 eventArgs)
		{
			this.insuranceCompanyClass.RemoveItemFromInsuranceQueue(eventArgs.Item, true);
		}

		// Token: 0x060105DF RID: 67039 RVA: 0x0062825C File Offset: 0x0062645C
		public void method_0(ItemClass obj)
		{
			InsuranceCompanyClass.GStruct452 gstruct452_ = this.GStruct452_0;
			this._insurerParametersPanel.UpdateLabels(gstruct452_.Price, true, false);
			this._insurerParametersPanel.UpdateInsureButtonStatus(gstruct452_.Error);
			this._itemsToInsureCount.text = string.Format("{0} items to insure".Localized(null), this.insuranceCompanyClass.AllItemsToInsure.Count);
		}

		// Token: 0x060105E0 RID: 67040 RVA: 0x0022A26B File Offset: 0x0022846B
		public void OnRefreshItem(GEventArgs18 eventArgs)
		{
			if (eventArgs.Item is MoneyItemClass)
			{
				this._insurerParametersPanel.UpdateLabels(0, false, true);
			}
		}

		// Token: 0x060105E1 RID: 67041 RVA: 0x0022A288 File Offset: 0x00228488
		public void Update()
		{
			if (Input.GetKeyDown(KeyCode.F5))
			{
				this._insureAllToggle.isOn = !this._insureAllToggle.isOn;
			}
		}

		// Token: 0x060105E2 RID: 67042 RVA: 0x006282C4 File Offset: 0x006264C4
		public override void Close()
		{
			this.inventoryController_0.UnregisterView(this);
			this._insurerParametersPanel.Close();
			this._itemsPanel.Close();
			this._itemsPanel.UnConfigure();
			this.insuranceCompanyClass.ClearInsuranceQueue();
			this._insureAllToggle.isOn = false;
			base.Close();
		}

		// Token: 0x060105E4 RID: 67044 RVA: 0x0062831C File Offset: 0x0062651C
		[CompilerGenerated]
		public void method_1(bool arg)
		{
			if (arg)
			{
				IEnumerable<Item> enumerable = this.inventoryController_0.Inventory.GetPlayerItems(EPlayerItems.Equipment).Where(new Func<Item, bool>(this.method_2));
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.InsuranceItemOnInsure);
				using (IEnumerator<Item> enumerator = enumerable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Item item = enumerator.Current;
						this.insuranceCompanyClass.AddItemToInsuranceQueue(item, true, false);
					}
					return;
				}
			}
			foreach (ItemClass item2 in this.insuranceCompanyClass.AllItemsToInsure)
			{
				this.insuranceCompanyClass.RemoveItemFromInsuranceQueue(item2, true);
			}
		}

		// Token: 0x060105E5 RID: 67045 RVA: 0x006283EC File Offset: 0x006265EC
		[CompilerGenerated]
		public bool method_2(Item item)
		{
			if (!(item is InventoryEquipment) && !(item is PocketsItemClass) && this.inventoryController_0.Inventory.Equipment.GetSlot(EquipmentSlot.Dogtag).ContainedItem != item)
			{
				MobContainerItemClass mobContainerItemClass = item as MobContainerItemClass;
				return mobContainerItemClass == null || !mobContainerItemClass.isSecured;
			}
			return false;
		}

		// Token: 0x060105E6 RID: 67046 RVA: 0x0022A2B7 File Offset: 0x002284B7
		[CompilerGenerated]
		public void method_3()
		{
			this._insureAllToggle.isOn = !this._insureAllToggle.isOn;
		}

		// Token: 0x060105E7 RID: 67047 RVA: 0x0022A2D2 File Offset: 0x002284D2
		[CompilerGenerated]
		public void method_4(bool available)
		{
			Action<bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(available);
		}

		// Token: 0x0400C9B0 RID: 51632
		[CompilerGenerated]
		private Action<bool> action_0;

		// Token: 0x0400C9B1 RID: 51633
		[SerializeField]
		private ComplexStashPanel _itemsPanel;

		// Token: 0x0400C9B2 RID: 51634
		[SerializeField]
		private ItemToInsurePanel _itemToInsurePanel;

		// Token: 0x0400C9B3 RID: 51635
		[SerializeField]
		private RectTransform _itemsToInsureContainer;

		// Token: 0x0400C9B4 RID: 51636
		[SerializeField]
		private ScrollRect _scrollRect;

		// Token: 0x0400C9B5 RID: 51637
		[SerializeField]
		private TextMeshProUGUI _itemsToInsureCount;

		// Token: 0x0400C9B6 RID: 51638
		[SerializeField]
		private InsurerParametersPanel _insurerParametersPanel;

		// Token: 0x0400C9B7 RID: 51639
		[SerializeField]
		private Button _insureAllButton;

		// Token: 0x0400C9B8 RID: 51640
		[SerializeField]
		private UpdatableToggle _insureAllToggle;

		// Token: 0x0400C9B9 RID: 51641
		[NonSerialized]
		public BindableEvent OnTraderChanged;

		// Token: 0x0400C9BA RID: 51642
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400C9BB RID: 51643
		private InventoryController inventoryController_0;

		// Token: 0x0400C9BC RID: 51644
		private GClass3823<ItemClass, ItemToInsurePanel> gclass3823_0;

		// Token: 0x02003820 RID: 14368
		[CompilerGenerated]
		[Serializable]
		public class Class3483
		{
			// Token: 0x060156F2 RID: 87794 RVA: 0x002613F0 File Offset: 0x0025F5F0
			public bool method_0(Item item)
			{
				return !(item is InventoryEquipment) && !(item is PocketsItemClass);
			}

			// Token: 0x040122D7 RID: 74455
			public static readonly ItemsToInsureScreen.Class3483 class3483_0 = new ItemsToInsureScreen.Class3483();

			// Token: 0x040122D8 RID: 74456
			public static Func<Item, bool> func_0;
		}

		// Token: 0x02003821 RID: 14369
		[CompilerGenerated]
		public class Class3484
		{
			// Token: 0x060156F4 RID: 87796 RVA: 0x00261410 File Offset: 0x0025F610
			public void method_0(ItemClass[] result)
			{
				this.itemsToInsureScreen_0.insuranceCompanyClass.Logger.LogInfo("<b>Insurance.</b> Due to all equipment items calculations ({0}) item(s) has been insured.", new object[]
				{
					this.allEquipmentItems.Count
				});
			}

			// Token: 0x060156F5 RID: 87797 RVA: 0x0071585C File Offset: 0x00713A5C
			public void method_1()
			{
				if (this.itemsToInsureScreen_0.gclass3823_0 != null && this.itemsToInsureScreen_0.gclass3823_0.Any())
				{
					GClass3819<ItemClass, ItemToInsurePanel> gclass3823_ = this.itemsToInsureScreen_0.gclass3823_0;
					Action<ItemToInsurePanel> updateAction;
					if ((updateAction = this.action_0) == null)
					{
						updateAction = (this.action_0 = new Action<ItemToInsurePanel>(this.method_2));
					}
					gclass3823_.UpdateItems(updateAction);
					this.itemsToInsureScreen_0.OnTraderChanged.Invoke();
					return;
				}
			}

			// Token: 0x060156F6 RID: 87798 RVA: 0x00261445 File Offset: 0x0025F645
			public void method_2(ItemToInsurePanel arg)
			{
				arg.UpdateInsuranceItemsPrices(this.itemsToInsureScreen_0.insuranceCompanyClass.AllItemsToInsure);
			}

			// Token: 0x060156F7 RID: 87799 RVA: 0x007158C8 File Offset: 0x00713AC8
			public void method_3(ItemClass item, ItemToInsurePanel view)
			{
				this.itemsToInsureScreen_0._scrollRect.verticalNormalizedPosition = 1f;
				this.itemsToInsureScreen_0._scrollRect.horizontalNormalizedPosition = 0f;
				view.Show(item, ItemViewFactory.GetItemType(item.Type), this.itemsToInsureScreen_0.insuranceCompanyClass, this.itemsToInsureScreen_0._itemToInsurePanel, this.itemsToInsureScreen_0);
			}

			// Token: 0x040122D9 RID: 74457
			public ItemsToInsureScreen itemsToInsureScreen_0;

			// Token: 0x040122DA RID: 74458
			public List<ItemClass> allEquipmentItems;

			// Token: 0x040122DB RID: 74459
			public Action<ItemToInsurePanel> action_0;
		}
	}
}
