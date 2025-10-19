using System;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Insurance
{
	// Token: 0x020020B4 RID: 8372
	public class InsuranceItemView : GridItemView
	{
		// Token: 0x17002B42 RID: 11074
		// (get) Token: 0x0601058A RID: 66954 RVA: 0x00229D62 File Offset: 0x00227F62
		public bool Boolean_0
		{
			get
			{
				return this.insuranceCompanyClass.Insured(base.Item.Id);
			}
		}

		// Token: 0x17002B43 RID: 11075
		// (get) Token: 0x0601058B RID: 66955 RVA: 0x00229D7A File Offset: 0x00227F7A
		public bool Boolean_1
		{
			get
			{
				return this.insuranceCompanyClass.InInsuranceQueue(base.Item.Id);
			}
		}

		// Token: 0x0601058C RID: 66956 RVA: 0x00626B2C File Offset: 0x00624D2C
		public static InsuranceItemView Create(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, [CanBeNull] FilterPanel filterPanel, [CanBeNull] global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
		{
			InsuranceItemView insuranceItemView = ItemViewFactory.CreateFromPool<InsuranceItemView>("insurance_layout").method_37(ItemClass.FindOrCreate(item), sourceContext, rotation, itemOwner, itemController, filterPanel, container, itemUiContext, insurance);
			insuranceItemView.Init();
			return insuranceItemView;
		}

		// Token: 0x0601058D RID: 66957 RVA: 0x00626B64 File Offset: 0x00624D64
		public InsuranceItemView method_37(ItemClass insuredItem, ItemContextAbstractClass sourceContext, ItemRotation rotation, IItemOwner itemOwner, TraderControllerClass itemController, [CanBeNull] FilterPanel filterPanel, [CanBeNull] global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
		{
			this.insuranceCompanyClass = insurance;
			this.itemClass = insuredItem;
			base.NewGridItemView(insuredItem.Item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance, itemUiContext.WishlistManager);
			this.CompositeDisposable.SubscribeEvent<ItemClass>(insurance.OnItemCovered, new Action<ItemClass>(this.method_38));
			this.CompositeDisposable.SubscribeEvent<ItemClass>(insurance.OnItemUncovered, new Action<ItemClass>(this.method_38));
			this.method_38(insuredItem);
			this.CanvasGroup.SetUnlockStatus(this.insuranceCompanyClass.ItemTypeAvailableForInsurance(insuredItem), false);
			return this;
		}

		// Token: 0x0601058E RID: 66958 RVA: 0x00229D92 File Offset: 0x00227F92
		public override ItemContextAbstractClass CreateNewItemContext(ItemContextAbstractClass sourceContext)
		{
			return new GClass3466(this.itemClass, sourceContext);
		}

		// Token: 0x0601058F RID: 66959 RVA: 0x00626C00 File Offset: 0x00624E00
		public void method_38(ItemClass item)
		{
			if (item == this.itemClass)
			{
				this._itemToInsureBorder.color = new Color(1f, 1f, 1f, (this.Boolean_1 || this.Boolean_0) ? 1f : 0f);
			}
		}

		// Token: 0x06010590 RID: 66960 RVA: 0x00626C54 File Offset: 0x00624E54
		public override void OnPointerEnter(PointerEventData eventData)
		{
			if (this.insuranceCompanyClass.ItemTypeAvailableForInsurance(this.itemClass))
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

		// Token: 0x06010591 RID: 66961 RVA: 0x00229DA0 File Offset: 0x00227FA0
		public override void OnPointerExit(PointerEventData eventData)
		{
			base.OnPointerExit(eventData);
			if (!this.Boolean_1 && !this.Boolean_0)
			{
				this._itemToInsureBorder.color = new Color(1f, 1f, 1f, 0f);
			}
		}

		// Token: 0x06010592 RID: 66962 RVA: 0x00626D78 File Offset: 0x00624F78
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
				if (!this.Boolean_1)
				{
					this.insuranceCompanyClass.AddItemToInsuranceQueue(this.itemClass, true, true);
					return;
				}
				this.insuranceCompanyClass.RemoveItemFromInsuranceQueue(this.itemClass, true);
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

		// Token: 0x0400C967 RID: 51559
		[SerializeField]
		private Image _itemToInsureBorder;

		// Token: 0x0400C968 RID: 51560
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400C969 RID: 51561
		private ItemClass itemClass;
	}
}
