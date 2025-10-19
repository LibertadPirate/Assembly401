using System;
using EFT;

// Token: 0x02001081 RID: 4225
public class GClass1978 : BaseDescriptorClass
{
	// Token: 0x06008459 RID: 33881 RVA: 0x001D0269 File Offset: 0x001CE469
	public GClass1978()
	{
	}

	// Token: 0x0600845A RID: 33882 RVA: 0x001D0271 File Offset: 0x001CE471
	public GClass1978(GClass3496 operation)
	{
		base.Operation = operation;
		this.TraderId = operation.TraderId;
		this.DialogId = operation.DialogId;
		this.LineId = operation.LineId;
	}

	// Token: 0x0600845B RID: 33883 RVA: 0x004883EC File Offset: 0x004865EC
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		Player player2 = player as Player;
		GClass3617 gclass = (player2 != null) ? player2.GClass3617_0 : null;
		if (gclass == null)
		{
			return new GClass1522("DialogController not available");
		}
		GStruct154<GClass3445> dialogProgressResult = gclass.GetDialogProgressResult(this);
		if (dialogProgressResult.Failed)
		{
			return dialogProgressResult.Error;
		}
		return new GClass3496(base.OperationId, player.InventoryController, dialogProgressResult.Value);
	}

	// Token: 0x0600845C RID: 33884 RVA: 0x0048845C File Offset: 0x0048665C
	public override string ToString()
	{
		return string.Format("{0}, TraderId: {1}, DialogId: {2}, LineId: {3}", new object[]
		{
			base.ToString(),
			this.TraderId,
			this.DialogId,
			this.LineId
		});
	}

	// Token: 0x04006E94 RID: 28308
	public MongoID TraderId;

	// Token: 0x04006E95 RID: 28309
	public MongoID DialogId;

	// Token: 0x04006E96 RID: 28310
	public MongoID LineId;
}
