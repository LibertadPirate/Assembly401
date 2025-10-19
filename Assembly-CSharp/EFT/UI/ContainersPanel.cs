using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DC4 RID: 7620
	[UsedImplicitly]
	public class ContainersPanel : UIElement
	{
		// Token: 0x0600E991 RID: 59793 RVA: 0x005B7148 File Offset: 0x005B5348
		public void Show(ItemContextAbstractClass parentContext, InventoryEquipment equipment, InventoryController inventoryController, SkillManager skills, InsuranceCompanyClass insurance, bool inRaid)
		{
			ItemUiContext instance = ItemUiContext.Instance;
			base.ShowGameObject();
			foreach (EquipmentSlot equipmentSlot in ContainersPanel.equipmentSlot_0)
			{
				Slot slot = equipment.GetSlot(equipmentSlot);
				if (inventoryController.IsAllowedToSeeSlot(slot, equipmentSlot))
				{
					SlotView slotView = this.method_0(equipmentSlot);
					bool flag = equipmentSlot == EquipmentSlot.Dogtag;
					if (equipmentSlot == EquipmentSlot.Pockets)
					{
						slotView.gameObject.GetComponent<HorizontalLayoutGroup>().spacing += 10f;
					}
					slotView.transform.SetParent(flag ? this.dictionary_0[EquipmentSlot.Pockets].transform : this._slotViewsContainer, false);
					slotView.Show(slot, parentContext, inventoryController, instance, skills, insurance, !inRaid);
					if (flag && this.slotView_0 == null)
					{
						this.slotView_0 = slotView;
						((RectTransform)slotView.transform).anchoredPosition = Vector2.zero;
					}
					else
					{
						this.dictionary_0.Add(equipmentSlot, slotView);
					}
				}
			}
		}

		// Token: 0x0600E992 RID: 59794 RVA: 0x00214105 File Offset: 0x00212305
		public SlotView method_0(EquipmentSlot slotName)
		{
			if (slotName - EquipmentSlot.Dogtag <= 1)
			{
				return UnityEngine.Object.Instantiate<SlotView>(this._dogtagTemplate);
			}
			return UnityEngine.Object.Instantiate<SlotView>(this._defaultSlotTemplate);
		}

		// Token: 0x0600E993 RID: 59795 RVA: 0x005B7248 File Offset: 0x005B5448
		public override void Close()
		{
			if (this.slotView_0 != null)
			{
				this.slotView_0.Close();
				UnityEngine.Object.DestroyImmediate(this.slotView_0.gameObject);
				this.slotView_0 = null;
			}
			foreach (SlotView slotView in this.dictionary_0.Values)
			{
				slotView.Close();
				UnityEngine.Object.DestroyImmediate(slotView.gameObject);
			}
			this.dictionary_0.Clear();
			base.Close();
		}

		// Token: 0x0400B14A RID: 45386
		private const int int_0 = 10;

		// Token: 0x0400B14B RID: 45387
		[SerializeField]
		private Transform _slotViewsContainer;

		// Token: 0x0400B14C RID: 45388
		[SerializeField]
		private SlotView _dogtagTemplate;

		// Token: 0x0400B14D RID: 45389
		[FormerlySerializedAs("SlotTemplate")]
		[SerializeField]
		private SlotView _defaultSlotTemplate;

		// Token: 0x0400B14E RID: 45390
		private readonly Dictionary<EquipmentSlot, SlotView> dictionary_0 = new Dictionary<EquipmentSlot, SlotView>();

		// Token: 0x0400B14F RID: 45391
		private SlotView slotView_0;

		// Token: 0x0400B150 RID: 45392
		private static readonly EquipmentSlot[] equipmentSlot_0 = new EquipmentSlot[]
		{
			EquipmentSlot.TacticalVest,
			EquipmentSlot.Pockets,
			EquipmentSlot.Backpack,
			EquipmentSlot.SecuredContainer,
			EquipmentSlot.Dogtag
		};
	}
}
