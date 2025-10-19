using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x020007F1 RID: 2033
public class TransferItemView : GridItemView
{
	// Token: 0x17000A5E RID: 2654
	// (get) Token: 0x060042E8 RID: 17128 RVA: 0x001A42A7 File Offset: 0x001A24A7
	public override IBindable<float> Transparency
	{
		get
		{
			return GClass1641.Combine<float, bool, bool, float>(base.Transparency, this.gclass1643_12, this.gclass1643_13, new Func<float, bool, bool, float>(TransferItemView.Class580.class580_0.method_0));
		}
	}

	// Token: 0x060042E9 RID: 17129 RVA: 0x0037759C File Offset: 0x0037579C
	public static TransferItemView Create(Item item, GClass3461 sourceContext, ItemRotation rotation, TraderControllerClass inventoryController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
	{
		return ItemViewFactory.CreateFromPool<TransferItemView>("arena_etf_transfer_layout").method_37(item, sourceContext, rotation, inventoryController, itemOwner, filterPanel, container, itemUiContext, insurance);
	}

	// Token: 0x060042EA RID: 17130 RVA: 0x003775C8 File Offset: 0x003757C8
	public TransferItemView method_37(Item item, GClass3461 sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
	{
		TransferItemView.Class581 @class = new TransferItemView.Class581();
		@class.transferItemView_0 = this;
		@class.sourceContext = sourceContext;
		this.gclass3455_1 = @class.sourceContext.CreateSelectableChild(item);
		base.NewGridItemView(item, @class.sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance, null);
		if (!@class.sourceContext.IsPlayerStashView)
		{
			this.gclass1643_12.Value = true;
			this._transferSelectedImage.gameObject.SetActive(true);
			this._stashSelectedImage.gameObject.SetActive(false);
		}
		base.Init();
		this.CompositeDisposable.BindState<bool>(this.gclass1643_12, new Action<bool>(@class.method_0));
		if (@class.sourceContext.IsSelected && @class.sourceContext.IsPlayerStashView)
		{
			this.gclass1643_12.Value = true;
		}
		return this;
	}

	// Token: 0x060042EB RID: 17131 RVA: 0x001A42DF File Offset: 0x001A24DF
	public override ItemContextAbstractClass CreateNewItemContext(ItemContextAbstractClass sourceContext)
	{
		return this.gclass3455_1;
	}

	// Token: 0x060042EC RID: 17132 RVA: 0x0037769C File Offset: 0x0037589C
	public override void ShowTooltip()
	{
		string text = this.Examined ? Singleton<ItemFactoryClass>.Instance.BriefItemName(base.Item, base.Item.Name.Localized(null)) : "Unknown item".Localized(null);
		if (this.gclass1643_13.Value)
		{
			this.ItemUiContext.Tooltip.Show(text, null, 0f, null);
			return;
		}
		string id;
		this.gclass3455_1.IsActive(out id);
		text = text + "\n" + id.Localized(null).SetColor(Color.red);
		this.ItemUiContext.Tooltip.Show(text, null, 0f, null);
	}

	// Token: 0x060042ED RID: 17133 RVA: 0x001A42E7 File Offset: 0x001A24E7
	public void method_38(GEventArgs1 eventArgs)
	{
		if (eventArgs.Status == CommandStatus.Succeed)
		{
			if (eventArgs.Item != base.Item)
			{
				if (eventArgs.Location.IsChildOf(base.Item, false))
				{
					this.method_39();
				}
				return;
			}
		}
	}

	// Token: 0x060042EE RID: 17134 RVA: 0x001A431D File Offset: 0x001A251D
	public override void OnItemAdded(GEventArgs2 eventArgs)
	{
		base.OnItemAdded(eventArgs);
		this.method_38(eventArgs);
	}

	// Token: 0x060042EF RID: 17135 RVA: 0x001A432D File Offset: 0x001A252D
	public override void OnItemRemoved(GEventArgs3 eventArgs)
	{
		base.OnItemRemoved(eventArgs);
		this.method_38(eventArgs);
	}

	// Token: 0x060042F0 RID: 17136 RVA: 0x001A433D File Offset: 0x001A253D
	public override void UpdateStaticInfo()
	{
		base.UpdateStaticInfo();
		this.method_39();
	}

	// Token: 0x060042F1 RID: 17137 RVA: 0x0037776C File Offset: 0x0037596C
	public void method_39()
	{
		string text;
		bool value = this.gclass3455_1.IsActive(out text);
		this.gclass1643_13.Value = value;
	}

	// Token: 0x060042F2 RID: 17138 RVA: 0x001A434B File Offset: 0x001A254B
	public override void ChangeSelectedStatus(bool selected)
	{
		base.ChangeSelectedStatus(selected);
		this.gclass1643_12.Value = selected;
	}

	// Token: 0x060042F3 RID: 17139 RVA: 0x00377794 File Offset: 0x00375994
	public override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
	{
		switch (button)
		{
		case PointerEventData.InputButton.Left:
		{
			GClass3455 gclass = base.ItemContext as GClass3455;
			if (gclass != null && this.gclass1643_13.Value)
			{
				gclass.ToggleSelection();
			}
			return;
		}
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

	// Token: 0x060042F4 RID: 17140 RVA: 0x001A4360 File Offset: 0x001A2560
	public override void Kill()
	{
		this.gclass1643_12.Value = false;
		this._transferSelectedImage.gameObject.SetActive(false);
		this._stashSelectedImage.gameObject.SetActive(false);
		base.Kill();
	}

	// Token: 0x040036A9 RID: 13993
	[SerializeField]
	private GameObject _stashSelectedImage;

	// Token: 0x040036AA RID: 13994
	[SerializeField]
	private GameObject _transferSelectedImage;

	// Token: 0x040036AB RID: 13995
	private readonly BindableStateClass<bool> gclass1643_12 = new BindableStateClass<bool>();

	// Token: 0x040036AC RID: 13996
	private readonly BindableStateClass<bool> gclass1643_13 = new BindableStateClass<bool>();

	// Token: 0x040036AD RID: 13997
	private GClass3455 gclass3455_1;

	// Token: 0x02002500 RID: 9472
	[CompilerGenerated]
	[Serializable]
	public class Class580
	{
		// Token: 0x0601160A RID: 71178 RVA: 0x002348C3 File Offset: 0x00232AC3
		public float method_0(float baseTransparent, bool isSelectedForTransfer, bool isTransferAllowed)
		{
			if (!isSelectedForTransfer && isTransferAllowed)
			{
				return baseTransparent;
			}
			return 0.25f;
		}

		// Token: 0x0400DAA7 RID: 55975
		public static readonly TransferItemView.Class580 class580_0 = new TransferItemView.Class580();

		// Token: 0x0400DAA8 RID: 55976
		public static Func<float, bool, bool, float> func_0;
	}

	// Token: 0x02002501 RID: 9473
	[CompilerGenerated]
	public class Class581
	{
		// Token: 0x0601160C RID: 71180 RVA: 0x002348DA File Offset: 0x00232ADA
		public void method_0(bool x)
		{
			this.transferItemView_0._stashSelectedImage.SetActive(x && this.sourceContext.IsPlayerStashView);
		}

		// Token: 0x0400DAA9 RID: 55977
		public TransferItemView transferItemView_0;

		// Token: 0x0400DAAA RID: 55978
		public GClass3461 sourceContext;
	}
}
