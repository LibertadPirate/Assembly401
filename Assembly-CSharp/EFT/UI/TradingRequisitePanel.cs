using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001F1F RID: 7967
	public class TradingRequisitePanel : ItemOnGrid, global::IContainer, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x0600F55B RID: 62811 RVA: 0x0021D383 File Offset: 0x0021B583
		public void Awake()
		{
			HoverTrigger orAddComponent = this.Icon.gameObject.GetOrAddComponent<HoverTrigger>();
			orAddComponent.OnHoverStart += this.method_1;
			orAddComponent.OnHoverEnd += this.method_2;
		}

		// Token: 0x0600F55C RID: 62812 RVA: 0x0021D3B8 File Offset: 0x0021B5B8
		public override void Close()
		{
			base.Close();
			ItemContextAbstractClass itemContextAbstractClass = this.itemContextAbstractClass;
			if (itemContextAbstractClass != null)
			{
				itemContextAbstractClass.Dispose();
			}
			this.itemContextAbstractClass = null;
		}

		// Token: 0x0600F55D RID: 62813 RVA: 0x005E80D4 File Offset: 0x005E62D4
		public void Show(GClass2571 requisite, TraderAssortmentControllerClass trader)
		{
			this.gclass2571_0 = requisite;
			this.traderAssortmentControllerClass = trader;
			this.itemUiContext_0 = ItemUiContext.Instance;
			this.simpleTooltip_0 = this.itemUiContext_0.Tooltip;
			this.itemContextAbstractClass = new GClass3453(this.gclass2571_0.RequiredItem, EItemViewType.Handbook);
			base.Show(requisite.RequiredItem, true, true);
			this.UI.BindEvent(requisite.PreparedChanged, new Action(this.method_0));
			this.UI.BindEvent(trader.QuantityChanged, new Action(this.method_0));
		}

		// Token: 0x0600F55E RID: 62814 RVA: 0x005E816C File Offset: 0x005E636C
		public void method_0()
		{
			int preparedItemsCount = this.gclass2571_0.PreparedItemsCount;
			this.Icon.color = ((preparedItemsCount > 0) ? Color.white : new Color(1f, 1f, 1f, 0.3f));
			int requiredItemsCount = this.gclass2571_0.RequiredItemsCount;
			bool flag = requiredItemsCount != 1;
			this._count.gameObject.SetActive(flag);
			if (flag)
			{
				this._count.text = ((requiredItemsCount >= int.MaxValue || requiredItemsCount < 0) ? "A LOT".Localized(null) : string.Concat(new string[]
				{
					"<color=#dadabc>",
					preparedItemsCount.ToString(),
					"/",
					requiredItemsCount.ToString(),
					"</color>"
				}));
			}
			bool isDogtagRequired;
			if (isDogtagRequired = this.gclass2571_0.IsDogtagRequired)
			{
				this._dogtagLevel.text = "LVLKILLLIST".Localized(null) + " " + this.gclass2571_0.Level.ToString();
				this._dogtagSide.text = this.gclass2571_0.Side.ToString().Localized(null);
			}
			this._dogtagLevel.gameObject.SetActive(isDogtagRequired);
			this._dogtagSide.gameObject.SetActive(isDogtagRequired && this.gclass2571_0.Side != EDogtagExchangeSide.Any);
			bool enough = this.gclass2571_0.Enough;
			this._yesCheck.SetActive(enough);
			this._noCheck.SetActive(!enough);
		}

		// Token: 0x0600F55F RID: 62815 RVA: 0x0021D3D8 File Offset: 0x0021B5D8
		public void HighlightItemViewPosition(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, bool preview)
		{
		}

		// Token: 0x0600F560 RID: 62816 RVA: 0x0021D3DA File Offset: 0x0021B5DA
		public void DisableHighlight()
		{
		}

		// Token: 0x0600F561 RID: 62817 RVA: 0x0021D3DC File Offset: 0x0021B5DC
		public void DragStarted()
		{
		}

		// Token: 0x0600F562 RID: 62818 RVA: 0x0021D3DE File Offset: 0x0021B5DE
		public void DragCancelled()
		{
		}

		// Token: 0x0600F563 RID: 62819 RVA: 0x005E8304 File Offset: 0x005E6504
		public bool CanAccept(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, out GStruct153 operation)
		{
			Item item = itemContext.Item;
			operation = default(GStruct153);
			return !this.gclass2571_0.Enough && this.gclass2571_0.IsRequired(item) && item.IsExchangeable(true) && !this.traderAssortmentControllerClass.CurrentRequisites.IsPreparedForTrade(item);
		}

		// Token: 0x0600F564 RID: 62820 RVA: 0x0021D3E0 File Offset: 0x0021B5E0
		public bool CanDrag(ItemContextAbstractClass itemContext)
		{
			return false;
		}

		// Token: 0x0600F565 RID: 62821 RVA: 0x0021D3E3 File Offset: 0x0021B5E3
		public Task AcceptItem(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext)
		{
			this.gclass2571_0.PrepareItem(itemContext.Item);
			return Task.CompletedTask;
		}

		// Token: 0x0600F566 RID: 62822 RVA: 0x0021D3FB File Offset: 0x0021B5FB
		public void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Right)
			{
				this.itemUiContext_0.ShowContextMenu(this.itemContextAbstractClass, eventData.pressPosition);
			}
		}

		// Token: 0x0600F568 RID: 62824 RVA: 0x005E835C File Offset: 0x005E655C
		[CompilerGenerated]
		public void method_1(PointerEventData arg)
		{
			if (this.gclass2571_0.IsDogtagRequired)
			{
				this.simpleTooltip_0.Show(string.Concat(new string[]
				{
					"Dogtag".Localized(null),
					" ≥ ",
					this.gclass2571_0.Level.ToString(),
					" ",
					"LVLKILLLIST".Localized(null),
					((this.gclass2571_0.Side != EDogtagExchangeSide.Any) ? (", " + this.gclass2571_0.Side.ToString()) : "").ToUpper()
				}), null, 0f, null);
				return;
			}
			this.simpleTooltip_0.Show(this.gclass2571_0.RequiredItem.ShortName.Localized(null), null, 0f, null);
		}

		// Token: 0x0600F569 RID: 62825 RVA: 0x0021D425 File Offset: 0x0021B625
		[CompilerGenerated]
		public void method_2(PointerEventData arg)
		{
			if (this.simpleTooltip_0 != null)
			{
				this.simpleTooltip_0.Close();
			}
		}

		// Token: 0x0400BC44 RID: 48196
		[SerializeField]
		private CustomTextMeshProUGUI _count;

		// Token: 0x0400BC45 RID: 48197
		[SerializeField]
		private CustomTextMeshProUGUI _dogtagLevel;

		// Token: 0x0400BC46 RID: 48198
		[SerializeField]
		private CustomTextMeshProUGUI _dogtagSide;

		// Token: 0x0400BC47 RID: 48199
		[SerializeField]
		private GameObject _yesCheck;

		// Token: 0x0400BC48 RID: 48200
		[SerializeField]
		private GameObject _noCheck;

		// Token: 0x0400BC49 RID: 48201
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400BC4A RID: 48202
		private GClass2571 gclass2571_0;

		// Token: 0x0400BC4B RID: 48203
		private TraderAssortmentControllerClass traderAssortmentControllerClass;

		// Token: 0x0400BC4C RID: 48204
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400BC4D RID: 48205
		private ItemContextAbstractClass itemContextAbstractClass;
	}
}
