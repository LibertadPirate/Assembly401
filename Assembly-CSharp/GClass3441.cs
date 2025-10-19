using System;
using EFT.InventoryLogic;

// Token: 0x02001ABC RID: 6844
public class GClass3441 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D0E0 RID: 53472 RVA: 0x00201915 File Offset: 0x001FFB15
	public GClass3441(TagComponent tag, string name, int color, string oldName, int oldColor)
	{
		this.Tag = tag;
		this.String_0 = oldName;
		this.Int_0 = oldColor;
		this.Name = name;
		this.Color = color;
	}

	// Token: 0x0600D0E1 RID: 53473 RVA: 0x00201942 File Offset: 0x001FFB42
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0600D0E2 RID: 53474 RVA: 0x00201945 File Offset: 0x001FFB45
	public GStruct153 Execute()
	{
		return this.Tag.Set(this.Name, this.Color, false);
	}

	// Token: 0x0600D0E3 RID: 53475 RVA: 0x00201964 File Offset: 0x001FFB64
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		if (status == CommandStatus.Succeed)
		{
			this.Tag.Item.RaiseRefreshEvent(false, false);
		}
	}

	// Token: 0x0600D0E4 RID: 53476 RVA: 0x0020197C File Offset: 0x001FFB7C
	public void RollBack()
	{
		this.Tag.Set(this.String_0, this.Int_0, false);
	}

	// Token: 0x0400A20B RID: 41483
	public readonly TagComponent Tag;

	// Token: 0x0400A20C RID: 41484
	public readonly string Name;

	// Token: 0x0400A20D RID: 41485
	public readonly int Color;

	// Token: 0x0400A20E RID: 41486
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A20F RID: 41487
	[NonSerialized]
	public int Int_0;
}
