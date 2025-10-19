using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001082 RID: 4226
public class GClass1979 : BaseDescriptorClass
{
	// Token: 0x0600845D RID: 33885 RVA: 0x004884AC File Offset: 0x004866AC
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		GStruct154<GClass3408> gstruct2 = InteractionsHandlerClass.Discard(gstruct.Value, player.InventoryController, true);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		return new GClass3498(base.OperationId, player.InventoryController, gstruct2.Value, this.ZoneId, this.Position, this.Rotation, player, this.SetupTime);
	}

	// Token: 0x0600845E RID: 33886 RVA: 0x001D02A4 File Offset: 0x001CE4A4
	public override string ToString()
	{
		return string.Format("{0}, ItemId: {1}, Position: {2}, Rotation: {3}", new object[]
		{
			base.ToString(),
			this.ItemId,
			this.Position,
			this.Rotation
		});
	}

	// Token: 0x04006E97 RID: 28311
	public string ItemId;

	// Token: 0x04006E98 RID: 28312
	public string ZoneId;

	// Token: 0x04006E99 RID: 28313
	public ClassVector3 Position;

	// Token: 0x04006E9A RID: 28314
	public ClassQuaternion Rotation;

	// Token: 0x04006E9B RID: 28315
	public float SetupTime;
}
