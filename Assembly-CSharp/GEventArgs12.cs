using System;
using EFT.InventoryLogic;

// Token: 0x02001A54 RID: 6740
public class GEventArgs12 : GEventArgs1
{
	// Token: 0x0600CDBF RID: 52671 RVA: 0x001FF7B1 File Offset: 0x001FD9B1
	public GEventArgs12(Item item, EBoundItem index, CommandStatus status, IItemOwner owner) : base(item, status, owner, null)
	{
		this.Item = item;
		this.Index = index;
	}

	// Token: 0x0400A03B RID: 41019
	public new readonly Item Item;

	// Token: 0x0400A03C RID: 41020
	public readonly EBoundItem Index;
}
