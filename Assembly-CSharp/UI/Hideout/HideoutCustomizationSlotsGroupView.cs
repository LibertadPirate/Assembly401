using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

namespace UI.Hideout
{
	// Token: 0x020009DC RID: 2524
	public class HideoutCustomizationSlotsGroupView : UIElement
	{
		// Token: 0x0600529D RID: 21149 RVA: 0x003D5824 File Offset: 0x003D3A24
		public Task Show(Dictionary<HideoutCustomizationOffer, Slot> offerSlotAssociation, Action<ItemAddress, Item> onSlotItemSelectionChangedAction, Func<Item, bool> canSelect, Action<HideoutCustomizationOffer> slotClickHandler)
		{
			HideoutCustomizationSlotsGroupView.Struct188 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutCustomizationSlotsGroupView_0 = this;
			@struct.offerSlotAssociation = offerSlotAssociation;
			@struct.onSlotItemSelectionChangedAction = onSlotItemSelectionChangedAction;
			@struct.canSelect = canSelect;
			@struct.slotClickHandler = slotClickHandler;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutCustomizationSlotsGroupView.Struct188>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600529E RID: 21150 RVA: 0x003D5888 File Offset: 0x003D3A88
		public void SetInteractable(bool interactable)
		{
			foreach (ItemSelectionCell itemSelectionCell in this.list_0)
			{
				itemSelectionCell.SetItemsSetAbility(interactable);
			}
		}

		// Token: 0x0600529F RID: 21151 RVA: 0x001AF11D File Offset: 0x001AD31D
		public void method_0(ItemAddress address, Item selectedItem)
		{
			Action<ItemAddress, Item> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(address, selectedItem);
		}

		// Token: 0x060052A0 RID: 21152 RVA: 0x003D58DC File Offset: 0x003D3ADC
		public bool method_1(Item itemToTest)
		{
			Func<Item, bool> func = this.func_0;
			bool? flag = (func != null) ? new bool?(func(itemToTest)) : null;
			return flag != null && flag.Value;
		}

		// Token: 0x0400490E RID: 18702
		[SerializeField]
		private HideoutCustomizationSlotItemSelectionCell _itemSelectionCellTemplate;

		// Token: 0x0400490F RID: 18703
		[SerializeField]
		private Transform _cellsContainer;

		// Token: 0x04004910 RID: 18704
		private List<ItemSelectionCell> list_0;

		// Token: 0x04004911 RID: 18705
		private Action<ItemAddress, Item> action_0;

		// Token: 0x04004912 RID: 18706
		private Func<Item, bool> func_0;

		// Token: 0x0200262F RID: 9775
		[CompilerGenerated]
		public class Class732
		{
			// Token: 0x060118E5 RID: 71909 RVA: 0x00236B13 File Offset: 0x00234D13
			public bool method_0(Item itemToTest)
			{
				return this.hideoutCustomizationSlotsGroupView_0.method_1(itemToTest);
			}

			// Token: 0x0400DF9D RID: 57245
			public HideoutCustomizationSlotsGroupView hideoutCustomizationSlotsGroupView_0;

			// Token: 0x0400DF9E RID: 57246
			public Action<HideoutCustomizationOffer> slotClickHandler;

			// Token: 0x0400DF9F RID: 57247
			public Func<Item, bool> func_0;
		}

		// Token: 0x02002630 RID: 9776
		[CompilerGenerated]
		public class Class733
		{
			// Token: 0x060118E7 RID: 71911 RVA: 0x00236B29 File Offset: 0x00234D29
			public void method_0(Item selectedItem)
			{
				this.class732_0.hideoutCustomizationSlotsGroupView_0.method_0(this.slot.CreateItemAddress(), selectedItem);
			}

			// Token: 0x060118E8 RID: 71912 RVA: 0x00236B47 File Offset: 0x00234D47
			public void method_1()
			{
				Action<HideoutCustomizationOffer> slotClickHandler = this.class732_0.slotClickHandler;
				if (slotClickHandler == null)
				{
					return;
				}
				slotClickHandler(this.offer);
			}

			// Token: 0x0400DFA0 RID: 57248
			public Slot slot;

			// Token: 0x0400DFA1 RID: 57249
			public HideoutCustomizationOffer offer;

			// Token: 0x0400DFA2 RID: 57250
			public HideoutCustomizationSlotsGroupView.Class732 class732_0;
		}

		// Token: 0x02002631 RID: 9777
		[CompilerGenerated]
		public class Class734
		{
			// Token: 0x060118EA RID: 71914 RVA: 0x00236B6C File Offset: 0x00234D6C
			public void method_0()
			{
				this.selector.Close();
				UnityEngine.Object.Destroy(this.selector.gameObject);
			}

			// Token: 0x0400DFA3 RID: 57251
			public HideoutCustomizationSlotItemSelectionCell selector;
		}
	}
}
