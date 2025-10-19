using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EA4 RID: 7844
	public class EquipmentTab : UIElement
	{
		// Token: 0x0600F1D2 RID: 61906 RVA: 0x005D89C8 File Offset: 0x005D6BC8
		public virtual void Awake()
		{
			this._slotViews = new Dictionary<EquipmentSlot, SlotView>
			{
				{
					EquipmentSlot.Scabbard,
					this._scabbardSlot
				},
				{
					EquipmentSlot.Holster,
					this._holsterSlot
				},
				{
					EquipmentSlot.FirstPrimaryWeapon,
					this._primaryWeaponSlot
				},
				{
					EquipmentSlot.SecondPrimaryWeapon,
					this._seconaryWeaponSlot
				},
				{
					EquipmentSlot.Eyewear,
					this._eyewearSlot
				},
				{
					EquipmentSlot.FaceCover,
					this._faceCoverSlot
				},
				{
					EquipmentSlot.Headwear,
					this._headwearSlot
				},
				{
					EquipmentSlot.Earpiece,
					this._earpieceSlot
				},
				{
					EquipmentSlot.ArmorVest,
					this._armorSlot
				},
				{
					EquipmentSlot.ArmBand,
					this._armbandSlot
				},
				{
					EquipmentSlot.Dogtag,
					this._dogTagSlot
				}
			};
		}

		// Token: 0x0600F1D3 RID: 61907 RVA: 0x005D8A78 File Offset: 0x005D6C78
		public void Show(ItemContextAbstractClass equipmentContext, InventoryEquipment equipment, InventoryController inventoryController, SkillManager skills, InsuranceCompanyClass insurance, bool inRaid)
		{
			this.UI.Dispose();
			ItemUiContext instance = ItemUiContext.Instance;
			this.inventoryController_0 = inventoryController;
			this.inventoryEquipment_0 = equipment;
			base.ShowGameObject();
			foreach (KeyValuePair<EquipmentSlot, SlotView> keyValuePair in this._slotViews)
			{
				EquipmentSlot equipmentSlot;
				SlotView slotView;
				keyValuePair.Deconstruct(out equipmentSlot, out slotView);
				EquipmentSlot equipmentSlot2 = equipmentSlot;
				SlotView slotView2 = slotView;
				if (!(slotView2 == null))
				{
					Slot slot = this.inventoryEquipment_0.GetSlot(equipmentSlot2);
					if (!this.inventoryController_0.IsAllowedToSeeEquipmentSlot(slot, equipmentSlot2))
					{
						slotView2.gameObject.SetActive(false);
					}
					else
					{
						ItemContextAbstractClass parentItemContext = (equipmentSlot2 == EquipmentSlot.Dogtag) ? new GClass3450() : equipmentContext;
						slotView2.Show(slot, parentItemContext, this.inventoryController_0, instance, skills, insurance, !inRaid);
						this.UI.AddDisposable<SlotView>(slotView2);
					}
				}
			}
		}

		// Token: 0x0600F1D4 RID: 61908 RVA: 0x0021A70B File Offset: 0x0021890B
		public SlotView GetSlotView(EquipmentSlot slotType)
		{
			if (this._slotViews != null && this._slotViews.Count >= 1)
			{
				return this._slotViews[slotType];
			}
			return null;
		}

		// Token: 0x0600F1D5 RID: 61909 RVA: 0x005D8B70 File Offset: 0x005D6D70
		public void Hide()
		{
			if (this._slotViews == null)
			{
				return;
			}
			foreach (KeyValuePair<EquipmentSlot, SlotView> keyValuePair in this._slotViews)
			{
				SlotView value = keyValuePair.Value;
				if (value != null)
				{
					value.Close();
				}
			}
			base.HideGameObject();
		}

		// Token: 0x0400B869 RID: 47209
		[SerializeField]
		private SlotView _earpieceSlot;

		// Token: 0x0400B86A RID: 47210
		[SerializeField]
		private SlotView _headwearSlot;

		// Token: 0x0400B86B RID: 47211
		[SerializeField]
		private SlotView _faceCoverSlot;

		// Token: 0x0400B86C RID: 47212
		[SerializeField]
		private SlotView _armbandSlot;

		// Token: 0x0400B86D RID: 47213
		[SerializeField]
		private SlotView _armorSlot;

		// Token: 0x0400B86E RID: 47214
		[SerializeField]
		private SlotView _eyewearSlot;

		// Token: 0x0400B86F RID: 47215
		[SerializeField]
		private SlotView _primaryWeaponSlot;

		// Token: 0x0400B870 RID: 47216
		[SerializeField]
		private SlotView _holsterSlot;

		// Token: 0x0400B871 RID: 47217
		[SerializeField]
		private SlotView _seconaryWeaponSlot;

		// Token: 0x0400B872 RID: 47218
		[SerializeField]
		private SlotView _scabbardSlot;

		// Token: 0x0400B873 RID: 47219
		[SerializeField]
		private SlotView _dogTagSlot;

		// Token: 0x0400B874 RID: 47220
		private InventoryController inventoryController_0;

		// Token: 0x0400B875 RID: 47221
		private InventoryEquipment inventoryEquipment_0;

		// Token: 0x0400B876 RID: 47222
		protected Dictionary<EquipmentSlot, SlotView> _slotViews;
	}
}
