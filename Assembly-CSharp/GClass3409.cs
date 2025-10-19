using System;
using EFT.InventoryLogic;

// Token: 0x02001A95 RID: 6805
public class GClass3409 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D020 RID: 53280 RVA: 0x00200C3B File Offset: 0x001FEE3B
	public GClass3409(Item item, int previousVersion)
	{
		this.Item_0 = item;
		this.Int_0 = previousVersion;
	}

	// Token: 0x0600D021 RID: 53281 RVA: 0x00200C51 File Offset: 0x001FEE51
	public GStruct153 Execute()
	{
		return new GStruct153(InteractionsHandlerClass.ChangeVersion(this.Item_0, false));
	}

	// Token: 0x0600D022 RID: 53282 RVA: 0x00200C64 File Offset: 0x001FEE64
	public void RollBack()
	{
		this.Item_0.Version = this.Int_0;
	}

	// Token: 0x0600D023 RID: 53283 RVA: 0x00200C77 File Offset: 0x001FEE77
	public void RaiseEvents(IItemOwner itemController, CommandStatus status)
	{
	}

	// Token: 0x0600D024 RID: 53284 RVA: 0x00200C79 File Offset: 0x001FEE79
	public bool CanExecute(TraderControllerClass controller)
	{
		return true;
	}

	// Token: 0x0400A18E RID: 41358
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A18F RID: 41359
	[NonSerialized]
	public int Int_0;
}
