using System;
using EFT.InventoryLogic;

// Token: 0x02001A58 RID: 6744
public class GEventArgs15 : GEventArgs1
{
	// Token: 0x0600CDC3 RID: 52675 RVA: 0x001FF81D File Offset: 0x001FDA1D
	public GEventArgs15(MapComponent map, int x, int y, MapMarker mapMarker, CommandStatus status, IItemOwner owner) : base(map.Item, status, owner, null)
	{
		this.X = x;
		this.Y = y;
		this.Map = map;
		this.MapMarker = mapMarker;
	}

	// Token: 0x0400A043 RID: 41027
	public readonly int X;

	// Token: 0x0400A044 RID: 41028
	public readonly int Y;

	// Token: 0x0400A045 RID: 41029
	public readonly MapComponent Map;

	// Token: 0x0400A046 RID: 41030
	public readonly MapMarker MapMarker;
}
