using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.ProfileEditor.UI
{
	// Token: 0x0200153E RID: 5438
	public class EquipmentItemPanel : UIElement
	{
		// Token: 0x0600ACA5 RID: 44197 RVA: 0x001EABCF File Offset: 0x001E8DCF
		public static string smethod_0(Item x)
		{
			if (x != null)
			{
				return x.ShortName.Localized(null);
			}
			return "EMPTY";
		}

		// Token: 0x0600ACA6 RID: 44198 RVA: 0x00503840 File Offset: 0x00501A40
		public void Show(string profileName, Item equipped, Item[] items, Action<Item> onItemSelected)
		{
			EquipmentItemPanel.Class2088 @class = new EquipmentItemPanel.Class2088();
			@class.equipmentItemPanel_0 = this;
			@class.profileName = profileName;
			@class.items = items;
			@class.onItemSelected = onItemSelected;
			base.ShowGameObject();
			this._caption.text = @class.profileName + ":";
			this.Equip(equipped);
			this._button.onClick.AddListener(new UnityAction(@class.method_0));
		}

		// Token: 0x0600ACA7 RID: 44199 RVA: 0x001EABE6 File Offset: 0x001E8DE6
		public void Equip(Item item)
		{
			this.item_0 = item;
			this._buttonLabel.text = EquipmentItemPanel.smethod_0(this.item_0);
			this._selector.Equip(this.item_0);
		}

		// Token: 0x04008ADE RID: 35550
		[SerializeField]
		private CustomTextMeshProUGUI _caption;

		// Token: 0x04008ADF RID: 35551
		[SerializeField]
		private Button _button;

		// Token: 0x04008AE0 RID: 35552
		[SerializeField]
		private CustomTextMeshProUGUI _buttonLabel;

		// Token: 0x04008AE1 RID: 35553
		[SerializeField]
		private SimpleEquipmentItemSelector _selector;

		// Token: 0x04008AE2 RID: 35554
		private Item item_0;

		// Token: 0x02002ED6 RID: 11990
		[CompilerGenerated]
		public class Class2088
		{
			// Token: 0x0601376A RID: 79722 RVA: 0x0024B5FD File Offset: 0x002497FD
			public void method_0()
			{
				this.equipmentItemPanel_0._selector.Show(this.profileName, this.equipmentItemPanel_0.item_0, this.items, this.onItemSelected);
			}

			// Token: 0x0401034C RID: 66380
			public EquipmentItemPanel equipmentItemPanel_0;

			// Token: 0x0401034D RID: 66381
			public string profileName;

			// Token: 0x0401034E RID: 66382
			public Item[] items;

			// Token: 0x0401034F RID: 66383
			public Action<Item> onItemSelected;
		}
	}
}
