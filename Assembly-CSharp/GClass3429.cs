using System;
using EFT.InventoryLogic;

// Token: 0x02001AAF RID: 6831
public class GClass3429 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D0A0 RID: 53408 RVA: 0x002013F6 File Offset: 0x001FF5F6
	public GClass3429(RecodableComponent recodable, bool newValue, string profileId)
	{
		this.Recodable = recodable;
		this.NewValue = newValue;
		this.String_0 = profileId;
	}

	// Token: 0x0600D0A1 RID: 53409 RVA: 0x00201413 File Offset: 0x001FF613
	public GStruct153 Execute()
	{
		return InteractionsHandlerClass.Recode(this.Recodable, !this.Recodable.IsEncoded, this.String_0, false);
	}

	// Token: 0x0600D0A2 RID: 53410 RVA: 0x0020143A File Offset: 0x001FF63A
	public void RollBack()
	{
		this.Recodable.SetEncoded(!this.NewValue);
		this.Recodable.Item.RaiseRefreshEvent(true, true);
	}

	// Token: 0x0600D0A3 RID: 53411 RVA: 0x00201462 File Offset: 0x001FF662
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		this.Recodable.Item.Parent.RaiseRemoveEvent(this.Recodable.Item, (status == CommandStatus.Begin) ? CommandStatus.Begin : CommandStatus.Failed, controller);
		if (status == CommandStatus.Succeed)
		{
			this.Recodable.Item.RaiseRefreshEvent(true, true);
		}
	}

	// Token: 0x0600D0A4 RID: 53412 RVA: 0x00569C58 File Offset: 0x00567E58
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.Recodable.Item.CheckAction(null).Succeeded;
	}

	// Token: 0x0400A1DE RID: 41438
	public readonly RecodableComponent Recodable;

	// Token: 0x0400A1DF RID: 41439
	public readonly bool NewValue;

	// Token: 0x0400A1E0 RID: 41440
	[NonSerialized]
	public string String_0;
}
