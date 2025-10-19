using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200202D RID: 8237
	public class RagfairNewOfferItemView : GridItemView
	{
		// Token: 0x17002A80 RID: 10880
		// (get) Token: 0x0601002C RID: 65580 RVA: 0x00225A49 File Offset: 0x00223C49
		public bool Boolean_0
		{
			get
			{
				return this.bool_9;
			}
		}

		// Token: 0x17002A81 RID: 10881
		// (get) Token: 0x0601002D RID: 65581 RVA: 0x00225A51 File Offset: 0x00223C51
		public override IBindable<float> Transparency
		{
			get
			{
				return GClass1641.Combine<float, bool, bool, float>(base.Transparency, this.gclass1643_12, this.gclass1643_13, new Func<float, bool, bool, float>(this.method_42));
			}
		}

		// Token: 0x17002A82 RID: 10882
		// (get) Token: 0x0601002E RID: 65582 RVA: 0x00225A76 File Offset: 0x00223C76
		public bool Boolean_1
		{
			get
			{
				return base.Item.IsEmpty();
			}
		}

		// Token: 0x0601002F RID: 65583 RVA: 0x0060E064 File Offset: 0x0060C264
		public static RagfairNewOfferItemView Create(Item item, GClass3465 sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, [CanBeNull] FilterPanel filterPanel, [CanBeNull] global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance, bool canSelect)
		{
			RagfairNewOfferItemView ragfairNewOfferItemView = ItemViewFactory.CreateFromPool<RagfairNewOfferItemView>("ragfair_layout").method_37(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance, canSelect);
			ragfairNewOfferItemView.Init();
			return ragfairNewOfferItemView;
		}

		// Token: 0x06010030 RID: 65584 RVA: 0x0060E098 File Offset: 0x0060C298
		public RagfairNewOfferItemView method_37(Item item, GClass3465 sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, [CanBeNull] FilterPanel filterPanel, [CanBeNull] global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance, bool canSelect)
		{
			this.bool_9 = canSelect;
			this.bool_8 = false;
			base.NewGridItemView(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance, itemUiContext.WishlistManager);
			this.ragfairOfferSellHelperClass = sourceContext.OfferContext;
			this.gclass1643_12.Value = (this.Boolean_1 && this.ragfairOfferSellHelperClass.HighlightedAtRagfair(item));
			this.ragfairOfferSellHelperClass.OnOfferTakesMaxCellsChanged += this.method_38;
			this.ragfairOfferSellHelperClass.OnItemSelectionChanged += this.method_39;
			this.method_38(this.ragfairOfferSellHelperClass.IsOfferTakesMaxCellsCount, this.ragfairOfferSellHelperClass.SelectedItem);
			this.method_40(this.ragfairOfferSellHelperClass.SelectedItems.Contains(base.Item));
			return this;
		}

		// Token: 0x06010031 RID: 65585 RVA: 0x00225A83 File Offset: 0x00223C83
		public override void OnItemAdded(GEventArgs2 eventArgs)
		{
			base.OnItemAdded(eventArgs);
			if (eventArgs.To.IsChildOf(base.Item, false))
			{
				this.method_41();
			}
		}

		// Token: 0x06010032 RID: 65586 RVA: 0x00225AA6 File Offset: 0x00223CA6
		public override void OnItemRemoved(GEventArgs3 eventArgs)
		{
			base.OnItemRemoved(eventArgs);
			if (eventArgs.From.IsChildOf(base.Item, false))
			{
				this.method_41();
			}
		}

		// Token: 0x06010033 RID: 65587 RVA: 0x00225AC9 File Offset: 0x00223CC9
		public void method_38(bool isMaxCellsCount, Item templateItem)
		{
			this.gclass1643_13.Value = (isMaxCellsCount && templateItem.Compare(base.Item));
		}

		// Token: 0x06010034 RID: 65588 RVA: 0x00225AE8 File Offset: 0x00223CE8
		public void method_39(Item item, bool selected)
		{
			if (base.Item == item)
			{
				this.method_40(selected);
			}
		}

		// Token: 0x06010035 RID: 65589 RVA: 0x00225AFA File Offset: 0x00223CFA
		public void method_40(bool selected)
		{
			this.bool_8 = selected;
			this._selectedMark.SetActive(selected);
			this._selectedBackground.SetActive(selected);
		}

		// Token: 0x06010036 RID: 65590 RVA: 0x0060E168 File Offset: 0x0060C368
		public void method_41()
		{
			bool flag = this.Boolean_1 && this.ragfairOfferSellHelperClass.HighlightedAtRagfair(base.Item);
			this.gclass1643_12.Value = flag;
			if (!flag)
			{
				this.ragfairOfferSellHelperClass.DeselectItem(base.Item);
			}
			this.ragfairOfferSellHelperClass.InvokeItemChanged(base.Item);
		}

		// Token: 0x06010037 RID: 65591 RVA: 0x0060E1C4 File Offset: 0x0060C3C4
		public override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
		{
			switch (button)
			{
			case PointerEventData.InputButton.Left:
				if (doubleClick)
				{
					base.NewContextInteractions.ExecuteInteraction(EItemInfoButton.Inspect);
					return;
				}
				if (this.Boolean_0)
				{
					this.ragfairOfferSellHelperClass.SelectItem(base.Item);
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

		// Token: 0x06010038 RID: 65592 RVA: 0x00225B1B File Offset: 0x00223D1B
		public override void OnEndDrag(PointerEventData eventData)
		{
			if (base.DraggedItemView == null)
			{
				return;
			}
			base.OnEndDrag(eventData);
		}

		// Token: 0x06010039 RID: 65593 RVA: 0x0060E220 File Offset: 0x0060C420
		public override void Kill()
		{
			this.ragfairOfferSellHelperClass.OnOfferTakesMaxCellsChanged -= this.method_38;
			this.ragfairOfferSellHelperClass.OnItemSelectionChanged -= this.method_39;
			this.ragfairOfferSellHelperClass.DeselectItem(base.Item);
			this.ragfairOfferSellHelperClass = null;
			base.Kill();
		}

		// Token: 0x0601003B RID: 65595 RVA: 0x00225B51 File Offset: 0x00223D51
		[CompilerGenerated]
		public float method_42(float baseTransparent, bool canBeOffered, bool maxCountReached)
		{
			if (canBeOffered && (!maxCountReached || this.bool_8))
			{
				return baseTransparent;
			}
			return 0.25f;
		}

		// Token: 0x0400C44D RID: 50253
		[SerializeField]
		private GameObject _selectedMark;

		// Token: 0x0400C44E RID: 50254
		[SerializeField]
		private GameObject _selectedBackground;

		// Token: 0x0400C44F RID: 50255
		private bool bool_8;

		// Token: 0x0400C450 RID: 50256
		private bool bool_9;

		// Token: 0x0400C451 RID: 50257
		private readonly BindableStateClass<bool> gclass1643_12 = new BindableStateClass<bool>();

		// Token: 0x0400C452 RID: 50258
		private readonly BindableStateClass<bool> gclass1643_13 = new BindableStateClass<bool>();

		// Token: 0x0400C453 RID: 50259
		private RagfairOfferSellHelperClass ragfairOfferSellHelperClass;
	}
}
