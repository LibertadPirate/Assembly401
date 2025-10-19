using System;
using Comfort.Common;

namespace EFT.InventoryLogic
{
	// Token: 0x02001914 RID: 6420
	public abstract class InventoryError : GClass1540
	{
		// Token: 0x0600C7AD RID: 51117 RVA: 0x001FB9F3 File Offset: 0x001F9BF3
		public override string GetLocalizedDescription()
		{
			return this.ToString();
		}

		// Token: 0x0600C7AE RID: 51118 RVA: 0x001FB9FB File Offset: 0x001F9BFB
		public IResult ToResult()
		{
			return new GClass3123(this);
		}

		// Token: 0x0600C7AF RID: 51119 RVA: 0x001FBA03 File Offset: 0x001F9C03
		public InventoryError()
		{
		}

		// Token: 0x04009C8C RID: 40076
		public const string PLAYER_IS_BUSY_ERROR = "Inventory/PlayerIsBusy";
	}
}
