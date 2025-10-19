using System;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002027 RID: 8231
	public class MailTransferItemsGridItemView : GridItemView
	{
		// Token: 0x0600FFFD RID: 65533 RVA: 0x0060D714 File Offset: 0x0060B914
		public static MailTransferItemsGridItemView Create(Item item, GClass3464 sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance, GClass2067 wishlistManager)
		{
			TimeSpan value;
			return ItemViewFactory.CreateFromPool<MailTransferItemsGridItemView>("mailTransferItems_selectable_layout").method_37(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance, sourceContext.TryGetExpirationTime(item, out value) ? new TimeSpan?(value) : null, wishlistManager);
		}

		// Token: 0x0600FFFE RID: 65534 RVA: 0x0060D75C File Offset: 0x0060B95C
		public MailTransferItemsGridItemView method_37(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance, TimeSpan? timeLeft, GClass2067 wishlistManager)
		{
			this.nullable_2 = timeLeft;
			base.NewGridItemView(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance, wishlistManager);
			base.Init();
			this.method_38(this.nullable_2 != null);
			return this;
		}

		// Token: 0x0600FFFF RID: 65535 RVA: 0x0060D7A4 File Offset: 0x0060B9A4
		public void method_38(bool enable)
		{
			this._expiredTimeBackground.SetActive(enable);
			this._timeLeftText.gameObject.SetActive(enable);
			this._timeLeftText.text = ((!enable || this.nullable_2 == null) ? string.Empty : this.nullable_2.Value.ToString("hh\\:mm"));
			this.CanvasGroup.alpha = (enable ? 0.5f : 1f);
		}

		// Token: 0x06010000 RID: 65536 RVA: 0x002257F9 File Offset: 0x002239F9
		public override void OnPointerEnter(PointerEventData eventData)
		{
			base.OnPointerEnter(eventData);
			this.method_38(false);
		}

		// Token: 0x06010001 RID: 65537 RVA: 0x00225809 File Offset: 0x00223A09
		public override void OnPointerExit(PointerEventData eventData)
		{
			base.OnPointerExit(eventData);
			this.method_38(this.nullable_2 != null);
		}

		// Token: 0x0400C435 RID: 50229
		[SerializeField]
		private GameObject _expiredTimeBackground;

		// Token: 0x0400C436 RID: 50230
		[SerializeField]
		private TMP_Text _timeLeftText;

		// Token: 0x0400C437 RID: 50231
		private TimeSpan? nullable_2;
	}
}
