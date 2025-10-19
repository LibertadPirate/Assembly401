using System;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E07 RID: 7687
	public class SelectingItemView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		// Token: 0x0600EBC9 RID: 60361 RVA: 0x005BF0A4 File Offset: 0x005BD2A4
		public void SetItem([CanBeNull] Item item, Action<Item> onSelected)
		{
			this.action_0 = onSelected;
			this.item_0 = item;
			if (item == null)
			{
				this._name.text = "EMPTY_SLOT".Localized(null);
				this._details.text = string.Empty;
				this._foundInRaid.SetActive(false);
				return;
			}
			this._name.text = item.ShortName.Localized(null);
			this.gclass929_0 = ItemViewFactory.LoadItemIcon(item, 1, false);
			this._foundInRaid.SetActive(item.MarkedAsSpawnedInSession);
			bool flag = item.PinLockState == EItemPinLockState.Locked;
			this._lockedIcon.gameObject.SetActive(flag);
			this._canvasGroup.SetUnlockStatus(!flag, true);
			this.UI.AddDisposable(this.gclass929_0.Changed.Bind(new Action(this.method_0)));
		}

		// Token: 0x0600EBCA RID: 60362 RVA: 0x00215AC5 File Offset: 0x00213CC5
		public void SetDetails(string details)
		{
			this._details.text = details;
		}

		// Token: 0x0600EBCB RID: 60363 RVA: 0x005BF180 File Offset: 0x005BD380
		public void method_0()
		{
			this._itemIcon.sprite = this.gclass929_0.Sprite;
			this._itemIcon.gameObject.SetActive(this.gclass929_0.Sprite != null);
			this._itemIcon.SetNativeSize();
			this.method_1(((RectTransform)base.transform).rect.size);
		}

		// Token: 0x0600EBCC RID: 60364 RVA: 0x005BF1F0 File Offset: 0x005BD3F0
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

		// Token: 0x0600EBCD RID: 60365 RVA: 0x00215AD3 File Offset: 0x00213CD3
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			Action<Item> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this.item_0);
		}

		// Token: 0x0600EBCE RID: 60366 RVA: 0x00215AEB File Offset: 0x00213CEB
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this._background.color = Color.gray;
		}

		// Token: 0x0600EBCF RID: 60367 RVA: 0x00215AFD File Offset: 0x00213CFD
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this._background.color = Color.white;
		}

		// Token: 0x0400B36E RID: 45934
		private const string string_0 = "EMPTY_SLOT";

		// Token: 0x0400B36F RID: 45935
		[SerializeField]
		private CustomTextMeshProUGUI _name;

		// Token: 0x0400B370 RID: 45936
		[SerializeField]
		private CustomTextMeshProUGUI _details;

		// Token: 0x0400B371 RID: 45937
		[SerializeField]
		private Image _itemIcon;

		// Token: 0x0400B372 RID: 45938
		[SerializeField]
		private Image _background;

		// Token: 0x0400B373 RID: 45939
		[SerializeField]
		private GameObject _foundInRaid;

		// Token: 0x0400B374 RID: 45940
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400B375 RID: 45941
		[SerializeField]
		private GameObject _lockedIcon;

		// Token: 0x0400B376 RID: 45942
		private GClass929 gclass929_0;

		// Token: 0x0400B377 RID: 45943
		private Action<Item> action_0;

		// Token: 0x0400B378 RID: 45944
		private Item item_0;
	}
}
