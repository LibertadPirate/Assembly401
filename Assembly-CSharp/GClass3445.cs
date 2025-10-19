using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001AC0 RID: 6848
public class GClass3445 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D0F4 RID: 53492 RVA: 0x00201A8B File Offset: 0x001FFC8B
	public GClass3445(GClass3617 dialogController, MongoID traderId, MongoID dialogId, MongoID lineId, MongoID? embeddedDialogId, bool queued)
	{
		this.Gclass3617_0 = dialogController;
		this.TraderId = traderId;
		this.DialogId = dialogId;
		this.LineId = lineId;
		this.EmbeddedDialogId = embeddedDialogId;
		this.Queued = queued;
	}

	// Token: 0x0600D0F5 RID: 53493 RVA: 0x0056A17C File Offset: 0x0056837C
	public GStruct153 Execute()
	{
		GStruct155 gstruct = this.Gclass3617_0.SetDialogProgress(this.TraderId, this.DialogId, new MongoID?(this.LineId));
		if (!gstruct.Succeeded)
		{
			return gstruct.Error;
		}
		return new GStruct153(this);
	}

	// Token: 0x0600D0F6 RID: 53494 RVA: 0x00201AC0 File Offset: 0x001FFCC0
	public void RollBack()
	{
	}

	// Token: 0x0600D0F7 RID: 53495 RVA: 0x00201AC2 File Offset: 0x001FFCC2
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600D0F8 RID: 53496 RVA: 0x00201AC4 File Offset: 0x001FFCC4
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A219 RID: 41497
	public readonly MongoID TraderId;

	// Token: 0x0400A21A RID: 41498
	public readonly MongoID DialogId;

	// Token: 0x0400A21B RID: 41499
	public readonly MongoID LineId;

	// Token: 0x0400A21C RID: 41500
	public readonly MongoID? EmbeddedDialogId;

	// Token: 0x0400A21D RID: 41501
	public readonly bool Queued;

	// Token: 0x0400A21E RID: 41502
	[NonSerialized]
	public GClass3617 Gclass3617_0;
}
