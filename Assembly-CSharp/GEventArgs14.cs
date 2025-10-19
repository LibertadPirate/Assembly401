using System;
using EFT.InventoryLogic;

// Token: 0x02001A57 RID: 6743
public class GEventArgs14 : GEventArgs1
{
	// Token: 0x0600CDC2 RID: 52674 RVA: 0x001FF7FD File Offset: 0x001FD9FD
	public GEventArgs14(MapComponent map, MapMarker mapMarker, CommandStatus status, IItemOwner owner) : base(map.Item, status, owner, null)
	{
		this.Map = map;
		this.MapMarker = mapMarker;
	}

	// Token: 0x0400A041 RID: 41025
	public readonly MapComponent Map;

	// Token: 0x0400A042 RID: 41026
	public readonly MapMarker MapMarker;
}
