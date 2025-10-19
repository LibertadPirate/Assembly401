using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.UI.Ragfair;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200202E RID: 8238
	public class RagfairOfferItemView : StaticGridItemView
	{
		// Token: 0x17002A83 RID: 10883
		// (get) Token: 0x0601003C RID: 65596 RVA: 0x00225B68 File Offset: 0x00223D68
		// (set) Token: 0x0601003D RID: 65597 RVA: 0x0060E27C File Offset: 0x0060C47C
		public override ItemRotation ItemRotation
		{
			get
			{
				return this._itemRotation;
			}
			set
			{
				this._itemRotation = value;
				if (!this.bool_8)
				{
					return;
				}
				this._itemRotation = value;
				this.MainImage.transform.rotation = ((value == ItemRotation.Horizontal) ? ItemViewFactory.HorizontalRotation : ItemViewFactory.VerticalRotation);
				if (base.RectTransform.anchorMin != base.RectTransform.anchorMax)
				{
					return;
				}
				XYCellSizeStruct cellPixelSize = ItemViewFactory.GetCellPixelSize(base.Item.CalculateRotatedSize(this._itemRotation));
				Vector2 vector = new Vector2((float)Mathf.Clamp(cellPixelSize.X, 0, 330), (float)Mathf.Clamp(cellPixelSize.Y, 0, 125));
				this._layoutElement.minWidth = vector.x;
				this._layoutElement.minHeight = vector.y;
				base.RectTransform.sizeDelta = vector;
			}
		}

		// Token: 0x17002A84 RID: 10884
		// (get) Token: 0x0601003E RID: 65598 RVA: 0x00225B70 File Offset: 0x00223D70
		public override IBindable<float> Transparency
		{
			get
			{
				return new BindableStateClass<float>(1f, null);
			}
		}

		// Token: 0x17002A85 RID: 10885
		// (get) Token: 0x0601003F RID: 65599 RVA: 0x00225B7D File Offset: 0x00223D7D
		public override bool PropagateClicks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002A86 RID: 10886
		// (get) Token: 0x06010040 RID: 65600 RVA: 0x00225B80 File Offset: 0x00223D80
		public bool Boolean_0
		{
			get
			{
				return this.bool_8 && base.Item.GetItemComponent<RepairableComponent>() != null;
			}
		}

		// Token: 0x06010041 RID: 65601 RVA: 0x0060E34C File Offset: 0x0060C54C
		public static GridItemView Create(Item item, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
		{
			RagfairOfferItemView ragfairOfferItemView = ItemViewFactory.CreateFromPool<RagfairOfferItemView>("ragfair_offer_layout");
			ragfairOfferItemView.Show(null, item, rotation, false, itemController, itemOwner, itemUiContext, insurance);
			return ragfairOfferItemView;
		}

		// Token: 0x06010042 RID: 65602 RVA: 0x0060E374 File Offset: 0x0060C574
		public void Show(Offer offer, Item item, ItemRotation rotation, bool expanded, TraderControllerClass itemController, IItemOwner itemOwner, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
		{
			this.offer_0 = offer;
			this.bool_8 = expanded;
			base.NewGridItemView(item, new GClass3453(item, EItemViewType.Ragfair), rotation, itemController, itemOwner, null, null, itemUiContext, insurance, itemUiContext.WishlistManager).Init();
			foreach (GEventArgs6 beingExaminedState in this.ItemOwner.SelectEvents<GEventArgs6>(base.Item))
			{
				base.SetBeingExaminedState(beingExaminedState);
			}
			if (this._durabilitySlider == null)
			{
				return;
			}
			RepairableComponent repairable;
			if (!item.TryGetItemComponent<RepairableComponent>(out repairable))
			{
				return;
			}
			this._durabilitySlider.method_0(repairable, 10f);
			this.itemAttributeClass = item.Attributes.Find(new Predicate<ItemAttributeClass>(RagfairOfferItemView.Class3357.class3357_0.method_0));
			this.itemAttributeClass.OnUpdate -= this.method_37;
			this.itemAttributeClass.OnUpdate += this.method_37;
		}

		// Token: 0x06010043 RID: 65603 RVA: 0x0060E48C File Offset: 0x0060C68C
		public override void OnBeingExaminedChanged(bool isBeingExamined)
		{
			base.OnBeingExaminedChanged(isBeingExamined);
			if (this._durabilitySlider == null)
			{
				return;
			}
			bool active = this.Boolean_0 && !isBeingExamined;
			this._durabilitySlider.gameObject.SetActive(active);
		}

		// Token: 0x06010044 RID: 65604 RVA: 0x00225B9A File Offset: 0x00223D9A
		public override string GetErrorText()
		{
			return null;
		}

		// Token: 0x06010045 RID: 65605 RVA: 0x00225B9D File Offset: 0x00223D9D
		public void method_37()
		{
			this._durabilitySlider.method_1(this.itemAttributeClass.Base());
		}

		// Token: 0x06010046 RID: 65606 RVA: 0x0060E4D0 File Offset: 0x0060C6D0
		public override void UpdateScale()
		{
			Vector2 sizeDelta = this.MainImage.rectTransform.sizeDelta;
			float x = sizeDelta.x;
			float y = sizeDelta.y;
			int num;
			int num2;
			if (this.bool_8)
			{
				base.UpdateScale();
				num = 330;
				num2 = 125;
				if (x < 330f && y < (float)num2)
				{
					return;
				}
			}
			else
			{
				num = 64;
				num2 = 64;
			}
			float num3 = Mathf.Min((float)num / x, (float)num2 / y);
			this.MainImage.rectTransform.sizeDelta = new Vector2(x * num3, y * num3);
		}

		// Token: 0x06010047 RID: 65607 RVA: 0x0060E554 File Offset: 0x0060C754
		public override void SetItemValue(GridItemView.EItemValueFormat format, bool display, string color, object arg1, object arg2 = null, string color2 = null)
		{
			if (this.offer_0 == null)
			{
				return;
			}
			string str = this.offer_0.TotalItemCount.ToString();
			if ((this.offer_0.BuyRestrictionMax <= 0 && this.offer_0.UnlimitedCount) || (float)this.offer_0.TotalItemCount > Mathf.Pow(10f, 5f) - 1f)
			{
				str = "A LOT".Localized(null);
			}
			base.UpdateItemValue("<color=#b6c1c7>" + str + "</color>");
		}

		// Token: 0x06010048 RID: 65608 RVA: 0x0060E5E0 File Offset: 0x0060C7E0
		public override void UpdateInfo()
		{
			base.UpdateInfo();
			this.Caption.gameObject.SetActive(false);
			this.SetInscriptionVisibility(false);
			base.SecureIcon.gameObject.SetActive(false);
			base.LockedIcon.gameObject.SetActive(false);
			base.TogglableIcon.gameObject.SetActive(false);
		}

		// Token: 0x06010049 RID: 65609 RVA: 0x00225BBA File Offset: 0x00223DBA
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
				base.ExecuteMiddleClick();
				return;
			default:
				return;
			}
		}

		// Token: 0x0400C454 RID: 50260
		private const float float_4 = 10f;

		// Token: 0x0400C455 RID: 50261
		private const int int_0 = 330;

		// Token: 0x0400C456 RID: 50262
		private const int int_1 = 125;

		// Token: 0x0400C457 RID: 50263
		[SerializeField]
		private LayoutElement _layoutElement;

		// Token: 0x0400C458 RID: 50264
		[SerializeField]
		private DurabilitySlider _durabilitySlider;

		// Token: 0x0400C459 RID: 50265
		private ItemAttributeClass itemAttributeClass;

		// Token: 0x0400C45A RID: 50266
		private bool bool_8;

		// Token: 0x0400C45B RID: 50267
		private Offer offer_0;

		// Token: 0x02003782 RID: 14210
		[CompilerGenerated]
		[Serializable]
		public class Class3357
		{
			// Token: 0x06015517 RID: 87319 RVA: 0x0025FDB4 File Offset: 0x0025DFB4
			public bool method_0(ItemAttributeClass x)
			{
				return x.Id.Equals(EItemAttributeId.Durability);
			}

			// Token: 0x040120DE RID: 73950
			public static readonly RagfairOfferItemView.Class3357 class3357_0 = new RagfairOfferItemView.Class3357();

			// Token: 0x040120DF RID: 73951
			public static Predicate<ItemAttributeClass> predicate_0;
		}
	}
}
