using System;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002024 RID: 8228
	public class HideoutItemView : StaticGridItemView
	{
		// Token: 0x17002A5B RID: 10843
		// (get) Token: 0x0600FF97 RID: 65431 RVA: 0x0022530B File Offset: 0x0022350B
		// (set) Token: 0x0600FF98 RID: 65432 RVA: 0x00225313 File Offset: 0x00223513
		public override ItemRotation ItemRotation
		{
			get
			{
				return this._itemRotation;
			}
			set
			{
				this._itemRotation = value;
			}
		}

		// Token: 0x0600FF99 RID: 65433 RVA: 0x0060C140 File Offset: 0x0060A340
		public static HideoutItemView Create(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderControllerClass itemController, ItemUiContext itemUiContext, InsuranceCompanyClass insurance, GClass2067 wishlist, bool modSlotView)
		{
			HideoutItemView hideoutItemView = ItemViewFactory.CreateFromPool<HideoutItemView>("hideout_layout");
			hideoutItemView.method_37(item, sourceContext, rotation, itemController, itemUiContext, insurance, wishlist, modSlotView);
			return hideoutItemView;
		}

		// Token: 0x0600FF9A RID: 65434 RVA: 0x0060C16C File Offset: 0x0060A36C
		public void method_37(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderControllerClass itemController, ItemUiContext itemUiContext, InsuranceCompanyClass insurance, GClass2067 wishlist, bool modSlotView)
		{
			base.NewGridItemView(item, sourceContext, rotation, itemController, null, null, null, itemUiContext, insurance, wishlist);
			this.bool_8 = modSlotView;
			base.Init();
		}

		// Token: 0x0600FF9B RID: 65435 RVA: 0x0022531C File Offset: 0x0022351C
		public override void UpdateRemoveError(bool ignoreMalfunctions = true)
		{
		}

		// Token: 0x0600FF9C RID: 65436 RVA: 0x0060C19C File Offset: 0x0060A39C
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

		// Token: 0x0600FF9D RID: 65437 RVA: 0x0060C218 File Offset: 0x0060A418
		public override void UpdateInfo()
		{
			base.UpdateInfo();
			this.Caption.gameObject.SetActive(this.bool_8);
			this.SetInscriptionVisibility(false);
			base.SecureIcon.gameObject.SetActive(false);
			base.LockedIcon.gameObject.SetActive(false);
			base.TogglableIcon.gameObject.SetActive(false);
			if (base.Item.StackObjectsCount <= 1)
			{
				base.SetValueVisibility(false);
			}
			ArmorComponent armorComponent;
			ArmorHolderComponent armorHolderComponent;
			if (base.Item.TryGetItemComponent<ArmorComponent>(out armorComponent) && !base.Item.TryGetItemComponent<ArmorHolderComponent>(out armorHolderComponent))
			{
				base.SetValueVisibility(true);
			}
			if (this.ItemOwner == null)
			{
				return;
			}
			foreach (GEventArgs6 beingExaminedState in this.ItemOwner.SelectEvents<GEventArgs6>(base.Item))
			{
				base.SetBeingExaminedState(beingExaminedState);
			}
		}

		// Token: 0x0600FF9E RID: 65438 RVA: 0x0022531E File Offset: 0x0022351E
		public override void OnPointerEnter(PointerEventData eventData)
		{
			base.Highlight(true);
			this.ShowTooltip();
		}

		// Token: 0x0600FF9F RID: 65439 RVA: 0x0022532D File Offset: 0x0022352D
		public override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
		{
			switch (button)
			{
			case PointerEventData.InputButton.Left:
				if (doubleClick)
				{
					base.NewContextInteractions.ExecuteInteraction(EItemInfoButton.Inspect);
				}
				return;
			case PointerEventData.InputButton.Right:
				base.ShowContextMenu(position);
				return;
			case PointerEventData.InputButton.Middle:
				base.NewContextInteractions.ExecuteInteraction(EItemInfoButton.Examine);
				return;
			default:
				return;
			}
		}

		// Token: 0x0400C3FB RID: 50171
		private bool bool_8;
	}
}
