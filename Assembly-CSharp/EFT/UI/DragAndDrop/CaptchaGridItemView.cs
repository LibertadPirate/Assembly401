using System;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200201B RID: 8219
	public class CaptchaGridItemView : BaseSelectableItemView
	{
		// Token: 0x17002A4C RID: 10828
		// (get) Token: 0x0600FF0E RID: 65294 RVA: 0x00224B3A File Offset: 0x00222D3A
		public override bool Examined
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600FF0F RID: 65295 RVA: 0x00224B3D File Offset: 0x00222D3D
		public static CaptchaGridItemView Create(Item item, GClass3455 sourceItemContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, ItemUiContext itemUiContext)
		{
			CaptchaGridItemView captchaGridItemView = ItemViewFactory.CreateFromPool<CaptchaGridItemView>("captcha_layout").method_38(item, sourceItemContext, rotation, itemController, itemOwner, itemUiContext);
			captchaGridItemView.Init();
			return captchaGridItemView;
		}

		// Token: 0x0600FF10 RID: 65296 RVA: 0x006099E8 File Offset: 0x00607BE8
		public CaptchaGridItemView method_38(Item item, GClass3455 sourceItemContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, ItemUiContext itemUiContext)
		{
			base.NewBaseSelectableItemView(item, sourceItemContext, rotation, itemController, itemOwner, null, null, itemUiContext, null);
			base.RectTransform.anchorMin = Vector2.zero;
			base.RectTransform.anchorMax = Vector2.zero;
			return this;
		}

		// Token: 0x0600FF11 RID: 65297 RVA: 0x00609A28 File Offset: 0x00607C28
		public override void UpdateInfo()
		{
			base.UpdateInfo();
			this.Caption.gameObject.SetActive(false);
			this.SetInscriptionVisibility(false);
			if (base.InsuredIcon != null)
			{
				base.InsuredIcon.gameObject.SetActive(false);
			}
			if (this.InsuredItemBorder != null)
			{
				this.InsuredItemBorder.gameObject.SetActive(false);
			}
			if (base.RepairBuffIcon != null)
			{
				base.RepairBuffIcon.gameObject.SetActive(false);
			}
			base.SecureIcon.gameObject.SetActive(false);
			base.LockedIcon.gameObject.SetActive(false);
			base.TogglableIcon.gameObject.SetActive(false);
			base.SetValueVisibility(false);
		}

		// Token: 0x0600FF12 RID: 65298 RVA: 0x00224B5C File Offset: 0x00222D5C
		public override void ShowTooltip()
		{
		}

		// Token: 0x0600FF13 RID: 65299 RVA: 0x00224B5E File Offset: 0x00222D5E
		public override void HideTooltip()
		{
		}

		// Token: 0x0600FF14 RID: 65300 RVA: 0x00224B60 File Offset: 0x00222D60
		public override void SetAvailability(bool available, string tooltip)
		{
		}
	}
}
