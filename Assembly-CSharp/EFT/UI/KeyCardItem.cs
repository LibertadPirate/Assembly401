using System;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E57 RID: 7767
	public class KeyCardItem : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		// Token: 0x0600EEFD RID: 61181 RVA: 0x005CD280 File Offset: 0x005CB480
		public void SetItem([CanBeNull] Item item, Action<Item> onSelected)
		{
			this.action_0 = onSelected;
			this.item_0 = item;
			if (item == null)
			{
				this._name.text = "NONE";
				return;
			}
			this._name.text = item.ShortName.Localized(null);
			this.gclass929_0 = ItemViewFactory.LoadItemIcon(item, 1, false);
			this.UI.AddDisposable(this.gclass929_0.Changed.Bind(new Action(this.method_0)));
		}

		// Token: 0x0600EEFE RID: 61182 RVA: 0x005CD2FC File Offset: 0x005CB4FC
		public void method_0()
		{
			this._itemIcon.sprite = this.gclass929_0.Sprite;
			this._itemIcon.gameObject.SetActive(this.gclass929_0.Sprite != null);
			this._itemIcon.SetNativeSize();
			this.method_1(((RectTransform)base.transform).rect.size);
		}

		// Token: 0x0600EEFF RID: 61183 RVA: 0x005CD36C File Offset: 0x005CB56C
		public void method_1(Vector2 size)
		{
			RectTransform rectTransform = (RectTransform)this._itemIcon.transform;
			Vector2 sizeDelta = rectTransform.sizeDelta;
			float num = size.x / sizeDelta.x;
			float num2 = size.y / sizeDelta.y;
			if (num > 1f && num2 > 1f)
			{
				return;
			}
			float num3 = Mathf.Min(num, num2);
			rectTransform.localScale = new Vector3(num3, num3, 1f);
			rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
		}

		// Token: 0x0600EF00 RID: 61184 RVA: 0x002182BB File Offset: 0x002164BB
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			Action<Item> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this.item_0);
		}

		// Token: 0x0600EF01 RID: 61185 RVA: 0x002182D3 File Offset: 0x002164D3
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this._background.color = Color.gray;
		}

		// Token: 0x0600EF02 RID: 61186 RVA: 0x002182E5 File Offset: 0x002164E5
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this._background.color = Color.white;
		}

		// Token: 0x0400B5E2 RID: 46562
		[SerializeField]
		private CustomTextMeshProUGUI _name;

		// Token: 0x0400B5E3 RID: 46563
		[SerializeField]
		private Image _itemIcon;

		// Token: 0x0400B5E4 RID: 46564
		[SerializeField]
		private Image _background;

		// Token: 0x0400B5E5 RID: 46565
		private GClass929 gclass929_0;

		// Token: 0x0400B5E6 RID: 46566
		private Action<Item> action_0;

		// Token: 0x0400B5E7 RID: 46567
		private Item item_0;
	}
}
