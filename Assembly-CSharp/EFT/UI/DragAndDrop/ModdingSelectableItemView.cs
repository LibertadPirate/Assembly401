using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002028 RID: 8232
	public class ModdingSelectableItemView : SelectableItemView
	{
		// Token: 0x17002A7C RID: 10876
		// (get) Token: 0x06010003 RID: 65539 RVA: 0x0022582B File Offset: 0x00223A2B
		// (set) Token: 0x06010004 RID: 65540 RVA: 0x00225833 File Offset: 0x00223A33
		public bool Boolean_0 { get; set; }

		// Token: 0x17002A7D RID: 10877
		// (get) Token: 0x06010005 RID: 65541 RVA: 0x0022583C File Offset: 0x00223A3C
		// (set) Token: 0x06010006 RID: 65542 RVA: 0x0022583F File Offset: 0x00223A3F
		public override ItemRotation ItemRotation
		{
			get
			{
				return ItemRotation.Horizontal;
			}
			set
			{
			}
		}

		// Token: 0x06010007 RID: 65543 RVA: 0x0060D824 File Offset: 0x0060BA24
		public static ModdingSelectableItemView Create(Item item, GClass3456 sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance, bool canSelect)
		{
			return ItemViewFactory.CreateFromPool<ModdingSelectableItemView>("modding_selectable_layout").method_38(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance, canSelect);
		}

		// Token: 0x06010008 RID: 65544 RVA: 0x0060D850 File Offset: 0x0060BA50
		public ModdingSelectableItemView method_38(Item item, GClass3456 sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance, bool canSelect)
		{
			this.Boolean_0 = canSelect;
			base.NewSelectableItemView(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance);
			base.Init();
			this.gclass3456_0 = (GClass3456)base.ItemContext;
			EEditBuildItemAvailability itemAvailability = this.gclass3456_0.ModdingSelectionContext.GetItemAvailability(item);
			this._notAvailable.SetActive(itemAvailability == EEditBuildItemAvailability.NotAvailable);
			this._availableFromMerchants.SetActive(itemAvailability == EEditBuildItemAvailability.AvailableFromMerchants);
			this._infoIcons.SetActive(itemAvailability == EEditBuildItemAvailability.InInventory);
			return this;
		}

		// Token: 0x06010009 RID: 65545 RVA: 0x00225841 File Offset: 0x00223A41
		public override void OnPointerEnter(PointerEventData eventData)
		{
			base.OnPointerEnter(eventData);
			this.gclass3456_0.Highlight(true);
		}

		// Token: 0x0601000A RID: 65546 RVA: 0x00225856 File Offset: 0x00223A56
		public override void OnPointerExit(PointerEventData eventData)
		{
			base.OnPointerExit(eventData);
			this.gclass3456_0.Highlight(false);
		}

		// Token: 0x0601000B RID: 65547 RVA: 0x0060D8D4 File Offset: 0x0060BAD4
		public override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
		{
			GClass3391 gclass = base.Item.CurrentAddress as GClass3391;
			if (gclass != null && gclass.Slot.Locked)
			{
				return;
			}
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
				if (this.Boolean_0)
				{
					base.SelectableContext.ToggleSelection();
					return;
				}
				if (doubleClick)
				{
					base.NewContextInteractions.ExecuteInteraction(EItemInfoButton.Inspect);
					return;
				}
				return;
			}
		}

		// Token: 0x0400C438 RID: 50232
		[SerializeField]
		private GameObject _notAvailable;

		// Token: 0x0400C439 RID: 50233
		[SerializeField]
		private GameObject _availableFromMerchants;

		// Token: 0x0400C43A RID: 50234
		[SerializeField]
		private GameObject _infoIcons;

		// Token: 0x0400C43B RID: 50235
		private GClass3456 gclass3456_0;

		// Token: 0x0400C43C RID: 50236
		[CompilerGenerated]
		private bool bool_9;
	}
}
