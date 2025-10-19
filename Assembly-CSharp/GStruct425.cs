using System;
using EFT.InventoryLogic;

// Token: 0x02001A9D RID: 6813
public readonly struct GStruct425 : GInterface407, IRaiseEvents, IRollback
{
	// Token: 0x17002380 RID: 9088
	// (get) Token: 0x0600D050 RID: 53328 RVA: 0x00200DEE File Offset: 0x001FEFEE
	public bool IsRealResize
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600D051 RID: 53329 RVA: 0x00200DF1 File Offset: 0x001FEFF1
	public GStruct425(StashGridClass grid, XYCellSizeStruct oldSize, XYCellSizeStruct newSize)
	{
		this.StashGridClass = grid;
		this.XYCellSizeStruct = oldSize;
		this.XYCellSizeStruct_1 = newSize;
	}

	// Token: 0x0600D052 RID: 53330 RVA: 0x00200E08 File Offset: 0x001FF008
	public void RollBack()
	{
		if (this.XYCellSizeStruct != this.XYCellSizeStruct_1)
		{
			this.StashGridClass.ClampSize(this.XYCellSizeStruct.X, this.XYCellSizeStruct.Y, false);
		}
	}

	// Token: 0x0600D053 RID: 53331 RVA: 0x00200E3F File Offset: 0x001FF03F
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		if (status == CommandStatus.Succeed && this.XYCellSizeStruct != this.XYCellSizeStruct_1)
		{
			this.StashGridClass.RaiseResizeEvent();
		}
	}

	// Token: 0x0600D054 RID: 53332 RVA: 0x00200E63 File Offset: 0x001FF063
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A1AB RID: 41387
	[NonSerialized]
	public StashGridClass StashGridClass;

	// Token: 0x0400A1AC RID: 41388
	[NonSerialized]
	public XYCellSizeStruct XYCellSizeStruct;

	// Token: 0x0400A1AD RID: 41389
	[NonSerialized]
	public XYCellSizeStruct XYCellSizeStruct_1;
}
