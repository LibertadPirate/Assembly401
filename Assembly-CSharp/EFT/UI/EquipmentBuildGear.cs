using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DEB RID: 7659
	public class EquipmentBuildGear : EquipmentTab
	{
		// Token: 0x0600EAA0 RID: 60064 RVA: 0x00214BD0 File Offset: 0x00212DD0
		public override void Awake()
		{
			base.Awake();
			this._slotViews.AddRange(new Dictionary<EquipmentSlot, SlotView>
			{
				{
					EquipmentSlot.TacticalVest,
					this._tacticalVestSlot
				},
				{
					EquipmentSlot.Backpack,
					this._backpackSlot
				},
				{
					EquipmentSlot.SecuredContainer,
					this._securedContainerSlot
				}
			});
		}

		// Token: 0x0400B23B RID: 45627
		[SerializeField]
		private SlotView _tacticalVestSlot;

		// Token: 0x0400B23C RID: 45628
		[SerializeField]
		private SlotView _backpackSlot;

		// Token: 0x0400B23D RID: 45629
		[SerializeField]
		private SlotView _securedContainerSlot;
	}
}
