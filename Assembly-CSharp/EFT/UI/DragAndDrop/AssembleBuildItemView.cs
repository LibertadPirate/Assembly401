using System;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002019 RID: 8217
	public class AssembleBuildItemView : StaticGridItemView
	{
		// Token: 0x17002A4A RID: 10826
		// (get) Token: 0x0600FEFA RID: 65274 RVA: 0x00224A43 File Offset: 0x00222C43
		// (set) Token: 0x0600FEFB RID: 65275 RVA: 0x00224A4B File Offset: 0x00222C4B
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

		// Token: 0x0600FEFC RID: 65276 RVA: 0x006097FC File Offset: 0x006079FC
		public void Show(Item item, ItemRotation rotation, TraderControllerClass inventoryController, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
		{
			base.NewGridItemView(item, new GClass3450(EItemViewType.WeaponModdingSimple), rotation, inventoryController, inventoryController, null, null, itemUiContext, insurance, null).Init();
			foreach (GEventArgs6 beingExaminedState in this.ItemOwner.SelectEvents<GEventArgs6>(base.Item))
			{
				base.SetBeingExaminedState(beingExaminedState);
			}
		}

		// Token: 0x0600FEFD RID: 65277 RVA: 0x00609874 File Offset: 0x00607A74
		public override void UpdateScale()
		{
			Vector2 sizeDelta = this.MainImage.rectTransform.sizeDelta;
			float x = sizeDelta.x;
			float y = sizeDelta.y;
			float num = Mathf.Min(64f / x, 64f / y);
			this.MainImage.rectTransform.sizeDelta = new Vector2(x * num, y * num);
		}

		// Token: 0x0600FEFE RID: 65278 RVA: 0x00224A54 File Offset: 0x00222C54
		public override string GetErrorText()
		{
			return null;
		}

		// Token: 0x0600FEFF RID: 65279 RVA: 0x00224A57 File Offset: 0x00222C57
		public override void SetItemValue(GridItemView.EItemValueFormat format, bool display, string color, object arg1, object arg2 = null, string color2 = null)
		{
		}

		// Token: 0x0600FF00 RID: 65280 RVA: 0x006098D0 File Offset: 0x00607AD0
		public override void UpdateInfo()
		{
			base.UpdateInfo();
			this.Caption.gameObject.SetActive(false);
			this.SetInscriptionVisibility(false);
			base.SecureIcon.gameObject.SetActive(false);
			base.LockedIcon.gameObject.SetActive(false);
			base.TogglableIcon.gameObject.SetActive(false);
		}

		// Token: 0x0600FF01 RID: 65281 RVA: 0x00224A59 File Offset: 0x00222C59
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
	}
}
