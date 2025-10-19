using System;
using EFT.Communications;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002031 RID: 8241
	public class SelectableSlotItemView : StaticSlotItemView
	{
		// Token: 0x06010057 RID: 65623 RVA: 0x0060E84C File Offset: 0x0060CA4C
		public static SlotItemView Create(Item item, ItemContextAbstractClass sourceContext, TraderControllerClass itemController, IItemOwner itemOwner, ItemUiContext itemUiContext, SkillManager skills, InsuranceCompanyClass insurance)
		{
			SelectableSlotItemView selectableSlotItemView = ItemViewFactory.CreateFromPool<SelectableSlotItemView>("slot_selectable_layout").NewSelectableSlotItemView(item, sourceContext, ItemRotation.Horizontal, itemController, itemOwner, itemUiContext, skills, insurance);
			selectableSlotItemView.Init();
			return selectableSlotItemView;
		}

		// Token: 0x06010058 RID: 65624 RVA: 0x0060E87C File Offset: 0x0060CA7C
		public SelectableSlotItemView NewSelectableSlotItemView(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, ItemUiContext itemUiContext, SkillManager skills, InsuranceCompanyClass insurance)
		{
			base.NewSlotItemView(item, sourceContext, rotation, itemController, itemOwner, itemUiContext, skills, insurance, itemUiContext.WishlistManager);
			this.gclass3455_1 = (GClass3455)base.ItemContext;
			string tooltip;
			this.method_41(this.gclass3455_1.IsActive(out tooltip), tooltip);
			return this;
		}

		// Token: 0x06010059 RID: 65625 RVA: 0x00225C65 File Offset: 0x00223E65
		public void method_41(bool available, string tooltip)
		{
			this.bool_12 = available;
			this._tooltipText = tooltip;
			this.CanvasGroup.SetUnlockStatus(this.bool_12, false);
		}

		// Token: 0x0601005A RID: 65626 RVA: 0x00225C87 File Offset: 0x00223E87
		public override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
		{
			if (button != PointerEventData.InputButton.Left)
			{
				if (button != PointerEventData.InputButton.Right)
				{
					return;
				}
				base.ShowContextMenu(position);
				return;
			}
			else
			{
				if (this.bool_12)
				{
					this.gclass3455_1.ToggleSelection();
					return;
				}
				NotificationManagerClass.DisplayWarningNotification(this._tooltipText, ENotificationDurationType.Default);
				return;
			}
		}

		// Token: 0x0601005B RID: 65627 RVA: 0x0060E8CC File Offset: 0x0060CACC
		public override void UpdateStaticInfo()
		{
			this.RefreshIcon();
			this.BackgroundColor = this._backgroundColor;
			this.BackgroundColor.a = 0.3019608f;
			base.UpdateColor();
			this.OriginalBackgroundColor = this.BackgroundColor;
			this.Animator.Init(this.OriginalBackgroundColor);
			this.SetInscription(string.Empty);
			this.SetInscriptionVisibility(false);
			base.ItemViewStats.SetStaticInfo(base.Item, this.Examined);
		}

		// Token: 0x17002A88 RID: 10888
		// (get) Token: 0x0601005C RID: 65628 RVA: 0x00225CB9 File Offset: 0x00223EB9
		// (set) Token: 0x0601005D RID: 65629 RVA: 0x00225CC1 File Offset: 0x00223EC1
		public override ItemRotation ItemRotation
		{
			get
			{
				return this._itemRotation;
			}
			set
			{
			}
		}

		// Token: 0x0601005E RID: 65630 RVA: 0x0060E948 File Offset: 0x0060CB48
		public override void OnPointerEnter(PointerEventData eventData)
		{
			if (!string.IsNullOrEmpty(this._tooltipText))
			{
				this.ItemUiContext.Tooltip.Show(this._tooltipText.SetColor(Color.red), null, 0f, null);
				return;
			}
			base.OnPointerEnter(eventData);
		}

		// Token: 0x0601005F RID: 65631 RVA: 0x00225CC3 File Offset: 0x00223EC3
		public override void Kill()
		{
			base.Kill();
			this.gclass3455_1 = null;
		}

		// Token: 0x0400C460 RID: 50272
		private GClass3455 gclass3455_1;

		// Token: 0x0400C461 RID: 50273
		private bool bool_12;

		// Token: 0x0400C462 RID: 50274
		protected string _tooltipText = string.Empty;

		// Token: 0x0400C463 RID: 50275
		protected Color _backgroundColor = new Color(0.098f, 0.113f, 0.117f, 1f);
	}
}
