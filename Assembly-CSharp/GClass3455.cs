using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;

// Token: 0x02001ADE RID: 6878
public class GClass3455 : ItemContextAbstractClass
{
	// Token: 0x1400037C RID: 892
	// (add) Token: 0x0600D17F RID: 53631 RVA: 0x0056AA3C File Offset: 0x00568C3C
	// (remove) Token: 0x0600D180 RID: 53632 RVA: 0x0056AA74 File Offset: 0x00568C74
	public event Action<bool> OnSelected
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_6;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_6;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170023BB RID: 9147
	// (get) Token: 0x0600D181 RID: 53633 RVA: 0x00202230 File Offset: 0x00200430
	public bool IsSelected
	{
		get
		{
			return this.IselectionContext_0.IsSelected(this.Item);
		}
	}

	// Token: 0x0600D182 RID: 53634 RVA: 0x00202243 File Offset: 0x00200443
	public GClass3455(EItemViewType viewType, GClass3455.ISelectionContext selectionContext) : this(null, viewType, selectionContext)
	{
	}

	// Token: 0x0600D183 RID: 53635 RVA: 0x0020224E File Offset: 0x0020044E
	public GClass3455(Item item, EItemViewType viewType, GClass3455.ISelectionContext selectionContext) : base(item, viewType, null)
	{
		this.IselectionContext_0 = selectionContext;
		this.IselectionContext_0.OnItemSelected += this.method_2;
	}

	// Token: 0x0600D184 RID: 53636 RVA: 0x00202277 File Offset: 0x00200477
	public GClass3455(Item item, GClass3455 sourceContext) : this(item, sourceContext, sourceContext.IselectionContext_0)
	{
	}

	// Token: 0x0600D185 RID: 53637 RVA: 0x00202287 File Offset: 0x00200487
	public GClass3455(Item item, ItemContextAbstractClass sourceContext, GClass3455.ISelectionContext selectionContext) : base(item, sourceContext.ViewType, sourceContext)
	{
		this.IselectionContext_0 = selectionContext;
		this.IselectionContext_0.OnItemSelected += this.method_2;
	}

	// Token: 0x0600D186 RID: 53638 RVA: 0x002022B5 File Offset: 0x002004B5
	public bool IsActive(out string tooltip)
	{
		return this.IselectionContext_0.IsActive(this, out tooltip);
	}

	// Token: 0x0600D187 RID: 53639 RVA: 0x002022C4 File Offset: 0x002004C4
	public void ToggleSelection()
	{
		this.IselectionContext_0.ToggleSelection(this);
	}

	// Token: 0x0600D188 RID: 53640 RVA: 0x002022D2 File Offset: 0x002004D2
	public virtual GClass3455 CreateSelectableChild(Item item)
	{
		return new GClass3455(item, this);
	}

	// Token: 0x0600D189 RID: 53641 RVA: 0x002022DB File Offset: 0x002004DB
	public override ItemContextAbstractClass CreateChild(Item item)
	{
		return this.CreateSelectableChild(item);
	}

	// Token: 0x0600D18A RID: 53642 RVA: 0x002022E4 File Offset: 0x002004E4
	public void method_2(Item item, bool selected)
	{
		if (item != this.Item)
		{
			return;
		}
		this.Bool_0 = selected;
		Action<bool> action = this.action_6;
		if (action == null)
		{
			return;
		}
		action(this.Bool_0);
	}

	// Token: 0x0600D18B RID: 53643 RVA: 0x0020230D File Offset: 0x0020050D
	public override void SwitchToParentsSource()
	{
		base.SwitchToParentsSource();
		GClass3455 gclass3455_ = this.Gclass3455_0;
		this.Gclass3455_0 = ((gclass3455_ != null) ? gclass3455_.Gclass3455_0 : null);
	}

	// Token: 0x0600D18C RID: 53644 RVA: 0x0020232D File Offset: 0x0020052D
	public override void Dispose()
	{
		this.IselectionContext_0.OnItemSelected -= this.method_2;
		base.Dispose();
	}

	// Token: 0x0400A282 RID: 41602
	[CompilerGenerated]
	private Action<bool> action_6;

	// Token: 0x0400A283 RID: 41603
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A284 RID: 41604
	[NonSerialized]
	public GClass3455.ISelectionContext IselectionContext_0;

	// Token: 0x0400A285 RID: 41605
	[NonSerialized]
	public GClass3455 Gclass3455_0;

	// Token: 0x020031E8 RID: 12776
	public interface ISelectionContext
	{
		// Token: 0x1400049D RID: 1181
		// (add) Token: 0x0601431A RID: 82714
		// (remove) Token: 0x0601431B RID: 82715
		event Action<Item, bool> OnItemSelected;

		// Token: 0x0601431C RID: 82716
		bool IsActive(ItemContextAbstractClass context, out string tooltip);

		// Token: 0x0601431D RID: 82717
		bool IsSelected(Item item);

		// Token: 0x0601431E RID: 82718
		void ToggleSelection(GClass3455 context);
	}
}
