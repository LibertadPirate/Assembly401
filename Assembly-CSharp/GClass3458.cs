using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;

// Token: 0x02001ADD RID: 6877
public class GClass3458 : GClass3455
{
	// Token: 0x0600D175 RID: 53621 RVA: 0x00202187 File Offset: 0x00200387
	public GClass3458(EItemViewType viewType) : this(null, viewType, new GClass3458.Class2484())
	{
	}

	// Token: 0x0600D176 RID: 53622 RVA: 0x00202196 File Offset: 0x00200396
	public GClass3458(Item item, EItemViewType viewType) : this(item, viewType, new GClass3458.Class2484())
	{
	}

	// Token: 0x0600D177 RID: 53623 RVA: 0x002021A5 File Offset: 0x002003A5
	public GClass3458(Item item, EItemViewType viewType, GClass3458.Class2484 selectionContext) : base(item, viewType, selectionContext)
	{
		this.Class2484_0 = selectionContext;
	}

	// Token: 0x0600D178 RID: 53624 RVA: 0x002021B7 File Offset: 0x002003B7
	public GClass3458(Item item, GClass3458 sourceContext) : base(item, sourceContext)
	{
		this.Class2484_0 = sourceContext.Class2484_0;
	}

	// Token: 0x0600D179 RID: 53625 RVA: 0x002021CD File Offset: 0x002003CD
	public GClass3458(ItemContextAbstractClass sourceContext, GClass3458.Class2484 selectionContext) : base(sourceContext.Item, sourceContext, selectionContext)
	{
		this.Class2484_0 = selectionContext;
	}

	// Token: 0x0600D17A RID: 53626 RVA: 0x002021E4 File Offset: 0x002003E4
	public void Enable(GClass3455.ISelectionContext realSelector)
	{
		this.Class2484_0.Enable(realSelector);
	}

	// Token: 0x0600D17B RID: 53627 RVA: 0x002021F2 File Offset: 0x002003F2
	public void Disable()
	{
		this.Class2484_0.Disable();
	}

	// Token: 0x0600D17C RID: 53628 RVA: 0x002021FF File Offset: 0x002003FF
	public static GClass3458 CreateFromDefaultContext(ItemContextAbstractClass sourceContext)
	{
		return new GClass3458(sourceContext, new GClass3458.Class2484());
	}

	// Token: 0x0600D17D RID: 53629 RVA: 0x0020220C File Offset: 0x0020040C
	public override GClass3455 CreateSelectableChild(Item item)
	{
		return new GClass3458(item, this);
	}

	// Token: 0x0600D17E RID: 53630 RVA: 0x00202215 File Offset: 0x00200415
	public override void Dispose()
	{
		if (base.ItemContextAbstractClass == null)
		{
			this.Class2484_0.Disable();
		}
		base.Dispose();
	}

	// Token: 0x0400A281 RID: 41601
	[NonSerialized]
	public GClass3458.Class2484 Class2484_0;

	// Token: 0x020031E7 RID: 12775
	public class Class2484 : GClass3455.ISelectionContext
	{
		// Token: 0x1400049C RID: 1180
		// (add) Token: 0x06014311 RID: 82705 RVA: 0x006E4C50 File Offset: 0x006E2E50
		// (remove) Token: 0x06014312 RID: 82706 RVA: 0x006E4C88 File Offset: 0x006E2E88
		public event Action<Item, bool> OnItemSelected
		{
			[CompilerGenerated]
			add
			{
				Action<Item, bool> action = this.action_0;
				Action<Item, bool> action2;
				do
				{
					action2 = action;
					Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Item, bool> action = this.action_0;
				Action<Item, bool> action2;
				do
				{
					action2 = action;
					Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06014313 RID: 82707 RVA: 0x002538BB File Offset: 0x00251ABB
		public void Enable(GClass3455.ISelectionContext realSelector)
		{
			this.IselectionContext_0 = realSelector;
			this.IselectionContext_0.OnItemSelected += this.method_0;
		}

		// Token: 0x06014314 RID: 82708 RVA: 0x002538DB File Offset: 0x00251ADB
		public void method_0(Item item, bool selected)
		{
			Action<Item, bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(item, selected);
		}

		// Token: 0x06014315 RID: 82709 RVA: 0x002538EF File Offset: 0x00251AEF
		public void Disable()
		{
			if (this.IselectionContext_0 == null)
			{
				return;
			}
			this.IselectionContext_0.OnItemSelected -= this.method_0;
			this.IselectionContext_0 = null;
		}

		// Token: 0x06014316 RID: 82710 RVA: 0x00253918 File Offset: 0x00251B18
		public bool IsActive(ItemContextAbstractClass context, out string tooltip)
		{
			tooltip = null;
			GClass3455.ISelectionContext iselectionContext_ = this.IselectionContext_0;
			return iselectionContext_ != null && iselectionContext_.IsActive(context, out tooltip);
		}

		// Token: 0x06014317 RID: 82711 RVA: 0x00253930 File Offset: 0x00251B30
		public bool IsSelected(Item item)
		{
			GClass3455.ISelectionContext iselectionContext_ = this.IselectionContext_0;
			return iselectionContext_ != null && iselectionContext_.IsSelected(item);
		}

		// Token: 0x06014318 RID: 82712 RVA: 0x00253944 File Offset: 0x00251B44
		public void ToggleSelection(GClass3455 context)
		{
			GClass3455.ISelectionContext iselectionContext_ = this.IselectionContext_0;
			if (iselectionContext_ == null)
			{
				return;
			}
			iselectionContext_.ToggleSelection(context);
		}

		// Token: 0x04010D1A RID: 68890
		[CompilerGenerated]
		private Action<Item, bool> action_0;

		// Token: 0x04010D1B RID: 68891
		[NonSerialized]
		public GClass3455.ISelectionContext IselectionContext_0;
	}
}
