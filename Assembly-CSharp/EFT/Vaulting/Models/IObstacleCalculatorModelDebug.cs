using System;

namespace EFT.Vaulting.Models
{
	// Token: 0x02001652 RID: 5714
	public interface IObstacleCalculatorModelDebug : GInterface299
	{
		// Token: 0x17001CB0 RID: 7344
		// (get) Token: 0x0600B580 RID: 46464
		// (set) Token: 0x0600B581 RID: 46465
		float MaxHeightOffset { get; set; }

		// Token: 0x17001CB1 RID: 7345
		// (get) Token: 0x0600B582 RID: 46466
		// (set) Token: 0x0600B583 RID: 46467
		float SlopedAreaThreshold { get; set; }

		// Token: 0x17001CB2 RID: 7346
		// (get) Token: 0x0600B584 RID: 46468
		// (set) Token: 0x0600B585 RID: 46469
		float RectangleAreaThreshold { get; set; }
	}
}
