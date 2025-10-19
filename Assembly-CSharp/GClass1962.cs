using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001071 RID: 4209
public class GClass1962 : BaseDescriptorClass
{
	// Token: 0x0600842B RID: 33835 RVA: 0x00487A68 File Offset: 0x00485C68
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.MapItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		GStruct154<GClass3440> gstruct2 = gstruct.Value.GetItemComponent<MapComponent>().DeleteMarker(this.X, this.Y, true);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		return new GClass3486(base.OperationId, player.InventoryController, gstruct2.Value);
	}

	// Token: 0x0600842C RID: 33836 RVA: 0x001D000D File Offset: 0x001CE20D
	public override string ToString()
	{
		return string.Format("{0}, MapItemId: {1}, X: {2}, Y: {3}", new object[]
		{
			base.ToString(),
			this.MapItemId,
			this.X,
			this.Y
		});
	}

	// Token: 0x04006E78 RID: 28280
	public string MapItemId;

	// Token: 0x04006E79 RID: 28281
	public int X;

	// Token: 0x04006E7A RID: 28282
	public int Y;
}
