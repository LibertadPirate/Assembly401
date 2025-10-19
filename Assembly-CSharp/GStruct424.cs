using System;
using EFT.InventoryLogic;

// Token: 0x02001A9C RID: 6812
public readonly struct GStruct424 : GInterface407, IRaiseEvents, IRollback
{
	// Token: 0x1700237F RID: 9087
	// (get) Token: 0x0600D04C RID: 53324 RVA: 0x00200DE4 File Offset: 0x001FEFE4
	public bool IsRealResize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600D04D RID: 53325 RVA: 0x00200DE7 File Offset: 0x001FEFE7
	public void RollBack()
	{
	}

	// Token: 0x0600D04E RID: 53326 RVA: 0x00200DE9 File Offset: 0x001FEFE9
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600D04F RID: 53327 RVA: 0x00200DEB File Offset: 0x001FEFEB
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}
}
