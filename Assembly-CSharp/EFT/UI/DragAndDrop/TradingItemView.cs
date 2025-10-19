using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.Binding;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002039 RID: 8249
	public class TradingItemView : GridItemView
	{
		// Token: 0x17002A8C RID: 10892
		// (get) Token: 0x0601008C RID: 65676 RVA: 0x00225E84 File Offset: 0x00224084
		public virtual TraderClass.GStruct300? ItemPrice
		{
			get
			{
				return this.traderAssortmentControllerClass.GetBarterPrice(new Item[]
				{
					base.Item
				});
			}
		}

		// Token: 0x17002A8D RID: 10893
		// (get) Token: 0x0601008D RID: 65677 RVA: 0x00225EA0 File Offset: 0x002240A0
		public bool Boolean_0
		{
			get
			{
				return this.Transparency.Value < 1f;
			}
		}

		// Token: 0x17002A8E RID: 10894
		// (get) Token: 0x0601008E RID: 65678 RVA: 0x0060F14C File Offset: 0x0060D34C
		public override IBindable<float> Transparency
		{
			get
			{
				return GClass1641.Combine<float, bool, bool, bool, bool, float>(base.Transparency, this.gclass1643_12, this.gclass1643_13, this.gclass1643_14, this.gclass1643_15, new Func<float, bool, bool, bool, bool, float>(TradingItemView.Class3361.class3361_0.method_0));
			}
		}

		// Token: 0x0601008F RID: 65679 RVA: 0x0060F19C File Offset: 0x0060D39C
		public override void InitInteractiveBinding()
		{
			this.IsInteractive = GClass1641.Combine<bool, bool, bool, bool, bool, bool, bool, bool>(base.IsFilteredOut, base.IsBeingDragged, base.IsBeingAdded, base.IsBeingDrained, base.IsBeingRemoved, base.IsBeingSearched, this.gclass1643_12, new Func<bool, bool, bool, bool, bool, bool, bool, bool>(TradingItemView.Class3361.class3361_0.method_1));
		}

		// Token: 0x06010090 RID: 65680 RVA: 0x0060F200 File Offset: 0x0060D400
		public static TradingItemView Create(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderClass trader, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ETradeMode tradeMode, bool canSelect, bool canDrag, ETradingItemViewType itemViewType, ItemUiContext itemUiContext, InsuranceCompanyClass insurance, GClass2067 wishlistStorage, bool modSlotView)
		{
			TradingItemView tradingItemView = ItemViewFactory.CreateFromPool<TradingItemView>("trading_layout").NewTradingItemView(item, sourceContext, rotation, trader, itemController, itemOwner, filterPanel, container, tradeMode, canSelect, canDrag, itemViewType, itemUiContext, insurance, wishlistStorage, modSlotView);
			tradingItemView.Init();
			return tradingItemView;
		}

		// Token: 0x06010091 RID: 65681 RVA: 0x0060F240 File Offset: 0x0060D440
		public TradingItemView NewTradingItemView(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderClass trader, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ETradeMode tradeMode, bool canSelect, bool canDrag, ETradingItemViewType itemViewType, ItemUiContext itemUiContext, InsuranceCompanyClass insurance, GClass2067 wishlistStorage, bool modSlotView)
		{
			base.NewGridItemView(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance, wishlistStorage);
			this.eownerType_0 = itemOwner.OwnerType;
			this.Trader = trader;
			this.traderAssortmentControllerClass = this.Trader.CurrentAssortment;
			this.etradeMode_0 = tradeMode;
			this.bool_8 = (canSelect && this.eownerType_0 > EOwnerType.Profile);
			this.bool_9 = canDrag;
			this.ModSlotView = modSlotView;
			this.etradingItemViewType_0 = itemViewType;
			if (this.traderAssortmentControllerClass == null)
			{
				return this;
			}
			this.CompositeDisposable.BindEvent(this.traderAssortmentControllerClass.SelectedItemChanged, new Action(this.method_37));
			this.CompositeDisposable.BindEvent(this.traderAssortmentControllerClass.AssortmentUpdated, new Action(this.method_38));
			this.CompositeDisposable.BindEvent(this.traderAssortmentControllerClass.PreparedItemsChanged, new Action(this.method_40));
			this.CompositeDisposable.BindState<bool>(this.gclass1643_12, new Action<bool>(this.method_41));
			return this;
		}

		// Token: 0x06010092 RID: 65682 RVA: 0x00225EB4 File Offset: 0x002240B4
		public override void UpdateRemoveError(bool ignoreMalfunctions = true)
		{
			if (base.Item.Owner != null)
			{
				base.UpdateRemoveError(ignoreMalfunctions);
			}
		}

		// Token: 0x06010093 RID: 65683 RVA: 0x00225ECA File Offset: 0x002240CA
		public void SetPrepareBorder(bool set)
		{
			if (this == null)
			{
				return;
			}
			if (this._prepareBorder.activeSelf != set)
			{
				this._prepareBorder.SetActive(set);
			}
		}

		// Token: 0x06010094 RID: 65684 RVA: 0x0060F350 File Offset: 0x0060D550
		public void method_37()
		{
			bool active = this.traderAssortmentControllerClass.SelectedItem == base.Item && this.etradeMode_0 == ETradeMode.Purchase;
			this._selectedBorder.SetActive(active);
			this._selectedCorner.SetActive(active);
		}

		// Token: 0x06010095 RID: 65685 RVA: 0x00225EF0 File Offset: 0x002240F0
		public void method_38()
		{
			if (this.IsKilled)
			{
				return;
			}
			this.UpdateInfo();
		}

		// Token: 0x06010096 RID: 65686 RVA: 0x00225F01 File Offset: 0x00224101
		public virtual void UpdateScheme()
		{
			this.SetPrice(this.ItemPrice);
		}

		// Token: 0x06010097 RID: 65687 RVA: 0x0060F398 File Offset: 0x0060D598
		public void SetPrice(TraderClass.GStruct300? price)
		{
			bool flag = price != null;
			int num = (price != null) ? price.GetValueOrDefault().Amount : 0;
			this.gclass1643_13.Value = !flag;
			this.gclass1643_15.Value = (flag && num < 1);
			bool flag2 = !flag || num < 1;
			this._currency.gameObject.SetActive(!flag2);
			this._schemeIcon.gameObject.SetActive(!flag2);
			this._price.gameObject.SetActive(!flag2);
			this.CanvasGroup.SetUnlockStatus(!this.Boolean_0, false);
			if (flag2)
			{
				return;
			}
			this._price.text = ((base.Item.CalculateRotatedSize(this._itemRotation).X == 1) ? num.ToStringReduceThousands() : num.ToString());
			MongoID? currencyId = price.Value.CurrencyId;
			ECurrencyType currencyType;
			bool flag3;
			if (!(flag3 = GClass3130.TryGetCurrencyType(currencyId, out currencyType)))
			{
				this._schemeIcon.sprite = EFTHardSettings.Instance.StaticIcons.GetSmallCurrencySign(currencyId, false);
				this._schemeIcon.SetNativeSize();
			}
			else
			{
				this._currency.text = GClass3130.GetCurrencyChar(currencyType);
			}
			this._currency.gameObject.SetActive(flag3);
			this._schemeIcon.gameObject.SetActive(!flag3);
		}

		// Token: 0x06010098 RID: 65688 RVA: 0x00225F0F File Offset: 0x0022410F
		public override void UpdateStaticInfo()
		{
			base.UpdateStaticInfo();
			this._prepareBorder.SetActive(false);
			this.UpdateScheme();
		}

		// Token: 0x06010099 RID: 65689 RVA: 0x0060F4FC File Offset: 0x0060D6FC
		public override void UpdateInfo()
		{
			base.UpdateInfo();
			this.UpdateScheme();
			CompoundItem compoundItem = base.Item as CompoundItem;
			if (compoundItem != null)
			{
				this.method_39(compoundItem);
			}
			if (!(base.Item is Weapon) && !this.ModSlotView)
			{
				this.Caption.gameObject.SetActive(false);
			}
			base.SetValueVisibility(false);
			if (!base.IsBeingExamined.Value)
			{
				base.SetValueVisibility(true);
			}
			if (base.Item.StackObjectsCount > 1)
			{
				base.SetValueVisibility(true);
			}
			ResourceComponent itemComponent = base.Item.GetItemComponent<ResourceComponent>();
			if (itemComponent != null && itemComponent.MaxResource > 0f)
			{
				base.SetValueVisibility(true);
			}
			this.gclass1643_14.Value = false;
			this.SetCountValue();
		}

		// Token: 0x0601009A RID: 65690 RVA: 0x0060F5BC File Offset: 0x0060D7BC
		public override void SetCountValue()
		{
			bool flag = false;
			if (base.Item.UnlimitedCount)
			{
				this.SetItemValue(GridItemView.EItemValueFormat.OneValue, true, GridItemView.GetStackColor(base.Item), "A LOT".Localized(null), null, null);
			}
			else if (base.Item.IsEmptyStack)
			{
				flag = true;
				this.SetItemValue(GridItemView.EItemValueFormat.OneValue, true, "#00000000", string.Empty, null, null);
				XYCellSizeStruct xycellSizeStruct = base.Item.CalculateCellSize();
				int num = (this.ItemRotation == ItemRotation.Horizontal) ? xycellSizeStruct.X : xycellSizeStruct.Y;
				this._outOfStockText.text = ((num > 1) ? "OUT OF STOCK".Localized(null) : "0");
			}
			else if (base.Item.StackObjectsCount != 1)
			{
				this.SetItemValue(GridItemView.EItemValueFormat.OneValue, true, GridItemView.GetStackColor(base.Item), base.Item.StackObjectsCount, null, null);
			}
			this.gclass1643_14.Value = flag;
			this._outOfStockPanel.SetActive(flag);
		}

		// Token: 0x0601009B RID: 65691 RVA: 0x0060F6B4 File Offset: 0x0060D8B4
		public void method_39(CompoundItem item)
		{
			if (item.Grids.SelectMany(new Func<StashGridClass, IEnumerable<KeyValuePair<Item, LocationInGrid>>>(TradingItemView.Class3361.class3361_0.method_2)).All(new Func<KeyValuePair<Item, LocationInGrid>, bool>(TradingItemView.Class3361.class3361_0.method_3)))
			{
				return;
			}
			this.CanvasGroup.SetUnlockStatus(false, false);
		}

		// Token: 0x0601009C RID: 65692 RVA: 0x0060F720 File Offset: 0x0060D920
		public override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
		{
			switch (button)
			{
			case PointerEventData.InputButton.Left:
			{
				bool flag = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
				if (this.etradingItemViewType_0 == ETradingItemViewType.TradingTable)
				{
					if (flag && this.etradeMode_0 == ETradeMode.Sale)
					{
						this.HideTooltip();
						this.traderAssortmentControllerClass.UnprepareSellItem(base.Item);
					}
					return;
				}
				if (!flag && doubleClick && base.NewContextInteractions.ExecuteInteraction(EItemInfoButton.Inspect))
				{
					return;
				}
				if (flag && this.etradeMode_0 == ETradeMode.Sale && this.traderAssortmentControllerClass.QuickFindTradingAppropriatePlace(base.Item, null))
				{
					base.ItemContext.CloseDependentWindows();
					this.HideTooltip();
					Singleton<GUISounds>.Instance.PlayItemSound(base.Item.ItemSound, EInventorySoundType.pickup, false);
				}
				if (this.bool_8)
				{
					this.traderAssortmentControllerClass.SelectItem(base.Item);
					return;
				}
				if (!flag)
				{
					base.OnClick(button, position, doubleClick);
				}
				return;
			}
			case PointerEventData.InputButton.Right:
				if (this.etradingItemViewType_0 != ETradingItemViewType.TradingTable)
				{
					base.ShowContextMenu(position);
					return;
				}
				this.HideTooltip();
				this.traderAssortmentControllerClass.UnprepareSellItem(base.Item);
				return;
			case PointerEventData.InputButton.Middle:
				base.ExecuteMiddleClick();
				return;
			default:
				return;
			}
		}

		// Token: 0x0601009D RID: 65693 RVA: 0x00225F29 File Offset: 0x00224129
		public override void OnBeginDrag(PointerEventData eventData)
		{
			if (this.bool_9)
			{
				base.OnBeginDrag(eventData);
			}
		}

		// Token: 0x0601009E RID: 65694 RVA: 0x00225F3A File Offset: 0x0022413A
		public override void OnDrag(PointerEventData eventData)
		{
			if (this.bool_9)
			{
				base.OnDrag(eventData);
			}
		}

		// Token: 0x0601009F RID: 65695 RVA: 0x00225F4B File Offset: 0x0022414B
		public override void OnEndDrag(PointerEventData eventData)
		{
			if (this.bool_9)
			{
				base.OnEndDrag(eventData);
			}
		}

		// Token: 0x060100A0 RID: 65696 RVA: 0x00225F5C File Offset: 0x0022415C
		public override void OnPointerEnter(PointerEventData eventData)
		{
			base.Highlight(true);
			base.OnPointerEnter(eventData);
		}

		// Token: 0x060100A1 RID: 65697 RVA: 0x0060F840 File Offset: 0x0060DA40
		public override void ShowTooltip()
		{
			TraderClass.GStruct300 valueOrDefault = this.ItemPrice.GetValueOrDefault();
			string text = this.Examined ? Singleton<ItemFactoryClass>.Instance.BriefItemName(base.Item, base.Item.Name.Localized(null)) : "Unknown item".Localized(null);
			if (this.ModSlotView)
			{
				text = "<color=red>" + "Trader lock".Localized(null) + "</color>\n\n" + text;
				this.ItemUiContext.Tooltip.Show(text, null, 0f, null);
				return;
			}
			if (this.gclass1643_14.Value)
			{
				text = text + "\n<color=red>(" + "OUT OF STOCK".Localized(null).ToLower() + ")</color>";
			}
			else if (this.gclass1643_15.Value)
			{
				text = text + "\n<color=red>" + "Trading/Bad standing".Localized(null) + "</color>";
			}
			this.ItemUiContext.PriceTooltip.Show(this.eownerType_0, text, valueOrDefault.Amount, valueOrDefault.CurrencyId);
		}

		// Token: 0x060100A2 RID: 65698 RVA: 0x00225F6C File Offset: 0x0022416C
		public override void HideTooltip()
		{
			this.ItemUiContext.PriceTooltip.Close();
			this.ItemUiContext.Tooltip.Close();
		}

		// Token: 0x060100A4 RID: 65700 RVA: 0x00225FC2 File Offset: 0x002241C2
		[CompilerGenerated]
		public void method_40()
		{
			this.gclass1643_12.Value = this.traderAssortmentControllerClass.IsBeingSold(base.Item);
		}

		// Token: 0x060100A5 RID: 65701 RVA: 0x00225FE0 File Offset: 0x002241E0
		[CompilerGenerated]
		public void method_41(bool x)
		{
			this._barterIcon.SetActive(x);
		}

		// Token: 0x0400C47A RID: 50298
		[SerializeField]
		private Image _schemeIcon;

		// Token: 0x0400C47B RID: 50299
		[SerializeField]
		private TextMeshProUGUI _currency;

		// Token: 0x0400C47C RID: 50300
		[SerializeField]
		private TextMeshProUGUI _price;

		// Token: 0x0400C47D RID: 50301
		[SerializeField]
		private GameObject _selectedBorder;

		// Token: 0x0400C47E RID: 50302
		[SerializeField]
		private GameObject _selectedCorner;

		// Token: 0x0400C47F RID: 50303
		[SerializeField]
		private GameObject _prepareBorder;

		// Token: 0x0400C480 RID: 50304
		[SerializeField]
		private GameObject _barterIcon;

		// Token: 0x0400C481 RID: 50305
		[SerializeField]
		private GameObject _outOfStockPanel;

		// Token: 0x0400C482 RID: 50306
		[SerializeField]
		private TextMeshProUGUI _outOfStockText;

		// Token: 0x0400C483 RID: 50307
		protected bool ModSlotView;

		// Token: 0x0400C484 RID: 50308
		protected TraderClass Trader;

		// Token: 0x0400C485 RID: 50309
		private TraderAssortmentControllerClass traderAssortmentControllerClass;

		// Token: 0x0400C486 RID: 50310
		private bool bool_8;

		// Token: 0x0400C487 RID: 50311
		private bool bool_9;

		// Token: 0x0400C488 RID: 50312
		private ETradeMode etradeMode_0;

		// Token: 0x0400C489 RID: 50313
		private ETradingItemViewType etradingItemViewType_0;

		// Token: 0x0400C48A RID: 50314
		private EOwnerType eownerType_0;

		// Token: 0x0400C48B RID: 50315
		private readonly BindableStateClass<bool> gclass1643_12 = new BindableStateClass<bool>();

		// Token: 0x0400C48C RID: 50316
		private readonly BindableStateClass<bool> gclass1643_13 = new BindableStateClass<bool>();

		// Token: 0x0400C48D RID: 50317
		private readonly BindableStateClass<bool> gclass1643_14 = new BindableStateClass<bool>();

		// Token: 0x0400C48E RID: 50318
		private readonly BindableStateClass<bool> gclass1643_15 = new BindableStateClass<bool>();

		// Token: 0x02003786 RID: 14214
		[CompilerGenerated]
		[Serializable]
		public class Class3361
		{
			// Token: 0x06015522 RID: 87330 RVA: 0x0025FE48 File Offset: 0x0025E048
			public float method_0(float baseTransparent, bool isBeingSold, bool hasNoScheme, bool outOfStock, bool priceToLow)
			{
				if (isBeingSold || hasNoScheme || priceToLow)
				{
					return 0.25f;
				}
				if (!outOfStock)
				{
					return baseTransparent;
				}
				return 0.5f;
			}

			// Token: 0x06015523 RID: 87331 RVA: 0x0025FE63 File Offset: 0x0025E063
			public bool method_1(bool filtered, bool dragged, bool added, bool drained, bool removed, bool searched, bool sold)
			{
				return !filtered && !dragged && !added && !drained && !removed && !searched && !sold;
			}

			// Token: 0x06015524 RID: 87332 RVA: 0x0025FE81 File Offset: 0x0025E081
			public IEnumerable<KeyValuePair<Item, LocationInGrid>> method_2(StashGridClass grid)
			{
				return grid.ContainedItems;
			}

			// Token: 0x06015525 RID: 87333 RVA: 0x0025FE89 File Offset: 0x0025E089
			public bool method_3(KeyValuePair<Item, LocationInGrid> containedItem)
			{
				return containedItem.Key == null;
			}

			// Token: 0x040120E5 RID: 73957
			public static readonly TradingItemView.Class3361 class3361_0 = new TradingItemView.Class3361();

			// Token: 0x040120E6 RID: 73958
			public static Func<float, bool, bool, bool, bool, float> func_0;

			// Token: 0x040120E7 RID: 73959
			public static Func<bool, bool, bool, bool, bool, bool, bool, bool> func_1;

			// Token: 0x040120E8 RID: 73960
			public static Func<StashGridClass, IEnumerable<KeyValuePair<Item, LocationInGrid>>> func_2;

			// Token: 0x040120E9 RID: 73961
			public static Func<KeyValuePair<Item, LocationInGrid>, bool> func_3;
		}
	}
}
