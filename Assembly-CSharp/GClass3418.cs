using System;
using EFT.InventoryLogic;

// Token: 0x02001AA6 RID: 6822
public abstract class GClass3418 : GInterface430, IRaiseEvents, IRollback, GInterface433, IExecute
{
	// Token: 0x17002386 RID: 9094
	// (get) Token: 0x0600D067 RID: 53351 RVA: 0x00200F97 File Offset: 0x001FF197
	public IRaiseEvents OperationResult
	{
		get
		{
			return this.Ginterface433_0;
		}
	}

	// Token: 0x0600D068 RID: 53352 RVA: 0x00200F9F File Offset: 0x001FF19F
	public GClass3418(GInterface433 operationResult)
	{
		this.Ginterface433_0 = operationResult;
	}

	// Token: 0x0600D069 RID: 53353 RVA: 0x00200FAE File Offset: 0x001FF1AE
	public GStruct153 Execute()
	{
		return this.Ginterface433_0.Execute();
	}

	// Token: 0x0600D06A RID: 53354 RVA: 0x00200FBB File Offset: 0x001FF1BB
	public void RollBack()
	{
		this.Ginterface433_0.RollBack();
	}

	// Token: 0x0600D06B RID: 53355 RVA: 0x00200FC8 File Offset: 0x001FF1C8
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		this.Ginterface433_0.RaiseEvents(controller, status);
	}

	// Token: 0x0600D06C RID: 53356 RVA: 0x00200FD7 File Offset: 0x001FF1D7
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.Ginterface433_0.CanExecute(itemController);
	}

	// Token: 0x0400A1B8 RID: 41400
	[NonSerialized]
	public GInterface433 Ginterface433_0;
}
