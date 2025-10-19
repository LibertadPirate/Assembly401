using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200203A RID: 8250
	public class TradingPlayerItemView : TradingItemView
	{
		// Token: 0x060100A6 RID: 65702 RVA: 0x0060F960 File Offset: 0x0060DB60
		public new static TradingPlayerItemView Create(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderClass trader, TraderControllerClass inventoryController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ETradeMode tradeMode, bool canSelect, bool canDrag, ETradingItemViewType itemViewType, ItemUiContext itemUiContext, InsuranceCompanyClass insurance, GClass2067 wishlistStorage, bool modSlotView)
		{
			TradingPlayerItemView tradingPlayerItemView = ItemViewFactory.CreateFromPool<TradingPlayerItemView>("trading_player_layout");
			tradingPlayerItemView.NewTradingItemView(item, sourceContext, rotation, trader, inventoryController, itemOwner, filterPanel, container, tradeMode, canSelect, canDrag, itemViewType, itemUiContext, insurance, wishlistStorage, modSlotView);
			tradingPlayerItemView.Init();
			return tradingPlayerItemView;
		}

		// Token: 0x17002A8F RID: 10895
		// (get) Token: 0x060100A7 RID: 65703 RVA: 0x00225FEE File Offset: 0x002241EE
		public override TraderClass.GStruct300? ItemPrice
		{
			get
			{
				return this.Trader.GetUserItemPrice(base.Item);
			}
		}

		// Token: 0x060100A8 RID: 65704 RVA: 0x00226001 File Offset: 0x00224201
		public override void OnPointerEnter(PointerEventData eventData)
		{
			this.HideTooltip();
			base.OnPointerEnter(eventData);
		}

		// Token: 0x060100A9 RID: 65705 RVA: 0x0060F9A0 File Offset: 0x0060DBA0
		public override void UpdateScheme()
		{
			TraderClass.GStruct300? price = this.Trader.GetUserItemPrice(base.Item);
			GClass3391 gclass = base.Item.CurrentAddress as GClass3391;
			if (gclass != null && gclass.Slot.Locked)
			{
				price = null;
			}
			base.SetPrice(price);
		}

		// Token: 0x060100AA RID: 65706 RVA: 0x0060F9F0 File Offset: 0x0060DBF0
		public override void RegisterItemView()
		{
			base.RegisterItemView();
			this.ItemController.AddItemEvent += this.method_42;
			this.ItemController.RemoveItemEvent += this.method_43;
			this.ItemController.RefreshItemEvent += this.method_44;
			this.CompositeDisposable.AddDisposable(new Action(this.method_48));
		}

		// Token: 0x060100AB RID: 65707 RVA: 0x00226010 File Offset: 0x00224210
		public void method_42(GEventArgs2 args)
		{
			if (args.Status == CommandStatus.Succeed)
			{
				this.method_45(args.Item);
			}
		}

		// Token: 0x060100AC RID: 65708 RVA: 0x00226027 File Offset: 0x00224227
		public void method_43(GEventArgs3 args)
		{
			if (args.Status == CommandStatus.Succeed)
			{
				this.method_45(args.Item);
			}
		}

		// Token: 0x060100AD RID: 65709 RVA: 0x0022603E File Offset: 0x0022423E
		public void method_44(GEventArgs18 args)
		{
			this.method_45(args.Item);
		}

		// Token: 0x060100AE RID: 65710 RVA: 0x0060FA60 File Offset: 0x0060DC60
		public void method_45(Item item)
		{
			GClass3248 gclass = base.Item as GClass3248;
			if (gclass != null && gclass.Contains(item))
			{
				this.UpdateStaticInfo();
			}
		}

		// Token: 0x060100AF RID: 65711 RVA: 0x0060FA8C File Offset: 0x0060DC8C
		public override void ShowTooltip()
		{
			string text = this.Examined ? Singleton<ItemFactoryClass>.Instance.BriefItemName(base.Item, base.Item.Name.Localized(null)) : "Unknown item".Localized(null);
			IReadOnlyList<Item> readOnlyList;
			if (this.Trader.Info.CanBuyRootItem(base.Item, out readOnlyList) && readOnlyList.Count > 0 && !this.method_46(base.Item))
			{
				this.ItemUiContext.MultiLineTooltip.Show(new GClass3843(this.method_47(base.Item, readOnlyList)));
				return;
			}
			if (this.ModSlotView)
			{
				this.ItemUiContext.Tooltip.Show(text, null, 0f, null);
				return;
			}
			base.ShowTooltip();
		}

		// Token: 0x060100B0 RID: 65712 RVA: 0x0060FB5C File Offset: 0x0060DD5C
		public bool method_46(Item item)
		{
			foreach (Item item2 in item.GetAllItems())
			{
				ArmorHolderComponent armorHolderComponent;
				ArmorComponent armorComponent;
				if (item2.TryGetItemComponent<ArmorHolderComponent>(out armorHolderComponent) || item2.TryGetItemComponent<ArmorComponent>(out armorComponent))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060100B1 RID: 65713 RVA: 0x0060FBC0 File Offset: 0x0060DDC0
		public GClass3842[] method_47(Item rootItem, IEnumerable<Item> unsellableParts)
		{
			string label = (this.ItemController == null || this.ItemController.Examined(rootItem)) ? Singleton<ItemFactoryClass>.Instance.BriefItemName(rootItem, rootItem.Name.Localized(null)) : "Unknown item".Localized(null);
			List<GClass3842> list = new List<GClass3842>
			{
				new GClass3842(label, ""),
				null
			};
			int num = 0;
			foreach (Item item in unsellableParts)
			{
				num++;
				string label2 = (this.ItemController == null || this.ItemController.Examined(item)) ? Singleton<ItemFactoryClass>.Instance.BriefItemName(item, item.Name.Localized(null)) : "Unknown item".Localized(null);
				list.Add(new GClass3842(label2, "<color=red>" + "Trader can't buy this item".Localized(null) + "</color>"));
				if (num == 10)
				{
					list.Add(new GClass3842("...", ""));
					break;
				}
			}
			return list.ToArray();
		}

		// Token: 0x060100B2 RID: 65714 RVA: 0x0022604C File Offset: 0x0022424C
		public override void HideTooltip()
		{
			base.HideTooltip();
			this.ItemUiContext.MultiLineTooltip.Close();
		}

		// Token: 0x060100B4 RID: 65716 RVA: 0x0060FCF0 File Offset: 0x0060DEF0
		[CompilerGenerated]
		public void method_48()
		{
			this.ItemController.AddItemEvent -= this.method_42;
			this.ItemController.RemoveItemEvent -= this.method_43;
			this.ItemController.RefreshItemEvent -= this.method_44;
		}

		// Token: 0x0400C48F RID: 50319
		private const int int_0 = 10;
	}
}
