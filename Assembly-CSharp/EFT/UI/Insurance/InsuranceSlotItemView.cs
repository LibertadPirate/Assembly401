using System;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Insurance
{
	// Token: 0x020020B5 RID: 8373
	public class InsuranceSlotItemView : SlotItemView
	{
		// Token: 0x17002B44 RID: 11076
		// (get) Token: 0x06010594 RID: 66964 RVA: 0x00229DE5 File Offset: 0x00227FE5
		public bool Boolean_0
		{
			get
			{
				return InsuranceSlotItemView.insuranceCompanyClass.Insured(base.Item.Id);
			}
		}

		// Token: 0x17002B45 RID: 11077
		// (get) Token: 0x06010595 RID: 66965 RVA: 0x00229DFC File Offset: 0x00227FFC
		public bool Boolean_1
		{
			get
			{
				return InsuranceSlotItemView.insuranceCompanyClass.InInsuranceQueue(base.Item.Id);
			}
		}

		// Token: 0x06010596 RID: 66966 RVA: 0x00626DF0 File Offset: 0x00624FF0
		public static SlotItemView Create(Item item, ItemContextAbstractClass sourceContext, TraderControllerClass itemController, IItemOwner itemOwner, ItemUiContext itemUiContext, SkillManager skills, InsuranceCompanyClass insurance)
		{
			InsuranceSlotItemView insuranceSlotItemView = ItemViewFactory.CreateFromPool<InsuranceSlotItemView>("slot_insurance_layout").method_41(ItemClass.FindOrCreate(item), sourceContext, ItemRotation.Horizontal, itemController, itemOwner, itemUiContext, skills, insurance);
			insuranceSlotItemView.Init();
			return insuranceSlotItemView;
		}

		// Token: 0x06010597 RID: 66967 RVA: 0x00626E24 File Offset: 0x00625024
		public InsuranceSlotItemView method_41(ItemClass insuredItem, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, ItemUiContext itemUiContext, SkillManager skills, InsuranceCompanyClass insurance)
		{
			InsuranceSlotItemView.insuranceCompanyClass = insurance;
			this.itemClass = insuredItem;
			base.NewSlotItemView(insuredItem.Item, sourceContext, rotation, itemController, itemOwner, itemUiContext, skills, insurance, itemUiContext.WishlistManager);
			this.CompositeDisposable.SubscribeEvent<ItemClass>(insurance.OnItemCovered, new Action<ItemClass>(this.method_42));
			this.CompositeDisposable.SubscribeEvent<ItemClass>(insurance.OnItemUncovered, new Action<ItemClass>(this.method_42));
			this.method_42(this.itemClass);
			base.ChangeInsuredStatus(this.itemClass);
			base.ChangeRepairBuffStatus();
			this.CanvasGroup.SetUnlockStatus(insurance.ItemTypeAvailableForInsurance(insuredItem), false);
			return this;
		}

		// Token: 0x06010598 RID: 66968 RVA: 0x00229E13 File Offset: 0x00228013
		public override ItemContextAbstractClass CreateNewItemContext(ItemContextAbstractClass sourceContext)
		{
			return new GClass3466(this.itemClass, sourceContext);
		}

		// Token: 0x06010599 RID: 66969 RVA: 0x00626ED0 File Offset: 0x006250D0
		public override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
		{
			switch (button)
			{
			case PointerEventData.InputButton.Left:
				if (!this.Examined)
				{
					NotificationManagerClass.DisplayWarningNotification("Item is not examined".Localized(null), ENotificationDurationType.Default);
					return;
				}
				if (this.Boolean_1)
				{
					InsuranceSlotItemView.insuranceCompanyClass.RemoveItemFromInsuranceQueue(this.itemClass, true);
					return;
				}
				InsuranceSlotItemView.insuranceCompanyClass.AddItemToInsuranceQueue(this.itemClass, true, true);
				return;
			case PointerEventData.InputButton.Right:
				base.ShowContextMenu(position);
				return;
			case PointerEventData.InputButton.Middle:
				base.ExecuteMiddleClick();
				return;
			default:
				return;
			}
		}

		// Token: 0x0601059A RID: 66970 RVA: 0x00626F48 File Offset: 0x00625148
		public override void OnPointerEnter(PointerEventData eventData)
		{
			if (InsuranceSlotItemView.insuranceCompanyClass.ItemTypeAvailableForInsurance(this.itemClass))
			{
				base.OnPointerEnter(eventData);
				if (this.ItemUiContext.Tooltip != null)
				{
					this.ItemUiContext.Tooltip.Show(this.Examined ? base.Item.Name.Localized(null) : "Unknown item".Localized(null), null, 0.5f, null);
				}
				else
				{
					Debug.LogWarning("Tooltip on " + base.name + " is null!");
				}
				if (!this.Boolean_1 && !this.Boolean_0)
				{
					this._itemToInsureBorder.color = new Color(1f, 1f, 1f, 0.5f);
					return;
				}
			}
			else if (this.ItemUiContext.Tooltip != null)
			{
				this.ItemUiContext.Tooltip.Show("That item cannot be insured".Localized(null), null, 0f, null);
			}
		}

		// Token: 0x0601059B RID: 66971 RVA: 0x00229E21 File Offset: 0x00228021
		public override void OnPointerExit(PointerEventData eventData)
		{
			base.OnPointerExit(eventData);
			if (!this.Boolean_1 && !this.Boolean_0)
			{
				this._itemToInsureBorder.color = new Color(1f, 1f, 1f, 0f);
			}
		}

		// Token: 0x0601059C RID: 66972 RVA: 0x0062706C File Offset: 0x0062526C
		public void method_42(ItemClass item)
		{
			if (item == this.itemClass)
			{
				this._itemToInsureBorder.color = new Color(1f, 1f, 1f, (this.Boolean_1 || this.Boolean_0) ? 1f : 0f);
			}
		}

		// Token: 0x0400C96A RID: 51562
		[SerializeField]
		private Image _itemToInsureBorder;

		// Token: 0x0400C96B RID: 51563
		private static InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400C96C RID: 51564
		private ItemClass itemClass;
	}
}
