using System;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;

// Token: 0x02002038 RID: 8248
public class GClass3460 : GClass3458
{
	// Token: 0x06010089 RID: 65673 RVA: 0x00225E3B File Offset: 0x0022403B
	public GClass3460(StashItemClass item, ETradeMode tradeMode, ETradingSide side) : base(item, (side == ETradingSide.Player) ? EItemViewType.TradingPlayer : EItemViewType.TradingTrader)
	{
		this.TradeMode = tradeMode;
		this.TradeSide = side;
	}

	// Token: 0x0601008A RID: 65674 RVA: 0x00225E59 File Offset: 0x00224059
	public GClass3460(Item item, GClass3460 sourceContext) : base(item, sourceContext)
	{
		this.TradeMode = sourceContext.TradeMode;
		this.TradeSide = sourceContext.TradeSide;
	}

	// Token: 0x0601008B RID: 65675 RVA: 0x00225E7B File Offset: 0x0022407B
	public override ItemContextAbstractClass CreateChild(Item item)
	{
		return new GClass3460(item, this);
	}

	// Token: 0x0400C478 RID: 50296
	public readonly ETradeMode TradeMode;

	// Token: 0x0400C479 RID: 50297
	public readonly ETradingSide TradeSide;
}
