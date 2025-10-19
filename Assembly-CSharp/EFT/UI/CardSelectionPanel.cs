using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E56 RID: 7766
	public class CardSelectionPanel : UIElement
	{
		// Token: 0x0600EEF2 RID: 61170 RVA: 0x0021822C File Offset: 0x0021642C
		public void Awake()
		{
			this._dropdownButton.onClick.AddListener(new UnityAction(this.method_4));
			this.bool_0 = false;
		}

		// Token: 0x0600EEF3 RID: 61171 RVA: 0x005CD080 File Offset: 0x005CB280
		public void Show(Item currentSelectedCard, Item[] availableCards, Action<Item> cardSelected)
		{
			this.action_0 = cardSelected;
			if (availableCards != null && availableCards.Length >= 1)
			{
				this._noCardTooltip.SetActive(false);
				this.UI.AddDisposable<GClass3823<Item, KeyCardItem>>(new GClass3823<Item, KeyCardItem>(new GClass1628<Item>(availableCards), this._cardItemPrefab, this._container, new Action<Item, KeyCardItem>(this.method_6)));
			}
			else
			{
				this._noCardTooltip.SetActive(true);
			}
			this.item_0 = currentSelectedCard;
			this.method_1(currentSelectedCard);
		}

		// Token: 0x0600EEF4 RID: 61172 RVA: 0x00218251 File Offset: 0x00216451
		public void method_0(Item item)
		{
			this.method_5(false);
			if (item == this.item_0)
			{
				return;
			}
			this.item_0 = item;
			Action<Item> action = this.action_0;
			if (action != null)
			{
				action(item);
			}
			this.method_1(item);
		}

		// Token: 0x0600EEF5 RID: 61173 RVA: 0x005CD0F4 File Offset: 0x005CB2F4
		public void method_1(Item item)
		{
			if (item != null)
			{
				this.gclass929_0 = ItemViewFactory.LoadItemIcon(item, 1, false);
				this.UI.AddDisposable(this.gclass929_0.Changed.Bind(new Action(this.method_2)));
				return;
			}
			this._selectedItemIcon.sprite = this._emptyIcon;
		}

		// Token: 0x0600EEF6 RID: 61174 RVA: 0x005CD14C File Offset: 0x005CB34C
		public void method_2()
		{
			this._selectedItemIcon.sprite = this.gclass929_0.Sprite;
			this._selectedItemIcon.gameObject.SetActive(this.gclass929_0.Sprite != null);
			this._selectedItemIcon.SetNativeSize();
			this.method_3(((RectTransform)base.transform).rect.size);
		}

		// Token: 0x0600EEF7 RID: 61175 RVA: 0x005CD1BC File Offset: 0x005CB3BC
		public void method_3(Vector2 size)
		{
			Vector2 sizeDelta = ((RectTransform)this._selectedItemIcon.transform).sizeDelta;
			float num = size.x / sizeDelta.x;
			float num2 = size.y / sizeDelta.y;
			if (num > 1f && num2 > 1f)
			{
				return;
			}
			float num3 = Mathf.Min(num, num2);
			this._selectedItemIcon.rectTransform.localScale = new Vector3(num3, num3, 1f);
		}

		// Token: 0x0600EEF8 RID: 61176 RVA: 0x00218284 File Offset: 0x00216484
		public void method_4()
		{
			this.method_5(!this.bool_0);
		}

		// Token: 0x0600EEF9 RID: 61177 RVA: 0x005CD230 File Offset: 0x005CB430
		public void method_5(bool isOpen)
		{
			this.bool_0 = isOpen;
			this._container.gameObject.SetActive(this.bool_0);
			this._dropdownButton.image.sprite = (this.bool_0 ? this._closeButtonIcon : this._openButtonIcon);
		}

		// Token: 0x0600EEFA RID: 61178 RVA: 0x00218295 File Offset: 0x00216495
		public void Hide()
		{
			this.method_5(false);
		}

		// Token: 0x0600EEFC RID: 61180 RVA: 0x002182A6 File Offset: 0x002164A6
		[CompilerGenerated]
		public void method_6(Item item, KeyCardItem view)
		{
			view.SetItem(item, new Action<Item>(this.method_0));
		}

		// Token: 0x0400B5D6 RID: 46550
		[SerializeField]
		private Image _selectedItemIcon;

		// Token: 0x0400B5D7 RID: 46551
		[SerializeField]
		private Sprite _emptyIcon;

		// Token: 0x0400B5D8 RID: 46552
		[SerializeField]
		private GameObject _noCardTooltip;

		// Token: 0x0400B5D9 RID: 46553
		[SerializeField]
		private Button _dropdownButton;

		// Token: 0x0400B5DA RID: 46554
		[SerializeField]
		private Sprite _closeButtonIcon;

		// Token: 0x0400B5DB RID: 46555
		[SerializeField]
		private Sprite _openButtonIcon;

		// Token: 0x0400B5DC RID: 46556
		[SerializeField]
		private RectTransform _container;

		// Token: 0x0400B5DD RID: 46557
		[SerializeField]
		private KeyCardItem _cardItemPrefab;

		// Token: 0x0400B5DE RID: 46558
		private Item item_0;

		// Token: 0x0400B5DF RID: 46559
		private Action<Item> action_0;

		// Token: 0x0400B5E0 RID: 46560
		private bool bool_0;

		// Token: 0x0400B5E1 RID: 46561
		private GClass929 gclass929_0;
	}
}
