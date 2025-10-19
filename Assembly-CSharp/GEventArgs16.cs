using System;
using EFT.InventoryLogic;

// Token: 0x02001A59 RID: 6745
public class GEventArgs16 : GEventArgs1
{
	// Token: 0x0600CDC4 RID: 52676 RVA: 0x001FF84D File Offset: 0x001FDA4D
	public GEventArgs16(MapComponent map, int x, int y, CommandStatus status, IItemOwner owner) : base(map.Item, status, owner, null)
	{
		this.Map = map;
		this.X = x;
		this.Y = y;
	}

	// Token: 0x0400A047 RID: 41031
	public readonly MapComponent Map;

	// Token: 0x0400A048 RID: 41032
	public readonly int X;

	// Token: 0x0400A049 RID: 41033
	public readonly int Y;
}
