using System;
using EFT.InventoryLogic;

// Token: 0x02001A4E RID: 6734
public class GEventArgs6 : GEventArgs1
{
	// Token: 0x0600CDB9 RID: 52665 RVA: 0x001FF712 File Offset: 0x001FD912
	public GEventArgs6(Item item, float examineTime, CommandStatus status, IItemOwner owner) : base(item, status, owner, null)
	{
		this.ExamineTime = examineTime;
	}

	// Token: 0x0400A030 RID: 41008
	public readonly float ExamineTime;
}
