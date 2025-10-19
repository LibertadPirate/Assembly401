using System;
using EFT.Communications;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002030 RID: 8240
	public class SelectableItemView : BaseSelectableItemView
	{
		// Token: 0x17002A87 RID: 10887
		// (get) Token: 0x0601004E RID: 65614 RVA: 0x00225C1A File Offset: 0x00223E1A
		public Image SelectedMarkBack
		{
			get
			{
				return this._selectedMarkBack;
			}
		}

		// Token: 0x0601004F RID: 65615 RVA: 0x0060E678 File Offset: 0x0060C878
		public static SelectableItemView Create(Item item, GClass3455 sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
		{
			SelectableItemView selectableItemView = ItemViewFactory.CreateFromPool<SelectableItemView>("selectable_layout").NewSelectableItemView(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance);
			selectableItemView.Init();
			return selectableItemView;
		}

		// Token: 0x06010050 RID: 65616 RVA: 0x0060E6A8 File Offset: 0x0060C8A8
		public SelectableItemView NewSelectableItemView(Item item, GClass3455 sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
		{
			base.NewBaseSelectableItemView(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance);
			return this;
		}

		// Token: 0x06010051 RID: 65617 RVA: 0x00225C22 File Offset: 0x00223E22
		public override void SetItemSelected(bool selected)
		{
			if (!this.bool_8)
			{
				return;
			}
			base.SetItemSelected(selected);
		}

		// Token: 0x06010052 RID: 65618 RVA: 0x0060E6CC File Offset: 0x0060C8CC
		public override void OnPointerEnter(PointerEventData eventData)
		{
			if (!string.IsNullOrEmpty(this.string_1))
			{
				this.ItemUiContext.Tooltip.Show(this.string_1, null, 0f, null);
				return;
			}
			base.OnPointerEnter(eventData);
		}

		// Token: 0x06010053 RID: 65619 RVA: 0x00225C34 File Offset: 0x00223E34
		public override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
		{
			if (!this.bool_8 && button == PointerEventData.InputButton.Left)
			{
				NotificationManagerClass.DisplaySingletonWarningNotification(this.string_1.Localized(null), ENotificationDurationType.Default);
				return;
			}
			base.OnClick(button, position, doubleClick);
		}

		// Token: 0x06010054 RID: 65620 RVA: 0x0060E71C File Offset: 0x0060C91C
		public override void SetAvailability(bool available, string tooltip)
		{
			if (base.Item.PinLockState == EItemPinLockState.Locked)
			{
				this.string_1 = new InteractionsHandlerClass.GClass1606(base.Item).GetLocalizedDescription();
				this.bool_8 = false;
			}
			else if (base.Item.IsNotEmpty())
			{
				this.bool_8 = false;
				this.string_1 = "ragfair/container_must_be_empty_notification".Localized(null);
			}
			else
			{
				this.bool_8 = available;
				this.string_1 = tooltip;
			}
			this.CanvasGroup.SetUnlockStatus(this.bool_8, false);
			this._unavailableBorder.SetActive(!this.bool_8);
			this._selectedMarkBack.color = (this.bool_8 ? Color.white : Color.red);
		}

		// Token: 0x06010055 RID: 65621 RVA: 0x0060E7D0 File Offset: 0x0060C9D0
		public override void UpdateScale()
		{
			this.MainImage.preserveAspect = true;
			RectTransform rectTransform = this.MainImage.rectTransform;
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
			rectTransform.anchoredPosition = new Vector2(0.5f, 0.5f);
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.offsetMin = Vector2.zero;
			rectTransform.offsetMax = Vector2.zero;
		}

		// Token: 0x0400C45C RID: 50268
		[SerializeField]
		private Image _selectedMarkBack;

		// Token: 0x0400C45D RID: 50269
		[SerializeField]
		private GameObject _unavailableBorder;

		// Token: 0x0400C45E RID: 50270
		private bool bool_8;

		// Token: 0x0400C45F RID: 50271
		private string string_1;
	}
}
