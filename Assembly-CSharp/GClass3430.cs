using System;
using EFT.InventoryLogic;

// Token: 0x02001AB0 RID: 6832
public class GClass3430 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D0A5 RID: 53413 RVA: 0x002014A2 File Offset: 0x001FF6A2
	public GClass3430(TogglableComponent togglable, bool newValue)
	{
		this.Togglable = togglable;
		this.Bool_0 = newValue;
	}

	// Token: 0x0600D0A6 RID: 53414 RVA: 0x002014B8 File Offset: 0x001FF6B8
	public GStruct153 Execute()
	{
		return this.Togglable.Set(this.Bool_0, false, false);
	}

	// Token: 0x0600D0A7 RID: 53415 RVA: 0x002014D2 File Offset: 0x001FF6D2
	public void RollBack()
	{
		this.Togglable.Set(!this.Bool_0, false, false);
	}

	// Token: 0x0600D0A8 RID: 53416 RVA: 0x002014EB File Offset: 0x001FF6EB
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		if (status == CommandStatus.Succeed)
		{
			this.Togglable.Item.RaiseRefreshEvent(true, true);
		}
	}

	// Token: 0x0600D0A9 RID: 53417 RVA: 0x00569C80 File Offset: 0x00567E80
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.Togglable.Item.CheckAction(null).Succeeded;
	}

	// Token: 0x0400A1E1 RID: 41441
	public readonly TogglableComponent Togglable;

	// Token: 0x0400A1E2 RID: 41442
	[NonSerialized]
	public bool Bool_0;
}
