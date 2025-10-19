using System;
using System.Collections;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E33 RID: 7731
	[UsedImplicitly]
	public class InfoWindow : Window<GClass3829>, IOnItemAdded, GInterface179, IOnItemRemoved, GInterface186
	{
		// Token: 0x0600ED25 RID: 60709 RVA: 0x005C3D94 File Offset: 0x005C1F94
		public GClass3829 Show(ItemContextAbstractClass itemContext, IItemOwner itemController, TraderClass trader, ItemUiContext itemUiContext, ItemInfoInteractionsAbstractClass<EItemInfoButton> contextInteractions)
		{
			base.Show();
			this.ShowGameObject(false);
			this.itemContextAbstractClass = itemContext.CreateChild(itemContext.Item);
			this.UI.AddDisposable<ItemContextAbstractClass>(this.itemContextAbstractClass);
			this.item_0 = this.itemContextAbstractClass.Item;
			this.iitemOwner_0 = this.item_0.Owner;
			IItemOwner itemOwner = this.iitemOwner_0;
			if (itemOwner != null)
			{
				itemOwner.RegisterView(this);
			}
			this.traderClass = trader;
			if (this.traderClass != null)
			{
				this.UI.AddDisposable(this.traderClass.AssortmentChanged.Bind(new Action(this.method_2)));
			}
			itemUiContext.InitSpecificationPanel(this._itemSpecificationPanel, this.itemContextAbstractClass, contextInteractions);
			this.method_4();
			this.itemContextAbstractClass.OnCloseDependentWindow += this.Close;
			return base.WindowContext;
		}

		// Token: 0x0600ED26 RID: 60710 RVA: 0x00216D59 File Offset: 0x00214F59
		public void method_2()
		{
			if (this.traderClass.CurrentAssortment != null)
			{
				this.traderClass.CurrentAssortment.ItemPrepared += this.method_3;
			}
		}

		// Token: 0x0600ED27 RID: 60711 RVA: 0x00216D84 File Offset: 0x00214F84
		public void method_3(Item item)
		{
			if (item == this.item_0)
			{
				this.Close();
			}
		}

		// Token: 0x0600ED28 RID: 60712 RVA: 0x005C3E78 File Offset: 0x005C2078
		public void OnItemAdded(GEventArgs2 eventArgs)
		{
			GClass3391 gclass = eventArgs.To as GClass3391;
			if (eventArgs.Status == CommandStatus.Succeed && gclass != null)
			{
				if (eventArgs.Item == this.item_0)
				{
					this.Close();
				}
				return;
			}
		}

		// Token: 0x0600ED29 RID: 60713 RVA: 0x00216D95 File Offset: 0x00214F95
		public void OnItemRemoved(GEventArgs3 eventArgs)
		{
			if (eventArgs.Item == this.item_0 && eventArgs.Status == CommandStatus.Succeed)
			{
				this.Close();
			}
		}

		// Token: 0x0600ED2A RID: 60714 RVA: 0x00216DB4 File Offset: 0x00214FB4
		public void OnRefreshItem(GEventArgs18 obj)
		{
			this.method_4();
		}

		// Token: 0x0600ED2B RID: 60715 RVA: 0x005C3EB4 File Offset: 0x005C20B4
		public void method_4()
		{
			if (this._tagColor == null || this._tagName == null)
			{
				return;
			}
			TagComponent itemComponent = this.item_0.GetItemComponent<TagComponent>();
			if (itemComponent != null && !string.IsNullOrEmpty(itemComponent.Name))
			{
				this._tagColor.gameObject.SetActive(true);
				this._tagColor.color = EditTagWindow.GetColor(itemComponent.Color);
				this._tagName.text = itemComponent.Name;
				base.StartCoroutine(this.method_5());
				return;
			}
			this._tagColor.gameObject.SetActive(false);
		}

		// Token: 0x0600ED2C RID: 60716 RVA: 0x00216DBC File Offset: 0x00214FBC
		public IEnumerator method_5()
		{
			InfoWindow.Class2881 @class = new InfoWindow.Class2881(0);
			@class.infoWindow_0 = this;
			return @class;
		}

		// Token: 0x0600ED2D RID: 60717 RVA: 0x005C3F54 File Offset: 0x005C2154
		public override void Close()
		{
			this.itemContextAbstractClass.OnCloseDependentWindow -= this.Close;
			TraderClass traderClass = this.traderClass;
			if (((traderClass != null) ? traderClass.CurrentAssortment : null) != null)
			{
				this.traderClass.CurrentAssortment.ItemPrepared -= this.method_3;
			}
			IItemOwner itemOwner = this.iitemOwner_0;
			if (itemOwner != null)
			{
				itemOwner.UnregisterView(this);
			}
			this._itemSpecificationPanel.Close();
			GClass3746.SetCursor(ECursorType.Idle);
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuInspectorWindowClose);
			base.Close();
			this.itemContextAbstractClass = null;
			this.iitemOwner_0 = null;
			this.item_0 = null;
		}

		// Token: 0x0400B41E RID: 46110
		private const float float_0 = 40f;

		// Token: 0x0400B41F RID: 46111
		private const float float_1 = 12f;

		// Token: 0x0400B420 RID: 46112
		[SerializeField]
		private ItemSpecificationPanel _itemSpecificationPanel;

		// Token: 0x0400B421 RID: 46113
		[SerializeField]
		private TextMeshProUGUI _tagName;

		// Token: 0x0400B422 RID: 46114
		[SerializeField]
		private Image _tagColor;

		// Token: 0x0400B423 RID: 46115
		private Item item_0;

		// Token: 0x0400B424 RID: 46116
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400B425 RID: 46117
		private IItemOwner iitemOwner_0;

		// Token: 0x0400B426 RID: 46118
		private TraderClass traderClass;
	}
}
