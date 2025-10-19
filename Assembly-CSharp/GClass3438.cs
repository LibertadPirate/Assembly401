using System;
using EFT.InventoryLogic;

// Token: 0x02001AB9 RID: 6841
public class GClass3438 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D0D1 RID: 53457 RVA: 0x00201757 File Offset: 0x001FF957
	public GClass3438(MapComponent map, MapMarker marker)
	{
		this.Map = map;
		this.Marker = marker;
	}

	// Token: 0x0600D0D2 RID: 53458 RVA: 0x0020176D File Offset: 0x001FF96D
	public GStruct153 Execute()
	{
		return this.Map.CreateMarker(this.Marker, false);
	}

	// Token: 0x0600D0D3 RID: 53459 RVA: 0x00201786 File Offset: 0x001FF986
	public void RollBack()
	{
		this.Map.Markers.Remove(this.Marker);
	}

	// Token: 0x0600D0D4 RID: 53460 RVA: 0x0020179F File Offset: 0x001FF99F
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		this.Map.Item.Parent.GetOwner().RaiseCreateMapMarkerEvent(new GEventArgs14(this.Map, this.Marker, status, controller));
	}

	// Token: 0x0600D0D5 RID: 53461 RVA: 0x0056A064 File Offset: 0x00568264
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.Map.Item.CheckAction(null).Succeeded;
	}

	// Token: 0x0400A200 RID: 41472
	public readonly MapComponent Map;

	// Token: 0x0400A201 RID: 41473
	public readonly MapMarker Marker;
}
