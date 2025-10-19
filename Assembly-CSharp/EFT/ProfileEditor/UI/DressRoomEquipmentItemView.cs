using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.ProfileEditor.UI
{
	// Token: 0x0200153D RID: 5437
	public class DressRoomEquipmentItemView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x0600AC9F RID: 44191 RVA: 0x0050370C File Offset: 0x0050190C
		public void Show(Item item, Action onItemSelected)
		{
			DressRoomEquipmentItemView.Class2087 @class = new DressRoomEquipmentItemView.Class2087();
			@class.onItemSelected = onItemSelected;
			@class.dressRoomEquipmentItemView_0 = this;
			this.bool_0 = false;
			this.string_0 = item.Name.Localized(null) + " | " + item.ShortName.Localized(null);
			this._button.onClick.AddListener(new UnityAction(@class.method_0));
			@class.itemIcon = ItemViewFactory.LoadItemIcon(item, 1, false);
			this.UI.BindEvent(@class.itemIcon.Changed, new Action(@class.method_1));
		}

		// Token: 0x0600ACA0 RID: 44192 RVA: 0x001EAB87 File Offset: 0x001E8D87
		public void SetEquipped(bool equipped)
		{
			this.bool_0 = equipped;
			this.method_0(false);
		}

		// Token: 0x0600ACA1 RID: 44193 RVA: 0x005037A8 File Offset: 0x005019A8
		public void OnPointerEnter(PointerEventData eventData)
		{
			ItemUiContext.Instance.Tooltip.Show(this.string_0, null, 0.6f, null);
			this.method_0(true);
		}

		// Token: 0x0600ACA2 RID: 44194 RVA: 0x005037EC File Offset: 0x005019EC
		public void OnPointerExit(PointerEventData eventData)
		{
			if (ItemUiContext.Instance.Tooltip.Displayed)
			{
				ItemUiContext.Instance.Tooltip.Close();
			}
			if (ItemUiContext.Instance.MultiLineTooltip.Displayed)
			{
				ItemUiContext.Instance.MultiLineTooltip.Close();
			}
			this.method_0(false);
		}

		// Token: 0x0600ACA3 RID: 44195 RVA: 0x001EAB97 File Offset: 0x001E8D97
		public void method_0(bool hover = false)
		{
			this._button.image.color = (this.bool_0 ? Color.green : (hover ? Color.gray : Color.white));
		}

		// Token: 0x04008AD9 RID: 35545
		private const float float_0 = 0.6f;

		// Token: 0x04008ADA RID: 35546
		[SerializeField]
		private Image _icon;

		// Token: 0x04008ADB RID: 35547
		[SerializeField]
		private Button _button;

		// Token: 0x04008ADC RID: 35548
		private string string_0;

		// Token: 0x04008ADD RID: 35549
		private bool bool_0;

		// Token: 0x02002ED5 RID: 11989
		[CompilerGenerated]
		public class Class2087
		{
			// Token: 0x06013767 RID: 79719 RVA: 0x0024B5A5 File Offset: 0x002497A5
			public void method_0()
			{
				Action action = this.onItemSelected;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x06013768 RID: 79720 RVA: 0x0024B5B7 File Offset: 0x002497B7
			public void method_1()
			{
				this.dressRoomEquipmentItemView_0.gameObject.SetActive(this.itemIcon.Sprite != null);
				this.dressRoomEquipmentItemView_0._icon.sprite = this.itemIcon.Sprite;
			}

			// Token: 0x04010349 RID: 66377
			public Action onItemSelected;

			// Token: 0x0401034A RID: 66378
			public DressRoomEquipmentItemView dressRoomEquipmentItemView_0;

			// Token: 0x0401034B RID: 66379
			public GClass929 itemIcon;
		}
	}
}
