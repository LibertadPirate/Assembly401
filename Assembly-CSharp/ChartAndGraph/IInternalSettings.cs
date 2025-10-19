using System;

namespace ChartAndGraph
{
	// Token: 0x02000EF7 RID: 3831
	public interface IInternalSettings
	{
		// Token: 0x14000189 RID: 393
		// (add) Token: 0x06007745 RID: 30533
		// (remove) Token: 0x06007746 RID: 30534
		event EventHandler InternalOnDataUpdate;

		// Token: 0x1400018A RID: 394
		// (add) Token: 0x06007747 RID: 30535
		// (remove) Token: 0x06007748 RID: 30536
		event EventHandler InternalOnDataChanged;
	}
}
