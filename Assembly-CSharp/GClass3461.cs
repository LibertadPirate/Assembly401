using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001D7B RID: 7547
public class GClass3461 : GClass3455
{
	// Token: 0x170027DC RID: 10204
	// (get) Token: 0x0600E72E RID: 59182 RVA: 0x00211F4F File Offset: 0x0021014F
	// (set) Token: 0x0600E72F RID: 59183 RVA: 0x00211F57 File Offset: 0x00210157
	public bool IsPlayerStashView { get; set; }

	// Token: 0x170027DD RID: 10205
	// (get) Token: 0x0600E730 RID: 59184 RVA: 0x00211F60 File Offset: 0x00210160
	public override bool DragAvailable
	{
		get
		{
			return !this.Bool_2 && this.IsPlayerStashView && !base.IsSelected;
		}
	}

	// Token: 0x170027DE RID: 10206
	// (get) Token: 0x0600E731 RID: 59185 RVA: 0x00211F7D File Offset: 0x0021017D
	public override bool MergeAvailable
	{
		get
		{
			return !this.Bool_2 && this.IsPlayerStashView && !base.IsSelected;
		}
	}

	// Token: 0x170027DF RID: 10207
	// (get) Token: 0x0600E732 RID: 59186 RVA: 0x00211F9A File Offset: 0x0021019A
	public override bool SplitAvailable
	{
		get
		{
			return !this.Bool_2 && this.IsPlayerStashView && !base.IsSelected;
		}
	}

	// Token: 0x0600E733 RID: 59187 RVA: 0x00211FB7 File Offset: 0x002101B7
	public GClass3461(EItemViewType viewType, GClass3455.ISelectionContext selectionContext) : base(viewType, selectionContext)
	{
	}

	// Token: 0x0600E734 RID: 59188 RVA: 0x00211FC1 File Offset: 0x002101C1
	public GClass3461(Item item, GClass3455 sourceContext) : base(item, sourceContext)
	{
	}

	// Token: 0x0600E735 RID: 59189 RVA: 0x00211FCB File Offset: 0x002101CB
	public override void CheckAccept(ItemContextClass itemContext)
	{
		if (base.IsSelected)
		{
			return;
		}
		base.CheckAccept(itemContext);
	}

	// Token: 0x0600E736 RID: 59190 RVA: 0x005AF800 File Offset: 0x005ADA00
	public override bool IsDropAvailable(ItemContextClass itemContext)
	{
		string text;
		return !this.Bool_2 && (this.IsPlayerStashView || this.IselectionContext_0.IsActive(itemContext, out text));
	}

	// Token: 0x0600E737 RID: 59191 RVA: 0x00211FDD File Offset: 0x002101DD
	public GClass3461 CreatePlayerSideChild(Item item, bool clickOnly = false)
	{
		return new GClass3461(item, this)
		{
			Bool_2 = clickOnly,
			IsPlayerStashView = true
		};
	}

	// Token: 0x0600E738 RID: 59192 RVA: 0x00211FF4 File Offset: 0x002101F4
	public override GClass3455 CreateSelectableChild(Item item)
	{
		return new GClass3461(item, this)
		{
			IsPlayerStashView = this.IsPlayerStashView
		};
	}

	// Token: 0x0600E739 RID: 59193 RVA: 0x00212009 File Offset: 0x00210209
	public override ItemInfoInteractionsAbstractClass<EItemInfoButton> GetItemContextInteractions(Action closeAction)
	{
		return new GClass3756(this, ItemUiContext.Instance, closeAction, base.IsSelected);
	}

	// Token: 0x0400AF04 RID: 44804
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400AF05 RID: 44805
	[NonSerialized]
	public bool Bool_2;
}
