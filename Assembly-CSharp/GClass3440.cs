using System;
using EFT.InventoryLogic;

// Token: 0x02001ABB RID: 6843
public class GClass3440 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D0DB RID: 53467 RVA: 0x00201884 File Offset: 0x001FFA84
	public GClass3440(MapComponent map, int x, int y, MapMarker deletedMarker)
	{
		this.Map = map;
		this.X = x;
		this.Y = y;
		this.MapMarker_0 = deletedMarker;
	}

	// Token: 0x0600D0DC RID: 53468 RVA: 0x002018A9 File Offset: 0x001FFAA9
	public GStruct153 Execute()
	{
		return this.Map.DeleteMarker(this.X, this.Y, false);
	}

	// Token: 0x0600D0DD RID: 53469 RVA: 0x002018C8 File Offset: 0x001FFAC8
	public void RollBack()
	{
		this.Map.Markers.Add(this.MapMarker_0);
	}

	// Token: 0x0600D0DE RID: 53470 RVA: 0x002018E0 File Offset: 0x001FFAE0
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		this.Map.Item.Parent.GetOwner().RaiseDeleteMapMarkerEvent(new GEventArgs16(this.Map, this.X, this.Y, status, controller));
	}

	// Token: 0x0600D0DF RID: 53471 RVA: 0x0056A0B4 File Offset: 0x005682B4
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.Map.Item.CheckAction(null).Succeeded;
	}

	// Token: 0x0400A207 RID: 41479
	public readonly MapComponent Map;

	// Token: 0x0400A208 RID: 41480
	public readonly int X;

	// Token: 0x0400A209 RID: 41481
	public readonly int Y;

	// Token: 0x0400A20A RID: 41482
	[NonSerialized]
	public MapMarker MapMarker_0;
}
