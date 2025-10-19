using System;
using EFT.InventoryLogic;

// Token: 0x02001ABA RID: 6842
public class GClass3439 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D0D6 RID: 53462 RVA: 0x002017CE File Offset: 0x001FF9CE
	public GClass3439(MapComponent map, MapMarker marker, int x, int y, MapMarker originalMarker)
	{
		this.Map = map;
		this.Marker = marker;
		this.X = x;
		this.Y = y;
		this.MapMarker_0 = originalMarker;
	}

	// Token: 0x0600D0D7 RID: 53463 RVA: 0x002017FB File Offset: 0x001FF9FB
	public GStruct153 Execute()
	{
		return this.Map.EditMarker(this.Marker, this.X, this.Y, false);
	}

	// Token: 0x0600D0D8 RID: 53464 RVA: 0x00201820 File Offset: 0x001FFA20
	public void RollBack()
	{
		MapMarker marker = this.Map.GetMarker(this.X, this.Y);
		if (marker == null)
		{
			return;
		}
		marker.CopyFieldsFrom(this.MapMarker_0);
	}

	// Token: 0x0600D0D9 RID: 53465 RVA: 0x00201849 File Offset: 0x001FFA49
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		this.Map.Item.Parent.GetOwner().RaiseEditMapMarkerEvent(new GEventArgs15(this.Map, this.X, this.Y, this.Marker, status, controller));
	}

	// Token: 0x0600D0DA RID: 53466 RVA: 0x0056A08C File Offset: 0x0056828C
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.Map.Item.CheckAction(null).Succeeded;
	}

	// Token: 0x0400A202 RID: 41474
	public readonly MapComponent Map;

	// Token: 0x0400A203 RID: 41475
	public readonly MapMarker Marker;

	// Token: 0x0400A204 RID: 41476
	public readonly int X;

	// Token: 0x0400A205 RID: 41477
	public readonly int Y;

	// Token: 0x0400A206 RID: 41478
	[NonSerialized]
	public MapMarker MapMarker_0;
}
