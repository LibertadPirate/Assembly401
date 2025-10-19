using System;
using EFT.InventoryLogic;

// Token: 0x02001A8A RID: 6794
public interface GInterface429 : GInterface424, IRaiseEvents, IRollback
{
	// Token: 0x1700234F RID: 9039
	// (get) Token: 0x0600CFCA RID: 53194
	Item TargetItem { get; }
}
