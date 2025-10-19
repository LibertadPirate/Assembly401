using System;

namespace EFT.InventoryLogic
{
	// Token: 0x020019FF RID: 6655
	[Serializable]
	public class WeightMultipliers
	{
		// Token: 0x1700220A RID: 8714
		// (get) Token: 0x0600CB7E RID: 52094 RVA: 0x001FE4D9 File Offset: 0x001FC6D9
		// (set) Token: 0x0600CB7F RID: 52095 RVA: 0x001FE4E1 File Offset: 0x001FC6E1
		public CurveMultiplier[] multipliers { get; set; }
	}
}
