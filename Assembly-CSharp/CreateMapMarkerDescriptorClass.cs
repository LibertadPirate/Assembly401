using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001070 RID: 4208
public class CreateMapMarkerDescriptorClass : BaseDescriptorClass
{
	// Token: 0x06008428 RID: 33832 RVA: 0x004879E4 File Offset: 0x00485BE4
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.MapItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		GStruct154<GClass3438> gstruct2 = gstruct.Value.GetItemComponent<MapComponent>().CreateMarker(this.MapMarker, true);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		return new GClass3485(base.OperationId, player.InventoryController, gstruct2.Value);
	}

	// Token: 0x06008429 RID: 33833 RVA: 0x001CFFE7 File Offset: 0x001CE1E7
	public override string ToString()
	{
		return string.Format("{0}, MapItemId: {1}, MapMarker: {2}", base.ToString(), this.MapItemId, this.MapMarker);
	}

	// Token: 0x04006E76 RID: 28278
	public string MapItemId;

	// Token: 0x04006E77 RID: 28279
	public MapMarker MapMarker;
}
