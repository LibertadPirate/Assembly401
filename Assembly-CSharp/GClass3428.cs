using System;
using EFT.InventoryLogic;

// Token: 0x02001AAE RID: 6830
public class GClass3428 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D09B RID: 53403 RVA: 0x0020138D File Offset: 0x001FF58D
	public GClass3428(FoldableComponent foldable, bool newValue, GClass3416 resizeResult)
	{
		this.Foldable = foldable;
		this.NewValue = newValue;
		this.Gclass3416_0 = resizeResult;
	}

	// Token: 0x0600D09C RID: 53404 RVA: 0x002013AA File Offset: 0x001FF5AA
	public GStruct153 Execute()
	{
		return InteractionsHandlerClass.Fold(this.Foldable, this.NewValue, false);
	}

	// Token: 0x0600D09D RID: 53405 RVA: 0x002013C3 File Offset: 0x001FF5C3
	public void RollBack()
	{
		this.Foldable.SetFolded(!this.NewValue);
		this.Gclass3416_0.RollBack();
		this.Foldable.Item.RaiseRefreshEvent(true, true);
	}

	// Token: 0x0600D09E RID: 53406 RVA: 0x00569BD4 File Offset: 0x00567DD4
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		this.Foldable.Item.Parent.RaiseRemoveEvent(this.Foldable.Item, (status == CommandStatus.Succeed) ? CommandStatus.Failed : status, controller);
		if (status == CommandStatus.Succeed)
		{
			this.Foldable.Item.RaiseRefreshEvent(true, true);
		}
		this.Gclass3416_0.RaiseEvents(controller, status);
	}

	// Token: 0x0600D09F RID: 53407 RVA: 0x00569C30 File Offset: 0x00567E30
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.Foldable.Item.CheckAction(null).Succeeded;
	}

	// Token: 0x0400A1DB RID: 41435
	public readonly FoldableComponent Foldable;

	// Token: 0x0400A1DC RID: 41436
	public readonly bool NewValue;

	// Token: 0x0400A1DD RID: 41437
	[NonSerialized]
	public GClass3416 Gclass3416_0;
}
