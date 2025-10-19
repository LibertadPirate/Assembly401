using System;
using EFT.InventoryLogic;

// Token: 0x02001A53 RID: 6739
public class GEventArgs11 : GEventArgs1
{
	// Token: 0x0600CDBE RID: 52670 RVA: 0x001FF796 File Offset: 0x001FD996
	public GEventArgs11(Item item, EBoundItem index, CommandStatus status, IItemOwner owner) : base(item, status, owner, null)
	{
		this.Item = item;
		this.Index = index;
	}

	// Token: 0x0400A039 RID: 41017
	public new readonly Item Item;

	// Token: 0x0400A03A RID: 41018
	public readonly EBoundItem Index;
}
