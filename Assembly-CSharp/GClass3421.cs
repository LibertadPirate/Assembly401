using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001AAA RID: 6826
public class GClass3421 : GInterface424, IRaiseEvents, IRollback
{
	// Token: 0x17002389 RID: 9097
	// (get) Token: 0x0600D078 RID: 53368 RVA: 0x002010E2 File Offset: 0x001FF2E2
	public int Count
	{
		get
		{
			return this.ResultItem.StackObjectsCount;
		}
	}

	// Token: 0x1700238A RID: 9098
	// (get) Token: 0x0600D079 RID: 53369 RVA: 0x002010EF File Offset: 0x001FF2EF
	public virtual Item Item
	{
		get
		{
			return this.Item_0;
		}
	}

	// Token: 0x1700238B RID: 9099
	// (get) Token: 0x0600D07A RID: 53370 RVA: 0x002010F7 File Offset: 0x001FF2F7
	public Item ResultItem { get; }

	// Token: 0x1700238C RID: 9100
	// (get) Token: 0x0600D07B RID: 53371 RVA: 0x002010FF File Offset: 0x001FF2FF
	public ItemAddress From { get; }

	// Token: 0x0600D07C RID: 53372 RVA: 0x00201107 File Offset: 0x001FF307
	public GClass3421(GClass3421 result) : this(result.Item_0, result.ResultItem, result.TraderControllerClass, result.IIdGenerator)
	{
		this.Bool_0 = result.Bool_0;
		this.Bool_1 = result.Bool_1;
	}

	// Token: 0x0600D07D RID: 53373 RVA: 0x0020113F File Offset: 0x001FF33F
	public GClass3421(Item sourceItem, Item cloneItem, TraderControllerClass itemController, IIdGenerator idGenerator)
	{
		this.Item_0 = sourceItem;
		this.ResultItem = cloneItem;
		this.From = this.Item_0.CurrentAddress;
		this.TraderControllerClass = itemController;
		this.IIdGenerator = idGenerator;
		this.Bool_0 = true;
	}

	// Token: 0x0600D07E RID: 53374 RVA: 0x005697D4 File Offset: 0x005679D4
	public virtual GStruct153 Execute()
	{
		if (this.Bool_0)
		{
			this.TraderControllerClass.Logger.LogError("SplitResult executed twice.", Array.Empty<object>());
		}
		if (this.Bool_1)
		{
			this.TraderControllerClass.Logger.LogError("Execution of finalized SplitResult.", Array.Empty<object>());
		}
		this.Bool_0 = true;
		this.Bool_1 = true;
		return new GClass1522("InternalSplitResult cannot be executed");
	}

	// Token: 0x0600D07F RID: 53375 RVA: 0x00569844 File Offset: 0x00567A44
	public virtual void RollBack()
	{
		if (!this.Bool_0)
		{
			this.TraderControllerClass.Logger.LogError("RollBack of not executed SplitResult.", Array.Empty<object>());
		}
		if (this.Bool_1)
		{
			this.TraderControllerClass.Logger.LogError("RollBack of finalized SplitResult.", Array.Empty<object>());
		}
		this.Bool_0 = false;
		this.Item_0.StackObjectsCount += this.Count;
		this.IIdGenerator.RollBack();
	}

	// Token: 0x0600D080 RID: 53376 RVA: 0x005698C0 File Offset: 0x00567AC0
	public virtual void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		CommandStatus status2 = (status == CommandStatus.Begin) ? CommandStatus.Begin : CommandStatus.Failed;
		if (this.Item_0.CurrentAddress != null)
		{
			this.Item_0.Parent.RaiseRemoveEvent(this.Item_0, status2, controller);
		}
		else
		{
			this.TraderControllerClass.Logger.LogError(string.Format("Failed raise event in Split.Operation, item {0} parent is null", this.Item_0), Array.Empty<object>());
		}
		if (status == CommandStatus.Succeed)
		{
			this.Item_0.RaiseRefreshEvent(false, true);
		}
	}

	// Token: 0x0600D081 RID: 53377 RVA: 0x00569934 File Offset: 0x00567B34
	public virtual bool CanExecute(TraderControllerClass itemController)
	{
		LockableComponent lockableComponent;
		return this.Item_0.CheckForLockable(out lockableComponent);
	}

	// Token: 0x0400A1BD RID: 41405
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A1BE RID: 41406
	[NonSerialized]
	public IIdGenerator IIdGenerator;

	// Token: 0x0400A1BF RID: 41407
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;

	// Token: 0x0400A1C0 RID: 41408
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A1C1 RID: 41409
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400A1C2 RID: 41410
	[CompilerGenerated]
	[NonSerialized]
	public Item Item_1;

	// Token: 0x0400A1C3 RID: 41411
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_0;
}
