using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001AA9 RID: 6825
public class GClass3424 : GClass3421, GInterface433, IExecute, IRollback, IRaiseEvents, GInterface428, GInterface424
{
	// Token: 0x17002388 RID: 9096
	// (get) Token: 0x0600D071 RID: 53361 RVA: 0x00201043 File Offset: 0x001FF243
	public ItemAddress To { get; }

	// Token: 0x0600D072 RID: 53362 RVA: 0x0020104B File Offset: 0x001FF24B
	public GClass3424(GClass3421 result, ItemAddress to, GClass3405 addResult, IDestroyResult destroyResult) : base(result)
	{
		this.To = to;
		this.Gclass3405_0 = addResult;
		this.IDestroyResult = destroyResult;
	}

	// Token: 0x0600D073 RID: 53363 RVA: 0x0020106A File Offset: 0x001FF26A
	public override GStruct153 Execute()
	{
		base.Execute();
		return InteractionsHandlerClass.SplitExact(this.Item_0, base.Count, this.To, this.TraderControllerClass, this.IIdGenerator, false);
	}

	// Token: 0x0600D074 RID: 53364 RVA: 0x00569768 File Offset: 0x00567968
	public void ExecuteWithNewCount(TraderControllerClass itemController, int count)
	{
		base.Execute();
		GStruct154<GClass3424> value = InteractionsHandlerClass.SplitExact(this.Item_0, count, this.To, this.TraderControllerClass, this.IIdGenerator, true);
		itemController.TryRunNetworkTransaction(value, null);
	}

	// Token: 0x0600D075 RID: 53365 RVA: 0x0020109C File Offset: 0x001FF29C
	public override void RollBack()
	{
		base.RollBack();
		this.IDestroyResult.RollBack();
		this.Gclass3405_0.RollBack();
	}

	// Token: 0x0600D076 RID: 53366 RVA: 0x002010BA File Offset: 0x001FF2BA
	public override void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		base.RaiseEvents(controller, status);
		if (status == CommandStatus.Succeed)
		{
			this.Gclass3405_0.RaiseEvents(controller, CommandStatus.Begin);
			this.Gclass3405_0.RaiseEvents(controller, CommandStatus.Succeed);
		}
	}

	// Token: 0x0600D077 RID: 53367 RVA: 0x005697AC File Offset: 0x005679AC
	public override bool CanExecute(TraderControllerClass controller)
	{
		return this.Item_0.CheckAction(this.To).Succeeded;
	}

	// Token: 0x0400A1BA RID: 41402
	[NonSerialized]
	public GClass3405 Gclass3405_0;

	// Token: 0x0400A1BB RID: 41403
	[NonSerialized]
	public IDestroyResult IDestroyResult;

	// Token: 0x0400A1BC RID: 41404
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_1;
}
