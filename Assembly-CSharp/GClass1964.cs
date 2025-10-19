using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001073 RID: 4211
public class GClass1964 : BaseDescriptorClass
{
	// Token: 0x06008431 RID: 33841 RVA: 0x00487B48 File Offset: 0x00485D48
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.MapItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		GStruct154<GClass3439> gstruct2 = gstruct.Value.GetItemComponent<MapComponent>().EditMarker(this.MapMarker, this.X, this.Y, true);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		return new GClass3488(base.OperationId, player.InventoryController, gstruct2.Value);
	}

	// Token: 0x06008432 RID: 33842 RVA: 0x00487BD8 File Offset: 0x00485DD8
	public override string ToString()
	{
		return string.Format("{0}, MapItemId: {1}, X: {2}, Y: {3}, MapMarker: {4}", new object[]
		{
			base.ToString(),
			this.MapItemId,
			this.X,
			this.Y,
			this.MapMarker
		});
	}

	// Token: 0x04006E7C RID: 28284
	public string MapItemId;

	// Token: 0x04006E7D RID: 28285
	public int X;

	// Token: 0x04006E7E RID: 28286
	public int Y;

	// Token: 0x04006E7F RID: 28287
	public MapMarker MapMarker;
}
