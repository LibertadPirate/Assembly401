using System;
using EFT.InventoryLogic;

// Token: 0x02001A55 RID: 6741
public class GEventArgs18 : EventArgs
{
	// Token: 0x0600CDC0 RID: 52672 RVA: 0x001FF7CC File Offset: 0x001FD9CC
	public GEventArgs18(Item item, EFT.InventoryLogic.IContainer container, bool refreshIcon, bool checkMagazine)
	{
		this.Item = item;
		this.Container = container;
		this.RefreshIcon = refreshIcon;
		this.CheckMagazine = checkMagazine;
	}

	// Token: 0x0400A03D RID: 41021
	public readonly Item Item;

	// Token: 0x0400A03E RID: 41022
	public readonly EFT.InventoryLogic.IContainer Container;

	// Token: 0x0400A03F RID: 41023
	public readonly bool RefreshIcon;

	// Token: 0x0400A040 RID: 41024
	public readonly bool CheckMagazine;
}
